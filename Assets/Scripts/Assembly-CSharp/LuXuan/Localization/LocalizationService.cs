using System;
using System.Collections.Generic;
using System.Globalization;
using LuXuan.AssetManagement;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace LuXuan.Localization
{
	public sealed class LocalizationService : ILocalizationService, IDisposable
	{
		private readonly IAssetService _assetService;

		private const string TextMetaCollectionAssetLabel = "LocalizedTextMetaCollections";

		private readonly IList<LocalizedTextMetaCollection> _primitiveLocalizedTextMetaCollections;

		private readonly Dictionary<string, LocalizedTextMetaCollection> _localizedTextMetaCollections = new Dictionary<string, LocalizedTextMetaCollection>();

		private readonly Dictionary<string, TMP_FontAsset> _currentLoadedFonts = new Dictionary<string, TMP_FontAsset>();

		private readonly Dictionary<string, Material> _currentLoadedMaterials = new Dictionary<string, Material>();

		private const string AssetPath_Font = "Fonts";

		private const string AssetPath_Material = "Materials";

		public CultureInfo CurrentCultureInfo { get; private set; }

		public event Action<CultureInfo> OnLocaleChanged;

		public LocalizationService(IAssetService assetService)
		{
			_assetService = assetService;
			// VN lives in the en slot: force-select en if startup selectors
			// left SelectedLocale null (async settings load on iOS).
			try
			{
				LocalizationSettings.InitializationOperation.WaitForCompletion();
				Debug.Log("[LocalizationService] locales=" + (LocalizationSettings.AvailableLocales?.Locales?.Count ?? -1) + " selected=" + (LocalizationSettings.SelectedLocale?.Identifier.Code ?? "null"));
				if (LocalizationSettings.SelectedLocale == null)
				{
					var en = LocalizationSettings.AvailableLocales?.GetLocale("en");
					if (en != null) LocalizationSettings.SelectedLocale = en;
				}
			}
			catch (Exception e) { Debug.LogWarning("[LocalizationService] force en failed: " + e.Message); }
			CurrentCultureInfo = LocalizationSettings.SelectedLocale?.Identifier.CultureInfo ?? new CultureInfo("en");
			_primitiveLocalizedTextMetaCollections = LoadLocalizedTextMetaCollections();
			SwitchLoadedStringAssets(CurrentCultureInfo);
			LocalizationSettings.SelectedLocaleChanged += SelectedLocaleChanged;
		}

		private IList<LocalizedTextMetaCollection> LoadLocalizedTextMetaCollections()
		{
			string[] assetKeys = new string[1] { "LocalizedTextMetaCollections" };
			return _assetService.LoadAssetsSync(assetKeys, (LocalizedTextMetaCollection loadedLTMC) =>
			{
				if (loadedLTMC == null || string.IsNullOrEmpty(loadedLTMC.Key))
				{
					return;
				}
				if (_localizedTextMetaCollections.ContainsKey(loadedLTMC.Key))
				{
					Debug.LogWarning("[LocalizationService.LoadLocalizedTextMetaCollections] Duplicate Key skipped: " + loadedLTMC.Key);
					return;
				}
				_localizedTextMetaCollections[loadedLTMC.Key] = loadedLTMC;
			});
		}

		public void Dispose()
		{
			LocalizationSettings.SelectedLocaleChanged -= SelectedLocaleChanged;
			foreach (TMP_FontAsset value in _currentLoadedFonts.Values)
			{
				_assetService.ReleaseAsset(value);
			}
			foreach (Material value2 in _currentLoadedMaterials.Values)
			{
				_assetService.ReleaseAsset(value2);
			}
			_assetService.ReleaseAsset(_primitiveLocalizedTextMetaCollections);
		}

		private void SelectedLocaleChanged(Locale obj)
		{
			if (obj == null) return;
			CurrentCultureInfo = obj.Identifier.CultureInfo;
			SwitchLoadedStringAssets(CurrentCultureInfo);
			OnLocaleChanged?.Invoke(obj.Identifier.CultureInfo);
		}

		private void SwitchLoadedAssets<T>(HashSet<string> assetKeys, Dictionary<string, T> currentLoadedAssets, Func<string, T> loadAsset)
		{
			foreach (KeyValuePair<string, T> item in new Dictionary<string, T>(currentLoadedAssets))
			{
				if (!assetKeys.Contains(item.Key))
				{
					_assetService.ReleaseAsset(item.Value);
					currentLoadedAssets.Remove(item.Key);
				}
			}
			foreach (string assetKey in assetKeys)
			{
				if (!currentLoadedAssets.ContainsKey(assetKey))
				{
					try
					{
						T value = loadAsset(assetKey);
						if (value != null)
						{
							currentLoadedAssets[assetKey] = value;
						}
					}
					catch (Exception e)
					{
						Debug.LogWarning("[LocalizationService] Failed to load asset key='" + assetKey + "': " + e.Message);
					}
				}
			}
		}

		public string GetLocalizedString(LocalizationKey key, LocalizationArguments arguments = null)
		{
			try { return GetLocalizedStringInternal(key, arguments); }
			catch (Exception e) { Debug.LogWarning("[LocalizationService] GetLocalizedString failed: " + e.Message); return key.TableEntry; }
		}

		private string GetLocalizedStringInternal(LocalizationKey key, LocalizationArguments arguments = null)
		{
			if (arguments == null)
			{
				return LocalizationSettings.StringDatabase.GetLocalizedString(key.Table, key.TableEntry, null, FallbackBehavior.UseProjectSettings);
			}
			return LocalizationSettings.StringDatabase.GetLocalizedStringAsync(key.Table, key.TableEntry, arguments.GetArguments(), null, FallbackBehavior.UseProjectSettings, arguments.VariableGroup).WaitForCompletion();
		}

		public LocalizedTextSetting GetLocalizedTextSetting(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}
			if (_localizedTextMetaCollections != null && _localizedTextMetaCollections.TryGetValue(key, out var value) && value != null)
			{
				CultureInfo cultureInfo = LocalizationSettings.SelectedLocale?.Identifier.CultureInfo ?? CurrentCultureInfo ?? new CultureInfo("en");
				LocalizedTextMeta localizedTextMeta = value.FindTextSetting(cultureInfo);
				if (!localizedTextMeta.Equals(default(LocalizedTextMeta)))
				{
					TMP_FontAsset font = (!string.IsNullOrEmpty(localizedTextMeta.FontAssetKey) && _currentLoadedFonts.TryGetValue(localizedTextMeta.FontAssetKey, out var f)) ? f : null;
					Material material = (!string.IsNullOrEmpty(localizedTextMeta.MaterialAssetKey) && _currentLoadedMaterials.TryGetValue(localizedTextMeta.MaterialAssetKey, out var m)) ? m : null;
					if (font == null)
					{
						font = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
					}
					if (material == null && font != null)
					{
						material = font.material;
					}
					return new LocalizedTextSetting(font, material, localizedTextMeta.FontSizeRatio, localizedTextMeta.CharacterSpacingBias, localizedTextMeta.LineSpacingBias);
				}
				return null;
			}
			Debug.LogWarning("[LocalizationService] missing LocalizedTextMetaCollection key: " + key);
			return null;
		}

		public LocalizedTextProperty GetLocalizedTextProperty(LocalizationKey key, string textSettingKey, LocalizationArguments stringArguments = null)
		{
			return new LocalizedTextProperty(GetLocalizedString(key, stringArguments), GetLocalizedTextSetting(textSettingKey));
		}

		private void SwitchLoadedStringAssets(CultureInfo cultureInfo)
		{
			HashSet<string> hashSet = new HashSet<string>();
			HashSet<string> hashSet2 = new HashSet<string>();
			foreach (LocalizedTextMetaCollection value in _localizedTextMetaCollections.Values)
			{
				LocalizedTextMeta localizedTextMeta = value.FindTextSetting(cultureInfo);
				if (!localizedTextMeta.Equals(default(LocalizedTextMeta)))
				{
					if (!string.IsNullOrEmpty(localizedTextMeta.FontAssetKey))
					{
						hashSet.Add(localizedTextMeta.FontAssetKey);
					}
					if (!string.IsNullOrEmpty(localizedTextMeta.MaterialAssetKey))
					{
						hashSet2.Add(localizedTextMeta.MaterialAssetKey);
					}
				}
			}
			SwitchLoadedAssets(hashSet, _currentLoadedFonts, (string key) =>
			{
				// On iOS, VN always uses BeVietnamPro-Regular SDF (Cubic_11 / DOSGothic are not in iOS bundles).
				if (key == "Cubic_11" || key == "DOSGothic")
				{
					return Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
				}
				TMP_FontAsset loaded = _assetService.LoadAssetSync<TMP_FontAsset>("Fonts/" + key + ".asset");
				if (loaded == null)
				{
					loaded = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
					Debug.LogWarning("[LocalizationService] Font fallback used for key='Fonts/" + key + ".asset'");
				}
				return loaded;
			});
			SwitchLoadedAssets(hashSet2, _currentLoadedMaterials, (string key) =>
			{
				Material loaded = _assetService.LoadAssetSync<Material>("Materials/" + key + ".mat");
				if (loaded == null)
				{
					TMP_FontAsset vnFont = Resources.Load<TMP_FontAsset>("BeVietnamPro-Regular SDF");
					if (vnFont != null) loaded = vnFont.material;
					Debug.LogWarning("[LocalizationService] Material fallback used for key='Materials/" + key + ".mat'");
				}
				return loaded;
			});
		}
	}
}
