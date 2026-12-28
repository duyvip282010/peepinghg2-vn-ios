using System;
using System.Text.RegularExpressions;
using TMPro;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("TextMeshPro/RichText/Color", 0)]
	public class UITransition_TMP_RichText_Color : IUITransition
	{
		public TMP_Text text;

		public string normalValue = "#FFFFFF";

		public string hightlightedValue = "#D0D0D0";

		public string pressedValue = "#7B7B7B";

		public string selectedValue = "#9D9D9D";

		public string disabledValue = "#3C3C3C";

		private string toValue;

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			switch (state)
			{
			case UITranstionState.Normal:
				toValue = normalValue;
				break;
			case UITranstionState.Highlighted:
				toValue = hightlightedValue;
				break;
			case UITranstionState.Pressed:
				toValue = pressedValue;
				break;
			case UITranstionState.Selected:
				toValue = selectedValue;
				break;
			case UITranstionState.Disabled:
				toValue = disabledValue;
				break;
			}
			string text = this.text.text;
			int count = Regex.Matches(text, "<color=").Count;
			int num = text.IndexOf("<color=");
			if (num >= 0)
			{
				for (int i = 0; i < count; i++)
				{
					if (num >= 0)
					{
						num = text.IndexOf("<color=", num);
						string oldValue = text.Substring(num + 7, 7);
						text = text.Replace(oldValue, toValue);
					}
				}
			}
			this.text.text = text;
		}

		public void KillTransition(bool killAfterCompleted)
		{
		}
	}
}
