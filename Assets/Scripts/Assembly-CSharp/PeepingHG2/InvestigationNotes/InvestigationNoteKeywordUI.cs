using System;
using System.Collections.Generic;
using LuXuan.Localization;
using LuXuan.ObjectPool.Unity;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace PeepingHG2.InvestigationNotes
{
	public class InvestigationNoteKeywordUI : MonoBehaviour
	{
		[SerializeField]
		private SimpleGameObjectPoolMono _keywordButtonPool;

		[SerializeField]
		private LScrollRect _keywordButtonScrollRect;

		[SerializeField]
		private RectTransform _activeKeywordButtonParent;

		[SerializeField]
		private LayoutGroup _keywordButtonLayoutGroup;

		[SerializeField]
		private ContentSizeFitter _keywordButtonContentSizeFitter;

		[SerializeField]
		private string _keywordButtonTextSettingKey = "Generic_Normal";

		[SerializeField]
		private LocalizedString _noKeyowrdContent;

		private readonly List<InvestigationNoteKeywordButton> _activedKeywordButtons = new List<InvestigationNoteKeywordButton>();

		private ILocalizationService _localizationService;

		public event Action OnNoNewKeywords;

		public void SetLocalizationService(ILocalizationService localizationService)
		{
			_localizationService = localizationService;
		}

		public InvestigationNoteKeywordButton CreateKeywordButton(string keyword, bool showIsNewOneTip, bool interactable, Action onNotNewOne, Action onClick)
		{
			InvestigationNoteKeywordButton component = _keywordButtonPool.Get(_activeKeywordButtonParent).GetComponent<InvestigationNoteKeywordButton>();
			LocalizedTextProperty text = new LocalizedTextProperty
			{
				Text = keyword,
				TextSetting = _localizationService.GetLocalizedTextSetting(_keywordButtonTextSettingKey)
			};
			component.SetText(text);
			component.ShowNewTip(showIsNewOneTip);
			component.SetInteractable(interactable);
			component.SetOnMoveToOtherKeywordButtonAction((InvestigationNoteKeywordButton otherButton) =>
			{
				_keywordButtonScrollRect.MoveContentTo(otherButton.RectTransform);
			});
			component.SetOnNotNewOneAction(() =>
			{
				onNotNewOne?.Invoke();
				if (_activedKeywordButtons.TrueForAll((InvestigationNoteKeywordButton button) => !button.IsNewOne))
				{
					OnNoNewKeywords?.Invoke();
				}
			});
			if (onClick != null)
			{
				component.SetOnClickAction(() =>
				{
					onClick();
				});
			}
			if (!_activedKeywordButtons.Contains(component))
			{
				_activedKeywordButtons.Add(component);
			}
			return component;
		}

		public InvestigationNoteKeywordButton CreateNoKeywordButton()
		{
			return CreateKeywordButton(_noKeyowrdContent.GetLocalizedString(), showIsNewOneTip: false, interactable: false, null, null);
		}

		public void RecycleAllActiveKeywordButtons()
		{
			_keywordButtonPool.RecycleAllActive();
			_activedKeywordButtons.Clear();
		}

		public void WiredKeywordButtonNavigation(Selectable infoGroup)
		{
			for (int i = 0; i < _activedKeywordButtons.Count; i++)
			{
				InvestigationNoteKeywordButton button = _activedKeywordButtons[i];
				Selectable upSelectable = ((i == 0) ? infoGroup : _activedKeywordButtons[i - 1]);
				Selectable downSelectable = ((i < _activedKeywordButtons.Count - 1) ? _activedKeywordButtons[i + 1] : null);
				SetKeywordButtonNavigation(button, upSelectable, downSelectable);
			}
		}

		private void SetKeywordButtonNavigation(InvestigationNoteKeywordButton button, Selectable upSelectable, Selectable downSelectable)
		{
			Navigation navigation = button.navigation;
			navigation.mode = Navigation.Mode.Explicit;
			navigation.selectOnUp = upSelectable;
			navigation.selectOnDown = downSelectable;
			button.navigation = navigation;
		}

		public void RebuildLayout()
		{
			_keywordButtonLayoutGroup.enabled = true;
			_keywordButtonContentSizeFitter.enabled = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(_activeKeywordButtonParent);
			_keywordButtonLayoutGroup.enabled = false;
			_keywordButtonContentSizeFitter.enabled = false;
			_keywordButtonScrollRect.VerticalNormalizedPosition = 1f;
		}
	}
}
