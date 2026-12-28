using PeepingHG2.Keyword;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	[DisallowMultipleComponent]
	public class PPItemShowcaseKeyword : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("熱區上的關鍵字收集器（關鍵字 ID 填在它身上）")]
		private KeywordCollector_DynamicImage m_Collector;

		[SerializeField]
		[Tooltip("熱區根物件（有 Override Sorting Canvas 的那個）。蒐集後或淡出時整個關掉")]
		private GameObject m_Hotspot;

		[SerializeField]
		[Tooltip("流光層：遮罩圖（只留要閃的字的像素，其餘透明），材質用 UI/PPKeywordMaskFlow")]
		private Image m_FlowImage;

		[SerializeField]
		[Tooltip("字級（Canvas 單位）。流光的亮帶寬度、間距、速度都以它為一個字寬，對到圖上一個字的高度")]
		[Min(0.5f)]
		private float m_EmSize = 6f;

		[SerializeField]
		[Tooltip("像素格大小（Canvas 單位）。展示圖 1 像素＝1 單位就填 1；0＝不對齊，亮帶平滑漸變")]
		[Min(0f)]
		private float m_PixelSize = 1f;

		private PPItemShowcase m_Showcase;

		private Material m_FlowMaterial;

		private void Awake()
		{
			m_Showcase = GetComponentInParent<PPItemShowcase>();
			if (m_FlowImage != null && m_FlowImage.material != null)
			{
				m_FlowMaterial = new Material(m_FlowImage.material)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
				m_FlowImage.material = m_FlowMaterial;
			}
		}

		private void OnEnable()
		{
			Refresh();
		}

		private void LateUpdate()
		{
			Refresh();
		}

		private void OnDestroy()
		{
			if (m_FlowMaterial != null)
			{
				Object.Destroy(m_FlowMaterial);
			}
		}

		private void Refresh()
		{
			bool num = m_Collector != null && m_Collector.HasUncollectedKeyword;
			bool flag = m_Showcase != null && m_Showcase.IsClosing;
			bool flag2 = num && !flag;
			if (m_Hotspot != null && m_Hotspot.activeSelf != flag2)
			{
				m_Hotspot.SetActive(flag2);
			}
			bool flag3 = num && m_FlowImage != null && m_FlowImage.sprite != null;
			if (m_FlowImage != null && m_FlowImage.enabled != flag3)
			{
				m_FlowImage.enabled = flag3;
			}
			if (flag3)
			{
				ApplyFlow();
			}
		}

		private void ApplyFlow()
		{
			PPKeywordMaskFlowUtil.Apply(m_FlowMaterial, KeywordCollectUtil.GetLinkStyleSettings(), m_EmSize, m_PixelSize);
		}
	}
}
