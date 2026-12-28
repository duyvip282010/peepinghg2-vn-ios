using System;
using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Messenger
{
	public class PPMessengerManager : PPMangerBase, IDisposable
	{
		private string _currentOwnerId;

		private List<PPChatModel> _unlockedChats;

		private Dictionary<string, List<string>> _selectedOptionKeysByChat = new Dictionary<string, List<string>>();

		private readonly PPMessengerSettingsMeta _messengerSettings;

		public PPMessengerProfileModel UserProfileModel { get; private set; }

		public PPMessengerModel MessengerModel { get; private set; }

		public PPChatModel CurrentChat { get; private set; }

		public Dictionary<string, List<string>> SelectedOptionKeysByChat => _selectedOptionKeysByChat;

		public bool HasUnreadMessages { get; private set; }

		public event PPSimpleEvent OnActiveChatChanged;

		public event PPSimpleEvent OnChatListUpdated;

		public event PPSimpleEvent OnReadStatusUpdated;

		public event PPDataEvent<PPMsgUnit> OnNewMessageReceived;

		public event PPDataEvent<PPMsgUnit> OnPlayerOptionSelected;

		public event PPSimpleEvent OnNewMessagesDetected;

		public event PPSimpleEvent OnUnreadStatusChanged;

		public static PPMessengerManager Create(PPPortraitDatabase portraitDatabase, PPMessengerSettingsMeta messengerSettings)
		{
			return new PPMessengerManager(portraitDatabase, messengerSettings);
		}

		private PPMessengerManager(PPPortraitDatabase portraitDatabase, PPMessengerSettingsMeta messengerSettings)
		{
			_messengerSettings = messengerSettings;
			MessengerModel = PPMessengerModel.Create(messengerSettings);
			UserProfileModel = PPMessengerProfileModel.Create(portraitDatabase, m_MainApplication);
			m_StoryManager.OnEventIdChanged += HandleOnStoryStateChanged;
			m_StoryManager.OnConditionIdChanged += HandleOnStoryStateChanged;
			m_KeywordManager.OnKeywordUpdated += HandleOnStoryStateChanged;
			foreach (PPChatModel value in MessengerModel.ChatModels.Values)
			{
				value.OnUnlockStateChanged = (PPSimpleEvent)Delegate.Combine(value.OnUnlockStateChanged, new PPSimpleEvent(HandleChatUnlockStateChanged));
				value.OnReadStatusChanged = (PPSimpleEvent)Delegate.Combine(value.OnReadStatusChanged, new PPSimpleEvent(HandleChatReadStatusChanged));
			}
			UpdateAllChatsUnlockStatus();
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			_selectedOptionKeysByChat.Clear();
			if (data != null)
			{
				UserProfileModel.Reload(data.Messenger.DisplayName, data.Messenger.StatusMessage, data.Messenger.PortraitId);
				foreach (SavedChatData chat in data.Messenger.Chats)
				{
					if (MessengerModel.ChatModels.TryGetValue(chat.GroupName, out var value))
					{
						value.Reload(chat.ReadIndex, chat.IgnoredOptionKeys, chat.DeletedMessageKeys, chat.SegmentUnlockOrder);
					}
				}
				for (int i = 0; i < data.Messenger.ChatNames.Count; i++)
				{
					_selectedOptionKeysByChat[data.Messenger.ChatNames[i]] = new List<string>(data.Messenger.SelectedOptionKeys[i]);
				}
			}
			if (!string.IsNullOrEmpty(_currentOwnerId))
			{
				SetCurrentOwner(_currentOwnerId);
			}
			UpdateAllChatsUnlockStatus();
			SetCurrentChat(null);
			OnChatListUpdated?.Invoke();
			finish?.Invoke();
		}

		public void Dispose()
		{
			m_StoryManager.OnEventIdChanged -= HandleOnStoryStateChanged;
			m_StoryManager.OnConditionIdChanged -= HandleOnStoryStateChanged;
			m_KeywordManager.OnKeywordUpdated -= HandleOnStoryStateChanged;
			foreach (PPChatModel value in MessengerModel.ChatModels.Values)
			{
				value.OnUnlockStateChanged = (PPSimpleEvent)Delegate.Remove(value.OnUnlockStateChanged, new PPSimpleEvent(HandleChatUnlockStateChanged));
				value.OnReadStatusChanged = (PPSimpleEvent)Delegate.Remove(value.OnReadStatusChanged, new PPSimpleEvent(HandleChatReadStatusChanged));
			}
		}

		public void ApplyPlayerOption(PPMsgUnit selectedOption)
		{
			CurrentChat.SelectPlayerOption(selectedOption);
			string key = selectedOption.Content.TableEntryReference.Key;
			string groupName = CurrentChat.GroupName;
			if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(groupName))
			{
				if (!_selectedOptionKeysByChat.ContainsKey(groupName))
				{
					_selectedOptionKeysByChat[groupName] = new List<string>();
				}
				_selectedOptionKeysByChat[groupName].Add(key);
			}
			OnPlayerOptionSelected?.Invoke(selectedOption);
		}

		public void UnlockGalleriesForShownMessages(IEnumerable<PPMsgUnit> shownMessages)
		{
			if (shownMessages == null || _messengerSettings == null)
			{
				return;
			}
			List<string> list = null;
			foreach (PPMsgUnit shownMessage in shownMessages)
			{
				if (shownMessage != null && shownMessage.Type == PPMsgUnit.MessageType.Image)
				{
					string galleryUnlockId = _messengerSettings.GetGalleryUnlockId(shownMessage.Content.TableEntryReference.Key);
					if (!string.IsNullOrEmpty(galleryUnlockId))
					{
						(list ?? (list = new List<string>())).Add(galleryUnlockId);
					}
				}
			}
			if (list != null && Singleton<PPNodeAction>.Instance != null)
			{
				Singleton<PPNodeAction>.Instance.UnlockGalleries(list);
			}
		}

		public void MarkMessageDeleted(PPChatModel chat, PPMsgUnit msg)
		{
			if (chat != null && msg != null && msg.IsDeletable)
			{
				string key = msg.Content.TableEntryReference.Key;
				if (!string.IsNullOrEmpty(key))
				{
					chat.DeletedMessageKeys.Add(key);
				}
			}
		}

		public void SetCurrentOwner(string ownerId)
		{
			_currentOwnerId = ownerId;
			_unlockedChats = MessengerModel.ChatModels.Values.Where((PPChatModel chat) => chat.Members.Contains(_currentOwnerId)).ToList();
			if (CurrentChat != null && !_unlockedChats.Contains(CurrentChat))
			{
				SetCurrentChat(null);
			}
		}

		public void SetCurrentChat(PPChatModel chat)
		{
			if (CurrentChat != chat)
			{
				if (chat != null && _currentOwnerId != "Protagonist" && !chat.Members.Contains("Protagonist"))
				{
					chat.ReadIndex = chat.UnlockedMessages.Count - 1;
				}
				CurrentChat = chat;
				OnActiveChatChanged?.Invoke();
			}
		}

		public void LoadAllSelectedOptionKeys(Dictionary<string, List<string>> allKeys)
		{
			_selectedOptionKeysByChat = new Dictionary<string, List<string>>(allKeys ?? new Dictionary<string, List<string>>());
		}

		private void HandleChatUnlockStateChanged()
		{
			UpdateAllChatsUnlockStatus();
			OnChatListUpdated?.Invoke();
		}

		private void HandleChatReadStatusChanged()
		{
			OnReadStatusUpdated?.Invoke();
			RefreshUnreadStatus();
		}

		private void HandleOnStoryStateChanged()
		{
			UpdateAllChatsUnlockStatus();
		}

		public void UpdateAllChatsUnlockStatus()
		{
			bool flag = false;
			List<PPChatModel> list = null;
			foreach (PPChatModel chat in MessengerModel.ChatModels.Values)
			{
				int count = chat.UnlockedMessages.Count;
				List<PPMsgUnit> unlockedMessages = chat.Msg.Where((PPMsgUnit m) => (string.IsNullOrEmpty(m.NeedEventId) || m_StoryManager.HasCompletedEventId(m.NeedEventId)) && m_StoryManager.AreAllConditionsMet(m.NeedConditionIds) && !chat.IgnoredOptionKeys.Contains(m.Content.TableEntryReference.Key)).ToList();
				chat.SetUnlockedMessages(unlockedMessages);
				if (chat.UnlockedMessages.Count > count)
				{
					if (chat.Members.Contains("Protagonist"))
					{
						flag = true;
					}
					else
					{
						chat.ReadIndex = chat.UnlockedMessages.Count - 1;
					}
				}
				if (NeedsHiddenConditionFlush(chat))
				{
					(list ?? (list = new List<PPChatModel>())).Add(chat);
				}
			}
			FlushHiddenChatConditions(list);
			if (flag)
			{
				OnNewMessagesDetected?.Invoke();
			}
			RefreshUnreadStatus();
		}

		private bool NeedsHiddenConditionFlush(PPChatModel chat)
		{
			if (!chat.Members.Contains("Protagonist"))
			{
				return false;
			}
			if (!chat.HasUnreadMsg)
			{
				return false;
			}
			if (HasDisplayableMessages(chat))
			{
				return false;
			}
			return chat.UnlockedMessages.Any((PPMsgUnit m) => m.Type == PPMsgUnit.MessageType.AddCondition);
		}

		private void FlushHiddenChatConditions(List<PPChatModel> chats)
		{
			if (chats == null)
			{
				return;
			}
			foreach (PPChatModel chat in chats)
			{
				foreach (PPMsgUnit unlockedMessage in chat.UnlockedMessages)
				{
					if (unlockedMessage.Type == PPMsgUnit.MessageType.AddCondition)
					{
						m_StoryManager.AddCompletedConditionId(unlockedMessage.Content.TableEntryReference.Key);
					}
				}
				chat.ReadIndex = chat.UnlockedMessages.Count - 1;
			}
		}

		private void RefreshUnreadStatus()
		{
			bool flag = MessengerModel.ChatModels.Values.Any((PPChatModel c) => c.HasUnreadMsg && c.Members.Contains("Protagonist") && HasDisplayableMessages(c));
			if (flag != HasUnreadMessages)
			{
				HasUnreadMessages = flag;
				OnUnreadStatusChanged?.Invoke();
			}
		}

		public string GetCurrentOwnerId()
		{
			return _currentOwnerId;
		}

		public PPChatModel GetCurrentChat()
		{
			return CurrentChat;
		}

		public List<PPChatModel> GetUnlockedChats()
		{
			if (_unlockedChats == null)
			{
				return new List<PPChatModel>();
			}
			List<PPChatModel> list = _unlockedChats.Where(HasDisplayableMessages).ToList();
			list.Sort((PPChatModel a, PPChatModel b) =>
			{
				if (a.HasUnreadMsg && !b.HasUnreadMsg)
				{
					return -1;
				}
				return (!a.HasUnreadMsg && b.HasUnreadMsg) ? 1 : 0;
			});
			return list;
		}

		public bool IsMessageDisplayable(PPChatModel chat, int index)
		{
			if (chat == null || index < 0 || index >= chat.UnlockedMessages.Count)
			{
				return false;
			}
			PPMsgUnit pPMsgUnit = chat.UnlockedMessages[index];
			if (pPMsgUnit.Type == PPMsgUnit.MessageType.AddCondition)
			{
				return false;
			}
			if (pPMsgUnit.Type == PPMsgUnit.MessageType.OptionResponse)
			{
				return GetBlockSelectedOptionKeys(chat, index).Contains(pPMsgUnit.NeedOptionKey);
			}
			return true;
		}

		public bool HasDisplayableMessages(PPChatModel chat)
		{
			if (chat == null)
			{
				return false;
			}
			for (int i = 0; i < chat.UnlockedMessages.Count; i++)
			{
				if (IsMessageDisplayable(chat, i) && chat.UnlockedMessages[i].Type != PPMsgUnit.MessageType.End)
				{
					return true;
				}
			}
			return false;
		}

		public HashSet<string> GetBlockSelectedOptionKeys(PPChatModel chat, int index)
		{
			if (chat == null)
			{
				return new HashSet<string>();
			}
			HashSet<string> selectedOptionKeys = (_selectedOptionKeysByChat.TryGetValue(chat.GroupName, out var value) ? new HashSet<string>(value) : new HashSet<string>());
			return chat.GetBlockSelectedOptionKeys(index, selectedOptionKeys);
		}

		public List<string> GetSelectedKeysForChat(string chatName)
		{
			if (_selectedOptionKeysByChat.TryGetValue(chatName, out var value))
			{
				return new List<string>(value);
			}
			return new List<string>();
		}

		public void UpdateDisplayedName(string newName)
		{
			UserProfileModel.UpdateDisplayName(newName);
		}

		public void UpdateStatusMessage(string newStatusMessage)
		{
			UserProfileModel.UpdateStatusMessage(newStatusMessage);
		}

		public void UpdatePortraitId(string newPortraitId)
		{
			UserProfileModel.UpdatePortraitId(newPortraitId);
		}
	}
}
