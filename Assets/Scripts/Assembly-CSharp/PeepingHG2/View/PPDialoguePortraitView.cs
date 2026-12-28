using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PeepingHG2.View
{
	public class PPDialoguePortraitView : Singleton<PPDialoguePortraitView>
	{
		[SerializeField]
		private RectTransform m_ViewContainer;

		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		private Dictionary<string, PPSpineSkeletonSettingsModel> m_SettingsDic;

		private PPSpineSkeletonSettingsModel m_CurrentSettings;

		private PPShowSpineSettingModel m_CurrentShowSpineSettingModel;

		private PPSpinePlayer m_CurrentPlayer;

		private AsyncOperationHandle<GameObject> m_CurrentPrefabHandle;

		private const float INIT_WAIT_TIMEOUT = 10f;

		private readonly List<AsyncOperationHandle<GameObject>> m_PreloadHandles = new List<AsyncOperationHandle<GameObject>>();

		private bool m_IsInitialized;

		private bool m_IsPreloading;

		private static bool IsDialogueUIHidden
		{
			get
			{
				if (Singleton<PPCoreApplication>.Instance != null)
				{
					return Singleton<PPCoreApplication>.Instance.IsDialogueUIHidden;
				}
				return false;
			}
		}

		public void Init(PPSpineSkeletonSettingsMeta settingsMeta, bool loadOnDemand)
		{
			m_SettingsDic = new Dictionary<string, PPSpineSkeletonSettingsModel>();
			foreach (PPSpineSkeletonSetting skeletonSetting in settingsMeta.SkeletonSettings)
			{
				m_SettingsDic[PPSpineSkeletonSettingsModel.GetKey(skeletonSetting.Actor, skeletonSetting.Variant)] = PPSpineSkeletonSettingsModel.Create(skeletonSetting);
			}
			ReleasePreloadHandles();
			if (!loadOnDemand)
			{
				PreloadAllAsync().Forget();
			}
			m_IsInitialized = true;
			PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
			if (instance != null)
			{
				instance.OnDialogueUIHiddenChanged += SetContentHidden;
			}
		}

		protected override void OnDestroy()
		{
			PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
			if (instance != null)
			{
				instance.OnDialogueUIHiddenChanged -= SetContentHidden;
			}
			PPSpinePrefabLoader.Release(ref m_CurrentPrefabHandle);
			ReleasePreloadHandles();
			base.OnDestroy();
		}

		public void Show(PPShowSpineSettingModel showSpineSettingModel)
		{
			if (showSpineSettingModel == null)
			{
				ResetView();
				return;
			}
			string key = PPSpineSkeletonSettingsModel.GetKey(showSpineSettingModel.Actor, showSpineSettingModel.Variant);
			if (m_CurrentPlayer == null || PPSpineSkeletonSettingsModel.GetKey(m_CurrentSettings.Actor, m_CurrentSettings.Variant) != key)
			{
				if (m_CurrentPlayer != null)
				{
					ResetView();
				}
				if (!m_SettingsDic.TryGetValue(key, out m_CurrentSettings))
				{
					if (!string.IsNullOrEmpty(showSpineSettingModel.Variant))
					{
						PPLog.Warning($"[PPDialoguePortraitView] character-portrait-settings 找不到立繪：{showSpineSettingModel.Actor}（外觀變體：{showSpineSettingModel.Variant}）");
					}
					return;
				}
				if (!PPSpinePrefabLoader.TryLoad(m_CurrentSettings.PrefabReference, m_CurrentSettings.Actor?.Id, out m_CurrentPrefabHandle))
				{
					m_CurrentSettings = null;
					return;
				}
				m_CurrentPlayer = Object.Instantiate(m_CurrentPrefabHandle.Result, m_ViewContainer).GetComponent<PPSpinePlayer>();
			}
			int num;
			if (m_CurrentShowSpineSettingModel != null)
			{
				num = ((m_CurrentShowSpineSettingModel.Actor != showSpineSettingModel.Actor) ? 1 : 0);
				if (num == 0 && !(m_CurrentShowSpineSettingModel.Animation != showSpineSettingModel.Animation))
				{
					if (m_CurrentShowSpineSettingModel.IsLoop != showSpineSettingModel.IsLoop)
					{
						m_CurrentPlayer.SetTrackLoop(0, showSpineSettingModel.IsLoop);
					}
					goto IL_017a;
				}
			}
			else
			{
				num = 1;
			}
			m_CurrentPlayer.PlayMainAnimation(showSpineSettingModel.Animation, showSpineSettingModel.IsLoop);
			goto IL_017a;
			IL_017a:
			PPSpineTrackApplier.Apply(m_CurrentPlayer, showSpineSettingModel.AdditionalAnimations);
			if (num != 0 || m_CurrentShowSpineSettingModel.Skin != showSpineSettingModel.Skin)
			{
				m_CurrentPlayer.ApplySkin(showSpineSettingModel.Skin);
			}
			m_CurrentShowSpineSettingModel = showSpineSettingModel;
			m_CurrentPlayer.SetPosition(m_CurrentSettings.PortraitPosition);
			m_CanvasGroup.SetInteract(active: false, IsDialogueUIHidden ? 0f : 1f);
		}

		private void ResetView()
		{
			if (m_CurrentPlayer != null)
			{
				Object.Destroy(m_CurrentPlayer.gameObject);
				m_CurrentPlayer = null;
			}
			if (m_CurrentSettings != null)
			{
				m_CurrentSettings = null;
			}
			if (m_CurrentShowSpineSettingModel != null)
			{
				m_CurrentShowSpineSettingModel = null;
			}
			PPSpinePrefabLoader.Release(ref m_CurrentPrefabHandle);
			m_CanvasGroup.SetInteract(active: false, 0f);
		}

		public void Hide()
		{
			ResetView();
		}

		public bool IsMainAnimationFinished(string animationName)
		{
			if (!(m_CurrentPlayer == null))
			{
				return m_CurrentPlayer.IsMainAnimationFinished(animationName);
			}
			return true;
		}

		private void SetContentHidden(bool hidden)
		{
			if (!(m_CanvasGroup == null))
			{
				bool flag = !hidden && m_CurrentPlayer != null;
				m_CanvasGroup.SetInteract(active: false, flag ? 1f : 0f);
			}
		}

		public static async UniTask WaitForPreloadAsync()
		{
			PPDialoguePortraitView view = Singleton<PPDialoguePortraitView>.Instance;
			if (view == null)
			{
				return;
			}
			float deadline = Time.realtimeSinceStartup + 10f;
			while (view != null && !view.m_IsInitialized)
			{
				if (Time.realtimeSinceStartup > deadline)
				{
					PPLog.Warning("[PPDialoguePortraitView] 等不到 Init，略過立繪預載的等待。");
					return;
				}
				await UniTask.Yield();
			}
			while (view != null && view.m_IsPreloading)
			{
				await UniTask.Yield();
			}
		}

		private async UniTaskVoid PreloadAllAsync()
		{
			m_IsPreloading = true;
			foreach (PPSpineSkeletonSettingsModel value in m_SettingsDic.Values)
			{
				if (PPSpinePrefabLoader.HasValidReference(value.PrefabReference))
				{
					m_PreloadHandles.Add(PPSpinePrefabLoader.LoadAsync(value.PrefabReference));
				}
			}
			for (int i = 0; i < m_PreloadHandles.Count; i++)
			{
				while (this != null && i < m_PreloadHandles.Count && m_PreloadHandles[i].IsValid() && !m_PreloadHandles[i].IsDone)
				{
					await UniTask.Yield();
				}
				if (this == null)
				{
					return;
				}
			}
			m_IsPreloading = false;
		}

		private void ReleasePreloadHandles()
		{
			for (int i = 0; i < m_PreloadHandles.Count; i++)
			{
				AsyncOperationHandle<GameObject> handle = m_PreloadHandles[i];
				PPSpinePrefabLoader.Release(ref handle);
			}
			m_PreloadHandles.Clear();
			m_IsPreloading = false;
		}
	}
}
