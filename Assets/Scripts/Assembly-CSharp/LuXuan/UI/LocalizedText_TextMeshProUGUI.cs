using LuXuan.Localization;
using TMPro;
using UnityEngine;

namespace LuXuan.UI
{
	public class LocalizedText_TextMeshProUGUI : TextMeshProUGUI, ILocalizedText
	{
		private bool _isOriginalTextPropertiesInitialized;

		private float _oriFontSize;

		private float _oriCharacterSpacing;

		private float _oriLineSpacing;

		protected override void Awake()
		{
			base.Awake();
			if (Application.isPlaying)
			{
				InitializeOriginalTextProperties();
			}
		}

		public void InitializeOriginalTextProperties()
		{
			if (!_isOriginalTextPropertiesInitialized)
			{
				_isOriginalTextPropertiesInitialized = true;
				_oriFontSize = m_fontSize;
				_oriCharacterSpacing = m_characterSpacing;
				_oriLineSpacing = m_lineSpacing;
			}
		}

		public void SetTextProperties(LocalizedTextProperty textProperty)
		{
			text = textProperty.Text;
			if (textProperty.HasTextSetting())
			{
				LocalizedTextSetting textSetting = textProperty.TextSetting;
				font = textSetting.Font;
				fontSharedMaterial = textSetting.Material;
				fontSize = _oriFontSize * textSetting.FontSizeRatio;
				characterSpacing = _oriCharacterSpacing + textSetting.CharacterSpacingBias;
				lineSpacing = _oriLineSpacing + textSetting.LineSpacingBias;
			}
		}
	}
}
