using DG.Tweening;
using LuXuan.Localization;
using LuXuan.ObjectPool.Unity;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.Keyword
{
	[RequireComponent(typeof(LocalizedText_TextMeshProUGUI))]
	public class KeywordCollectEffect : SimplePooledGameObjectMono
	{
		private LocalizedText_TextMeshProUGUI _localizedText;

		private LocalizedText_TextMeshProUGUI LocalizedText
		{
			get
			{
				if (_localizedText == null)
				{
					_localizedText = GetComponent<LocalizedText_TextMeshProUGUI>();
				}
				return _localizedText;
			}
		}

		public void TakeOffToTarget(LocalizedTextProperty localizedTextProperty, float fontSize, Vector3 targetPos, Vector3 targetScale, float duration, AnimationCurve posEase, AnimationCurve scaleEase)
		{
			LocalizedText.SetTextProperties(localizedTextProperty);
			LocalizedText.fontSize = fontSize;
			transform.localScale = Vector3.one;
			transform.DOMove(targetPos, duration).SetEase(posEase).OnComplete(OnKeywordCollected);
			transform.DOScale(targetScale, duration).SetEase(scaleEase);
		}

		private void OnKeywordCollected()
		{
			RecycleItselfBackToPool();
		}
	}
}
