using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

namespace PeepingHG2.Messenger
{
	public class PPMessengerView : CanvasOpenClose, IPPChatThumbnailView
	{
		[Header("UI References")]
		[SerializeField]
		private PPProfileSettingsView _profileSettings;

		[SerializeField]
		private PPProfileThumbnailView _profileThumbnail;

		[SerializeField]
		private RectTransform _chatThumbnailContainer;

		[SerializeField]
		private RectTransform _messageContainer;

		[SerializeField]
		private RectTransform _optionContainer;

		[SerializeField]
		private ScrollRect _messageScrollRect;

		[SerializeField]
		private LButton _profileSettingBtn;

		[Header("Delete Mode Settings")]
		[SerializeField]
		private LButton _deleteModeBtn;

		[SerializeField]
		private LButton _printBtn;

		[SerializeField]
		private GameObject _deletemode_VFX_obj;

		[SerializeField]
		[Tooltip("這個 condition 成立後就不再出現刪除模式按鈕（留空＝不鎖）。預設是「印出」對話加上的 has_print_out_msg")]
		private string _deleteModeLockConditionId;

		[SerializeField]
		[Tooltip("這個 condition 成立後才開放刪除模式；未成立時刪除模式按鈕整個隱藏（留空＝不限制）。與下方關鍵字兩者都填時須同時成立")]
		private string _deleteModeUnlockConditionId;

		[SerializeField]
		[Tooltip("取得這個關鍵字後才開放刪除模式；未取得時刪除模式按鈕整個隱藏（留空＝不限制）。與上方 condition 兩者都填時須同時成立")]
		private PPKeywordId _deleteModeUnlockKeyword = new PPKeywordId();

		[Header("Delete Mode SFX")]
		[SerializeField]
		[Tooltip("刪除模式開著時循環播放（獨立軌道，疊在場景 BGM 上）。離開刪除模式、換聊天室、關聊天室時淡出。留空不播。")]
		private EventReference _sfxRef_DeleteModeLoop;

		[SerializeField]
		[Min(0f)]
		[Tooltip("刪除模式循環音的淡入秒數，0 = 直接全音量")]
		private float _deleteModeLoopFadeIn = 0.5f;

		[SerializeField]
		[Min(0f)]
		[Tooltip("刪除模式循環音的淡出秒數，0 = 立即停止")]
		private float _deleteModeLoopFadeOut = 0.5f;

		[SerializeField]
		[Tooltip("玩家按泡泡上的刪除鈕、那則訊息被刪掉時播放。留空不播。")]
		private EventReference _sfxRef_DeleteMessage;

		[SerializeField]
		[Tooltip("按下「列印」鈕時播放（不管有沒有刪完）。留空不播。")]
		private EventReference _sfxRef_Print;

		private const string DeleteModeLoopTrackId = "messenger_delete_mode";

		private bool _isDeleteModeLoopPlaying;

		[Header("Layout Animation Settings")]
		[SerializeField]
		[Tooltip("選項窗（錨在底部）。訊息窗高度固定由 prefab 決定，程式只伸縮這一個")]
		private RectTransform _optionWindowRect;

		private const float OptionWindowCollapsedHeight = 16f;

		private const float OptionWindowTweenDuration = 0.25f;

		[Header("Prefabs")]
		[SerializeField]
		private PPChatThumbnailView _chatThumbnailPrefab;

		[SerializeField]
		private PPOptionBubbleView _optionBubblePrefab;

		[Header("Message Bubble Prefabs")]
		[SerializeField]
		private PPMessageBubbleView _systemMessageBubblePrefab;

		[SerializeField]
		private PPMessageBubbleView _selfMessageBubblePrefab;

		[SerializeField]
		private PPMessageBubbleView _otherMessageBubblePrefab;

		[Header("Message Bubble Prefabs")]
		[SerializeField]
		private string _dialogueID_KeepDeleting;

		[SerializeField]
		private string _dialogueID_Printout;

		[Header("Uncollected Keyword Hint")]
		[SerializeField]
		private RectTransform _uncollectedKeywordHint;

		[Header("Message Replay Timing")]
		[SerializeField]
		[Tooltip("每則訊息顯示「輸入中…」的預設秒數。Google Sheet 的 typing_time 欄位有填時，該則訊息會改用欄位的值")]
		private float _defaultTypingDuration = 1f;

		[Header("Chat Scroll Smoothing")]
		[SerializeField]
		[Tooltip("聊天內容捲到底的平滑時間（秒）。值越大越軟；填 0 就退回舊行為，直接跳到底")]
		private float _scrollSmoothTime = 0.15f;

		[SerializeField]
		[Tooltip("平滑捲動的速度上限（像素／秒）。一次補上大量內容時用來避免甩過頭")]
		private float _scrollMaxSpeed = 3000f;

		[SerializeField]
		[Tooltip("距離底部幾像素以內算「在最底端」。在最底端才自動捲到新訊息；玩家往上看歷史訊息時不捲")]
		private float _bottomThreshold = 16f;

