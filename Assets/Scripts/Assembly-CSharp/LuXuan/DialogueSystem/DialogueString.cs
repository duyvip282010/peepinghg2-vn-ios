using LuXuan.Localization;

namespace LuXuan.DialogueSystem
{
	public class DialogueString
	{
		private LocalizedTextProperty _localizedText;

		public LocalizedTextProperty LocalizedText => _localizedText;

		public bool IsDisabled { get; private set; }

		public DialogueString(LocalizedTextProperty localizedTextProperty, bool isDisabled = false)
		{
			_localizedText = localizedTextProperty;
			IsDisabled = isDisabled;
		}

		public void SetTextProperty(LocalizedTextProperty localizedTextProperty)
		{
			_localizedText = localizedTextProperty;
		}

		public void SetIsDisabled(bool isDisabled)
		{
			IsDisabled = isDisabled;
		}
	}
}
