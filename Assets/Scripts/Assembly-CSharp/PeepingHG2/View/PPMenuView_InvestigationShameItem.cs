using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_InvestigationShameItem : PPBadgeableViewBase, IPointerEnterHandler, IEventSystemHandler
	{
		[SerializeField]
		private PPInvestigationValueItemType m_ValueType;

		[SerializeField]
		private TextMeshProUGUI m_CaptionText;

		[SerializeField]
		private TextMeshProUGUI m_ValueText;

		[SerializeField]
		private Slider m_Slider;

		[SerializeField]
		private RectTransform m_Rect;

		private IPPMenuView_InvestigationShameItemDelegate m_Delegate;

		private LButton m_Button;

		private float HEIGHT = 12f;

		public PPInvestigationValueItemType ValueType => m_ValueType;

		public string ActorId { get; private set; }

		private void Awake()
		{
			m_Button = GetComponent<LButton>();
		}

		public void Setup(IPPMenuView_InvestigationShameItemDelegate d, string actorId = null)
		{
			m_Delegate = d;
			ActorId = actorId;
			if (m_CaptionText != null)
			{
				string key = ((m_ValueType == PPInvestigationValueItemType.Horny) ? "touch_game_horny_value" : "rin_ShameValue_Caption");
				m_CaptionText.text = PPExtension.GetUILocalizedText(key, m_CaptionText.text);
			}
		}

		public void UpdateView(int value)
		{
			UpdateView(value, 100);
		}

		public void UpdateView(int value, int maxValue)
		{
			if (maxValue <= 0)
			{
				maxValue = 100;
			}
			int num = Mathf.Clamp(Mathf.RoundToInt((float)value * 100f / (float)maxValue), 0, 100);
			m_Slider.maxValue = 100f;
			m_Slider.value = num;
			if (m_ValueText != null)
			{
				m_ValueText.text = $"{num}%";
			}
			m_Rect.SetHeight(HEIGHT);
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!(m_Button != null) || m_Button.IsInteractable())
			{
				m_Delegate?.OnShameItemHovered(this);
			}
		}

		private void OnEnable()
		{
			if (m_ValueType == PPInvestigationValueItemType.Shame && Singleton<PPMainApplication>.Instance != null && Singleton<PPMainApplication>.Instance.KeywordManager != null)
			{
				Singleton<PPMainApplication>.Instance.KeywordManager.OnShameValueChanged += UpdateView;
				UpdateView(Singleton<PPMainApplication>.Instance.KeywordManager.ShameValue);
			}
		}

		private void OnDisable()
		{
			if (m_ValueType == PPInvestigationValueItemType.Shame && Singleton<PPMainApplication>.Instance != null && Singleton<PPMainApplication>.Instance.KeywordManager != null)
			{
				Singleton<PPMainApplication>.Instance.KeywordManager.OnShameValueChanged -= UpdateView;
			}
		}
	}
}
