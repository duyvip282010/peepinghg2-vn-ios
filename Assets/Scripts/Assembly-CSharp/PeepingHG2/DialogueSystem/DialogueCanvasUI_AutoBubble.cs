using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.DOTween;
using LuXuan.DialogueSystem;
using LuXuan.DialogueSystem.Unity;
using LuXuan.Localization;
using LuXuan.UI;
using R3;
using UnityEngine;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueCanvasUI_AutoBubble : CanvasOpenClose
	{
		[Header("Dialogue")]
		[SerializeField]
		private DialogueUiType _uiType = new DialogueUiType("Default");

		[SerializeField]
		private RectTransform _rootRect;

		[SerializeField]
		private DialogueSubtitleUI_Mono _subtitleUI;

		[Tooltip("\ufffd\ufffd\ufffd")]
		[SerializeField]
		private DialogueBubbleArrowUI _bubbleArrowUI;

		[SerializeField]
		private float _defaultDuration = 4f;

		[Tooltip("\ufffd\ufffd\ufffd")]
		[SerializeField]
		private TweenAnimation _rootTweenEffect;

		private RectTransform _rootParentRect;

		private IDialogueUIReference_AutoBubble _currentUIReference;

		private IDisposable _updateRootTransformDisposable;

		private CancellationTokenSource _showSubtitleCts;

		public DialogueUiType UIType => _uiType;

		private RectTransform RootParentRect
		{
			get
			{
				if (_rootParentRect == null)
				{
					_rootParentRect = _rootRect.parent as RectTransform;
				}
				return _rootParentRect;
			}
		}

		public override GameObject FirstFocusWhenInteractable => null;

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_subtitleUI.Dispose();
			CancelShowDialogueLine();
		}

		public void Activate(bool active)
		{
			if (active)
			{
				Open(instant: true, checkIfClosed: false, notify: false, playAudio: false);
			}
			else
			{
				Close(instant: true, checkIfOpened: false, notify: false, playAudio: false);
			}
		}

		public void Show(bool checkIfHid, bool instant)
		{
			Open(instant, checkIfHid, notify: true, playAudio: true);
		}

		public void Hide(bool checkIfShowed, bool instant, Action onFinish)
		{
			if (onFinish != null)
			{
				CloseAsync(instant, checkIfShowed, notify: true, playAudio: true).ContinueWith(onFinish);
			}
			else
			{
				Close(instant, checkIfShowed, notify: true, playAudio: true);
			}
		}

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			_updateRootTransformDisposable = Observable.EveryUpdate(UnityFrameProvider.PostLateUpdate).Subscribe((Unit _) =>
			{
				UpdateRootTransform();
			}).AddTo(this);
			if (_rootTweenEffect != null)
			{
				_rootTweenEffect.Play();
			}
		}

		protected override void OnAfterClosed()
		{
			base.OnAfterClosed();
			_currentUIReference = null;
			_subtitleUI.ResetSubtitle();
			DisposeUpdateRootTransform();
			if (_rootTweenEffect != null)
			{
				_rootTweenEffect.Stop();
			}
		}

		private void UpdateRootTransform()
		{
			if (_currentUIReference != null)
			{
				_rootRect.localPosition = RootParentRect.TransformWorldToScreenToLocalUIPoint(UnityEngine.Camera.main, RenderMode.ScreenSpaceOverlay, _currentUIReference.BubblePoint);
			}
		}

		private void DisposeUpdateRootTransform()
		{
			if (_updateRootTransformDisposable != null)
			{
				_updateRootTransformDisposable.Dispose();
				_updateRootTransformDisposable = null;
			}
		}

		public void ShowDialogueLine(IDialogueUIReference_AutoBubble uiReference, DialogueActor actor, ILocalizationService localizationService, DialogueString dialogueLine, Action onFinish)
		{
			ShowDialogueLineInternal(uiReference, actor, localizationService, dialogueLine, onFinish).Forget();
		}

		private async UniTaskVoid ShowDialogueLineInternal(IDialogueUIReference_AutoBubble uiReference, DialogueActor actor, ILocalizationService localizationService, DialogueString dialogueLine, Action onFinish)
		{
			CancelShowDialogueLine();
			_showSubtitleCts = new CancellationTokenSource();
			if (_currentUIReference != null && _currentUIReference != uiReference)
			{
				Close(instant: true, checkIfOpened: false, notify: true, playAudio: false);
				Open(instant: false, checkIfClosed: false, notify: true, playAudio: true);
			}
			_currentUIReference = uiReference;
			_subtitleUI.Show(actor.Name, localizationService, dialogueLine, null);
			if (_bubbleArrowUI != null)
			{
				_bubbleArrowUI.RebuildLayout();
				UpdateRootTransform();
				Vector3 pointTarget = _rootRect.TransformWorldToScreenToLocalUIPoint(UnityEngine.Camera.main, RenderMode.ScreenSpaceOverlay, _currentUIReference.ArrowTargetPoint);
				_bubbleArrowUI.UpdateArrow(pointTarget);
			}
			await UniTask.Delay(TimeSpan.FromSeconds(_defaultDuration), ignoreTimeScale: false, PlayerLoopTiming.Update, _showSubtitleCts.Token);
			_showSubtitleCts.Dispose();
			_showSubtitleCts = null;
			onFinish?.Invoke();
		}

		private void CancelShowDialogueLine()
		{
			if (_showSubtitleCts != null)
			{
				_showSubtitleCts.Cancel();
				_showSubtitleCts.Dispose();
				_showSubtitleCts = null;
			}
		}

		public override void OnCancel()
		{
		}
	}
}
