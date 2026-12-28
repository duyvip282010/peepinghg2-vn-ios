using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PeepingHG2.View
{
	public class PPWebpageOpenFade : MonoBehaviour
	{
		[Tooltip("要淡入的 CanvasGroup；留空＝同物件上的 CanvasGroup（網頁根物件）")]
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[Tooltip("淡入秒數")]
		[SerializeField]
		private float _fadeDuration = 0.15f;

		private const int _settleFrames = 2;

		private const float _maxWaitSeconds = 1f;

		private void Awake()
		{
			if (_canvasGroup == null)
			{
				_canvasGroup = GetComponent<CanvasGroup>();
			}
			if (!(_canvasGroup == null))
			{
				_canvasGroup.alpha = 0f;
				FadeInWhenReady().Forget();
			}
		}

		private async UniTaskVoid FadeInWhenReady()
		{
			CancellationToken token = this.GetCancellationTokenOnDestroy();
			await UniTask.Yield(PlayerLoopTiming.Update, token);
			await WaitForLocalizedStrings(token);
			await UniTask.DelayFrame(2, PlayerLoopTiming.Update, token);
			_canvasGroup.DOFade(1f, _fadeDuration).SetUpdate(isIndependentUpdate: true).SetLink(gameObject);
		}

		private async UniTask WaitForLocalizedStrings(CancellationToken token)
		{
			LocalizeStringEvent[] stringEvents = GetComponentsInChildren<LocalizeStringEvent>(includeInactive: false);
			float deadline = Time.unscaledTime + 1f;
			while (Time.unscaledTime < deadline)
			{
				bool flag = true;
				LocalizeStringEvent[] array = stringEvents;
				foreach (LocalizeStringEvent localizeStringEvent in array)
				{
					if (localizeStringEvent == null || !localizeStringEvent.isActiveAndEnabled)
					{
						continue;
					}
					LocalizedString stringReference = localizeStringEvent.StringReference;
					if (stringReference != null && !stringReference.IsEmpty)
					{
						AsyncOperationHandle<LocalizedDatabase<UnityEngine.Localization.Tables.StringTable, UnityEngine.Localization.Tables.StringTableEntry>.TableEntryResult> currentLoadingOperationHandle = stringReference.CurrentLoadingOperationHandle;
						if (currentLoadingOperationHandle.IsValid() && !currentLoadingOperationHandle.IsDone)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					break;
				}
				await UniTask.Yield(PlayerLoopTiming.Update, token);
			}
		}
	}
}