		[Header("New Message Indicator")]
		[SerializeField]
		[Tooltip("玩家往上看歷史訊息時有新訊息就顯示的浮窗（N 則新訊息），捲回最底端就收起。留空＝不顯示")]
		private GameObject _newMessageIndicator;

		[SerializeField]
		private TextMeshProUGUI _newMessageIndicatorText;

		[SerializeField]
		[Tooltip("點浮窗＝捲到玩家往上看時冒出來的第一則新訊息")]
		private LButton _newMessageIndicatorButton;

		[SerializeField]
		[Tooltip("浮窗文字，{0}＝新訊息數。字串表還沒有這個 key 時用程式內建的「{0} 則新訊息」")]
		private LocalizedString _newMessageIndicatorFormat = new LocalizedString
		{
			TableReference = "UI",
			TableEntryReference = "messenger_new_msg"
		};

		private List<PPOptionBubbleView> _currentOptionBubbles = new List<PPOptionBubbleView>();

		private List<PPChatThumbnailView> _thumbnailInstances = new List<PPChatThumbnailView>();

		private List<PPMessageBubbleView> _activeBubbles = new List<PPMessageBubbleView>();

		private PPMessageBubbleView _pendingPlayerOptionBubble;

		private DG.Tweening.Sequence _hintSequence;

		private Vector2 _hintShownPos;

		private bool _isHintPosCaptured;

		private PPMessengerManager _messengerManager;

		private CancellationTokenSource _cts;

		private CancellationTokenSource _updateChatCts;

		private CancellationTokenSource _scrollFollowCts;

		private float _scrollFollowVelocity;

		private bool _isFollowingBottom = true;

		private float _lastContentY = float.NaN;

		private int _newMessageCount;

		private PPMessageBubbleView _firstUnseenBubble;

		private UniTaskCompletionSource<PPMsgUnit> _optionSelectionTcs;

		private PPMessageBubbleView _lastBubble;

		private bool _isDeleteMode;

		private readonly List<LocalizedString> _typingIndicatorStrings = new List<LocalizedString>
		{
			new LocalizedString
			{
				TableReference = "Messenger",
				TableEntryReference = "messenger_typing_1"
			},
			new LocalizedString
			{
				TableReference = "Messenger",
				TableEntryReference = "messenger_typing_2"
			},
			new LocalizedString
			{
				TableReference = "Messenger",
				TableEntryReference = "messenger_typing_3"
			}
		};

		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		private const float JumpTopMargin = 4f;

		private readonly Vector3[] _cornerBuffer = new Vector3[4];

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			_messengerManager = Singleton<PPMainApplication>.Instance.MessengerManager;
			_messengerManager.OnActiveChatChanged += OnActiveChatChanged;
			_messengerManager.OnNewMessageReceived += OnNewMessageReceived;
			_messengerManager.OnChatListUpdated += UpdateChatThumbnails;
			_messengerManager.OnPlayerOptionSelected += HandlePlayerOptionSelected;
			Singleton<PPMainApplication>.Instance.StoryManager.OnConditionIdChanged += HandleDeleteModeGateChanged;
			Singleton<PPMainApplication>.Instance.KeywordManager.OnKeywordUpdated += HandleDeleteModeGateChanged;
			_profileThumbnail.Init(_messengerManager);
			_profileSettings.Initialize(uILayerManager);
			_isDeleteMode = false;
			UpdateDeleteModeUI();
			if (_messageScrollRect != null)
			{
				_messageScrollRect.onValueChanged.AddListener(HandleMessageScrolled);
			}
			if (_newMessageIndicator != null)
			{
				_newMessageIndicator.SetActive(value: false);
			}
			if (_newMessageIndicatorButton != null)
			{
				_newMessageIndicatorButton.OnClick += HandleNewMessageIndicatorClicked;
			}
			if (_uncollectedKeywordHint != null)
			{
				_hintShownPos = _uncollectedKeywordHint.anchoredPosition;
				_isHintPosCaptured = true;
				_uncollectedKeywordHint.gameObject.SetActive(value: false);
			}
		}

		public override void OnCancel()
		{
			if (HasUncollectedKeywords())
			{
				ShowUncollectedKeywordHint();
				return;
			}
			Close();
			UnityEngine.Object.Destroy(gameObject);
		}

		private bool HasUncollectedKeywords()
		{
			foreach (PPMessageBubbleView activeBubble in _activeBubbles)
			{
				if (activeBubble != null && activeBubble.gameObject.activeSelf && activeBubble.HasUncollectedKeywords())
				{
					return true;
				}
			}
			return false;
		}

