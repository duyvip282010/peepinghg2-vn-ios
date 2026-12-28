namespace LuXuan.Localization
{
	public class LocalizedTextProperty
	{
		public string Text { get; set; }

		public LocalizedTextSetting TextSetting { get; set; }

		public bool IsEmpty
		{
			get
			{
				if (string.IsNullOrEmpty(Text))
				{
					return !HasTextSetting();
				}
				return false;
			}
		}

		public LocalizedTextProperty()
		{
			Text = string.Empty;
			TextSetting = null;
		}

		public LocalizedTextProperty(string textString, LocalizedTextSetting textSetting)
		{
			Text = textString;
			TextSetting = textSetting;
		}

		public static bool IsNullOrEmpty(LocalizedTextProperty property)
		{
			return property?.IsEmpty ?? true;
		}

		public bool HasTextSetting()
		{
			return TextSetting != null;
		}
	}
}
