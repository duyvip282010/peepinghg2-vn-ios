using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace PeepingHG2.View
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(SkeletonGraphic))]
	public class PPSpineLightingLayerIntensity : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("要調整的插槽名稱（Spine 的 slot 名，含資料夾前綴，例：CC/LightA）")]
		private List<string> m_SlotNames = new List<string>();

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("透明度係數：1＝跟 Spine 原檔一樣，0.5＝一半")]
		private float m_Intensity = 0.5f;

		private SkeletonGraphic m_SkeletonGraphic;

		private Skeleton m_CachedSkeleton;

		private readonly List<Slot> m_Slots = new List<Slot>();

		private readonly List<float> m_BaseAlpha = new List<float>();

		private readonly List<float> m_LastWritten = new List<float>();

		private float m_AppliedIntensity = -1f;

		private bool m_HasWarned;

		public float Intensity
		{
			get
			{
				return m_Intensity;
			}
			set
			{
				m_Intensity = Mathf.Clamp01(value);
			}
		}

		private void OnEnable()
		{
			m_SkeletonGraphic = GetComponent<SkeletonGraphic>();
			m_SkeletonGraphic.UpdateComplete += HandleUpdateComplete;
			ApplyNow();
		}

		private void OnDisable()
		{
			if (m_SkeletonGraphic != null)
			{
				m_SkeletonGraphic.UpdateComplete -= HandleUpdateComplete;
			}
			RestoreOriginal();
		}

		private void HandleUpdateComplete(ISkeletonAnimation animated)
		{
			ApplyNow();
		}

		public void ApplyNow()
		{
			if (m_SkeletonGraphic == null)
			{
				m_SkeletonGraphic = GetComponent<SkeletonGraphic>();
			}
			Skeleton skeleton = ((m_SkeletonGraphic != null) ? m_SkeletonGraphic.Skeleton : null);
			if (skeleton == null)
			{
				return;
			}
			if (skeleton != m_CachedSkeleton)
			{
				CacheSlots(skeleton);
			}
			bool flag = m_AppliedIntensity != m_Intensity;
			m_AppliedIntensity = m_Intensity;
			for (int i = 0; i < m_Slots.Count; i++)
			{
				Slot slot = m_Slots[i];
				if (slot.A != m_LastWritten[i])
				{
					m_BaseAlpha[i] = slot.A;
				}
				else if (!flag)
				{
					continue;
				}
				float value = (slot.A = m_BaseAlpha[i] * m_Intensity);
				m_LastWritten[i] = value;
			}
		}

		private void CacheSlots(Skeleton skeleton)
		{
			m_CachedSkeleton = skeleton;
			m_Slots.Clear();
			m_BaseAlpha.Clear();
			m_LastWritten.Clear();
			foreach (string slotName in m_SlotNames)
			{
				if (string.IsNullOrEmpty(slotName))
				{
					continue;
				}
				Slot slot = skeleton.FindSlot(slotName);
				if (slot == null)
				{
					if (!m_HasWarned)
					{
						PPLog.Warning("[PPSpineLightingLayerIntensity] 找不到插槽 " + slotName + "（" + gameObject.name + "），可能是美術改了 slot 名", this);
					}
				}
				else
				{
					m_Slots.Add(slot);
					m_BaseAlpha.Add(slot.A);
					m_LastWritten.Add(float.NaN);
				}
			}
			m_HasWarned = true;
		}

		private void RestoreOriginal()
		{
			for (int i = 0; i < m_Slots.Count; i++)
			{
				if (m_Slots[i].A == m_LastWritten[i])
				{
					m_Slots[i].A = m_BaseAlpha[i];
				}
			}
			m_Slots.Clear();
			m_BaseAlpha.Clear();
			m_LastWritten.Clear();
			m_CachedSkeleton = null;
			m_AppliedIntensity = -1f;
		}
	}
}
