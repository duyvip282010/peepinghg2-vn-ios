using HowTungTung;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMenuView_DialogueHistoryItem : InfiniteCell
	{
		[SerializeField]
		private TextMeshProUGUI m_SpeakerNameText;

		[SerializeField]
		private TextMeshProUGUI m_DialogueText;

		[SerializeField]
		private float m_TopPadding = 8f;

		[SerializeField]
		private float m_BottomPadding = 8f;

		[SerializeField]
		private float m_Spacing = 4f;

		public override void OnUpdate()
		{
			PPMenuView_DialogueHistoryItemPayload pPMenuView_DialogueHistoryItemPayload = (PPMenuView_DialogueHistoryItemPayload)CellData.data;
			RectTransform.anchorMin = new Vector2(0f, 1f);
			RectTransform.anchorMax = new Vector2(1f, 1f);
			RectTransform.pivot = new Vector2(0.5f, 1f);
			m_SpeakerNameText.text = pPMenuView_DialogueHistoryItemPayload.SpeakerName;
			m_DialogueText.text = pPMenuView_DialogueHistoryItemPayload.DialogueText;
			float y = CellData.cellSize.y;
			float preferredHeight = m_SpeakerNameText.preferredHeight;
			float y2 = Mathf.Max(0f, y - m_TopPadding - preferredHeight - m_Spacing - m_BottomPadding);
			RectTransform rectTransform = (RectTransform)m_SpeakerNameText.transform;
			rectTransform.anchoredPosition = new Vector2(0f, 0f - m_TopPadding);
			rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, preferredHeight);
			RectTransform rectTransform2 = (RectTransform)m_DialogueText.transform;
			rectTransform2.anchoredPosition = new Vector2(0f, 0f - (m_TopPadding + preferredHeight + m_Spacing));
			rectTransform2.sizeDelta = new Vector2(rectTransform2.sizeDelta.x, y2);
			RectTransform.sizeDelta = new Vector2(0f, y);
		}

		public float MeasureHeight(string speakerName, string dialogueText, float contentWidth)
		{
			float y = m_SpeakerNameText.GetPreferredValues(speakerName, contentWidth, 0f).y;
			float y2 = m_DialogueText.GetPreferredValues(dialogueText, contentWidth, 0f).y;
			return m_TopPadding + y + m_Spacing + y2 + m_BottomPadding;
		}
	}
}
