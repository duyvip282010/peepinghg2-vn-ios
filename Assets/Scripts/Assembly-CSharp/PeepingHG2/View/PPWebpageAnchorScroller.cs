using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPWebpageAnchorScroller : MonoBehaviour
	{
		[SerializeField]
		private ScrollRect _scrollRect;

		[Tooltip("標題頂端停在 viewport 頂端往下多少（px）")]
		[SerializeField]
		private float _topPadding = 20f;

		[Tooltip("捲動秒數，0 = 瞬移")]
		[SerializeField]
		private float _duration = 0.15f;

		[SerializeField]
		private Ease _ease = Ease.OutCubic;

		private Tween _tween;

		public void ScrollTo(RectTransform target)
		{
			if (!(_scrollRect == null) && !(target == null))
			{
				RectTransform content = _scrollRect.content;
				RectTransform rectTransform = ((_scrollRect.viewport != null) ? _scrollRect.viewport : ((RectTransform)_scrollRect.transform));
				Canvas.ForceUpdateCanvases();
				_scrollRect.StopMovement();
				_tween?.Kill();
				Vector3[] array = new Vector3[4];
				target.GetWorldCorners(array);
				float y = content.InverseTransformPoint(array[1]).y;
				float value = (1f - content.pivot.y) * content.rect.height - y - _topPadding;
				float max = Mathf.Max(0f, content.rect.height - rectTransform.rect.height);
				value = Mathf.Clamp(value, 0f, max);
				Vector2 vector = new Vector2(content.anchoredPosition.x, value);
				if (_duration <= 0f)
				{
					content.anchoredPosition = vector;
				}
				else
				{
					_tween = content.DOAnchorPos(vector, _duration).SetEase(_ease).SetLink(gameObject);
				}
			}
		}

		private void OnDisable()
		{
			_tween?.Kill();
		}
	}
}
