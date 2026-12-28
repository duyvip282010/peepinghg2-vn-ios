using System.Collections.Generic;
using Common.Utilities;
using DG.Tweening;
using PeepingHG2.Event;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPSecondaryCGView : Singleton<PPSecondaryCGView>
	{
		[Tooltip("次要 CG 生成的容器，未設定時使用自己的 RectTransform。需為全螢幕拉伸，Offset 才會以畫面中心為原點。")]
		[SerializeField]
		private RectTransform m_ViewContainer;

		[Tooltip("（可選填）遮罩：放在容器上的 RectMask2D（cg-root-secondary/secondary-mask）。沒開遮罩時它是全螢幕拉伸、停用；開遮罩時改成遮罩範圍大小，Scale／Offset 改套在它身上，CG 跟著一起移動。")]
		[SerializeField]
		private RectMask2D m_Mask;

		[Tooltip("（可選填）遮罩外框：九宮格 Image，放在遮罩旁邊（cg-root-secondary/secondary-frame，排在 secondary-mask 後面，不受裁切）。開遮罩時自動套成遮罩範圍大小並啟用，沒開遮罩時停用。跟著 cg-root-secondary 的 CanvasGroup 一起顯示／隱藏。")]
		[SerializeField]
		private Image m_MaskFrame;

		[Tooltip("框線內緣到素材外緣的距離（素材像素，Spilt_Window_Frame 是 L58 R58 T42 B43）。外框會往外撐這麼多，讓框線內緣剛好貼齊遮罩邊；改 Pixels Per Unit Multiplier 也會自動換算。")]
		[SerializeField]
		private RectOffset m_MaskFramePadding = new RectOffset();

		private static readonly Vector2 CGDesignSize = new Vector2(640f, 360f);

		private Dictionary<string, PPCharacterCGSettingModel> m_SettingsDic;

		private PPCharacterCGSettingModel m_CurrentSettings;

		private PPSpinePlayer m_CurrentPlayer;

		private RectTransform m_CurrentRect;

		private readonly PPCGOutfitState m_Outfit = new PPCGOutfitState();

		private AsyncOperationHandle<GameObject> m_CurrentPrefabHandle;

		private Vector3 m_PrefabScale = Vector3.one;

		private Vector2 m_PrefabPosition = Vector2.zero;

		private float m_CurrentScale = 1f;

		private Vector2 m_CurrentOffset = Vector2.zero;

		private float m_TargetScale = 1f;

		private Vector2 m_TargetOffset = Vector2.zero;

		private bool m_UseMask;

		private Rect m_MaskRect = new Rect(0f, 0f, 640f, 360f);

		private Tween m_TransformTween;

		private CanvasGroup m_VisibilityGroup;

		private Tween m_VisibilityTween;

		public bool IsShowing { get; private set; }

		public bool IsVisible { get; private set; } = true;

		public PPSpinePlayer CurrentPlayer => m_CurrentPlayer;

		public string CurrentCGId => m_CurrentSettings?.CGId;

		public float CurrentScale => m_CurrentScale;

		public Vector2 CurrentOffset => m_CurrentOffset;

		public float TargetScale => m_TargetScale;

		public Vector2 TargetOffset => m_TargetOffset;

		public bool CurrentUseMask => m_UseMask;

		public Rect CurrentMaskRect => m_MaskRect;

		public bool SupportsMask => m_Mask != null;

		private RectTransform Container
		{
			get
			{
				if (!(m_ViewContainer != null))
				{
					return (RectTransform)transform;
				}
				return m_ViewContainer;
			}
		}

		private CanvasGroup VisibilityGroup
		{
			get
			{
				if (m_VisibilityGroup == null && !TryGetComponent<CanvasGroup>(out m_VisibilityGroup))
				{
					m_VisibilityGroup = gameObject.AddComponent<CanvasGroup>();
				}
				return m_VisibilityGroup;
			}
		}

		public void Init(PPCharacterCGSettingsMeta meta)
		{
			m_SettingsDic = new Dictionary<string, PPCharacterCGSettingModel>();
			foreach (PPCharacterCGSetting characterCGSetting in meta.CharacterCGSettings)
			{
				foreach (PPCGSetting cGSetting in characterCGSetting.CGSettings)
				{
					m_SettingsDic[cGSetting.CGId] = PPCharacterCGSettingModel.Create(characterCGSetting.Actor, cGSetting);
				}
			}
		}

		public void Show(PPShowCharacterCGSetting cgSetting, bool isLooping, float scale, Vector2 offset, PPSecondaryCGTweenSetting tween = null, PPSimpleEvent onTweenComplete = null, PPSecondaryCGMaskSetting mask = null, bool visible = true)
		{
			if (cgSetting == null || string.IsNullOrEmpty(cgSetting.CGId))
			{
				onTweenComplete?.Invoke();
				return;
			}
			bool flag = UpdateCurrentCG(cgSetting, isLooping);
			if (m_CurrentPlayer == null)
			{
				onTweenComplete?.Invoke();
				return;
			}
			IsShowing = true;
			SetVisible(visible);
			m_TargetScale = scale;
			m_TargetOffset = offset;
			SetMask(mask);
			if (!flag)
			{
				ApplyTransform(m_CurrentScale, m_CurrentOffset);
			}
			if (flag && tween != null && tween.UseStartValues)
			{
				ApplyTransform(tween.StartScale, tween.StartOffset);
			}
			else if (flag)
			{
				ApplyTransform(scale, offset);
			}
			AnimateTransform(scale, offset, tween, onTweenComplete);
		}

		public void SetLayout(float scale, Vector2 offset, PPSecondaryCGMaskSetting mask)
		{
			m_TransformTween?.Kill();
			m_TransformTween = null;
			m_TargetScale = scale;
			m_TargetOffset = offset;
			SetMask(mask);
			ApplyTransform(scale, offset);
		}

		public void SetVisible(bool visible, float fadeDuration = 0f, PPSimpleEvent onComplete = null)
		{
			IsVisible = visible;
			m_VisibilityTween?.Kill();
			m_VisibilityTween = null;
			CanvasGroup visibilityGroup = VisibilityGroup;
			visibilityGroup.blocksRaycasts = visible;
			visibilityGroup.interactable = visible;
			float num = (visible ? 1f : 0f);
			if (fadeDuration <= 0f)
			{
				visibilityGroup.alpha = num;
				onComplete?.Invoke();
				return;
			}
			m_VisibilityTween = visibilityGroup.DOFade(num, fadeDuration).OnComplete(() =>
			{
				m_VisibilityTween = null;
				onComplete?.Invoke();
			});
		}

		public void Hide(PPSimpleEvent onHideComplete = null)
		{
			IsShowing = false;
			m_TransformTween?.Kill();
			m_TransformTween = null;
			ResetView();
			onHideComplete?.Invoke();
		}

		protected override void OnDestroy()
		{
			m_TransformTween?.Kill();
			m_VisibilityTween?.Kill();
			PPSpinePrefabLoader.Release(ref m_CurrentPrefabHandle);
			base.OnDestroy();
		}

		public void SyncOutfit(string cgId, PPCGOutfitState source)
		{
			if (IsShowing && !(m_CurrentPlayer == null) && m_CurrentSettings != null && source != null && !(m_CurrentSettings.CGId != cgId) && (!(m_Outfit.Outfit == source.Outfit) || !(m_Outfit.Variant == source.Variant)))
			{
				m_Outfit.TryApply(m_CurrentSettings.OutfitSetting, m_CurrentPlayer, source.Outfit, source.Variant);
			}
		}

		private bool UpdateCurrentCG(PPShowCharacterCGSetting cgSetting, bool isLooping)
		{
			bool flag = false;
			if (m_CurrentPlayer == null || m_CurrentSettings == null || m_CurrentSettings.CGId != cgSetting.CGId)
			{
				m_TransformTween?.Kill();
				ResetView();
				if (m_SettingsDic == null || !m_SettingsDic.TryGetValue(cgSetting.CGId, out m_CurrentSettings))
				{
					PPLog.Warning("[PPSecondaryCGView] CGId 找不到：" + cgSetting.CGId);
					m_CurrentSettings = null;
					return false;
				}
				if (!PPSpinePrefabLoader.TryLoad(m_CurrentSettings.PrefabReference, m_CurrentSettings.CGId, out m_CurrentPrefabHandle))
				{
					m_CurrentSettings = null;
					return false;
				}
				GameObject gameObject = Object.Instantiate(m_CurrentPrefabHandle.Result, Container);
				DisableSfxBinders(gameObject);
				m_CurrentPlayer = gameObject.GetComponent<PPSpinePlayer>();
				m_CurrentRect = gameObject.GetComponent<RectTransform>();
				m_PrefabScale = m_CurrentRect.localScale;
				m_PrefabPosition = m_CurrentRect.anchoredPosition;
				m_CurrentPlayer.ClearStartingAnimation(cgSetting.Animation);
				flag = true;
			}
			PPCharacterCGView instance = Singleton<PPCharacterCGView>.Instance;
			PPCGOutfitState inheritFrom = ((instance != null && instance.CurrentCGId == cgSetting.CGId) ? instance.Outfit : null);
			m_Outfit.ApplyRequest(m_CurrentSettings, m_CurrentPlayer, cgSetting.Outfit, cgSetting.OutfitVariant, flag, inheritFrom);
			m_CurrentPlayer.PlayMainAnimation(cgSetting.Animation, isLooping, -1f, keepLoopIfSame: true);
			PPSpineTrackApplier.Apply(m_CurrentPlayer, cgSetting.AdditionalAnimations, -1f, cgSetting.HoldClearedTracksUntilMixEnd);
			m_CurrentPlayer.UpdateAnimationSpeed(1f);
			return flag;
		}

		private void AnimateTransform(float scale, Vector2 offset, PPSecondaryCGTweenSetting tween, PPSimpleEvent onComplete)
		{
			m_TransformTween?.Kill();
			m_TransformTween = null;
			if (tween == null || tween.Duration <= 0f)
			{
				ApplyTransform(scale, offset);
				onComplete?.Invoke();
				return;
			}
			float fromScale = m_CurrentScale;
			Vector2 fromOffset = m_CurrentOffset;
			m_TransformTween = DOVirtual.Float(0f, 1f, tween.Duration, (float t) =>
			{
				ApplyTransform(Mathf.LerpUnclamped(fromScale, scale, t), Vector2.LerpUnclamped(fromOffset, offset, t));
			}).SetEase(tween.Ease).OnComplete(() =>
			{
				m_TransformTween = null;
				onComplete?.Invoke();
			});
		}

		private void SetMask(PPSecondaryCGMaskSetting mask)
		{
			bool flag = mask?.Enabled ?? false;
			if (flag && m_Mask == null)
			{
				PPLog.Warning("[PPSecondaryCGView] 要求遮罩但 cg-view 的 cg-root-secondary 沒有接 RectMask2D（m_Mask），這次不遮罩。");
				flag = false;
			}
			m_UseMask = flag;
			if (flag)
			{
				m_MaskRect = mask.Rect;
			}
		}

		private void ApplyTransform(float scale, Vector2 offset)
		{
			m_CurrentScale = scale;
			m_CurrentOffset = offset;
			RectTransform rectTransform = ((m_Mask != null) ? m_Mask.rectTransform : null);
			if (!m_UseMask || rectTransform == null)
			{
				if (rectTransform != null)
				{
					m_Mask.enabled = false;
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.pivot = new Vector2(0.5f, 0.5f);
					rectTransform.sizeDelta = Vector2.zero;
					rectTransform.anchoredPosition = Vector2.zero;
					rectTransform.localScale = Vector3.one;
				}
				if (m_MaskFrame != null)
				{
					m_MaskFrame.gameObject.SetActive(value: false);
				}
				if (!(m_CurrentRect == null))
				{
					m_CurrentRect.localScale = m_PrefabScale * scale;
					m_CurrentRect.anchoredPosition = m_PrefabPosition + offset;
				}
			}
			else
			{
				Vector2 vector = m_PrefabPosition + new Vector2(m_MaskRect.x + m_MaskRect.width * 0.5f - CGDesignSize.x * 0.5f, CGDesignSize.y * 0.5f - (m_MaskRect.y + m_MaskRect.height * 0.5f));
				m_Mask.enabled = true;
				Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
				rectTransform.anchorMin = anchorMin;
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				rectTransform.sizeDelta = m_MaskRect.size;
				rectTransform.anchoredPosition = vector + offset;
				rectTransform.localScale = new Vector3(scale, scale, 1f);
				ApplyMaskFrame(vector + offset, m_MaskRect.size * scale);
				if (!(m_CurrentRect == null))
				{
					m_CurrentRect.localScale = m_PrefabScale;
					m_CurrentRect.anchoredPosition = m_PrefabPosition - vector;
				}
			}
		}

		private void ApplyMaskFrame(Vector2 center, Vector2 size)
		{
			if (!(m_MaskFrame == null))
			{
				float num = m_MaskFrame.pixelsPerUnit * m_MaskFrame.pixelsPerUnitMultiplier;
				float num2 = ((num > 0f) ? (1f / num) : 1f);
				RectOffset maskFramePadding = m_MaskFramePadding;
				float num3 = (float)maskFramePadding.left * num2;
				float num4 = (float)maskFramePadding.right * num2;
				float num5 = (float)maskFramePadding.top * num2;
				float num6 = (float)maskFramePadding.bottom * num2;
				RectTransform rectTransform = m_MaskFrame.rectTransform;
				Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
				rectTransform.anchorMin = anchorMin;
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				rectTransform.localScale = Vector3.one;
				rectTransform.sizeDelta = size + new Vector2(num3 + num4, num5 + num6);
				rectTransform.anchoredPosition = center + new Vector2((num4 - num3) * 0.5f, (num5 - num6) * 0.5f);
				m_MaskFrame.gameObject.SetActive(value: true);
			}
		}

		private static void DisableSfxBinders(GameObject go)
		{
			PPSpineSfxBinder[] componentsInChildren = go.GetComponentsInChildren<PPSpineSfxBinder>(includeInactive: true);
			foreach (PPSpineSfxBinder obj in componentsInChildren)
			{
				obj.enabled = false;
				Object.Destroy(obj);
			}
		}

		private void ResetView()
		{
			if (m_CurrentPlayer != null)
			{
				Object.Destroy(m_CurrentPlayer.gameObject);
			}
			m_CurrentPlayer = null;
			m_CurrentRect = null;
			m_CurrentSettings = null;
			m_Outfit.Clear();
			m_UseMask = false;
			m_TargetScale = 1f;
			m_TargetOffset = Vector2.zero;
			ApplyTransform(1f, Vector2.zero);
			SetVisible(visible: true);
			PPSpinePrefabLoader.Release(ref m_CurrentPrefabHandle);
		}
	}
}
