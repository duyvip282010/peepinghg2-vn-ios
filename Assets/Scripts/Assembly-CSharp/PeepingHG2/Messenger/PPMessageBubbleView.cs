using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Keyword;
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
	[RequireComponent(typeof(LocalizeStringEvent), typeof(CanvasGroup))]
	public class PPMessageBubbleView : MonoBehaviour
	{
		public enum BubbleState
		{
			Typing = 0,
			Final = 1
		}

		[SerializeField]
		private CanvasGroup _mainCanvasGroup;

		[SerializeField]
		private CanvasGroup _contentCanvasGroup;

		[Header("文字訊息")]
		[SerializeField]
		private TextMeshProUGUI _contentText;

		[SerializeField]
		private LocalizeStringEvent _contentLocalizeEvent;

		[SerializeField]
		private KeywordCollector_Clickable _keywordCollector;

		[Header("貼圖控制")]
		[SerializeField]
		private Image _stickerImage;

		[SerializeField]
		private LocalizeSpriteEvent _stickerLocalizeEvent;

		[Header("StyleFormat")]
		[SerializeField]
		private Image _portraitImage;

		[SerializeField]
		private Image _background;

		[SerializeField]
		private GameObject _contentBackground;

		[SerializeField]
		private LayoutElement _layoutElement;

		[SerializeField]
		private RectTransform _rectBubble;

		[Header("Deletion Settings")]
		[SerializeField]
		private LButton _deleteButton;

		[Header("連續訊息設定")]
		[SerializeField]
		private LayoutGroup _layoutGroup;

		[SerializeField]
		private Sprite bgn_Default;

		[SerializeField]
		private Sprite bgn_Consecutive;

		[Header("音效")]
		[Tooltip("（選填）訊息內容顯示出來時播放的 FMOD 音效。\n只在呼叫端明確要求時才會播（歷史訊息回填不播），所以只要填在「對方訊息」的 bubble prefab 上即可。")]
		[SerializeField]
		private EventReference m_SfxRef_OnFinal;

		private float maxwidth;

		private CancellationTokenSource _typingAnimCts;

		private CancellationTokenSource _currentDisplayCts;

		public string SpeakerID { get; private set; }

		public bool IsDeletable { get; private set; }

		public PPMsgUnit MsgUnit { get; private set; }

		public event Action<PPMessageBubbleView> OnDeleteRequested;

		public event Action<PPMessageBubbleView> OnDeleted;

		private void OnValidate()
		{
			if (_keywordCollector == null && _contentText != null)
			{
				_keywordCollector = _contentText.GetComponent<KeywordCollector_Clickable>();
			}
		}

		private void Awake()
		{
			maxwidth = _layoutElement.preferredWidth;
			if (_mainCanvasGroup == null)
			{
				_mainCanvasGroup = GetComponent<CanvasGroup>();
			}
		}

		private void OnDestroy()
		{
			_typingAnimCts?.Cancel();
			_typingAnimCts?.Dispose();
			_typingAnimCts = null;
			_currentDisplayCts?.Cancel();
			_currentDisplayCts?.Dispose();
			_currentDisplayCts = null;
		}

		public void Initialize(string speakerId, Sprite portrait)
		{
			if (!(this == null) && !(gameObject == null))
			{
				_mainCanvasGroup.alpha = 0f;
				_layoutElement.enabled = false;
				SpeakerID = speakerId;
				SetPortrait(portrait);
				SetConsecutive(isConsecutive: false);
				if (_deleteButton != null)
				{
					_deleteButton.gameObject.SetActive(value: false);
				}
			}
		}

		public async UniTask SetState(BubbleState state, PPMsgUnit msgUnit = null, List<LocalizedString> typingTexts = null, bool playSfx = false)
		{
			if (this == null || gameObject == null)
			{
				return;
			}
			_typingAnimCts?.Cancel();
			_typingAnimCts?.Dispose();
			_typingAnimCts = null;
			_currentDisplayCts?.Cancel();
			_currentDisplayCts?.Dispose();
			_currentDisplayCts = null;
			switch (state)
			{
			case BubbleState.Typing:
				_typingAnimCts = new CancellationTokenSource();
				StartTypingAnimation(typingTexts, _typingAnimCts.Token).Forget();
				_mainCanvasGroup.DOFade(1f, 0.2f);
				_contentCanvasGroup.alpha = 1f;
				_contentBackground.SetActive(value: true);
				_contentText.gameObject.SetActive(value: true);
				_layoutElement.enabled = true;
				_layoutElement.preferredWidth = 24f;
				LayoutRebuilder.ForceRebuildLayoutImmediate(_rectBubble);
				break;
			case BubbleState.Final:
				if (msgUnit == null)
				{
					PPLog.Error("PPMsgUnit cannot be null for Final state.");
					break;
				}
				MsgUnit = msgUnit;
				IsDeletable = msgUnit.IsDeletable;
				_mainCanvasGroup.alpha = 1f;
				_currentDisplayCts = new CancellationTokenSource();
				await DisplayFinalContent(msgUnit, _currentDisplayCts.Token, playSfx);
				break;
			}
		}

		public void SetDeleteMode(bool isDeleteMode)
		{
			if (_deleteButton != null)
			{
				_deleteButton.gameObject.SetActive(isDeleteMode && IsDeletable);
			}
		}

		public void HandleDeleteButtonClicked()
		{
			if (_deleteButton != null)
			{
				_deleteButton.gameObject.SetActive(value: false);
			}
			OnDeleteRequested?.Invoke(this);
			PlayDeleteAnimation().Forget();
		}

		public async UniTask PlayDeleteAnimation()
		{
			if (this == null || gameObject == null)
			{
				return;
			}
			CancellationToken cancellationTokenOnDestroy = this.GetCancellationTokenOnDestroy();
			try
			{
				await PlayDeleteAnimationCore(cancellationTokenOnDestroy);
			}
			catch (OperationCanceledException)
			{
			}
		}

		private async UniTask PlayDeleteAnimationCore(CancellationToken destroyToken)
		{
			_typingAnimCts?.Cancel();
			_typingAnimCts?.Dispose();
			_typingAnimCts = null;
			_currentDisplayCts?.Cancel();
			_currentDisplayCts?.Dispose();
			_currentDisplayCts = null;
			if (_contentLocalizeEvent != null)
			{
				_contentLocalizeEvent.enabled = false;
			}
			if (_stickerLocalizeEvent != null)
			{
				_stickerLocalizeEvent.enabled = false;
			}
			if (_contentText.gameObject.activeSelf && !string.IsNullOrEmpty(_contentText.text))
			{
				string currentText = _contentText.text;
				while (currentText.Length > 0)
				{
					currentText = currentText.Substring(0, currentText.Length - 1);
					_contentText.text = currentText;
					await UniTask.Delay(TimeSpan.FromSeconds(0.029999999329447746), ignoreTimeScale: true, PlayerLoopTiming.Update, destroyToken);
				}
			}
			else if (_stickerImage != null)
			{
				_stickerImage.gameObject.SetActive(value: false);
			}
			string messengerLocalizedText = PPExtension.GetMessengerLocalizedText("messenger_deleted");
			_contentText.text = messengerLocalizedText;
			_contentText.gameObject.SetActive(value: true);
			_contentBackground.SetActive(value: true);
			_layoutElement.enabled = false;
			LayoutRebuilder.ForceRebuildLayoutImmediate(_rectBubble);
			await UniTask.Delay(TimeSpan.FromSeconds(0.5), ignoreTimeScale: true, PlayerLoopTiming.Update, destroyToken);
			if (_mainCanvasGroup != null)
			{
				await _mainCanvasGroup.DOFade(0f, 0.2f).ToUniTask(TweenCancelBehaviour.Kill, destroyToken);
			}
			if (!(this == null))
			{
				gameObject.SetActive(value: false);
				OnDeleted?.Invoke(this);
			}
		}

		private async UniTask StartTypingAnimation(List<LocalizedString> typingTexts, CancellationToken token)
		{
			if (!(this == null) && !(gameObject == null))
			{
				_contentCanvasGroup.alpha = 1f;
				_contentBackground.SetActive(value: true);
				_contentText.gameObject.SetActive(value: true);
				_layoutElement.enabled = true;
				_layoutElement.preferredWidth = 32f;
				LayoutRebuilder.ForceRebuildLayoutImmediate(_rectBubble);
				LocalizedString localizedString = typingTexts.FirstOrDefault() ?? new LocalizedString("Messenger", "messenger_typing_1");
				localizedString.Arguments = new object[1] { Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.ArgumentDic };
				_contentLocalizeEvent.StringReference = localizedString;
				await localizedString.GetLocalizedStringAsync();
				await UniTask.WaitForEndOfFrame(token);
				AnimateTyping(typingTexts, token).Forget();
			}
		}

		private async UniTask DisplayFinalContent(PPMsgUnit msgUnit, CancellationToken token, bool playSfx = false)
		{
			if (this == null || gameObject == null)
			{
				return;
			}
			_contentCanvasGroup.alpha = 0f;
			if (msgUnit.Type == PPMsgUnit.MessageType.Image)
			{
				_contentBackground.SetActive(value: false);
				_contentText.gameObject.SetActive(value: false);
				if (_stickerLocalizeEvent != null && _stickerImage != null)
				{
					_stickerImage.gameObject.SetActive(value: true);
					_background.enabled = false;
					_stickerImage.color = new Color(1f, 1f, 1f, 0f);
					UnityAction<Sprite> onLoaded = null;
					onLoaded = (Sprite sprite) =>
					{
						_stickerImage.color = Color.white;
						_stickerLocalizeEvent.OnUpdateAsset.RemoveListener(onLoaded);
					};
					_stickerLocalizeEvent.OnUpdateAsset.AddListener(onLoaded);
					_stickerLocalizeEvent.AssetReference.TableReference = "MessengerStickers";
					_stickerLocalizeEvent.AssetReference.TableEntryReference = msgUnit.Content.TableEntryReference;
				}
			}
			else
			{
				_contentBackground.SetActive(value: true);
				_contentText.gameObject.SetActive(value: true);
				msgUnit.Content.Arguments = new object[1] { Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.ArgumentDic };
				_contentLocalizeEvent.StringReference = msgUnit.Content;
				await msgUnit.Content.GetLocalizedStringAsync();
				LayoutRebuilder.ForceRebuildLayoutImmediate(_rectBubble);
				if (_contentText.preferredWidth > maxwidth)
				{
					_layoutElement.preferredWidth = maxwidth;
					_layoutElement.enabled = true;
				}
				else
				{
					_layoutElement.enabled = false;
				}
				await UniTask.WaitForEndOfFrame(token);
			}
			if (playSfx)
			{
				PlayFinalSfx();
			}
			await _contentCanvasGroup.DOFade(1f, 0.2f).ToUniTask(TweenCancelBehaviour.Kill, token);
		}

		private void PlayFinalSfx()
		{
			if (!m_SfxRef_OnFinal.IsNull)
			{
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				if (!(instance == null) && instance.AudioManager != null)
				{
					instance.AudioManager.PlayOneShot(m_SfxRef_OnFinal);
				}
			}
		}

		private async UniTask AnimateTyping(List<LocalizedString> texts, CancellationToken token)
		{
			if (texts == null || texts.Count == 0)
			{
				LocalizedString localizedString = new LocalizedString("Messenger", "messenger_typing_1");
				localizedString.Arguments = new object[1] { Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.ArgumentDic };
				_contentLocalizeEvent.StringReference = localizedString;
				return;
			}
			int textIndex = 0;
			while (!token.IsCancellationRequested && !(this == null) && !token.IsCancellationRequested)
			{
				texts[textIndex].Arguments = new object[1] { Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.ArgumentDic };
				_contentLocalizeEvent.StringReference = texts[textIndex];
				textIndex = (textIndex + 1) % texts.Count;
				await UniTask.Delay(TimeSpan.FromMilliseconds(300.0), ignoreTimeScale: true, PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			}
		}

		public void SetConsecutive(bool isConsecutive)
		{
			if (isConsecutive)
			{
				if (_portraitImage != null)
				{
					_portraitImage.color = Color.clear;
				}
				if (_layoutGroup != null)
				{
					_layoutGroup.padding = new RectOffset(0, 0, 0, 2);
				}
				if (_background != null)
				{
					_background.sprite = bgn_Consecutive;
				}
			}
			else
			{
				if (_portraitImage != null)
				{
					_portraitImage.color = Color.white;
				}
				if (_layoutGroup != null)
				{
					_layoutGroup.padding = new RectOffset(0, 0, 0, 20);
				}
				if (_background != null)
				{
					_background.sprite = bgn_Default;
				}
			}
		}

		public void CollectAllKeywords()
		{
			if (_keywordCollector != null)
			{
				_keywordCollector.CollectAllKeywords();
			}
		}

		public bool HasUncollectedKeywords()
		{
			if (_keywordCollector == null)
			{
				return false;
			}
			if (_contentText == null || !_contentText.gameObject.activeSelf)
			{
				return false;
			}
			return _keywordCollector.HasUncollectedKeywords();
		}

		private void SetPortrait(Sprite portrait)
		{
			if (!(_portraitImage == null))
			{
				if (portrait != null)
				{
					_portraitImage.sprite = portrait;
					_portraitImage.gameObject.SetActive(value: true);
				}
				else
				{
					_portraitImage.gameObject.SetActive(value: false);
				}
			}
		}
	}
}
