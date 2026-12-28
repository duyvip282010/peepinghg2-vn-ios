using System;
using System.Linq;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.Messenger
{
	public class PPChatThumbnailView : MonoBehaviour
	{
		[SerializeField]
		private LButton _btn;

		[SerializeField]
		private Image _groupIcon;

		[SerializeField]
		private LocalizeSpriteEvent _groupIconLocalizeEvent;

		[SerializeField]
		private LocalizeStringEvent _groupNameLocalizeEvent;

		[SerializeField]
		private TextMeshProUGUI _groupNameText;

		[SerializeField]
		private TextMeshProUGUI _previewMessageText;

		[SerializeField]
		private LocalizeStringEvent _previewMessageLocalizeEvent;

		[SerializeField]
		private Image _unreadIndicator;

		[Header("新訊息提示")]
		[Tooltip("（選填）從已讀變成未讀時要播放的醒目動畫。音效由電腦頁統一播放，這裡只負責視覺。")]
		[SerializeField]
		private Animator _newMessageAnimator;

		[SerializeField]
		private string _newMessageTrigger = "NewMessage";

		private PPChatModel _data;

		private IPPChatThumbnailView m_Delegate;

		private PPMessengerManager _messengerManager;

		private bool _wasUnread;

		private bool _isActiveChat;

		public void Init(PPChatModel data, IPPChatThumbnailView d, PPMessengerManager messengerManager)
		{
			_data = data;
			m_Delegate = d;
			PPChatModel data2 = _data;
			data2.OnReadStatusChanged = (PPSimpleEvent)Delegate.Combine(data2.OnReadStatusChanged, new PPSimpleEvent(UpdateUnreadStatus));
			_messengerManager = messengerManager;
			UpdateDisplay(_messengerManager);
			_wasUnread = _data.HasUnreadMsg;
			UpdateUnreadStatus();
		}

		private void UpdateDisplay(PPMessengerManager messengerManager)
		{
			PPCharacterSettingManager characterSettingManager = Singleton<PPMainApplication>.Instance.CharacterSettingManager;
			PPCharacterDatabaseModel characterDatabaseModel = characterSettingManager.CharacterDatabaseModel;
			string ownerId = messengerManager.GetCurrentOwnerId();
			if (_data.Members.Count > 2)
			{
				_groupNameLocalizeEvent.StringReference = new LocalizedString("Messenger", _data.GroupName);
				if (_groupIconLocalizeEvent != null && !string.IsNullOrEmpty(_data.IconTableReference) && !string.IsNullOrEmpty(_data.IconEntryKey))
				{
					_groupIcon.gameObject.SetActive(value: true);
					_groupIcon.color = new Color(1f, 1f, 1f, 0f);
					UnityAction<Sprite> onLoaded = null;
					onLoaded = (Sprite sprite) =>
					{
						_groupIcon.color = Color.white;
						_groupIconLocalizeEvent.OnUpdateAsset.RemoveListener(onLoaded);
					};
					_groupIconLocalizeEvent.OnUpdateAsset.AddListener(onLoaded);
					_groupIconLocalizeEvent.AssetReference.TableReference = _data.IconTableReference;
					_groupIconLocalizeEvent.AssetReference.TableEntryReference = _data.IconEntryKey;
				}
				else
				{
					_groupIcon.gameObject.SetActive(value: false);
				}
			}
			else
			{
				if (_data.Members.Count != 2)
				{
					return;
				}
				string text = _data.Members.FirstOrDefault((string id) => id != ownerId);
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				if (text == "Protagonist")
				{
					_groupNameText.text = _messengerManager.UserProfileModel.DisplayName;
					_groupIcon.sprite = _messengerManager.UserProfileModel.GetPortraitSprite();
					_groupIcon.color = Color.white;
					return;
				}
				PPCharacterDataModel characterData = characterDatabaseModel.GetCharacterData(text);
				if (characterData != null)
				{
					_groupNameLocalizeEvent.StringReference = (characterSettingManager.TryGetMessengerDisplayName(text, out var displayName) ? displayName : characterSettingManager.GetCharacterRealName(text));
					_groupIcon.sprite = characterData.CharacterPortrait_Messenger;
					_groupIcon.color = Color.white;
				}
			}
		}

		public PPChatModel GetData()
		{
			return _data;
		}

		private void OnDestroy()
		{
			if (_data != null)
			{
				PPChatModel data = _data;
				data.OnReadStatusChanged = (PPSimpleEvent)Delegate.Remove(data.OnReadStatusChanged, new PPSimpleEvent(UpdateUnreadStatus));
			}
		}

		public void SetIsActive(bool isActive)
		{
			_isActiveChat = isActive;
			UpdatePreviewMessage();
		}

		private void UpdatePreviewMessage()
		{
			if (_data?.UnlockedMessages == null || _data.UnlockedMessages.Count == 0)
			{
				_previewMessageLocalizeEvent.StringReference = null;
				_previewMessageText.text = "";
				return;
			}
			LocalizedString localizedString = null;
			for (int num = _data.ReadIndex; num >= 0; num--)
			{
				if (num < _data.UnlockedMessages.Count)
				{
					PPMsgUnit pPMsgUnit = _data.UnlockedMessages[num];
					PPMsgUnit.MessageType type = pPMsgUnit.Type;
					if (type != PPMsgUnit.MessageType.End && type != PPMsgUnit.MessageType.Image && type != PPMsgUnit.MessageType.AddCondition)
					{
						localizedString = pPMsgUnit.Content;
						break;
					}
				}
			}
			_previewMessageLocalizeEvent.StringReference = localizedString;
			if (localizedString == null)
			{
				_previewMessageText.text = "";
			}
		}

		private void UpdateUnreadStatus()
		{
			if (_data != null)
			{
				bool hasUnreadMsg = _data.HasUnreadMsg;
				if (hasUnreadMsg && !_wasUnread && !_isActiveChat)
				{
					PlayNewMessageHighlight();
				}
				_wasUnread = hasUnreadMsg;
				SetUnreadIndicator(hasUnreadMsg);
				UpdatePreviewMessage();
			}
		}

		private void PlayNewMessageHighlight()
		{
			if (!(_newMessageAnimator == null) && !string.IsNullOrEmpty(_newMessageTrigger) && !(_messengerManager.GetCurrentOwnerId() != "Protagonist"))
			{
				_newMessageAnimator.SetTrigger(_newMessageTrigger);
			}
		}

		public void SetUnreadIndicator(bool hasUnread)
		{
			bool flag = _messengerManager.GetCurrentOwnerId() == "Protagonist";
			_unreadIndicator.gameObject.SetActive(hasUnread & flag);
		}

		public void HandleOnButtonClick()
		{
			m_Delegate.OnChatThumbnailSelected(_data);
		}
	}
}
