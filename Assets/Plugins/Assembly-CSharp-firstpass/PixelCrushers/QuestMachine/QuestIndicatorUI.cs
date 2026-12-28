using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestIndicatorUI : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_offerDisabled;

		[SerializeField]
		private GameObject m_offer;

		[SerializeField]
		private GameObject m_talkDisabled;

		[SerializeField]
		private GameObject m_talk;

		[SerializeField]
		private GameObject m_interactDisabled;

		[SerializeField]
		private GameObject m_interact;

		[SerializeField]
		private GameObject[] m_custom = new GameObject[0];

		public GameObject[] custom => m_custom;

		public virtual void SetIndicator(int index, bool value)
		{
			switch (index)
			{
			case 1:
				SetActive(m_offerDisabled, value);
				return;
			case 4:
				SetActive(m_offer, value);
				return;
			case 2:
				SetActive(m_talkDisabled, value);
				return;
			case 5:
				SetActive(m_talk, value);
				return;
			case 3:
				SetActive(m_interactDisabled, value);
				return;
			case 6:
				SetActive(m_interact, value);
				return;
			}
			int num = index - 7;
			if (0 <= num && num < custom.Length)
			{
				SetActive(custom[num], value);
			}
		}

		protected void SetActive(GameObject go, bool value)
		{
			if (go != null)
			{
				go.SetActive(value);
			}
		}

		public virtual void HideAllIndicators()
		{
			SetIndicator(1, value: false);
			SetIndicator(4, value: false);
			SetIndicator(2, value: false);
			SetIndicator(5, value: false);
			SetIndicator(3, value: false);
			SetIndicator(6, value: false);
			for (int i = 0; i < custom.Length; i++)
			{
				SetIndicator(7 + i, value: false);
			}
		}
	}
}
