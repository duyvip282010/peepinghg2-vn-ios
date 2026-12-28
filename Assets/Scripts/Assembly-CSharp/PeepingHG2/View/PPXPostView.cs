using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using LuXuan.Localization;
using LuXuan.UI;
using PeepingHG2.HUD;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPXPostView : MonoBehaviour
	{
		[Header("Content References")]
		[SerializeField]
		private Image _avatar;

		[SerializeField]
		private LocalizeStringEvent _displayName;

		[SerializeField]
		private TextMeshProUGUI _xIdText;

		[SerializeField]
		private LocalizeStringEvent _content;

		[SerializeField]
		private TextMeshProUGUI _dateText;

		[Header("Stats & Interaction")]
		[SerializeField]
		private TextMeshProUGUI _retweetTimes;

		[SerializeField]
		private TextMeshProUGUI _likeTimes;

		[SerializeField]
		private TextMeshProUGUI _replyTimes;

		[SerializeField]
		private LButton _likeBtn;

		[SerializeField]
		private LButton _replyBtn;

		[SerializeField]
		private GameObject _likedIcon;

		[Header("Photo & Interaction")]
		[SerializeField]
		private GameObject _photoContainer;

		[SerializeField]
		private Image _photo;

		[SerializeField]
		private LButton _photo_btn;

		[SerializeField]
		private GameObject _highlightFrame;

		[Header("Structure")]
		[SerializeField]
		private Transform _replyContainer;

		[SerializeField]
		private PPXPostView _replyPostPrefab;

		private PPXPostUnit _data;

		private PPXManager _manager;

		private List<PPXPostView> _activeReplies = new List<PPXPostView>();

		private IPPXPostViewDelegate _delegate;

		private string _photoLinkedKeywordId;

		private KeywordCollectorClickableDelegate _keywordDelegate;

		private const string _collectEffectTextSettingKey = "Generic_Normal";

		private const float _collectEffectFontSize = 30f;

		public void Initialize(PPXPostUnit postData, PPXManager manager, PPXPageView pageView)
		{
			_data = postData;
			_manager = manager;
			_delegate = pageView;
			_keywordDelegate = Singleton<PPCoreApplication>.Instance.MainHUDPresenter;
			if (_highlightFrame != null)
			{
				_highlightFrame.SetActive(value: false);
			}
			if (postData.IsAnonymous)
			{
				if (_displayName != null)
				{
					_displayName.StringReference = _manager.AnonymousDisplayName;
				}
				if (_xIdText != null)
				{
					_xIdText.text = string.Empty;
				}
				_avatar.sprite = _manager.AnonymousAvatar;
			}
			else if (postData.IsNumericPoster)
			{
				if (_displayName != null)
				{
					_displayName.StringReference = _manager.GetNumericUserDisplayName(postData.PosterId);
				}
				if (_xIdText != null)
				{
					_xIdText.text = string.Empty;
				}
				_avatar.sprite = _manager.AnonymousAvatar;
			}
			else
			{
				PPCharacterSettingManager characterSettingManager = Singleton<PPMainApplication>.Instance.CharacterSettingManager;
				PPXCharacterProfileModel profile = _manager.GetProfile(postData.PosterId);
				if (profile != null)
				{
					if (_displayName != null)
					{
						_displayName.StringReference = profile.DisplayName;
					}
					if (_xIdText != null)
					{
						_xIdText.text = "@" + profile.XId;
					}
					_avatar.sprite = characterSettingManager.GetMessengerPortrait(postData.PosterId);
				}
				else if (characterSettingManager.HasDialogueActorSetting(postData.PosterId))
				{
					if (_displayName != null)
					{
						_displayName.StringReference = characterSettingManager.GetCharacterName(postData.PosterId);
					}
					if (_xIdText != null)
					{
						_xIdText.text = string.Empty;
					}
					_avatar.sprite = characterSettingManager.GetMessengerPortrait(postData.PosterId);
				}
				else
				{
					LocalizedString socialMediaEntryName = _manager.GetSocialMediaEntryName(postData.PosterId);
					if (_displayName != null)
					{
						_displayName.StringReference = socialMediaEntryName ?? _manager.AnonymousDisplayName;
					}
					if (_xIdText != null)
					{
						_xIdText.text = string.Empty;
					}
					_avatar.sprite = _manager.AnonymousAvatar;
				}
			}
			if (_content != null)
			{
				_content.StringReference = _data.Content;
			}
			if (_dateText != null)
			{
				string text = ((_data.Year <= 0) ? PPExtension.GetUILocalizedString("Timestamp").GetLocalizedString(_data.Month, _data.Date) : PPExtension.GetUILocalizedString("Timestamp_Year").GetLocalizedString(_data.Year, _data.Month, _data.Date));
				if (!string.IsNullOrEmpty(_data.DateKeywordId))
				{
					text = "<link=" + _data.DateKeywordId + ">" + text + "</link>";
				}
				_dateText.text = text;
			}
			InitializePhoto();
			UpdateStatsDisplay();
			UpdateLikeButtonStateAsync().Forget();
			_replyBtn.interactable = _data.Replies != null && _data.Replies.Count > 0;
			foreach (Transform item in _replyContainer)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			_activeReplies.Clear();
			if (_data.Replies != null && _replyPostPrefab != null)
			{
				foreach (PPXPostUnit reply in _data.Replies)
				{
					PPXPostView pPXPostView = UnityEngine.Object.Instantiate(_replyPostPrefab, _replyContainer);
					pPXPostView.Initialize(reply, _manager, pageView);
					_activeReplies.Add(pPXPostView);
				}
			}
			_replyContainer.gameObject.SetActive(_activeReplies.Count > 0);
		}

		private void InitializePhoto()
		{
			_photoContainer.SetActive(value: false);
			_photo_btn.gameObject.SetActive(value: false);
			if (string.IsNullOrEmpty(_data.PhotoId))
			{
				return;
			}
			Sprite postPhoto = _manager.GetPostPhoto(_data.PhotoId);
			if (!(postPhoto == null))
			{
				_photo.sprite = postPhoto;
				_photoContainer.SetActive(value: true);
				_photo_btn.gameObject.SetActive(value: true);
				_photoLinkedKeywordId = _manager.GetPostPhotoKeywordId(_data.PhotoId);
				_photo_btn.SetOnClickAction(HandlePhotoClick);
				LButton photo_btn = _photo_btn;
				photo_btn.OnPointerEnterAction = (Action)Delegate.Combine(photo_btn.OnPointerEnterAction, (Action)(() =>
				{
					OnPhotoHover(isHovering: true);
				}));
				LButton photo_btn2 = _photo_btn;
				photo_btn2.OnPointerExitAction = (Action)Delegate.Combine(photo_btn2.OnPointerExitAction, (Action)(() =>
				{
					OnPhotoHover(isHovering: false);
				}));
				UpdatePhotoButtonState();
			}
		}

		private void OnPhotoHover(bool isHovering)
		{
			if (!(_highlightFrame == null))
			{
				if (isHovering && _photo_btn != null && _photo_btn.interactable)
				{
					_highlightFrame.SetActive(value: true);
					Singleton<PPCursor>.Instance.SetCursor(PeepingHG2.PPBaseCursorType.KeywordCollectable);
				}
				else
				{
					_highlightFrame.SetActive(value: false);
					Singleton<PPCursor>.Instance.SetCursor(PeepingHG2.PPBaseCursorType.Normal);
				}
			}
		}

		private void HandlePhotoClick()
		{
			if (!string.IsNullOrEmpty(_photoLinkedKeywordId) && !Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(_photoLinkedKeywordId))
			{
				string collectEffectText = KeywordCollectUtil.GetCollectEffectText(_photoLinkedKeywordId, _photoLinkedKeywordId);
				KeywordCollectedEffectDto effectDto = new KeywordCollectedEffectDto
				{
					LocalizedTextProperty = new LocalizedTextProperty(collectEffectText, null),
					TextSettingKey = "Generic_Normal",
					FontSize = 30f,
					StartPositon = _photo.transform.position
				};
				_keywordDelegate.OnKeywordCollectorClickableCollect(_photoLinkedKeywordId, effectDto);
				UpdatePhotoButtonState();
			}
		}

		private void UpdatePhotoButtonState()
		{
			bool flag = !string.IsNullOrEmpty(_photoLinkedKeywordId);
			bool flag2 = flag && Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(_photoLinkedKeywordId);
			_photo_btn.interactable = flag && !flag2;
			if (!_photo_btn.interactable && _highlightFrame != null)
			{
				_highlightFrame.SetActive(value: false);
			}
		}

		private void UpdateStatsDisplay()
		{
			if (_retweetTimes != null)
			{
				_retweetTimes.text = _data.RetweetCount.ToString();
			}
			if (_likeTimes != null)
			{
				int likeCount = _data.LikeCount;
				int num = (_data.IsLikedByPlayer ? 1 : 0);
				_likeTimes.text = (likeCount + num).ToString();
			}
			if (_replyTimes != null)
			{
				_replyTimes.text = (_data.Replies?.Count ?? 0).ToString();
			}
		}

		private async UniTaskVoid UpdateLikeButtonStateAsync()
		{
			await UniTask.Yield(this.GetCancellationTokenOnDestroy());
			UpdateLikeButtonState();
		}

		private void UpdateLikeButtonState()
		{
			_likedIcon.SetActive(_data.IsLikedByPlayer);
		}

		public void HandleOnLikeClick()
		{
			_manager.ToggleLike(_data);
			UpdateStatsDisplay();
			UpdateLikeButtonState();
		}

		public void HandleOnReplyClick()
		{
			bool flag = !_replyContainer.gameObject.activeSelf;
			_replyContainer.gameObject.SetActive(flag);
			if (flag)
			{
				_delegate.OnReplyClick();
			}
		}

		public bool HasUncollectedKeywordsRecursive()
		{
			if (_data != null && CheckTextForUncollectedKeywords(_data.Content.GetLocalizedString()))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(_photoLinkedKeywordId) && !Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(_photoLinkedKeywordId))
			{
				return true;
			}
			if (_data != null && !string.IsNullOrEmpty(_data.DateKeywordId) && !Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(_data.DateKeywordId))
			{
				return true;
			}
			foreach (PPXPostView activeReply in _activeReplies)
			{
				if (activeReply != null && activeReply.HasUncollectedKeywordsRecursive())
				{
					return true;
				}
			}
			return false;
		}

		private bool CheckTextForUncollectedKeywords(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			foreach (Match item in Regex.Matches(text, "<link=(.*?)>"))
			{
				if (item.Groups.Count > 1)
				{
					string value = item.Groups[1].Value;
					if (!Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(value))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
