using LuXuan.Localization;

namespace LuXuan.DialogueSystem
{
	public readonly struct DialogueStringParams
	{
		public readonly LocalizationKey LocalizedText;

		public readonly LocalizationArguments TextFormatArgs;

		public readonly bool IsDisabled;

		public DialogueStringParams(LocalizationKey localizedText, LocalizationArguments textFormatArgs, bool isDisabled = false)
		{
			LocalizedText = localizedText;
			TextFormatArgs = textFormatArgs;
			IsDisabled = isDisabled;
		}

		public override string ToString()
		{
			return $"LocalizedText: {LocalizedText}\nTextFormatArgs: {TextFormatArgs}\nIsDisabled: {IsDisabled}";
		}
	}
}
