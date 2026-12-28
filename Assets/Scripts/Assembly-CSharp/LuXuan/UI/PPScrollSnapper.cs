using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LuXuan.UI
{
	[RequireComponent(typeof(ScrollRect))]
	public class PPScrollSnapper : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler
	{
		[Header("References")]
		[SerializeField]
		private ScrollRect _scrollRect;

		[Header("Snap Settings")]
		[Tooltip("要對齊的單位間隔，例：10 代表每 10 單位對齊一次。")]
		[Min(0.0001f)]
		[SerializeField]
		private float _interval = 10f;

		[Tooltip("是否套用在水平軸。")]
		[SerializeField]
		private bool _snapHorizontal = true;

		[Tooltip("是否套用在垂直軸。")]
		[SerializeField]
		private bool _snapVertical;

		[Tooltip("是否自動將結果限制在 Content 與 Viewport 範圍內。")]
		[SerializeField]
		private bool _clampToBounds = true;

		[Header("Layout Settings")]
		[Tooltip("是否改由 LayoutGroup 自動推算間隔。")]
		[SerializeField]
		private bool _useLayoutMetrics;

		[Tooltip("若啟用自動推算，會讀取此 LayoutGroup 的 padding 與 spacing。")]
		[SerializeField]
		private LayoutGroup _layoutGroup;

		[Tooltip("Item 寬度，僅在水平捲動且啟用自動推算時使用。")]
		[Min(0.0001f)]
		[SerializeField]
		private float _itemWidth = 100f;

		[Tooltip("Item 高度，僅在垂直捲動且啟用自動推算時使用。")]
		[Min(0.0001f)]
		[SerializeField]
		private float _itemHeight = 100f;

		[Header("Button Settings")]
		[Tooltip("自動控制按鈕顯示。")]
		[SerializeField]
		private bool _autoToggleButtons = true;

		[SerializeField]
		private GameObject _leftButton;

		[SerializeField]
		private GameObject _rightButton;

		[SerializeField]
		private GameObject _upButton;

		[SerializeField]
		private GameObject _downButton;

		[Header("Tween Settings")]
		[Tooltip("貼齊動畫的時間。")]
		[SerializeField]
		private float _tweenDuration = 0.25f;

		[Tooltip("貼齊動畫的緩動曲線。")]
		[SerializeField]
		private Ease _tweenEase = Ease.OutCubic;

		[Header("Inertia Settings")]
		[Tooltip("拖曳放開後不立刻貼齊，而是讓 ScrollRect 慣性自然減速（減速率在 ScrollRect 的 Deceleration Rate 調），速度低於此值（單位/秒）才開始貼齊。")]
		[Min(0f)]
		[SerializeField]
		private float _snapVelocityThreshold = 60f;

		private Tweener _currentTween;

		private bool _isDragging;

		private bool _pendingSnap;

		private int _endDragFrame;

		private Vector2 _lastContentPosition;

		private bool _lastLeftActive;

		private bool _lastRightActive;

		private bool _lastUpActive;

		private bool _lastDownActive;

		private RectTransform Content => _scrollRect.content;

		private RectTransform Viewport
		{
			get
			{
				if (!(_scrollRect.viewport != null))
				{
					return _scrollRect.GetComponent<RectTransform>();
				}
				return _scrollRect.viewport;
			}
		}

		private void Awake()
		{
			if (_scrollRect == null)
			{
				_scrollRect = GetComponent<ScrollRect>();
			}
		}

		private void OnEnable()
		{
			RefreshButtonVisibility(force: true);
		}

		private void OnDisable()
		{
			KillTween();
			_isDragging = false;
			_pendingSnap = false;
		}

		private void Update()
		{
			if (_autoToggleButtons)
			{
				RefreshButtonVisibility(force: false);
			}
			TrySnapAfterInertia();
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			_isDragging = true;
			_pendingSnap = false;
			KillTween();
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			_isDragging = false;
			_pendingSnap = true;
			_endDragFrame = Time.frameCount;
			_lastContentPosition = ((Content != null) ? Content.anchoredPosition : Vector2.zero);
		}

		private void TrySnapAfterInertia()
		{
			if (!_pendingSnap || _isDragging || Content == null)
			{
				return;
			}
			Vector2 velocity = _scrollRect.velocity;
			float num;
			if (_snapHorizontal && !_snapVertical)
			{
				num = Mathf.Abs(velocity.x);
			}
			else
			{
				num = ((_snapVertical && !_snapHorizontal) ? Mathf.Abs(velocity.y) : velocity.magnitude);
			}
			Vector2 anchoredPosition = Content.anchoredPosition;
			bool flag = Time.frameCount > _endDragFrame && (anchoredPosition - _lastContentPosition).sqrMagnitude < 0.0001f;
			_lastContentPosition = anchoredPosition;
			if (!(num > _snapVelocityThreshold) || flag)
			{
				_pendingSnap = false;
				Vector2 source = anchoredPosition;
				float decelerationRate = _scrollRect.decelerationRate;
				if (_scrollRect.inertia && decelerationRate > 0f && decelerationRate < 1f)
				{
					source += velocity * (-1f / Mathf.Log(decelerationRate));
				}
				PlayTween(GetSnappedPosition(source));
			}
		}

		public void SnapToClosestInterval()
		{
			if (!(Content == null))
			{
				Vector2 snappedPosition = GetSnappedPosition(Content.anchoredPosition);
				PlayTween(snappedPosition);
			}
		}

		public void ScrollToLeft()
		{
			ScrollByStep(1, 0);
		}

		public void ScrollToRight()
		{
			ScrollByStep(-1, 0);
		}

		public void ScrollToUp()
		{
			ScrollByStep(0, -1);
		}

		public void ScrollToDown()
		{
			ScrollByStep(0, 1);
		}

		private void ScrollByStep(int horizontalStep, int verticalStep)
		{
			if (!(Content == null))
			{
				Vector2 snappedPosition = GetSnappedPosition(Content.anchoredPosition);
				if (_snapHorizontal)
				{
					float num = ResolveInterval(isHorizontal: true);
					snappedPosition.x += (float)horizontalStep * num;
					snappedPosition.x = Mathf.Clamp(snappedPosition.x, GetMinHorizontalOffset(), GetMaxHorizontalOffset());
				}
				if (_snapVertical)
				{
					float num2 = ResolveInterval(isHorizontal: false);
					snappedPosition.y += (float)verticalStep * num2;
					snappedPosition.y = Mathf.Clamp(snappedPosition.y, GetMinVerticalOffset(), GetMaxVerticalOffset());
				}
				PlayTween(snappedPosition);
			}
		}

		private Vector2 GetSnappedPosition(Vector2 source)
		{
			if (_snapHorizontal)
			{
				float num = ResolveInterval(isHorizontal: true);
				source.x = Mathf.Round(source.x / num) * num;
			}
			if (_snapVertical)
			{
				float num2 = ResolveInterval(isHorizontal: false);
				source.y = Mathf.Round(source.y / num2) * num2;
			}
			if (_clampToBounds)
			{
				source = ClampToBounds(source);
			}
			return source;
		}

		private Vector2 ClampToBounds(Vector2 position)
		{
			if (Content == null || Viewport == null)
			{
				return position;
			}
			Vector2 size = Content.rect.size;
			Vector2 size2 = Viewport.rect.size;
			if (_snapHorizontal)
			{
				float num = Mathf.Max(0f, size.x - size2.x);
				position.x = Mathf.Clamp(position.x, 0f - num, 0f);
			}
			if (_snapVertical)
			{
				float max = Mathf.Max(0f, size.y - size2.y);
				position.y = Mathf.Clamp(position.y, 0f, max);
			}
			return position;
		}

		private void PlayTween(Vector2 target)
		{
			if (!(Content == null))
			{
				_scrollRect.velocity = Vector2.zero;
				_pendingSnap = false;
				KillTween();
				_currentTween = Content.DOAnchorPos(target, _tweenDuration).SetEase(_tweenEase).SetUpdate(isIndependentUpdate: true);
			}
		}

		private float ResolveInterval(bool isHorizontal)
		{
			if (!_useLayoutMetrics || _layoutGroup == null)
			{
				return Mathf.Max(0.0001f, _interval);
			}
			float itemSize = GetItemSize(isHorizontal);
			float layoutSpacing = GetLayoutSpacing(isHorizontal);
			return Mathf.Max(0.0001f, itemSize + layoutSpacing);
		}

		private float GetItemSize(bool isHorizontal)
		{
			if (_layoutGroup is GridLayoutGroup gridLayoutGroup)
			{
				if (!isHorizontal)
				{
					return Mathf.Max(0.0001f, gridLayoutGroup.cellSize.y);
				}
				return Mathf.Max(0.0001f, gridLayoutGroup.cellSize.x);
			}
			if (!isHorizontal)
			{
				return Mathf.Max(0.0001f, _itemHeight);
			}
			return Mathf.Max(0.0001f, _itemWidth);
		}

		private float GetLayoutSpacing(bool isHorizontal)
		{
			if (_layoutGroup is GridLayoutGroup gridLayoutGroup)
			{
				if (!isHorizontal)
				{
					return gridLayoutGroup.spacing.y;
				}
				return gridLayoutGroup.spacing.x;
			}
			if (_layoutGroup is HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup)
			{
				return horizontalOrVerticalLayoutGroup.spacing;
			}
			return 0f;
		}

		private void KillTween()
		{
			if (_currentTween != null)
			{
				_currentTween.Kill();
				_currentTween = null;
			}
		}

		private void RefreshButtonVisibility(bool force)
		{
			if (_autoToggleButtons)
			{
				bool flag = ShouldShowLeft();
				bool flag2 = ShouldShowRight();
				bool flag3 = ShouldShowUp();
				bool flag4 = ShouldShowDown();
				if (force || flag != _lastLeftActive)
				{
					SetButtonActive(_leftButton, flag);
					_lastLeftActive = flag;
				}
				if (force || flag2 != _lastRightActive)
				{
					SetButtonActive(_rightButton, flag2);
					_lastRightActive = flag2;
				}
				if (force || flag3 != _lastUpActive)
				{
					SetButtonActive(_upButton, flag3);
					_lastUpActive = flag3;
				}
				if (force || flag4 != _lastDownActive)
				{
					SetButtonActive(_downButton, flag4);
					_lastDownActive = flag4;
				}
			}
		}

		private void SetButtonActive(GameObject button, bool active)
		{
			if (!(button == null) && button.activeSelf != active)
			{
				button.SetActive(active);
			}
		}

		public bool NeedHorizontalScroll()
		{
			if (!_snapHorizontal || Content == null || Viewport == null)
			{
				return false;
			}
			return Content.rect.width - Viewport.rect.width > 0.01f;
		}

		public bool NeedVerticalScroll()
		{
			if (!_snapVertical || Content == null || Viewport == null)
			{
				return false;
			}
			return Content.rect.height - Viewport.rect.height > 0.01f;
		}

		private bool ShouldShowLeft()
		{
			if (!NeedHorizontalScroll())
			{
				return false;
			}
			return Content.anchoredPosition.x < GetMaxHorizontalOffset() - 0.01f;
		}

		private bool ShouldShowRight()
		{
			if (!NeedHorizontalScroll())
			{
				return false;
			}
			return Content.anchoredPosition.x > GetMinHorizontalOffset() + 0.01f;
		}

		private bool ShouldShowUp()
		{
			if (!NeedVerticalScroll())
			{
				return false;
			}
			return Content.anchoredPosition.y > GetMinVerticalOffset() + 0.01f;
		}

		private bool ShouldShowDown()
		{
			if (!NeedVerticalScroll())
			{
				return false;
			}
			return Content.anchoredPosition.y < GetMaxVerticalOffset() - 0.01f;
		}

		private float GetMinHorizontalOffset()
		{
			if (!NeedHorizontalScroll())
			{
				return 0f;
			}
			return 0f - Mathf.Max(0f, Content.rect.width - Viewport.rect.width);
		}

		private float GetMaxHorizontalOffset()
		{
			return 0f;
		}

		private float GetMinVerticalOffset()
		{
			return 0f;
		}

		private float GetMaxVerticalOffset()
		{
			if (!NeedVerticalScroll())
			{
				return 0f;
			}
			return Mathf.Max(0f, Content.rect.height - Viewport.rect.height);
		}
	}
}
