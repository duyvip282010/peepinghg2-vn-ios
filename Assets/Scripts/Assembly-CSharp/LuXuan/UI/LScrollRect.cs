using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LuXuan.UI
{
	[SelectionBase]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	public class LScrollRect : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
	{
		public enum MovementType
		{
			Unrestricted = 0,
			Elastic = 1,
			Clamped = 2
		}

		public enum ScrollbarVisibility
		{
			Permanent = 0,
			AutoHide = 1,
			AutoHideAndExpandViewport = 2
		}

		[NonSerialized]
		private RectTransform _rectTransform;

		[NonSerialized]
		private bool _hasRebuiltLayout;

		private DrivenRectTransformTracker _tracker;

		public UnityEvent<Vector2> OnValueChangedUnityEvent = new UnityEvent<Vector2>();

		[SerializeField]
		private RectTransform _content;

		[SerializeField]
		private RectTransform _viewport;

		[SerializeField]
		private bool _horizontal = true;

		[SerializeField]
		private bool _vertical = true;

		[SerializeField]
		private MovementType _contentMovementType = MovementType.Elastic;

		[SerializeField]
		private float _elasticity = 0.1f;

		private RectTransform _viewRect;

		protected Bounds _contentBounds;

		private Bounds _viewBounds;

		private readonly Vector3[] _contentCorners = new Vector3[4];

		private Vector2 _contentDisplacementVelocity;

		private Vector2 _scrollVelocity;

		private Vector2 _prevConentAnchoredPosition = Vector2.zero;

		private Bounds _prevContentBounds;

		private Bounds _prevViewBounds;

		[SerializeField]
		private bool _scrollable = true;

		[SerializeField]
		private float _scrollSensitivity = 1f;

		[SerializeField]
		private Scrollbar _horizontalScrollbar;

		[SerializeField]
		private ScrollbarVisibility _horizontalScrollbarVisibility;

		[SerializeField]
		private float _horizontalScrollbarSpacing;

		[SerializeField]
		private Scrollbar _verticalScrollbar;

		[SerializeField]
		private ScrollbarVisibility _verticalScrollbarVisibility;

		[SerializeField]
		private float _verticalScrollbarSpacing;

		private RectTransform _horizontalScrollbarRect;

		private RectTransform _verticalScrollbarRect;

		private bool _hScrollbarNeedExpand;

		private bool _vScrollbarNeedExpand;

		private float _hScrollbarHeight;

		private float _vScrollbarWidth;

		[SerializeField]
		private bool _draggable = true;

		[SerializeField]
		private bool _dragInertia = true;

		[SerializeField]
		private float _dragInertiaDecelerationRate = 0.135f;

		private Vector2 _pointerStartLocalCursor = Vector2.zero;

		private Vector2 _contentStartPosition = Vector2.zero;

		public RectTransform RectTransform
		{
			get
			{
				if (_rectTransform == null)
				{
					_rectTransform = GetComponent<RectTransform>();
				}
				return _rectTransform;
			}
		}

		public float DeltaTime => Time.unscaledDeltaTime;

		public virtual float minWidth => -1f;

		public virtual float preferredWidth => -1f;

		public virtual float flexibleWidth => -1f;

		public virtual float minHeight => -1f;

		public virtual float preferredHeight => -1f;

		public virtual float flexibleHeight => -1f;

		public virtual int layoutPriority => -1;

		public RectTransform Content
		{
			get
			{
				return _content;
			}
			set
			{
				_content = value;
			}
		}

		public RectTransform Viewport
		{
			get
			{
				return _viewport;
			}
			set
			{
				_viewport = value;
				SetDirtyCaching();
			}
		}

		public RectTransform ViewRectTransform
		{
			get
			{
				if (_viewRect == null)
				{
					_viewRect = _viewport;
				}
				if (_viewRect == null)
				{
					_viewRect = (RectTransform)transform;
				}
				return _viewRect;
			}
		}

		public bool Horizontal
		{
			get
			{
				return _horizontal;
			}
			set
			{
				_horizontal = value;
			}
		}

		public bool Vertical
		{
			get
			{
				return _vertical;
			}
			set
			{
				_vertical = value;
			}
		}

		public MovementType ContentMovementType
		{
			get
			{
				return _contentMovementType;
			}
			set
			{
				_contentMovementType = value;
			}
		}

		public Vector2 ContentDisplacementVelocity
		{
			get
			{
				return _contentDisplacementVelocity;
			}
			set
			{
				_contentDisplacementVelocity = value;
			}
		}

		public Vector2 ScrollVelocity
		{
			get
			{
				return _scrollVelocity;
			}
			set
			{
				_scrollVelocity = value;
			}
		}

		public float Elasticity
		{
			get
			{
				return _elasticity;
			}
			set
			{
				_elasticity = value;
			}
		}

		public Vector2 NormalizedPosition
		{
			get
			{
				return new Vector2(HorizontalNormalizedPosition, VerticalNormalizedPosition);
			}
			set
			{
				SetNormalizedPosition(value.x, 0);
				SetNormalizedPosition(value.y, 1);
			}
		}

		public float HorizontalNormalizedPosition
		{
			get
			{
				UpdateBounds();
				if (_contentBounds.size.x <= _viewBounds.size.x || Mathf.Approximately(_contentBounds.size.x, _viewBounds.size.x))
				{
					return (_viewBounds.min.x > _contentBounds.min.x) ? 1 : 0;
				}
				return (_viewBounds.min.x - _contentBounds.min.x) / (_contentBounds.size.x - _viewBounds.size.x);
			}
			set
			{
				SetNormalizedPosition(value, 0);
			}
		}

		public float VerticalNormalizedPosition
		{
			get
			{
				UpdateBounds();
				if (_contentBounds.size.y <= _viewBounds.size.y || Mathf.Approximately(_contentBounds.size.y, _viewBounds.size.y))
				{
					return (_viewBounds.min.y > _contentBounds.min.y) ? 1 : 0;
				}
				return (_viewBounds.min.y - _contentBounds.min.y) / (_contentBounds.size.y - _viewBounds.size.y);
			}
			set
			{
				SetNormalizedPosition(value, 1);
			}
		}

		public bool IsHorizontalScrollingNeeded => _contentBounds.size.x > _viewBounds.size.x + 0.01f;

		public bool IsVerticalScrollingNeeded => _contentBounds.size.y > _viewBounds.size.y + 0.01f;

		public bool IsScrolling { get; private set; }

		public bool Scrollable
		{
			get
			{
				return _scrollable;
			}
			set
			{
				_scrollable = value;
			}
		}

		public float ScrollSensitivity
		{
			get
			{
				return _scrollSensitivity;
			}
			set
			{
				_scrollSensitivity = value;
			}
		}

		public Scrollbar HorizontalScrollbar
		{
			get
			{
				return _horizontalScrollbar;
			}
			set
			{
				if ((bool)_horizontalScrollbar)
				{
					_horizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
				}
				_horizontalScrollbar = value;
				if (_horizontal && (bool)_horizontalScrollbar)
				{
					_horizontalScrollbar.onValueChanged.AddListener(SetHorizontalNormalizedPosition);
				}
				SetDirtyCaching();
			}
		}

		public ScrollbarVisibility HorizontalScrollbarVisibility
		{
			get
			{
				return _horizontalScrollbarVisibility;
			}
			set
			{
				_horizontalScrollbarVisibility = value;
				SetDirtyCaching();
			}
		}

		public float HorizontalScrollbarSpacing
		{
			get
			{
				return _horizontalScrollbarSpacing;
			}
			set
			{
				_horizontalScrollbarSpacing = value;
				SetDirty();
			}
		}

		public Scrollbar VerticalScrollbar
		{
			get
			{
				return _verticalScrollbar;
			}
			set
			{
				if ((bool)_verticalScrollbar)
				{
					_verticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
				}
				_verticalScrollbar = value;
				if (_vertical && (bool)_verticalScrollbar)
				{
					_verticalScrollbar.onValueChanged.AddListener(SetVerticalNormalizedPosition);
				}
				SetDirtyCaching();
			}
		}

		public ScrollbarVisibility VerticalScrollbarVisibility
		{
			get
			{
				return _verticalScrollbarVisibility;
			}
			set
			{
				_verticalScrollbarVisibility = value;
				SetDirtyCaching();
			}
		}

		public float VerticalScrollbarSpacing
		{
			get
			{
				return _verticalScrollbarSpacing;
			}
			set
			{
				_verticalScrollbarSpacing = value;
				SetDirty();
			}
		}

		public bool IsDragging { get; private set; }

		public bool Draggable
		{
			get
			{
				return _draggable;
			}
			set
			{
				_draggable = value;
			}
		}

		public bool DragInertia
		{
			get
			{
				return _dragInertia;
			}
			set
			{
				_dragInertia = value;
			}
		}

		public float DragInertiaDecelerationRate
		{
			get
			{
				return _dragInertiaDecelerationRate;
			}
			set
			{
				_dragInertiaDecelerationRate = value;
			}
		}

		Transform ICanvasElement.transform => transform;

		public event Action<Vector2> OnValueChanged;

		protected LScrollRect()
		{
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if (_horizontal && (bool)_horizontalScrollbar)
			{
				_horizontalScrollbar.onValueChanged.AddListener(SetHorizontalNormalizedPosition);
			}
			if (_vertical && (bool)_verticalScrollbar)
			{
				_verticalScrollbar.onValueChanged.AddListener(SetVerticalNormalizedPosition);
			}
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
			SetDirty();
		}

		protected override void OnDisable()
		{
			CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
			if ((bool)_horizontalScrollbar)
			{
				_horizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
			}
			if ((bool)_verticalScrollbar)
			{
				_verticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
			}
			IsDragging = false;
			IsScrolling = false;
			_hasRebuiltLayout = false;
			_tracker.Clear();
			_scrollVelocity = Vector2.zero;
			LayoutRebuilder.MarkLayoutForRebuild(RectTransform);
			base.OnDisable();
		}

		public override bool IsActive()
		{
			if (base.IsActive())
			{
				return _content != null;
			}
			return false;
		}

		protected override void OnRectTransformDimensionsChange()
		{
			SetDirty();
		}

		protected virtual void LateUpdate()
		{
			if (_content == null)
			{
				return;
			}
			EnsureLayoutHasRebuilt();
			UpdateBounds();
			Vector2 vector = CalculateOffsetOfViewAndContent(Vector2.zero);
			if (DeltaTime > 0f)
			{
				if (IsDragging)
				{
					if (_dragInertia)
					{
						Vector3 b = (_content.anchoredPosition - _prevConentAnchoredPosition) / DeltaTime;
						_scrollVelocity = Vector3.Lerp(_scrollVelocity, b, DeltaTime * 10f);
					}
				}
				else if (vector != Vector2.zero || _scrollVelocity != Vector2.zero)
				{
					Vector2 anchoredPosition = _content.anchoredPosition;
					for (int i = 0; i < 2; i++)
					{
						if (_contentMovementType == MovementType.Elastic && vector[i] != 0f)
						{
							float currentVelocity = _scrollVelocity[i];
							float num = _elasticity;
							if (IsScrolling)
							{
								num *= 3f;
							}
							anchoredPosition[i] = Mathf.SmoothDamp(_content.anchoredPosition[i], _content.anchoredPosition[i] + vector[i], ref currentVelocity, num, float.PositiveInfinity, DeltaTime);
							if (Mathf.Abs(currentVelocity) < 1f)
							{
								currentVelocity = 0f;
							}
							_scrollVelocity[i] = currentVelocity;
						}
						else if (_dragInertia)
						{
							_scrollVelocity[i] *= Mathf.Pow(_dragInertiaDecelerationRate, DeltaTime);
							if (Mathf.Abs(_scrollVelocity[i]) < 1f)
							{
								_scrollVelocity[i] = 0f;
							}
							anchoredPosition[i] += _scrollVelocity[i] * DeltaTime;
						}
						else
						{
							_scrollVelocity[i] = 0f;
						}
					}
					if (_contentMovementType == MovementType.Clamped)
					{
						vector = CalculateOffsetOfViewAndContent(anchoredPosition - _content.anchoredPosition);
						anchoredPosition += vector;
					}
					SetContentAnchoredPosition(anchoredPosition);
				}
			}
			if (_viewBounds != _prevViewBounds || _contentBounds != _prevContentBounds || _content.anchoredPosition != _prevConentAnchoredPosition)
			{
				UpdateContentDisplacementVelocity();
				UpdateScrollbars(vector);
				UISystemProfilerApi.AddMarker("ScrollRect.value", this);
				OnValueChanged?.Invoke(NormalizedPosition);
				OnValueChangedUnityEvent?.Invoke(NormalizedPosition);
				UpdatePrevData();
			}
			UpdateScrollbarVisibility();
			IsScrolling = false;
		}

		private void EnsureLayoutHasRebuilt()
		{
			if (!_hasRebuiltLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
			{
				Canvas.ForceUpdateCanvases();
			}
		}

		protected void SetDirty()
		{
			if (IsActive())
			{
				LayoutRebuilder.MarkLayoutForRebuild(RectTransform);
			}
		}

		protected void SetDirtyCaching()
		{
			if (IsActive())
			{
				CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
				LayoutRebuilder.MarkLayoutForRebuild(RectTransform);
				_viewRect = null;
			}
		}

		public virtual void Rebuild(CanvasUpdate executing)
		{
			if (executing == CanvasUpdate.Prelayout)
			{
				CacheScrollbarData();
			}
			if (executing == CanvasUpdate.PostLayout)
			{
				UpdateBounds();
				UpdateScrollbars(Vector2.zero);
				UpdatePrevData();
				_hasRebuiltLayout = true;
			}
		}

		public virtual void LayoutComplete()
		{
		}

		public virtual void GraphicUpdateComplete()
		{
		}

		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		public virtual void CalculateLayoutInputVertical()
		{
		}

		public void MoveContentTo(RectTransform target)
		{
			if (!(_content == null) && !(target == null))
			{
				Vector3 vector = RectTransform.InverseTransformPoint(LocalRectTransformToWorldPoint(target));
				Vector3 vector2 = ViewRectTransform.localPosition - vector;
				vector2.z = 0f;
				if (!Horizontal)
				{
					vector2.x = 0f;
				}
				if (!Vertical)
				{
					vector2.y = 0f;
				}
				Vector2 vector3 = new Vector2(vector2.x / (_content.rect.size.x - ViewRectTransform.rect.size.x), vector2.y / (_content.rect.size.y - ViewRectTransform.rect.size.y));
				Vector2 normalizedPosition = NormalizedPosition - vector3;
				if (ContentMovementType != MovementType.Unrestricted)
				{
					normalizedPosition.x = Mathf.Clamp01(normalizedPosition.x);
					normalizedPosition.y = Mathf.Clamp01(normalizedPosition.y);
				}
				NormalizedPosition = normalizedPosition;
			}
		}

		private Vector3 LocalRectTransformToWorldPoint(RectTransform target)
		{
			Vector3 vector = new Vector3((0.5f - target.pivot.x) * target.rect.size.x, (0.5f - target.pivot.y) * target.rect.size.y, 0f);
			return target.parent.TransformPoint(target.localPosition + vector);
		}

		protected virtual void SetContentAnchoredPosition(Vector2 position)
		{
			if (!_horizontal)
			{
				position.x = _content.anchoredPosition.x;
			}
			if (!_vertical)
			{
				position.y = _content.anchoredPosition.y;
			}
			if (position != _content.anchoredPosition)
			{
				_content.anchoredPosition = position;
				UpdateBounds();
			}
		}

		protected void UpdateBounds()
		{
			_viewBounds = new Bounds(ViewRectTransform.rect.center, ViewRectTransform.rect.size);
			_contentBounds = GetContentBounds();
			if (_content == null)
			{
				return;
			}
			Vector3 contentSize = _contentBounds.size;
			Vector3 contentPos = _contentBounds.center;
			Vector2 contentPivot = _content.pivot;
			MakeContentFitViewport(ref _viewBounds, ref contentPivot, ref contentSize, ref contentPos);
			_contentBounds.size = contentSize;
			_contentBounds.center = contentPos;
			if (ContentMovementType != MovementType.Clamped)
			{
				return;
			}
			Vector2 zero = Vector2.zero;
			if (_viewBounds.max.x > _contentBounds.max.x)
			{
				zero.x = System.Math.Min(_viewBounds.min.x - _contentBounds.min.x, _viewBounds.max.x - _contentBounds.max.x);
			}
			else if (_viewBounds.min.x < _contentBounds.min.x)
			{
				zero.x = System.Math.Max(_viewBounds.min.x - _contentBounds.min.x, _viewBounds.max.x - _contentBounds.max.x);
			}
			if (_viewBounds.min.y < _contentBounds.min.y)
			{
				zero.y = System.Math.Max(_viewBounds.min.y - _contentBounds.min.y, _viewBounds.max.y - _contentBounds.max.y);
			}
			else if (_viewBounds.max.y > _contentBounds.max.y)
			{
				zero.y = System.Math.Min(_viewBounds.min.y - _contentBounds.min.y, _viewBounds.max.y - _contentBounds.max.y);
			}
			if (zero.sqrMagnitude > float.Epsilon)
			{
				contentPos = _content.anchoredPosition + zero;
				if (!_horizontal)
				{
					contentPos.x = _content.anchoredPosition.x;
				}
				if (!_vertical)
				{
					contentPos.y = _content.anchoredPosition.y;
				}
				MakeContentFitViewport(ref _viewBounds, ref contentPivot, ref contentSize, ref contentPos);
			}
		}

		private void MakeContentFitViewport(ref Bounds viewBounds, ref Vector2 contentPivot, ref Vector3 contentSize, ref Vector3 contentPos)
		{
			Vector3 vector = viewBounds.size - contentSize;
			if (vector.x > 0f)
			{
				contentPos.x -= vector.x * (contentPivot.x - 0.5f);
				contentSize.x = viewBounds.size.x;
			}
			if (vector.y > 0f)
			{
				contentPos.y -= vector.y * (contentPivot.y - 0.5f);
				contentSize.y = viewBounds.size.y;
			}
		}

		private Bounds GetContentBounds()
		{
			if (_content == null)
			{
				return default;
			}
			_content.GetWorldCorners(_contentCorners);
			Matrix4x4 viewWorldToLocalMatrix = ViewRectTransform.worldToLocalMatrix;
			return GetBoundsInternal(_contentCorners, ref viewWorldToLocalMatrix);
		}

		private static Bounds GetBoundsInternal(Vector3[] corners, ref Matrix4x4 viewWorldToLocalMatrix)
		{
			Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
			for (int i = 0; i < 4; i++)
			{
				Vector3 lhs = viewWorldToLocalMatrix.MultiplyPoint3x4(corners[i]);
				vector = Vector3.Min(lhs, vector);
				vector2 = Vector3.Max(lhs, vector2);
			}
			Bounds result = new Bounds(vector, Vector3.zero);
			result.Encapsulate(vector2);
			return result;
		}

		private void SetHorizontalNormalizedPosition(float value)
		{
			SetNormalizedPosition(value, 0);
		}

		private void SetVerticalNormalizedPosition(float value)
		{
			SetNormalizedPosition(value, 1);
		}

		protected virtual void SetNormalizedPosition(float value, int axis)
		{
			EnsureLayoutHasRebuilt();
			UpdateBounds();
			float num = _contentBounds.size[axis] - _viewBounds.size[axis];
			float num2 = _viewBounds.min[axis] - value * num;
			float num3 = _content.anchoredPosition[axis] + num2 - _contentBounds.min[axis];
			Vector3 vector = _content.anchoredPosition;
			if (Mathf.Abs(vector[axis] - num3) > 0.01f)
			{
				vector[axis] = num3;
				_content.anchoredPosition = vector;
				_scrollVelocity[axis] = 0f;
				UpdateBounds();
			}
		}

		private Vector2 CalculateOffsetOfViewAndContent(Vector2 delta)
		{
			return CalculateOffsetInternal(ref _viewBounds, ref _contentBounds, _horizontal, _vertical, _contentMovementType, ref delta);
		}

		private static Vector2 CalculateOffsetInternal(ref Bounds viewBounds, ref Bounds contentBounds, bool horizontal, bool vertical, MovementType movementType, ref Vector2 delta)
		{
			Vector2 zero = Vector2.zero;
			if (movementType == MovementType.Unrestricted)
			{
				return zero;
			}
			Vector2 vector = contentBounds.min;
			Vector2 vector2 = contentBounds.max;
			if (horizontal)
			{
				vector.x += delta.x;
				vector2.x += delta.x;
				float num = viewBounds.max.x - vector2.x;
				float num2 = viewBounds.min.x - vector.x;
				if (num2 < -0.001f)
				{
					zero.x = num2;
				}
				else if (num > 0.001f)
				{
					zero.x = num;
				}
			}
			if (vertical)
			{
				vector.y += delta.y;
				vector2.y += delta.y;
				float num3 = viewBounds.max.y - vector2.y;
				float num4 = viewBounds.min.y - vector.y;
				if (num3 > 0.001f)
				{
					zero.y = num3;
				}
				else if (num4 < -0.001f)
				{
					zero.y = num4;
				}
			}
			return zero;
		}

		public void UpdateContentDisplacementVelocity()
		{
			if (!(_content == null))
			{
				Vector2 vector = _content.anchoredPosition - _prevConentAnchoredPosition;
				_contentDisplacementVelocity = vector / DeltaTime;
			}
		}

		public virtual void StopScrollMovement()
		{
			_scrollVelocity = Vector2.zero;
		}

		protected void UpdatePrevData()
		{
			if (_content == null)
			{
				_prevConentAnchoredPosition = Vector2.zero;
			}
			else
			{
				_prevConentAnchoredPosition = _content.anchoredPosition;
			}
			_prevViewBounds = _viewBounds;
			_prevContentBounds = _contentBounds;
		}

		public virtual void SetLayoutHorizontal()
		{
			_tracker.Clear();
			CacheScrollbarData();
			if (_hScrollbarNeedExpand || _vScrollbarNeedExpand)
			{
				_tracker.Add(this, ViewRectTransform, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.SizeDelta);
				ViewRectTransform.anchorMin = Vector2.zero;
				ViewRectTransform.anchorMax = Vector2.one;
				ViewRectTransform.sizeDelta = Vector2.zero;
				ViewRectTransform.anchoredPosition = Vector2.zero;
				LayoutRebuilder.ForceRebuildLayoutImmediate(Content);
				_viewBounds = new Bounds(ViewRectTransform.rect.center, ViewRectTransform.rect.size);
				_contentBounds = GetContentBounds();
			}
			if (_vScrollbarNeedExpand && IsVerticalScrollingNeeded)
			{
				ViewRectTransform.sizeDelta = new Vector2(0f - (_vScrollbarWidth + _verticalScrollbarSpacing), ViewRectTransform.sizeDelta.y);
				LayoutRebuilder.ForceRebuildLayoutImmediate(Content);
				_viewBounds = new Bounds(ViewRectTransform.rect.center, ViewRectTransform.rect.size);
				_contentBounds = GetContentBounds();
			}
			if (_hScrollbarNeedExpand && IsHorizontalScrollingNeeded)
			{
				ViewRectTransform.sizeDelta = new Vector2(ViewRectTransform.sizeDelta.x, 0f - (_hScrollbarHeight + _horizontalScrollbarSpacing));
				_viewBounds = new Bounds(ViewRectTransform.rect.center, ViewRectTransform.rect.size);
				_contentBounds = GetContentBounds();
			}
			if (_vScrollbarNeedExpand && IsVerticalScrollingNeeded && ViewRectTransform.sizeDelta.x == 0f && ViewRectTransform.sizeDelta.y < 0f)
			{
				ViewRectTransform.sizeDelta = new Vector2(0f - (_vScrollbarWidth + _verticalScrollbarSpacing), ViewRectTransform.sizeDelta.y);
			}
		}

		public virtual void SetLayoutVertical()
		{
			UpdateScrollbarLayout();
			_viewBounds = new Bounds(ViewRectTransform.rect.center, ViewRectTransform.rect.size);
			_contentBounds = GetContentBounds();
		}

		public virtual void OnScroll(PointerEventData data)
		{
			if (!IsActive() || !Scrollable)
			{
				return;
			}
			EnsureLayoutHasRebuilt();
			UpdateBounds();
			Vector2 scrollDelta = data.scrollDelta;
			scrollDelta.y *= -1f;
			if (Vertical && !Horizontal)
			{
				if (Mathf.Abs(scrollDelta.x) > Mathf.Abs(scrollDelta.y))
				{
					scrollDelta.y = scrollDelta.x;
				}
				scrollDelta.x = 0f;
			}
			if (Horizontal && !Vertical)
			{
				if (Mathf.Abs(scrollDelta.y) > Mathf.Abs(scrollDelta.x))
				{
					scrollDelta.x = scrollDelta.y;
				}
				scrollDelta.y = 0f;
			}
			if (data.IsScrolling())
			{
				IsScrolling = true;
			}
			Vector2 anchoredPosition = _content.anchoredPosition;
			anchoredPosition += scrollDelta * _scrollSensitivity;
			if (_contentMovementType == MovementType.Clamped)
			{
				anchoredPosition += CalculateOffsetOfViewAndContent(anchoredPosition - _content.anchoredPosition);
			}
			SetContentAnchoredPosition(anchoredPosition);
			UpdateBounds();
		}

		private void UpdateScrollbars(Vector2 offset)
		{
			if ((bool)_horizontalScrollbar)
			{
				if (_contentBounds.size.x > 0f)
				{
					_horizontalScrollbar.size = Mathf.Clamp01((_viewBounds.size.x - Mathf.Abs(offset.x)) / _contentBounds.size.x);
				}
				else
				{
					_horizontalScrollbar.size = 1f;
				}
				_horizontalScrollbar.value = HorizontalNormalizedPosition;
			}
			if ((bool)_verticalScrollbar)
			{
				if (_contentBounds.size.y > 0f)
				{
					_verticalScrollbar.size = Mathf.Clamp01((_viewBounds.size.y - Mathf.Abs(offset.y)) / _contentBounds.size.y);
				}
				else
				{
					_verticalScrollbar.size = 1f;
				}
				_verticalScrollbar.value = VerticalNormalizedPosition;
			}
		}

		private void UpdateScrollbarVisibility()
		{
			UpdateOneScrollbarVisibility(IsVerticalScrollingNeeded, _vertical, _verticalScrollbarVisibility, _verticalScrollbar);
			UpdateOneScrollbarVisibility(IsHorizontalScrollingNeeded, _horizontal, _horizontalScrollbarVisibility, _horizontalScrollbar);
		}

		private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollbarVisibility scrollbarVisibility, Scrollbar scrollbar)
		{
			if (!scrollbar)
			{
				return;
			}
			if (scrollbarVisibility == ScrollbarVisibility.Permanent)
			{
				if (scrollbar.gameObject.activeSelf != xAxisEnabled)
				{
					scrollbar.gameObject.SetActive(xAxisEnabled);
				}
			}
			else if (scrollbar.gameObject.activeSelf != xScrollingNeeded)
			{
				scrollbar.gameObject.SetActive(xScrollingNeeded);
			}
		}

		private void UpdateScrollbarLayout()
		{
			if (_vScrollbarNeedExpand && (bool)_horizontalScrollbar)
			{
				_tracker.Add(this, _horizontalScrollbarRect, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.SizeDeltaX);
				_horizontalScrollbarRect.anchorMin = new Vector2(0f, _horizontalScrollbarRect.anchorMin.y);
				_horizontalScrollbarRect.anchorMax = new Vector2(1f, _horizontalScrollbarRect.anchorMax.y);
				_horizontalScrollbarRect.anchoredPosition = new Vector2(0f, _horizontalScrollbarRect.anchoredPosition.y);
				if (IsVerticalScrollingNeeded)
				{
					_horizontalScrollbarRect.sizeDelta = new Vector2(0f - (_vScrollbarWidth + _verticalScrollbarSpacing), _horizontalScrollbarRect.sizeDelta.y);
				}
				else
				{
					_horizontalScrollbarRect.sizeDelta = new Vector2(0f, _horizontalScrollbarRect.sizeDelta.y);
				}
			}
			if (_hScrollbarNeedExpand && (bool)_verticalScrollbar)
			{
				_tracker.Add(this, _verticalScrollbarRect, DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.SizeDeltaY);
				_verticalScrollbarRect.anchorMin = new Vector2(_verticalScrollbarRect.anchorMin.x, 0f);
				_verticalScrollbarRect.anchorMax = new Vector2(_verticalScrollbarRect.anchorMax.x, 1f);
				_verticalScrollbarRect.anchoredPosition = new Vector2(_verticalScrollbarRect.anchoredPosition.x, 0f);
				if (IsHorizontalScrollingNeeded)
				{
					_verticalScrollbarRect.sizeDelta = new Vector2(_verticalScrollbarRect.sizeDelta.x, 0f - (_hScrollbarHeight + _horizontalScrollbarSpacing));
				}
				else
				{
					_verticalScrollbarRect.sizeDelta = new Vector2(_verticalScrollbarRect.sizeDelta.x, 0f);
				}
			}
		}

		private void CacheScrollbarData()
		{
			Transform transform = base.transform;
			_horizontalScrollbarRect = ((_horizontalScrollbar == null) ? null : (_horizontalScrollbar.transform as RectTransform));
			_verticalScrollbarRect = ((_verticalScrollbar == null) ? null : (_verticalScrollbar.transform as RectTransform));
			bool flag = ViewRectTransform.parent == transform;
			bool flag2 = !_horizontalScrollbarRect || _horizontalScrollbarRect.parent == transform;
			bool flag3 = !_verticalScrollbarRect || _verticalScrollbarRect.parent == transform;
			bool flag4 = flag & flag2 & flag3;
			_hScrollbarNeedExpand = flag4 && (bool)_horizontalScrollbarRect && HorizontalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
			_vScrollbarNeedExpand = flag4 && (bool)_verticalScrollbarRect && VerticalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
			_hScrollbarHeight = ((_horizontalScrollbarRect == null) ? 0f : _horizontalScrollbarRect.rect.height);
			_vScrollbarWidth = ((_verticalScrollbarRect == null) ? 0f : _verticalScrollbarRect.rect.width);
		}

		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				StopScrollMovement();
			}
		}

		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			if (IsActive() && Draggable && eventData.button == PointerEventData.InputButton.Left)
			{
				UpdateBounds();
				_pointerStartLocalCursor = Vector2.zero;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(ViewRectTransform, eventData.position, eventData.pressEventCamera, out _pointerStartLocalCursor);
				_contentStartPosition = _content.anchoredPosition;
				IsDragging = true;
			}
		}

		public virtual void OnDrag(PointerEventData eventData)
		{
			if (!IsActive() || !Draggable || !IsDragging || eventData.button != PointerEventData.InputButton.Left || !RectTransformUtility.ScreenPointToLocalPointInRectangle(ViewRectTransform, eventData.position, eventData.pressEventCamera, out var localPoint))
			{
				return;
			}
			UpdateBounds();
			Vector2 vector = localPoint - _pointerStartLocalCursor;
			Vector2 vector2 = _contentStartPosition + vector;
			Vector2 vector3 = CalculateOffsetOfViewAndContent(vector2 - _content.anchoredPosition);
			vector2 += vector3;
			if (_contentMovementType == MovementType.Elastic)
			{
				if (vector3.x != 0f)
				{
					vector2.x -= RubberDelta(vector3.x, _viewBounds.size.x);
				}
				if (vector3.y != 0f)
				{
					vector2.y -= RubberDelta(vector3.y, _viewBounds.size.y);
				}
			}
			SetContentAnchoredPosition(vector2);
		}

		public virtual void OnEndDrag(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				IsDragging = false;
			}
		}

		private static float RubberDelta(float overStretching, float viewSize)
		{
			return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize * Mathf.Sign(overStretching);
		}
	}
}
