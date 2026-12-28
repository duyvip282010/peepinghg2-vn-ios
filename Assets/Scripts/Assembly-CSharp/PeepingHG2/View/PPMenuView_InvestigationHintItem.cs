using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMenuView_InvestigationHintItem : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_HintText;

		[SerializeField]
		private RectTransform m_Rect;

		[Header("Style")]
		[SerializeField]
		private Color m_ActiveColor = Color.white;

		[SerializeField]
		private Color m_CompletedColor = new Color(0.5f, 0.5f, 0.5f, 1f);

		private const float TEXT_PADDING_Y = 5f;

		private PPHintSetting m_Hint;

		public void UpdateView(PPHintSetting hint)
		{
			m_Hint = hint;
			Refresh();
		}

		private void OnEnable()
		{
			if (!(Singleton<PPMainApplication>.Instance == null))
			{
				if (Singleton<PPMainApplication>.Instance.StoryManager != null)
				{
					Singleton<PPMainApplication>.Instance.StoryManager.OnConditionIdChanged += Refresh;
				}
				if (Singleton<PPMainApplication>.Instance.KeywordManager != null)
				{
					Singleton<PPMainApplication>.Instance.KeywordManager.OnKeywordUpdated += Refresh;
				}
				Refresh();
			}
		}

		private void OnDisable()
		{
			if (!(Singleton<PPMainApplication>.Instance == null))
			{
				if (Singleton<PPMainApplication>.Instance.StoryManager != null)
				{
					Singleton<PPMainApplication>.Instance.StoryManager.OnConditionIdChanged -= Refresh;
				}
				if (Singleton<PPMainApplication>.Instance.KeywordManager != null)
				{
					Singleton<PPMainApplication>.Instance.KeywordManager.OnKeywordUpdated -= Refresh;
				}
			}
		}

		private void Refresh()
		{
			if (m_Hint != null && !(Singleton<PPMainApplication>.Instance == null) && Singleton<PPMainApplication>.Instance.StoryManager != null)
			{
				string questTipLocalizedText = PPExtension.GetQuestTipLocalizedText(m_Hint.HintId, m_Hint.HintId);
				bool flag = Singleton<PPMainApplication>.Instance.StoryManager.IsHintCompleted(m_Hint);
				m_HintText.richText = true;
				m_HintText.text = (flag ? ("<s>" + questTipLocalizedText + "</s>") : questTipLocalizedText);
				m_HintText.color = (flag ? m_CompletedColor : m_ActiveColor);
				if (m_Rect != null)
				{
					m_Rect.SetHeight(m_HintText.preferredHeight + 5f);
				}
			}
		}
	}
}
