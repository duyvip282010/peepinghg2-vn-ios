using LuXuan.Localization;
using UnityEngine;

namespace LuXuan.UI
{
	public class LocalizedTextButton_TextMeshProUGUI : LButton
	{
		[SerializeField]
		private LocalizedText_TextMeshProUGUI _text;

		public void SetTextProperties(LocalizedTextProperty textProperty)
		{
			_text.SetTextProperties(textProperty);
		}
	}
}
