using System;
using LuXuan.Localization;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.InvestigationNotes
{
	public class InvestigationNotes : CanvasOpenClose, IInvestigationNotes, IMenu, IUILayer
	{
		private ILocalizationService _localizationService;

		[SerializeField]
		private LButton _cancelButton;

		[Header("Investigation Notes")]
		[SerializeField]
		private LocalizedText_TextMeshProUGUI _titleText;

		[SerializeField]
		private LocalizedTextField _titleTextField;

		[SerializeField]
		private InvestigationNotePortraitUI _portraitUI;

		[SerializeField]
		private InvestigationNoteKeywordUI _keywordUI;

		public override GameObject FirstFocusWhenInteractable => null;

		public InvestigationNotePortraitUI PortraitUI => _portraitUI;

		public event Action OnNoNewKeywords;

		public void SetLocalizationService(ILocalizationService localizationService)
		{
			_localizationService = localizationService;
			_portraitUI.SetLocalizationService(localizationService);
		}

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			SetTitle(new LocalizedTextProperty
			{
				Text = _titleTextField.GetLocalizedString(),
				TextSetting = _localizationService.GetLocalizedTextSetting(_titleTextField.TextSettingKey)
			});
			_portraitUI.OnPortraitToggleNotNewOne += CheckIfHaveNewKeyword;
			_keywordUI.OnNoNewKeywords += CheckIfHaveNewKeyword;
			_cancelButton.SetOnClickAction(OnCancel);
			_portraitUI.ActivateScrollSnap(active: true);
		}

		protected override void OnOpening()
		{
			base.OnOpening();
			_portraitUI.RestoreToLastState();
		}

		protected override void OnAfterClosed()
		{
			base.OnAfterClosed();
			_portraitUI.ResetContent();
			_portraitUI.OnPortraitToggleNotNewOne -= CheckIfHaveNewKeyword;
			_keywordUI.OnNoNewKeywords -= CheckIfHaveNewKeyword;
			_cancelButton.ResetOnClickAction();
			_portraitUI.ActivateScrollSnap(active: false);
		}

		public override void OnCancel()
		{
			Close(instant: false);
		}

		public void SetTitle(LocalizedTextProperty textProperty)
		{
			_titleText.SetTextProperties(textProperty);
		}

		private void CheckIfHaveNewKeyword()
		{
			if (!_portraitUI.IsAnyActivedPortraitToggleShowingNewKeyword())
			{
				OnNoNewKeywords?.Invoke();
			}
		}
	}
}
