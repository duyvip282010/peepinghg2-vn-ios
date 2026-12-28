using System;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.Messenger
{
	public class PPProfileThumbnailView : MonoBehaviour
	{
		[SerializeField]
		private Image _profilePortrait;

		[SerializeField]
		private TextMeshProUGUI _displayNameText;

		[SerializeField]
		private TextMeshProUGUI _statusText;

		[SerializeField]
		private LButton _thumbnailButton;

		[SerializeField]
		private LocalizeSpriteEvent _profilePortraitLocalizeEvent;

		[Header("For Npcs")]
		[SerializeField]
		private LocalizeStringEvent _npcDisplayNameText;

		[SerializeField]
		private LocalizeStringEvent _npcStatusText;

		private PPMessengerManager messengerManager;

		public void Init(PPMessengerManager manager)
		{
			messengerManager = manager;
			PPMessengerProfileModel userProfileModel = messengerManager.UserProfileModel;
			userProfileModel.OnDisplayedNameChanged = (PPSimpleEvent)Delegate.Combine(userProfileModel.OnDisplayedNameChanged, new PPSimpleEvent(HandleOnDisplayedNameChanged));
			PPMessengerProfileModel userProfileModel2 = messengerManager.UserProfileModel;
			userProfileModel2.OnStatusMessageChanged = (PPSimpleEvent)Delegate.Combine(userProfileModel2.OnStatusMessageChanged, new PPSimpleEvent(HandleOnStatusMessageChanged));
			PPMessengerProfileModel userProfileModel3 = messengerManager.UserProfileModel;
			userProfileModel3.OnPortraitIdChanged = (PPSimpleEvent)Delegate.Combine(userProfileModel3.OnPortraitIdChanged, new PPSimpleEvent(HandleOnPortraitIdChanged));
		}

		private void OnDestroy()
		{
			PPMessengerProfileModel userProfileModel = messengerManager.UserProfileModel;
			userProfileModel.OnDisplayedNameChanged = (PPSimpleEvent)Delegate.Remove(userProfileModel.OnDisplayedNameChanged, new PPSimpleEvent(HandleOnDisplayedNameChanged));
			PPMessengerProfileModel userProfileModel2 = messengerManager.UserProfileModel;
			userProfileModel2.OnStatusMessageChanged = (PPSimpleEvent)Delegate.Remove(userProfileModel2.OnStatusMessageChanged, new PPSimpleEvent(HandleOnStatusMessageChanged));
			PPMessengerProfileModel userProfileModel3 = messengerManager.UserProfileModel;
			userProfileModel3.OnPortraitIdChanged = (PPSimpleEvent)Delegate.Remove(userProfileModel3.OnPortraitIdChanged, new PPSimpleEvent(HandleOnPortraitIdChanged));
		}

		private void HandleOnDisplayedNameChanged()
		{
			_displayNameText.text = messengerManager.UserProfileModel.DisplayName;
		}

		private void HandleOnStatusMessageChanged()
		{
			_statusText.text = messengerManager.UserProfileModel.StatusMessage;
		}

		private void HandleOnPortraitIdChanged()
		{
			_profilePortrait.sprite = messengerManager.UserProfileModel.GetPortraitSprite();
		}

		public void UpdateView(string ownerID)
		{
			if (ownerID != "Protagonist")
			{
				PPCharacterSettingManager characterSettingManager = Singleton<PPMainApplication>.Instance.CharacterSettingManager;
				_npcDisplayNameText.StringReference = (characterSettingManager.TryGetMessengerDisplayName(ownerID, out var displayName) ? displayName : characterSettingManager.GetCharacterName(ownerID));
				_npcStatusText.StringReference = characterSettingManager.GetCharacterMessengerStatus(ownerID);
				_profilePortrait.sprite = characterSettingManager.GetMessengerPortrait(ownerID);
				return;
			}
			PPMessengerProfileModel userProfileModel = messengerManager.UserProfileModel;
			if (userProfileModel != null)
			{
				_displayNameText.text = userProfileModel.DisplayName;
				_statusText.text = userProfileModel.StatusMessage;
				_profilePortrait.sprite = messengerManager.UserProfileModel.GetPortraitSprite();
			}
		}
	}
}
