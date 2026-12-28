using System.Collections.Generic;
using DG.Tweening;
using PeepingHG2.Model;
using Spine.Unity;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PeepingHG2.View
{
	public class PPCreditsPortraitShowcaseView : MonoBehaviour
	{
		[SerializeField]
		private PPSpineSkeletonSettingsMeta m_SpineSkeletonSettingsMeta;

		[Tooltip("出場名單。動畫名不統一（00_Idle/00_Idel/A_01_Idle），逐條目指定，不自動撈全表。\n同一個 slot 有多筆已觸發時，清單順序較後者優先")]
		[SerializeField]
		private List<PPCreditsPortraitEntry> m_Entries;

		[SerializeField]
		private List<PPCreditsPortraitSlot> m_Slots;

		[Header("過場")]
		[SerializeField]
		private float m_SlideDuration = 0.4f;

		[SerializeField]
		private Ease m_SlideEase = Ease.InOutQuad;

		private Dictionary<string, PPSpineSkeletonSetting> m_SettingsDic;

		private float[] m_TriggerScrollYs;

		private int[] m_SlotCurrentEntries;

		private Vector2[] m_ShownPositions;

		private Tween[] m_SlideTweens;

		private AsyncOperationHandle<GameObject>[] m_SlotPrefabHandles;

		private readonly List<AsyncOperationHandle<GameObject>> m_PreloadHandles = new List<AsyncOperationHandle<GameObject>>();

		public void Initialize(PPCreditsRollView rollView)
		{
			m_SettingsDic = new Dictionary<string, PPSpineSkeletonSetting>();
			if (m_SpineSkeletonSettingsMeta != null && m_SpineSkeletonSettingsMeta.SkeletonSettings != null)
			{
				foreach (PPSpineSkeletonSetting skeletonSetting in m_SpineSkeletonSettingsMeta.SkeletonSettings)
				{
					if (!(skeletonSetting?.Actor == null) && !string.IsNullOrEmpty(skeletonSetting.Actor.Id) && string.IsNullOrEmpty(skeletonSetting.Variant))
					{
						m_SettingsDic[skeletonSetting.Actor.Id] = skeletonSetting;
					}
				}
			}
			ReleasePreloads();
			foreach (PPSpineSkeletonSetting value in m_SettingsDic.Values)
			{
				if (PPSpinePrefabLoader.HasValidReference(value.PrefabReference))
				{
					m_PreloadHandles.Add(PPSpinePrefabLoader.LoadAsync(value.PrefabReference));
				}
			}
			int num = m_Slots?.Count ?? 0;
			m_ShownPositions = new Vector2[num];
			m_SlideTweens = new Tween[num];
			m_SlotCurrentEntries = new int[num];
			m_SlotPrefabHandles = new AsyncOperationHandle<GameObject>[num];
			for (int i = 0; i < num; i++)
			{
				m_SlotCurrentEntries[i] = -1;
				PPCreditsPortraitSlot pPCreditsPortraitSlot = m_Slots[i];
				if (!(pPCreditsPortraitSlot?.Container == null))
				{
					m_ShownPositions[i] = pPCreditsPortraitSlot.Container.anchoredPosition;
					pPCreditsPortraitSlot.Container.anchoredPosition = m_ShownPositions[i] + pPCreditsPortraitSlot.HiddenOffset;
				}
			}
			int num2 = m_Entries?.Count ?? 0;
			m_TriggerScrollYs = new float[num2];
			for (int j = 0; j < num2; j++)
			{
				PPCreditsPortraitEntry pPCreditsPortraitEntry = m_Entries[j];
				m_TriggerScrollYs[j] = float.NegativeInfinity;
				if (pPCreditsPortraitEntry != null && pPCreditsPortraitEntry.TriggerRow > 0)
				{
					if (rollView.TryGetRowTriggerScrollY(pPCreditsPortraitEntry.TriggerRow, out var scrollY))
					{
						m_TriggerScrollYs[j] = scrollY;
					}
					else
					{
						PPLog.Warning(string.Format("[{0}] TriggerRow {1} ", "PPCreditsPortraitShowcaseView", pPCreditsPortraitEntry.TriggerRow) + "在名單裡找不到對應列，" + pPCreditsPortraitEntry.ActorId + " 改為開場就出現");
					}
				}
			}
		}

		private void OnDestroy()
		{
			ReleasePreloads();
			if (m_SlotPrefabHandles != null)
			{
				for (int i = 0; i < m_SlotPrefabHandles.Length; i++)
				{
					PPSpinePrefabLoader.Release(ref m_SlotPrefabHandles[i]);
				}
			}
			if (m_SlideTweens == null)
			{
				return;
			}
			Tween[] slideTweens = m_SlideTweens;
			foreach (Tween obj in slideTweens)
			{
				if (obj != null)
				{
					obj.Kill();
				}
			}
		}

		private void ReleasePreloads()
		{
			for (int i = 0; i < m_PreloadHandles.Count; i++)
			{
				AsyncOperationHandle<GameObject> handle = m_PreloadHandles[i];
				PPSpinePrefabLoader.Release(ref handle);
			}
			m_PreloadHandles.Clear();
		}

		public void UpdateScroll(float scrollY)
		{
			if (m_Entries == null || m_TriggerScrollYs == null)
			{
				return;
			}
			int num = m_Slots?.Count ?? 0;
			if (num == 0)
			{
				return;
			}
			for (int i = 0; i < m_Entries.Count; i++)
			{
				if (m_TriggerScrollYs[i] > scrollY)
				{
					continue;
				}
				PPCreditsPortraitEntry pPCreditsPortraitEntry = m_Entries[i];
				if (pPCreditsPortraitEntry != null)
				{
					int num2 = Mathf.Clamp(pPCreditsPortraitEntry.SlotIndex, 0, num - 1);
					if (m_SlotCurrentEntries[num2] < i)
					{
						m_SlotCurrentEntries[num2] = i;
						ShowEntry(num2, pPCreditsPortraitEntry);
					}
				}
			}
		}

		private void ShowEntry(int slotIndex, PPCreditsPortraitEntry entry)
		{
			PPCreditsPortraitSlot pPCreditsPortraitSlot = m_Slots[slotIndex];
			if (!(pPCreditsPortraitSlot?.Container == null))
			{
				Tween obj = m_SlideTweens[slotIndex];
				if (obj != null)
				{
					obj.Kill();
				}
				Vector2 vector = m_ShownPositions[slotIndex];
				Vector2 endValue = vector + pPCreditsPortraitSlot.HiddenOffset;
				DG.Tweening.Sequence sequence = DOTween.Sequence().Append(pPCreditsPortraitSlot.Container.DOAnchorPos(endValue, m_SlideDuration).SetEase(m_SlideEase)).AppendCallback(() =>
				{
					SetupPortrait(slotIndex, entry);
				})
					.Append(pPCreditsPortraitSlot.Container.DOAnchorPos(vector, m_SlideDuration).SetEase(m_SlideEase));
				m_SlideTweens[slotIndex] = sequence;
			}
		}

		private void SetupPortrait(int slotIndex, PPCreditsPortraitEntry entry)
		{
			RectTransform container = m_Slots[slotIndex].Container;
			for (int num = container.childCount - 1; num >= 0; num--)
			{
				Object.Destroy(container.GetChild(num).gameObject);
			}
			PPSpinePrefabLoader.Release(ref m_SlotPrefabHandles[slotIndex]);
			if (!m_SettingsDic.TryGetValue(entry.ActorId, out var value) || !PPSpinePrefabLoader.HasValidReference(value.PrefabReference))
			{
				PPLog.Warning("[PPCreditsPortraitShowcaseView] character-portrait-settings 找不到立繪：" + entry.ActorId);
			}
			else
			{
				if (!PPSpinePrefabLoader.TryLoad(value.PrefabReference, entry.ActorId, out m_SlotPrefabHandles[slotIndex]))
				{
					return;
				}
				GameObject gameObject = Object.Instantiate(m_SlotPrefabHandles[slotIndex].Result, container);
				PPSpinePlayer component = gameObject.GetComponent<PPSpinePlayer>();
				if (component == null)
				{
					Object.Destroy(gameObject);
					PPSpinePrefabLoader.Release(ref m_SlotPrefabHandles[slotIndex]);
					PPLog.Warning("[PPCreditsPortraitShowcaseView] 立繪 prefab 上沒有 PPSpinePlayer：" + entry.ActorId);
					return;
				}
				string text;
				if (string.IsNullOrEmpty(entry.Animation))
				{
					text = ((value.MainAnimations != null && value.MainAnimations.Count > 0) ? value.MainAnimations[0] : null);
				}
				else
				{
					text = entry.Animation;
				}
				if (!string.IsNullOrEmpty(text))
				{
					component.PlayMainAnimation(text);
				}
				if (value.Emotions != null && value.Emotions.Count > 0)
				{
					component.PlayEmotion(value.Emotions[0]);
				}
				string text2;
				if (string.IsNullOrEmpty(entry.Skin))
				{
					text2 = ((value.Skins != null && value.Skins.Count > 0) ? value.Skins[0] : null);
				}
				else
				{
					text2 = entry.Skin;
				}
				if (!string.IsNullOrEmpty(text2))
				{
					component.ApplySkin(text2);
				}
				component.SetPosition(entry.Offset);
				gameObject.transform.localScale *= entry.Scale;
				SkeletonGraphic component2 = gameObject.GetComponent<SkeletonGraphic>();
				if (component2 != null)
				{
					component2.raycastTarget = false;
					if (component2.layoutScaleMode == SkeletonGraphic.LayoutMode.None && gameObject.transform is RectTransform rectTransform)
					{
						rectTransform.sizeDelta = new Vector2(8000f, 8000f);
					}
				}
			}
		}
	}
}
