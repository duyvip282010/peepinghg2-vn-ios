using System;
using System.Globalization;
using R3;

namespace LuXuan.Localization
{
	public class ReadOnlyLocalizedTextReactiveProperty : IDisposable
	{
		private readonly ILocalizationService _localizationService;

		private readonly LocalizationKey _key;

		private readonly string _textSettingKey;

		private readonly LocalizationArguments _argruments;

		private ReactiveProperty<LocalizedTextProperty> _reactiveProperty;

		private IDisposable _subscribeDisposable;

		public LocalizedTextProperty Value => _reactiveProperty.Value;

		public ReadOnlyLocalizedTextReactiveProperty(ILocalizationService localizationService, LocalizationKey key, string textSettingKey, LocalizationArguments argruments = null)
		{
			_localizationService = localizationService;
			_key = key;
			_textSettingKey = textSettingKey;
			_argruments = argruments;
		}

		public ReadOnlyLocalizedTextReactiveProperty(ILocalizationService localizationService, LocalizedTextField textField)
		{
			_localizationService = localizationService;
			_key = textField.GetLocalizationKey();
			_textSettingKey = textField.TextSettingKey;
			_argruments = textField.GetArguments();
		}

		public void Dispose()
		{
			_localizationService.OnLocaleChanged -= OnLocaleChanged;
			_reactiveProperty?.Dispose();
			_subscribeDisposable?.Dispose();
		}

		public IDisposable Subscribe(Action<LocalizedTextProperty> onNext)
		{
			_reactiveProperty = new ReactiveProperty<LocalizedTextProperty>();
			_localizationService.OnLocaleChanged += OnLocaleChanged;
			UpdateValue();
			_subscribeDisposable = _reactiveProperty.Subscribe(onNext);
			return this;
		}

		private void OnLocaleChanged(CultureInfo locale)
		{
			UpdateValue();
		}

		private void UpdateValue()
		{
			_reactiveProperty.Value = _localizationService.GetLocalizedTextProperty(_key, _textSettingKey, _argruments);
		}
	}
}