		private void ShowUncollectedKeywordHint()
		{
			if (!(_uncollectedKeywordHint == null))
			{
				if (!_isHintPosCaptured)
				{
					_hintShownPos = _uncollectedKeywordHint.anchoredPosition;
					_isHintPosCaptured = true;
				}
				_hintSequence?.Kill();
				_uncollectedKeywordHint.gameObject.SetActive(value: true);
				float y = _uncollectedKeywordHint.rect.height + 100f;
				Vector2 vector = _hintShownPos + new Vector2(0f, y);
				_uncollectedKeywordHint.anchoredPosition = vector;
				_hintSequence = DOTween.Sequence();
				_hintSequence.Append(_uncollectedKeywordHint.DOAnchorPos(_hintShownPos, 0.5f).SetEase(Ease.OutBack));
				_hintSequence.AppendInterval(3f);
				_hintSequence.Append(_uncollectedKeywordHint.DOAnchorPos(vector, 0.5f).SetEase(Ease.InBack));
				_hintSequence.OnComplete(() =>
				{
					_uncollectedKeywordHint.gameObject.SetActive(value: false);
				});
				_hintSequence.SetLink(gameObject);
			}
		}

		protected override void OnDestroy()
		{
			if (_messengerManager != null)
			{
				_messengerManager.OnActiveChatChanged -= OnActiveChatChanged;
				_messengerManager.OnNewMessageReceived -= OnNewMessageReceived;
				_messengerManager.OnChatListUpdated -= UpdateChatThumbnails;
				_messengerManager.OnPlayerOptionSelected -= HandlePlayerOptionSelected;
			}
			PPStoryManager pPStoryManager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.StoryManager : null);
			if (pPStoryManager != null)
			{
				pPStoryManager.OnConditionIdChanged -= HandleDeleteModeGateChanged;
			}
			PPKeywordManager pPKeywordManager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.KeywordManager : null);
			if (pPKeywordManager != null)
			{
				pPKeywordManager.OnKeywordUpdated -= HandleDeleteModeGateChanged;
			}
			if (_messageScrollRect != null)
			{
				_messageScrollRect.onValueChanged.RemoveListener(HandleMessageScrolled);
			}
			if (_newMessageIndicatorButton != null)
			{
				_newMessageIndicatorButton.OnClick -= HandleNewMessageIndicatorClicked;
			}
			CancelMessageAnimation();
			CancelUpdateChat();
			CancelScrollFollow();
			_hintSequence?.Kill();
			base.OnDestroy();
		}

		public void ToggleDeleteMode()
		{
			SetDeleteMode(!_isDeleteMode);
		}

		private void SetDeleteMode(bool isDeleteMode)
		{
			_isDeleteMode = isDeleteMode && CanUseDeleteMode(_messengerManager.CurrentChat);
			UpdateDeleteModeUI();
			foreach (PPMessageBubbleView activeBubble in _activeBubbles)
			{
				if (activeBubble != null)
				{
					activeBubble.SetDeleteMode(_isDeleteMode);
				}
			}
		}

		private void UpdateDeleteModeUI()
		{
			bool flag = CanUseDeleteMode(_messengerManager.CurrentChat);
			if (!flag)
			{
				_isDeleteMode = false;
			}
			if (_printBtn != null)
			{
				_printBtn.gameObject.SetActive(_isDeleteMode);
			}
			if (_deletemode_VFX_obj != null)
			{
				_deletemode_VFX_obj.SetActive(_isDeleteMode);
			}
			if (_deleteModeBtn != null)
			{
				_deleteModeBtn.gameObject.SetActive(flag);
			}
			SyncDeleteModeLoop();
		}

		private void SyncDeleteModeLoop()
		{
			bool flag = _isDeleteMode && isActiveAndEnabled && !_sfxRef_DeleteModeLoop.IsNull;
			if (flag == _isDeleteModeLoopPlaying)
			{
				return;
			}
			PPAudioManager pPAudioManager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.AudioManager : null);
			if (pPAudioManager != null)
			{
				if (flag)
				{
					pPAudioManager.PlayLoop("messenger_delete_mode", _sfxRef_DeleteModeLoop, _deleteModeLoopFadeOut, _deleteModeLoopFadeIn);
				}
				else
				{
					pPAudioManager.StopLoop("messenger_delete_mode", _deleteModeLoopFadeOut);
				}
				_isDeleteModeLoopPlaying = flag;
			}
		}

		private void OnEnable()
		{
			SyncDeleteModeLoop();
		}

		private void OnDisable()
		{
			SyncDeleteModeLoop();
		}

		private bool IsDeleteModeLocked()
		{
			if (!string.IsNullOrEmpty(_deleteModeLockConditionId))
			{
				return Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(_deleteModeLockConditionId);
			}
			return false;
		}

		private bool IsDeleteModeUnlocked()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (!string.IsNullOrEmpty(_deleteModeUnlockConditionId) && !instance.StoryManager.HasCompletedConditionId(_deleteModeUnlockConditionId))
			{
				return false;
			}
			string text = ((_deleteModeUnlockKeyword != null) ? _deleteModeUnlockKeyword.Id : null);
			if (!string.IsNullOrEmpty(text) && !instance.KeywordManager.HasCompletedKeyId(text))
			{
				return false;
			}
			return true;
		}

		private bool CanUseDeleteMode(PPChatModel chat)
		{
			if (chat == null || !IsDeleteModeUnlocked() || IsDeleteModeLocked())
			{
				return false;
			}
			for (int i = 0; i <= chat.ReadIndex && i < chat.UnlockedMessages.Count; i++)
			{
				if (chat.UnlockedMessages[i].IsDeletable && _messengerManager.IsMessageDisplayable(chat, i))
				{
					return true;
				}
			}
			return false;
		}

		private bool HasUndeletedMessages(PPChatModel chat)
		{
			if (chat == null)
			{
				return false;
			}
			for (int i = 0; i <= chat.ReadIndex && i < chat.UnlockedMessages.Count; i++)
			{
				PPMsgUnit pPMsgUnit = chat.UnlockedMessages[i];
				if (pPMsgUnit.IsDeletable && !chat.IsMessageDeleted(pPMsgUnit) && _messengerManager.IsMessageDisplayable(chat, i))
				{
					return true;
				}
			}
			return false;
		}

		private void HandleDeleteModeGateChanged()
		{
			if (!(this == null))
			{
				RefreshDeleteModeAvailability();
			}
		}

		private void RefreshDeleteModeAvailability()
		{
			bool isDeleteMode = _isDeleteMode;
			UpdateDeleteModeUI();
			if (!isDeleteMode || _isDeleteMode)
			{
				return;
			}
			foreach (PPMessageBubbleView activeBubble in _activeBubbles)
			{
				if (activeBubble != null)
				{
					activeBubble.SetDeleteMode(isDeleteMode: false);
				}
			}
		}

		public void HandlePrintButtonClicked()
		{
			Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(_sfxRef_Print);
			if (!HasUndeletedMessages(_messengerManager.CurrentChat))
			{
				SetDeleteMode(isDeleteMode: false);
				Singleton<PPMainApplication>.Instance.StartDialogue(_dialogueID_Printout);
			}
			else
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(_dialogueID_KeepDeleting);
			}
		}

		private void CreateProfileSettingView()
		{
			PPProfileSettingsView pPProfileSettingsView = UnityEngine.Object.Instantiate(_profileSettings, transform);
			pPProfileSettingsView.Initialize(_uILayerManager);
			pPProfileSettingsView.Open();
		}

		private void HandlePlayerOptionSelected(PPMsgUnit selectedOption)
		{
			if (_pendingPlayerOptionBubble != null)
			{
				_pendingPlayerOptionBubble.SetState(PPMessageBubbleView.BubbleState.Final, selectedOption).Forget();
				_pendingPlayerOptionBubble = null;
			}
		}

		public void UpdateView(string ownerId)
		{
			_messengerManager.SetCurrentOwner(ownerId);
			_messengerManager.SetCurrentChat(null);
			UpdateChatThumbnails();
			OnActiveChatChanged();
			UpdateProfileDisplay(ownerId);
		}

		public void Hide()
		{
			CancelMessageAnimation();
			_messengerManager.SetCurrentChat(null);
			UnityEngine.Object.Destroy(gameObject);
		}

		public void HandleOptionSelected(PPMsgUnit selectedOption)
		{
			HidePlayerOptions();
			ResetFollowState();
			StartScrollFollow();
			_messengerManager.ApplyPlayerOption(selectedOption);
			_optionSelectionTcs?.TrySetResult(selectedOption);
		}

		public void HandleOnProfileSettingBtnClicked()
		{
			CreateProfileSettingView();
		}

		public async UniTask DeleteAllMessagesAsync()
		{
			CancelMessageAnimation();
			LocalizedString localizedString = new LocalizedString("Messenger", "messenger_deleted_label");
			try
			{
				string.IsNullOrEmpty(await localizedString.GetLocalizedStringAsync());
			}
			catch
			{
			}
			List<PPMessageBubbleView> snapshot = _activeBubbles.ToList();
			for (int i = snapshot.Count - 1; i >= 0; i--)
			{
				if (snapshot[i] != null)
				{
					await snapshot[i].PlayDeleteAnimation();
				}
			}
			ClearMessages();
		}

		private void ClearChatThumbnails()
		{
			foreach (Transform item in _chatThumbnailContainer)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		private void ClearMessages()
		{
			foreach (PPMessageBubbleView activeBubble in _activeBubbles)
			{
				if (!(activeBubble == null))
				{
					activeBubble.OnDeleteRequested -= HandleBubbleDeleteRequested;
					activeBubble.OnDeleted -= HandleBubbleDeleted;
				}
			}
			_activeBubbles.Clear();
			foreach (Transform item in _messageContainer)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			_lastBubble = null;
		}

		private void HandleBubbleDeleteRequested(PPMessageBubbleView bubble)
		{
			_messengerManager.MarkMessageDeleted(_messengerManager.CurrentChat, bubble.MsgUnit);
			Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(_sfxRef_DeleteMessage);
		}

		private void HandleBubbleDeleted(PPMessageBubbleView bubble)
		{
			_activeBubbles.Remove(bubble);
			bubble.OnDeleteRequested -= HandleBubbleDeleteRequested;
			bubble.OnDeleted -= HandleBubbleDeleted;
		}

		private void RegisterBubble(PPMessageBubbleView bubble)
		{
			bubble.OnDeleteRequested += HandleBubbleDeleteRequested;
			bubble.OnDeleted += HandleBubbleDeleted;
			_activeBubbles.Add(bubble);
		}

		private void UpdateChatThumbnails()
		{
			ClearChatThumbnails();
			_thumbnailInstances.Clear();
			List<PPChatModel> unlockedChats = _messengerManager.GetUnlockedChats();
			if (unlockedChats == null)
			{
				return;
			}
			foreach (PPChatModel item in unlockedChats)
			{
				PPChatThumbnailView pPChatThumbnailView = UnityEngine.Object.Instantiate(_chatThumbnailPrefab, _chatThumbnailContainer);
				pPChatThumbnailView.Init(item, this, _messengerManager);
				_thumbnailInstances.Add(pPChatThumbnailView);
			}
		}

		private void OnActiveChatChanged()
		{
			PPChatModel currentChat = _messengerManager.CurrentChat;
			CancelMessageAnimation();
			CancelUpdateChat();
			_isDeleteMode = false;
			UpdateDeleteModeUI();
			_updateChatCts = new CancellationTokenSource();
			UpdateChatWindow(currentChat, _updateChatCts.Token).Forget();
			foreach (PPChatThumbnailView thumbnailInstance in _thumbnailInstances)
			{
				thumbnailInstance.SetIsActive(thumbnailInstance.GetData() == currentChat);
			}
			if (currentChat != null && currentChat.HasUnreadMsg && _messengerManager.GetCurrentOwnerId() == "Protagonist")
			{
				_cts = new CancellationTokenSource();
				RunMessageAnimationAsync(_cts.Token).Forget();
			}
		}

		private void UpdateProfileDisplay(string ownerID)
		{
			_profileSettingBtn.interactable = ownerID == "Protagonist";
			_profileThumbnail.UpdateView(ownerID);
		}

		private async UniTask UpdateChatWindow(PPChatModel chatGroup, CancellationToken token)
		{
			ClearMessages();
			ResetFollowState();
			if (chatGroup == null)
			{
				return;
			}
			List<PPMsgUnit> list = null;
			for (int i = 0; i <= chatGroup.ReadIndex && i < chatGroup.UnlockedMessages.Count; i++)
			{
				if (token.IsCancellationRequested)
				{
					return;
				}
				PPMsgUnit pPMsgUnit = chatGroup.UnlockedMessages[i];
				if (_messengerManager.IsMessageDisplayable(chatGroup, i) && !chatGroup.IsMessageDeleted(pPMsgUnit))
				{
					Sprite portrait = Singleton<PPMainApplication>.Instance.CharacterSettingManager.GetCharacterData(pPMsgUnit.SpeakerID)?.CharacterPortrait_Messenger;
					if (pPMsgUnit.SpeakerID == "Protagonist")
					{
						portrait = _messengerManager.UserProfileModel.GetPortraitSprite();
					}
					PPMessageBubbleView pPMessageBubbleView = UnityEngine.Object.Instantiate(GetBubblePrefab(pPMsgUnit.SpeakerID), _messageContainer);
					pPMessageBubbleView.Initialize(pPMsgUnit.SpeakerID, portrait);
					RegisterBubble(pPMessageBubbleView);
					if (_lastBubble != null && _lastBubble.SpeakerID == pPMessageBubbleView.SpeakerID)
					{
						_lastBubble.SetConsecutive(isConsecutive: true);
					}
					pPMessageBubbleView.SetState(PPMessageBubbleView.BubbleState.Final, pPMsgUnit).Forget();
					_lastBubble = pPMessageBubbleView;
					if (pPMsgUnit.Type == PPMsgUnit.MessageType.Image)
					{
						(list ?? (list = new List<PPMsgUnit>())).Add(pPMsgUnit);
					}
				}
			}
			_messengerManager.UnlockGalleriesForShownMessages(list);
			await ScrollToBottom(instant: true);
		}

		void IPPChatThumbnailView.OnChatThumbnailSelected(PPChatModel selectedChat)
		{
			if (selectedChat != _messengerManager.CurrentChat && HasUncollectedKeywords())
			{
				ShowUncollectedKeywordHint();
			}
			else
			{
				_messengerManager.SetCurrentChat(selectedChat);
			}
		}

		private void OnNewMessageReceived(PPMsgUnit newMessage)
		{
			PPChatModel currentChat = _messengerManager.GetCurrentChat();
			if (currentChat != null && currentChat.UnlockedMessages.Contains(newMessage) && currentChat.HasUnreadMsg && (_cts == null || _cts.IsCancellationRequested))
			{
				_cts = new CancellationTokenSource();
				RunMessageAnimationAsync(_cts.Token).Forget();
			}
		}

		private async UniTask RunMessageAnimationAsync(CancellationToken cancellationToken)
		{
			PPChatModel currentChat = _messengerManager.GetCurrentChat();
			if (currentChat == null)
			{
				return;
			}
			while (currentChat.HasUnreadMsg && !cancellationToken.IsCancellationRequested)
			{
				PPMsgUnit nextMsg = currentChat.UnlockedMessages[currentChat.ReadIndex + 1];
				if (nextMsg.Type == PPMsgUnit.MessageType.OptionResponse && !_messengerManager.IsMessageDisplayable(currentChat, currentChat.ReadIndex + 1))
				{
					currentChat.ReadIndex++;
					continue;
				}
				if (nextMsg.Type == PPMsgUnit.MessageType.AddCondition)
				{
					string key = nextMsg.Content.TableEntryReference.Key;
					Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId(key);
					currentChat.ReadIndex++;
					continue;
				}
				Sprite portrait = Singleton<PPMainApplication>.Instance.CharacterSettingManager.GetCharacterData(nextMsg.SpeakerID)?.CharacterPortrait_Messenger;
				if (nextMsg.SpeakerID == "Protagonist")
				{
					portrait = _messengerManager.UserProfileModel.GetPortraitSprite();
				}
				PPMessageBubbleView bubblePrefab = GetBubblePrefab(nextMsg.SpeakerID);
				PPMessageBubbleView bubbleInstance = UnityEngine.Object.Instantiate(bubblePrefab, _messageContainer);
				bubbleInstance.Initialize(nextMsg.SpeakerID, portrait);
				RegisterBubble(bubbleInstance);
				if (_lastBubble != null && _lastBubble.SpeakerID == bubbleInstance.SpeakerID)
				{
					_lastBubble.SetConsecutive(isConsecutive: true);
				}
				_lastBubble = bubbleInstance;
				await ScrollToBottom(instant: false, countAsNewMessage: true);
				if (nextMsg.SpeakerID == "System")
				{
					await bubbleInstance.SetState(PPMessageBubbleView.BubbleState.Final, nextMsg);
				}
				else if (nextMsg.Type == PPMsgUnit.MessageType.PlayerOption && _messengerManager.GetCurrentOwnerId() == "Protagonist")
				{
					_pendingPlayerOptionBubble = bubbleInstance;
					_pendingPlayerOptionBubble.SetState(PPMessageBubbleView.BubbleState.Typing, null, _typingIndicatorStrings).Forget();
					if (!_isFollowingBottom)
					{
						await UniTask.WaitUntil(() => _isFollowingBottom, PlayerLoopTiming.Update, cancellationToken).SuppressCancellationThrow();
						if (cancellationToken.IsCancellationRequested)
						{
							break;
						}
					}
					List<PPMsgUnit> currentOptionGroup = currentChat.GetCurrentOptionGroup(currentChat.ReadIndex + 1);
					ShowPlayerOptions(currentOptionGroup);
					await WaitForPlayerOptionSelection(currentOptionGroup);
				}
				else
				{
					bubbleInstance.SetState(PPMessageBubbleView.BubbleState.Typing, null, _typingIndicatorStrings).Forget();
					await UniTask.Delay(TimeSpan.FromSeconds((nextMsg.TypingTime > 0f) ? nextMsg.TypingTime : _defaultTypingDuration), ignoreTimeScale: true, PlayerLoopTiming.Update, cancellationToken).SuppressCancellationThrow();
					if (cancellationToken.IsCancellationRequested)
					{
						break;
					}
					bool playSfx = _messengerManager.GetCurrentOwnerId() == "Protagonist";
					await bubbleInstance.SetState(PPMessageBubbleView.BubbleState.Final, nextMsg, null, playSfx);
				}
				currentChat.ReadIndex++;
				if (nextMsg.Type == PPMsgUnit.MessageType.Image)
				{
					_messengerManager.UnlockGalleriesForShownMessages(new PPMsgUnit[1] { nextMsg });
				}
				if (_isDeleteMode)
				{
					bubbleInstance.SetDeleteMode(isDeleteMode: true);
				}
				RefreshDeleteModeAvailability();
				await ScrollToBottom();
				if (!cancellationToken.IsCancellationRequested)
				{
					continue;
				}
				break;
			}
		}

		private void CancelMessageAnimation()
		{
			if (_cts != null)
			{
				_cts.Cancel();
				_cts.Dispose();
				_cts = null;
			}
			_optionSelectionTcs?.TrySetCanceled();
			_optionSelectionTcs = null;
			_pendingPlayerOptionBubble = null;
			HidePlayerOptions();
		}

		private void CancelUpdateChat()
		{
			if (_updateChatCts != null)
			{
				_updateChatCts.Cancel();
				_updateChatCts.Dispose();
				_updateChatCts = null;
			}
		}

		private PPMessageBubbleView GetBubblePrefab(string speakerId)
		{
			if (speakerId == "System")
			{
				return _systemMessageBubblePrefab;
			}
			if (speakerId == _messengerManager.GetCurrentOwnerId())
			{
				return _selfMessageBubblePrefab;
			}
			return _otherMessageBubblePrefab;
		}

		private async UniTask ScrollToBottom(bool instant = false, bool countAsNewMessage = false)
		{
			if (this == null || _messageScrollRect == null)
			{
				return;
			}
			CancellationToken token = this.GetCancellationTokenOnDestroy();
			try
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(_messageContainer);
				if (!instant && !_isFollowingBottom)
				{
					if (countAsNewMessage)
					{
						if (_newMessageCount == 0)
						{
							_firstUnseenBubble = _lastBubble;
						}
						_newMessageCount++;
						UpdateNewMessageIndicator();
					}
					await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
				}
				else if (instant)
				{
					CancelScrollFollow();
					await UniTask.Delay(TimeSpan.FromMilliseconds(50.0), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
					await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
					SnapToBottom();
					ResetFollowState();
				}
				else
				{
					StartScrollFollow();
					await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
				}
			}
			catch (OperationCanceledException)
			{
			}
		}

		private void StartScrollFollow()
		{
			StartScrollTo(GetBottomAnchoredY);
		}

		private void StartScrollTo(Func<float> getTarget)
		{
			if (this == null || _messageScrollRect == null || _messageScrollRect.content == null)
			{
				return;
			}
			CancelScrollFollow();
			if (_scrollSmoothTime <= 0f)
			{
				RectTransform content = _messageScrollRect.content;
				content.anchoredPosition = new Vector2(content.anchoredPosition.x, getTarget());
				_lastContentY = content.anchoredPosition.y;
				_messageScrollRect.velocity = Vector2.zero;
				_scrollFollowVelocity = 0f;
				if (IsAtBottom())
				{
					ResetFollowState();
				}
			}
			else
			{
				_scrollFollowCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
				ScrollTowardAsync(getTarget, _scrollFollowCts.Token).Forget();
			}
		}

		private async UniTask ScrollTowardAsync(Func<float> getTarget, CancellationToken token)
		{
			RectTransform content = _messageScrollRect.content;
			if (content == null)
			{
				return;
			}
			int settledFrames = 0;
			float lastTarget = float.NaN;
			try
			{
				while (!token.IsCancellationRequested)
				{
					await UniTask.Yield(PlayerLoopTiming.Update, token);
					if (this == null || _messageScrollRect == null || content == null)
					{
						break;
					}
					float num = getTarget();
					float num2 = Mathf.SmoothDamp(content.anchoredPosition.y, num, ref _scrollFollowVelocity, _scrollSmoothTime, _scrollMaxSpeed, Time.unscaledDeltaTime);
					bool flag = !float.IsNaN(lastTarget) && Mathf.Abs(num - lastTarget) < 0.01f;
					lastTarget = num;
					if (Mathf.Abs(num - num2) < 0.5f)
					{
						num2 = num;
						_scrollFollowVelocity = 0f;
						settledFrames = (flag ? (settledFrames + 1) : 0);
					}
					else
					{
						settledFrames = 0;
					}
					content.anchoredPosition = new Vector2(content.anchoredPosition.x, num2);
					_lastContentY = num2;
					_messageScrollRect.velocity = Vector2.zero;
					if (settledFrames >= 2)
					{
						if (IsAtBottom())
						{
							ResetFollowState();
						}
						break;
					}
				}
			}
			catch (OperationCanceledException)
			{
			}
		}

		private void HandleNewMessageIndicatorClicked()
		{
			PPMessageBubbleView firstUnseenBubble = _firstUnseenBubble;
			_newMessageCount = 0;
			_firstUnseenBubble = null;
			UpdateNewMessageIndicator();
			if (firstUnseenBubble == null)
			{
				ResetFollowState();
				StartScrollFollow();
				return;
			}
			RectTransform targetRect = (RectTransform)firstUnseenBubble.transform;
			StartScrollTo(() => (!(targetRect != null)) ? GetBottomAnchoredY() : GetAnchoredYToShowAtTop(targetRect));
		}

		private float GetAnchoredYToShowAtTop(RectTransform rect)
		{
			RectTransform content = _messageScrollRect.content;
			rect.GetWorldCorners(_cornerBuffer);
			float y = content.InverseTransformPoint(_cornerBuffer[1]).y;
			return Mathf.Clamp(content.rect.yMax - y - 4f, 0f, GetBottomAnchoredY());
		}

		private void SnapToBottom()
		{
			if (!(_messageScrollRect == null) && !(_messageScrollRect.content == null))
			{
				RectTransform content = _messageScrollRect.content;
				content.anchoredPosition = new Vector2(content.anchoredPosition.x, GetBottomAnchoredY());
				_lastContentY = content.anchoredPosition.y;
				_messageScrollRect.velocity = Vector2.zero;
				_scrollFollowVelocity = 0f;
			}
		}

		private void HandleMessageScrolled(Vector2 _)
		{
			if (_messageScrollRect == null || _messageScrollRect.content == null)
			{
				return;
			}
			float y = _messageScrollRect.content.anchoredPosition.y;
			if (!float.IsNaN(_lastContentY) && Mathf.Abs(y - _lastContentY) < 0.5f)
			{
				return;
			}
			_lastContentY = y;
			CancelScrollFollow();
			bool flag = IsAtBottom();
			if (flag != _isFollowingBottom)
			{
				_isFollowingBottom = flag;
				if (flag)
				{
					_newMessageCount = 0;
					_firstUnseenBubble = null;
				}
				UpdateNewMessageIndicator();
			}
		}

		private bool IsAtBottom()
		{
			RectTransform content = _messageScrollRect.content;
			return GetBottomAnchoredY() - content.anchoredPosition.y <= _bottomThreshold;
		}

		private void ResetFollowState()
		{
			_isFollowingBottom = true;
			_newMessageCount = 0;
			_firstUnseenBubble = null;
			UpdateNewMessageIndicator();
		}

		private void UpdateNewMessageIndicator()
		{
			if (!(_newMessageIndicator == null))
			{
				bool flag = !_isFollowingBottom && _newMessageCount > 0;
				if (_newMessageIndicator.activeSelf != flag)
				{
					_newMessageIndicator.SetActive(flag);
				}
				if (flag && _newMessageIndicatorText != null)
				{
					_newMessageIndicatorText.text = GetNewMessageIndicatorText(_newMessageCount);
				}
			}
		}

		private string GetNewMessageIndicatorText(int count)
		{
			StringTable table = LocalizationSettings.StringDatabase.GetTable(_newMessageIndicatorFormat.TableReference);
			if (table == null || table.GetEntryFromReference(_newMessageIndicatorFormat.TableEntryReference) == null)
			{
				return $"{count} 則新訊息";
			}
			return _newMessageIndicatorFormat.GetLocalizedString(count);
		}

		private float GetBottomAnchoredY()
		{
			RectTransform content = _messageScrollRect.content;
			RectTransform rectTransform = ((_messageScrollRect.viewport != null) ? _messageScrollRect.viewport : ((RectTransform)_messageScrollRect.transform));
			return Mathf.Max(0f, content.rect.height - rectTransform.rect.height);
		}

		private void CancelScrollFollow()
		{
			if (_scrollFollowCts != null)
			{
				_scrollFollowCts.Cancel();
				_scrollFollowCts.Dispose();
				_scrollFollowCts = null;
			}
		}

		public void ShowPlayerOptions(List<PPMsgUnit> options)
		{
			ShowPlayerOptionsAsync(options).Forget();
		}

		private async UniTask ShowPlayerOptionsAsync(List<PPMsgUnit> options)
		{
			HidePlayerOptions(animate: false);
			if (_optionBubblePrefab == null || _optionContainer == null)
			{
				return;
			}
			foreach (PPMsgUnit option in options)
			{
				PPOptionBubbleView pPOptionBubbleView = UnityEngine.Object.Instantiate(_optionBubblePrefab, _optionContainer);
				pPOptionBubbleView.Init(option, HandleOptionSelected);
				_currentOptionBubbles.Add(pPOptionBubbleView);
			}
			await UniTask.Delay(TimeSpan.FromSeconds(0.16670000553131104));
			float num = 8f;
			float num2 = 4f;
			float num3 = 14f + num;
			for (int i = 0; i < _currentOptionBubbles.Count; i++)
			{
				num3 += _currentOptionBubbles[i].GetPreferredHeight();
				if (i < _currentOptionBubbles.Count - 1)
				{
					num3 += num2;
				}
			}
			await AnimateOptionWindow(num3);
			List<UniTask> list = new List<UniTask>();
			foreach (PPOptionBubbleView currentOptionBubble in _currentOptionBubbles)
			{
				list.Add(currentOptionBubble.FadeIn(0.2f));
			}
			await UniTask.WhenAll(list);
		}

		public void HidePlayerOptions(bool animate = true)
		{
			if (animate)
			{
				HidePlayerOptionsAsync().Forget();
				return;
			}
			ClearOptionBubbles();
			AnimateOptionWindow(16f).Forget();
		}

		private async UniTask HidePlayerOptionsAsync()
		{
			ClearOptionBubbles();
			await AnimateOptionWindow(16f);
		}

		private void ClearOptionBubbles()
		{
			foreach (PPOptionBubbleView currentOptionBubble in _currentOptionBubbles)
			{
				if (currentOptionBubble != null)
				{
					UnityEngine.Object.Destroy(currentOptionBubble.gameObject);
				}
			}
			_currentOptionBubbles.Clear();
		}

		private async UniTask AnimateOptionWindow(float targetOptHeight)
		{
			if (this == null || _optionWindowRect == null || Mathf.Approximately(_optionWindowRect.sizeDelta.y, targetOptHeight))
			{
				return;
			}
			CancellationToken cancellationTokenOnDestroy = this.GetCancellationTokenOnDestroy();
			try
			{
				_optionWindowRect.DOKill();
				await _optionWindowRect.DOSizeDelta(new Vector2(_optionWindowRect.sizeDelta.x, targetOptHeight), 0.25f).SetEase(Ease.OutQuad).ToUniTask(TweenCancelBehaviour.Kill, cancellationTokenOnDestroy);
			}
			catch (OperationCanceledException)
			{
			}
		}

		private UniTask<PPMsgUnit> WaitForPlayerOptionSelection(List<PPMsgUnit> options)
		{
			_optionSelectionTcs = new UniTaskCompletionSource<PPMsgUnit>();
			return _optionSelectionTcs.Task;
		}

		public void DeleteAll()
		{
			DeleteAllMessagesAsync().Forget();
		}
	}
}
