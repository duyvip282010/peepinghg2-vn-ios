using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public static class PPPasswordFeedbackEffect
	{
		public static DG.Tweening.Sequence PlayShakeFade(TextMeshProUGUI target, float shakeDuration, float shakeStrength, int shakeVibrato, float fadeDuration, Action onComplete = null)
		{
			if (target == null)
			{
				return null;
			}
			target.alpha = 1f;
			target.transform.localPosition = Vector3.zero;
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			sequence.Append(target.transform.DOShakePosition(shakeDuration, new Vector3(shakeStrength, 0f, 0f), shakeVibrato));
			sequence.Append(target.DOFade(0f, fadeDuration));
			sequence.OnComplete(() =>
			{
				if (target != null)
				{
					target.transform.localPosition = Vector3.zero;
				}
				onComplete?.Invoke();
			});
			return sequence;
		}

		public static void Stop(DG.Tweening.Sequence sequence, TextMeshProUGUI target, float restoreAlpha = 1f)
		{
			if (sequence != null && sequence.IsActive())
			{
				sequence.Kill();
			}
			if (!(target == null))
			{
				target.transform.localPosition = Vector3.zero;
				target.alpha = restoreAlpha;
			}
		}
	}
}
