using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace PeepingHG2.GameConfiguration
{
	[RequireComponent(typeof(TMP_Dropdown))]
	public class Dropdown_VoiceLanguage : MonoBehaviour
	{
		[Serializable]
		public class OptionTextLocalizedSetting
		{
			[Tooltip("代表此地區的識別碼。")]
			public string localeIdentifier;

			[Tooltip("在地化所要呈現的文字。")]
			public LocalizedString localizedString;
		}

		private TMP_Dropdown _Dropdown;

		[Tooltip("下拉式選單中，各選項的在地化設定。")]
		[SerializeField]
		private List<OptionTextLocalizedSetting> optionTextLocalizedSettings;

		private readonly List<LocalizedString> optionTextLocalizedStrings = new List<LocalizedString>();

		private readonly List<string> _optionLocaleCodes = new List<string>();

		private IGameConfig _gameConfig;

		public TMP_Dropdown Dropdown
		{
			get
			{
				if (_Dropdown == null)
				{
					_Dropdown = GetComponent<TMP_Dropdown>();
				}
				return _Dropdown;
			}
		}

		protected void OnEnable()
		{
			LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
			Dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
		}

		protected void OnDisable()
		{
			LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
			Dropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
		}

		public void Initialize(IGameConfig gameConfig)
		{
			_gameConfig = gameConfig;
			if (gameObject.activeInHierarchy)
			{
				StartCoroutine(IInitialize());
			}
		}

		private IEnumerator IInitialize()
		{
			yield return LocalizationSettings.InitializationOperation;
			Dropdown.ClearOptions();
			optionTextLocalizedStrings.Clear();
			_optionLocaleCodes.Clear();
			int valueWithoutNotify = 0;
			List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
			string text = _gameConfig?.Locale?.VoiceLocaleIdentifier;
			for (int i = 0; i < GameLocaleConfig.EnabledVoiceLocaleCodes.Count; i++)
			{
				string localeCode = GameLocaleConfig.EnabledVoiceLocaleCodes[i];
				Locale locale = locales.Find((Locale x) => x.Identifier.Code == localeCode);
				if (!(locale == null))
				{
					if (text == locale.Identifier.Code)
					{
						valueWithoutNotify = Dropdown.options.Count;
					}
					LocalizedString localizedString = (optionTextLocalizedSettings?.Find((OptionTextLocalizedSetting x) => x.localeIdentifier == locale.Identifier.Code))?.localizedString;
					string text2 = ((localizedString != null) ? localizedString.GetLocalizedString() : locale.LocaleName);
					Dropdown.options.Add(new TMP_Dropdown.OptionData(text2));
					optionTextLocalizedStrings.Add(localizedString);
					_optionLocaleCodes.Add(locale.Identifier.Code);
				}
			}
			Dropdown.SetValueWithoutNotify(valueWithoutNotify);
			Dropdown.RefreshShownValue();
			Dropdown.interactable = Dropdown.options.Count > 1;
		}

		public void OnDropdownValueChanged(int index)
		{
			if (_gameConfig?.Locale != null && index >= 0 && index < _optionLocaleCodes.Count)
			{
				_gameConfig.Locale.VoiceLocaleIdentifier = _optionLocaleCodes[index];
			}
		}

		public void RefreshOptionText()
		{
			for (int i = 0; i < optionTextLocalizedStrings.Count && i < Dropdown.options.Count; i++)
			{
				if (optionTextLocalizedStrings[i] != null)
				{
					Dropdown.options[i].text = optionTextLocalizedStrings[i].GetLocalizedString();
				}
			}
			Dropdown.RefreshShownValue();
		}

		protected virtual void OnLocaleChanged(Locale locale)
		{
			RefreshOptionText();
		}
	}
}
