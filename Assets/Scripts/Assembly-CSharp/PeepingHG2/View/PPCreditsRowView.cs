using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPCreditsRowView : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text m_EnText;

		[SerializeField]
		private TMP_Text m_NativeText;

		public void SetTexts(string en, string native)
		{
			Apply(m_EnText, en);
			Apply(m_NativeText, native);
		}

		private static void Apply(TMP_Text text, string value)
		{
			if (!(text == null))
			{
				bool flag = !string.IsNullOrEmpty(value);
				text.gameObject.SetActive(flag);
				if (flag)
				{
					text.text = value;
				}
			}
		}
	}
}
