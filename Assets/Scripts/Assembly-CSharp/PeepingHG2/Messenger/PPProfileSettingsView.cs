using System;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.Messenger
{
	public class PPProfileSettingsView : CanvasOpenClose
	{
		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[Header("Sub-UI")]
		[SerializeField]
		private PPPortraitSettingView _profilePortraitSetting;

		[Header("Profile Display")]
		[SerializeField]
		private Image _profilePortrait;

		[Header("Name Components")]
		[SerializeField]
		private TMP_InputField _displayNameInputField;

		[SerializeField]
		private LButton _editNameButton;

		[SerializeField]
		private ContentSizeFitter _displayNameContentFitter;

		[SerializeField]
		private RectTransform _displayNameRectTransform;

		[SerializeField]
		private Vector2 _nameEditingSize;

		[Header("Status Components")]
		[SerializeField]
		private TMP_InputField _statusInputField;

		[SerializeField]
		private LButton _editStatusButton;

		[SerializeField]
		private ContentSizeFitter _statusContentFitter;

		[SerializeField]
		private RectTransform _statusRectTransform;

		[SerializeField]
		private Vector2 _statusEditingSize;

		private PPMessengerManager _messengerManager;

		private PPGameManager _gameManager;

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			_messengerManager = Singleton<PPMainApplication>.Instance.MessengerManager;
			_gameManager = Singleton<PPMainApplication>.Instance.GameManager;
			_uILayerManager = uILayerManager;
			UpdateProfileDisplay();
			ExitEditMode(_displayNameInputField, _displayNameContentFitter, _editNameButton, _displayNameRectTransform, _nameEditingSize);
			ExitEditMode(_statusInputField, _statusContentFitter, _editStatusButton, _statusRectTransform, _statusEditingSize);
			_displayNameInputField.onEndEdit.AddListener(HandleOnEndEditName);
			_statusInputField.onEndEdit.AddListener(HandleOnEndEditStatus);
			PPMessengerProfileModel userProfileModel = _messengerManager.UserProfileModel;
			userProfileModel.OnPortraitIdChanged = (PPSimpleEvent)Delegate.Combine(userProfileModel.OnPortraitIdChanged, new PPSimpleEvent(HandleOnPortraitChanged));
		}

		public void HandleOnEditPortraitClick()
		{
			CreatePortraitSettingView();
		}

		public void HandleOnEditNameClick()
		{
			EnterEditMode(_displayNameInputField, _displayNameRectTransform, _nameEditingSize, _displayNameContentFitter, _editNameButton);
		}

		public void HandleOnEditStatusClick()
		{
			EnterEditMode(_statusInputField, _statusRectTransform, _statusEditingSize, _statusContentFitter, _editStatusButton);
		}

		public void HandleOnEndEditName(string newName)
		{
			ExitEditMode(_displayNameInputField, _displayNameContentFitter, _editNameButton, _displayNameRectTransform, _nameEditingSize);
			_gameManager.UpdatePlayerName(newName);
		}

		public void HandleOnEndEditStatus(string newStatus)
		{
			ExitEditMode(_statusInputField, _statusContentFitter, _editStatusButton, _statusRectTransform, _statusEditingSize);
			_messengerManager.UpdateStatusMessage(newStatus);
		}

		public void HandleOnCloseClick()
		{
			OnCancel();
		}

		public override void OnCancel()
		{
			Close();
			_displayNameInputField.onEndEdit.RemoveListener(HandleOnEndEditName);
			_statusInputField.onEndEdit.RemoveListener(HandleOnEndEditStatus);
			PPMessengerProfileModel userProfileModel = _messengerManager.UserProfileModel;
			userProfileModel.OnPortraitIdChanged = (PPSimpleEvent)Delegate.Remove(userProfileModel.OnPortraitIdChanged, new PPSimpleEvent(HandleOnPortraitChanged));
			UnityEngine.Object.Destroy(gameObject);
		}

		private void UpdateProfileDisplay()
		{
			if (_messengerManager != null && _messengerManager.UserProfileModel != null)
			{
				PPMessengerProfileModel userProfileModel = _messengerManager.UserProfileModel;
				_displayNameInputField.text = userProfileModel.DisplayName;
				_statusInputField.text = userProfileModel.StatusMessage;
				_profilePortrait.sprite = _messengerManager.UserProfileModel.GetPortraitSprite();
			}
		}

		private void HandleOnPortraitChanged()
		{
			_profilePortrait.sprite = _messengerManager.UserProfileModel.GetPortraitSprite();
		}

		private void EnterEditMode(TMP_InputField inputField, RectTransform rect, Vector2 editingSize, ContentSizeFitter fitter, LButton editButton)
		{
			fitter.enabled = false;
			rect.sizeDelta = editingSize;
			editButton.gameObject.SetActive(value: false);
			inputField.interactable = true;
			inputField.Select();
			inputField.ActivateInputField();
		}

		private void ExitEditMode(TMP_InputField inputField, ContentSizeFitter fitter, LButton editButton, RectTransform rect, Vector2 designSize)
		{
			inputField.interactable = false;
			editButton.gameObject.SetActive(value: true);
			if (inputField.preferredWidth > designSize.x)
			{
				fitter.enabled = false;
				rect.sizeDelta = designSize;
			}
			else
			{
				fitter.enabled = true;
			}
		}

		private void CreatePortraitSettingView()
		{
			PPPortraitSettingView pPPortraitSettingView = UnityEngine.Object.Instantiate(_profilePortraitSetting, transform);
			pPPortraitSettingView.Initialize(_uILayerManager);
			pPPortraitSettingView.Open();
		}
	}
}
