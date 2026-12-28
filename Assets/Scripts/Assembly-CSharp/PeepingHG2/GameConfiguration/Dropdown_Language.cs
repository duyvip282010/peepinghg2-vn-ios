using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace PeepingHG2.GameConfiguration
{
	[RequireComponent(typeof(TMP_Dropdown))]
	public class Dropdown_Language : MonoBehaviour
	{
		private TMP_Dropdown _Dropdown;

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
			Dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
		}

		protected void OnDisable()
		{
			Dropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
		}

		public void Initialize()
		{
			StartCoroutine(IInitialize());
		}

		private IEnumerator IInitialize()
		{
			yield return LocalizationSettings.InitializationOperation;
			Dropdown.ClearOptions();
			int valueWithoutNotify = 0;
			for (int i = 0; i < LocalizationSettings.AvailableLocales.Locales.Count; i++)
			{
				Locale locale = LocalizationSettings.AvailableLocales.Locales[i];
				if (LocalizationSettings.SelectedLocale == locale)
				{
					valueWithoutNotify = i;
				}
				Dropdown.options.Add(new TMP_Dropdown.OptionData(locale.LocaleName));
			}
			Dropdown.SetValueWithoutNotify(valueWithoutNotify);
			Dropdown.RefreshShownValue();
		}

		public void OnDropdownValueChanged(int index)
		{
			LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[index];
		}
	}
}
