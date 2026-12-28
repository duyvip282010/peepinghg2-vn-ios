using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LuXuan.UI
{
	[RequireComponent(typeof(LScrollRect))]
	public class LScrollSnap : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
	{
		public enum SnapTargetType
		{
			Nearest = 0,
			Previous = 1,
			Next = 2
		}

		[Tooltip("預設設置好的 Panels，建議只用在不會動態增減 Panel 的情況下。")]
		[SerializeField]
		private LScrollSnapPanel[] _presetPanels;

		[Tooltip("（選填）自動排動 Panel 的 LayoutGroup，可視情況決定要不要設置。只會在需要 RebuildLayout 時被呼叫一次後關閉，以節省效能。")]
		[SerializeField]
		private LayoutGroup _panelLayoutGroup;

		[Tooltip("（選填）自動調整 Content 大小的 ContentSizeFitter，可視情況決定要不要設置。只會在需要 RebuildLayout 時被呼叫一次後關閉，以節省效能。")]
		[SerializeField]
		private ContentSizeFitter _contentSizeFitter;

		[Tooltip("面板是否應該在被經過後繞到對面的結尾，給人一種無限元素列表的幻覺？")]
		[SerializeField]
		private bool _useInfiniteScrolling;

		[Tooltip("每次循環無限捲動時之間保持的間距。")]
		[SerializeField]
		private Vector2 _infiniteScrollingSpacing;

		[Tooltip("Viewport 中被遮擋而不可見的面板是否應該被剔除，也就是被關閉？")]
		[SerializeField]
		private bool _useOcclusionCulling;

		[Tooltip("滑動到另一個面板的最低速度，如果低於這個值就不會切換到另一個面板。")]
		[SerializeField]
		private float _minimumSwipeSpeed;

		[Tooltip("（選填）點選後會切換到上一個 Panel 的按鈕")]
		[SerializeField]
		private LButton _previousButton;

		[Tooltip("（選填）點選後會切換到下一個 Panel 的按鈕")]
		[SerializeField]
		private LButton _nextButton;

		[Tooltip("當尋找要貼齊的目標 Panel 時，應該針對哪個 Panel")]
		[SerializeField]
		private SnapTargetType _snapTarget = SnapTargetType.Next;

		[Tooltip("貼齊速度")]
		[Min(0f)]
		[SerializeField]
		private float _snapSpeed = 10f;

		[Tooltip("當 Panel 距離 Viewport 中心小於這個值時，就會強制貼齊到 Viewport 中心。")]
		[SerializeField]
		private float _snapOffsetThreshold = 0.1f;

		[Tooltip("停止拖曳時，ScrollRect 的捲動速度要低於這個值才會貼齊到鎖定的目標 Panel。如果 -1 就是不管 ScrollRect 的速度有多快都會貼齊到目標 Panel。")]
		[SerializeField]
		private float _thresholdVelocityToSnap = -1f;

		private RectTransform _viewport;

		private RectTransform _content;

		private float _releaseSpeed;

		private Vector2 _releaseDirection;

		private Vector2 _targetPosition;

		private readonly List<ILScrollSnapPanel> _panels = new List<ILScrollSnapPanel>();

		private Toggle[] _paginationToggles;

		private LScrollRect _scrollRect;

		public Action<ILScrollSnapPanel> OnPanelTargeted;

		public Action<ILScrollSnapPanel> OnPanelSnapped;

		public Action<int> OnPanelNumberChanged;

		public UnityEvent<ILScrollSnapPanel> OnPanelTargetedUnityEvent;

		public UnityEvent<ILScrollSnapPanel> OnPanelSnappedUnityEvent;

		public bool UseInfiniteScrolling
		{
			get
			{
				return _useInfiniteScrolling;
			}
			set
			{
				_useInfiniteScrolling = value;
			}
		}

		public Vector2 InfiniteScrollingSpacing
		{
			get
			{
				return _infiniteScrollingSpacing;
			}
			set
			{
				_infiniteScrollingSpacing = value;
			}
		}

		private Vector2 InfiniteScrollingContentSize => _content.rect.size + _infiniteScrollingSpacing;

		public bool UseOcclusionCulling
		{
			get
			{
				return _useOcclusionCulling;
			}
			set
			{
				_useOcclusionCulling = value;
			}
		}

		public float MinimumSwipeSpeed
		{
			get
			{
				return _minimumSwipeSpeed;
			}
			set
			{
				_minimumSwipeSpeed = value;
			}
		}

		public LButton PreviousButton
		{
			get
			{
				return _previousButton;
			}
			set
			{
				_previousButton = value;
			}
		}

		public LButton NextButton
		{
			get
			{
				return _nextButton;
			}
			set
			{
				_nextButton = value;
			}
		}

		public SnapTargetType SnapTarget
		{
			get
			{
				return _snapTarget;
			}
			set
			{
				_snapTarget = value;
			}
		}

		public float SnapSpeed
		{
			get
			{
				return _snapSpeed;
			}
			set
			{
				_snapSpeed = value;
			}
		}

		public float SnapOffsetThreshold
		{
			get
			{
				return _snapOffsetThreshold;
			}
			set
			{
				_snapOffsetThreshold = value;
			}
		}

		public float ThresholdSpeedToSnap
		{
			get
			{
				return _thresholdVelocityToSnap;
			}
			set
			{
				_thresholdVelocityToSnap = value;
			}
		}

		public int NumberOfPanels => _panels.Count;

		public bool IsPressing { get; private set; }

		public bool IsTargeted { get; private set; } = true;

		public int TargetPanelIndex { get; private set; } = -1;

		public int SnappedPanelIndex { get; private set; } = -1;

		private LScrollRect ScrollRect
		{
			get
			{
				if (_scrollRect == null)
				{
					_scrollRect = GetComponent<LScrollRect>();
				}
				return _scrollRect;
			}
		}

		private void Awake()
		{
			_panels.AddRange(_presetPanels);
			_viewport = ScrollRect.Viewport;
			_content = ScrollRect.Content;
			if (_useInfiniteScrolling)
			{
				ScrollRect.ContentMovementType = LScrollRect.MovementType.Unrestricted;
			}
		}

		private void Start()
		{
			if (NumberOfPanels > 0)
			{
				RebuildLayout();
				SnapPanel(0, instant: true, notifyEvent: false);
			}
		}

		private void OnEnable()
		{
			if (_previousButton != null)
			{
				_previousButton.OnClick += SnapPreviousPanel;
			}
			if (_nextButton != null)
			{
				_nextButton.OnClick += SnapNextPanel;
			}
		}

		private void OnDisable()
		{
			if (_previousButton != null)
			{
				_previousButton.OnClick -= SnapPreviousPanel;
			}
			if (_nextButton != null)
			{
				_nextButton.OnClick -= SnapNextPanel;
			}
		}

		private void Update()
		{
			if (NumberOfPanels != 0)
			{
				UpdateSnapping();
				if (ScrollRect.ContentDisplacementVelocity.magnitude > 0f)
				{
					UpdateOcclusionCulling();
					UpdateInfiniteScrolling();
				}
				UpdateTransitionEffects();
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			IsPressing = true;
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			IsPressing = false;
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			IsTargeted = false;
			TargetPanelIndex = -1;
			SnappedPanelIndex = -1;
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			_releaseSpeed = ScrollRect.ContentDisplacementVelocity.magnitude;
			_releaseDirection = ScrollRect.ContentDisplacementVelocity.normalized;
		}

		private void UpdateSnapping()
		{
			if (ScrollRect.IsDragging)
			{
				return;
			}
			if (IsTargeted)
			{
				if (!IsPressing)
				{
					SnappingTargetPanel(instant: false);
				}
			}
			else if (ScrollRect.ScrollVelocity.magnitude <= _thresholdVelocityToSnap || _thresholdVelocityToSnap == -1f)
			{
				DetermineTargetPanel();
			}
		}

		public void SnapPanel(ILScrollSnapPanel panel)
		{
			SnapPanel(panel, instant: false);
		}

		public void SnapPanel(ILScrollSnapPanel panel, bool instant, bool notifyEvent = true)
		{
			int num = _panels.IndexOf(panel);
			if (num == -1)
			{
				throw new Exception("[LScrollSnap.SnapPanel] 找不到要貼齊的 Panel。");
			}
			SnapPanel(num, instant, notifyEvent);
		}

		public void SnapPanel(int panelIndex)
		{
			SnapPanel(panelIndex, instant: false);
		}

		public void SnapPanel(int panelIndex, bool instant, bool notifyEvent = true)
		{
			if (_panels.Count != 0)
			{
				IsTargeted = true;
				TargetPanelIndex = panelIndex;
				SnappedPanelIndex = -1;
				ILScrollSnapPanel iLScrollSnapPanel = _panels[TargetPanelIndex];
				_targetPosition = -iLScrollSnapPanel.SnapPosition;
				if (instant)
				{
					SnappingTargetPanel(instant: true);
				}
				if (notifyEvent)
				{
					OnPanelTargeted?.Invoke(_panels[TargetPanelIndex]);
					OnPanelTargetedUnityEvent?.Invoke(_panels[TargetPanelIndex]);
				}
			}
		}

		public void SnapPreviousPanel()
		{
			SnapPreviousPanel(instant: false);
		}

		public void SnapPreviousPanel(bool instant, bool notifyEvent = true)
		{
			int nearestPanelIndexFromViewportCenter = GetNearestPanelIndexFromViewportCenter();
			if (nearestPanelIndexFromViewportCenter != 0)
			{
				SnapPanel(nearestPanelIndexFromViewportCenter - 1, instant, notifyEvent);
			}
			else if (_useInfiniteScrolling)
			{
				SnapPanel(NumberOfPanels - 1, instant, notifyEvent);
			}
			else
			{
				SnapPanel(nearestPanelIndexFromViewportCenter, instant, notifyEvent);
			}
		}

		public void SnapNextPanel()
		{
			SnapNextPanel(instant: false);
		}

		public void SnapNextPanel(bool instant, bool notifyEvent = true)
		{
			int nearestPanelIndexFromViewportCenter = GetNearestPanelIndexFromViewportCenter();
			if (nearestPanelIndexFromViewportCenter != NumberOfPanels - 1)
			{
				SnapPanel(nearestPanelIndexFromViewportCenter + 1, instant, notifyEvent);
			}
			else if (_useInfiniteScrolling)
			{
				SnapPanel(0, instant, notifyEvent);
			}
			else
			{
				SnapPanel(nearestPanelIndexFromViewportCenter, instant, notifyEvent);
			}
		}

		public void SnapPanelToCurrentTarget(bool instant, bool notifyEvent = true)
		{
			if (TargetPanelIndex != -1)
			{
				SnapPanel(TargetPanelIndex, instant, notifyEvent);
			}
		}

		public void AddPanel(ILScrollSnapPanel panel, bool setAsContentChild = true, bool rebuildLayout = false)
		{
			_panels.Add(panel);
			if (setAsContentChild)
			{
				panel.SetParent(_content);
			}
			if (rebuildLayout)
			{
				RebuildLayout();
			}
			OnPanelNumberChanged?.Invoke(NumberOfPanels);
		}

		public void InsertPanel(ILScrollSnapPanel panel, int index, bool setAsContentChild = true, bool rebuildLayout = false)
		{
			if (NumberOfPanels != 0 && (index < 0 || index > NumberOfPanels))
			{
				throw new Exception($"[LScrollSnap.Add] Index must be an integer from 0 to {NumberOfPanels}.");
			}
			_panels.Insert(index, panel);
			if (setAsContentChild)
			{
				panel.SetParent(_content, index);
			}
			if (rebuildLayout)
			{
				RebuildLayout();
			}
			OnPanelNumberChanged?.Invoke(NumberOfPanels);
		}

		public void RemovePanel(ILScrollSnapPanel panel, bool rebuildLayout = false)
		{
			_panels.Remove(panel);
			if (rebuildLayout)
			{
				RebuildLayout();
			}
			OnPanelNumberChanged?.Invoke(NumberOfPanels);
		}

		public void RemovePanelAt(int index, bool rebuildLayout = false)
		{
			if (NumberOfPanels == 0)
			{
				throw new Exception("[LScrollSnap.Remove] There are no panels to remove.");
			}
			if (index < 0 || index > NumberOfPanels - 1)
			{
				throw new Exception($"[LScrollSnap.Remove] Index must be an integer from 0 to {NumberOfPanels - 1}.");
			}
			_panels.RemoveAt(index);
			if (rebuildLayout)
			{
				RebuildLayout();
			}
			OnPanelNumberChanged?.Invoke(NumberOfPanels);
		}

		public void ClearPanels(bool rebuildLayout = false)
		{
			_panels.Clear();
			if (rebuildLayout)
			{
				RebuildLayout();
			}
			OnPanelNumberChanged?.Invoke(NumberOfPanels);
		}

		public bool Contains(ILScrollSnapPanel panel)
		{
			return _panels.Contains(panel);
		}

		public int GetPanelIndex(ILScrollSnapPanel panel)
		{
			return _panels.IndexOf(panel);
		}

		private void SnappingTargetPanel(bool instant)
		{
			if (TargetPanelIndex == -1 || SnappedPanelIndex == TargetPanelIndex)
			{
				return;
			}
			if (instant)
			{
				ScrollRect.StopScrollMovement();
				OnSnapped();
				return;
			}
			_content.localPosition = Vector2.Lerp(_content.localPosition, _targetPosition, _snapSpeed * ScrollRect.DeltaTime);
			if (GetPanelOffsetFromViewportCenter(TargetPanelIndex).magnitude < _snapOffsetThreshold)
			{
				OnSnapped();
			}
			void OnSnapped()
			{
				SnappedPanelIndex = TargetPanelIndex;
				_content.localPosition = _targetPosition;
				OnPanelSnapped?.Invoke(_panels[SnappedPanelIndex]);
				OnPanelSnappedUnityEvent?.Invoke(_panels[SnappedPanelIndex]);
			}
		}

		private void DetermineTargetPanel()
		{
			int nearestPanelIndexFromViewportCenter = GetNearestPanelIndexFromViewportCenter();
			Vector2 panelOffsetFromViewportCenter = GetPanelOffsetFromViewportCenter(nearestPanelIndexFromViewportCenter);
			if (_snapTarget == SnapTargetType.Nearest || _releaseSpeed <= _minimumSwipeSpeed)
			{
				SnapPanel(nearestPanelIndexFromViewportCenter);
			}
			else if (_snapTarget == SnapTargetType.Previous)
			{
				if ((_releaseDirection.x < 0f && panelOffsetFromViewportCenter.x > 0f) || (_releaseDirection.y < 0f && panelOffsetFromViewportCenter.y > 0f))
				{
					SnapPreviousPanel();
				}
				else if ((_releaseDirection.x > 0f && panelOffsetFromViewportCenter.x < 0f) || (_releaseDirection.y > 0f && panelOffsetFromViewportCenter.y < 0f))
				{
					SnapNextPanel();
				}
				else
				{
					SnapPanel(nearestPanelIndexFromViewportCenter);
				}
			}
			else if (_snapTarget == SnapTargetType.Next)
			{
				if ((_releaseDirection.x > 0f && panelOffsetFromViewportCenter.x > 0f) || (_releaseDirection.y > 0f && panelOffsetFromViewportCenter.y > 0f))
				{
					SnapPreviousPanel();
				}
				else if ((_releaseDirection.x < 0f && panelOffsetFromViewportCenter.x < 0f) || (_releaseDirection.y < 0f && panelOffsetFromViewportCenter.y < 0f))
				{
					SnapNextPanel();
				}
				else
				{
					SnapPanel(nearestPanelIndexFromViewportCenter);
				}
			}
		}

		private Vector2 GetPanelOffsetFromViewportCenter(int panelIndex)
		{
			return (Vector2)_viewport.InverseTransformPoint(_panels[panelIndex].SnapWorldPosition) - _viewport.rect.center;
		}

		private int GetNearestPanelIndexFromViewportCenter()
		{
			float[] array = new float[NumberOfPanels];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = GetPanelOffsetFromViewportCenter(i).magnitude;
			}
			float num = Mathf.Min(array);
			for (int j = 0; j < array.Length; j++)
			{
				if (num == array[j])
				{
					return j;
				}
			}
			return -1;
		}

		private void UpdateOcclusionCulling()
		{
			if (_useOcclusionCulling)
			{
				for (int i = 0; i < _panels.Count; i++)
				{
					ILScrollSnapPanel iLScrollSnapPanel = _panels[i];
					iLScrollSnapPanel.Activate(Mathf.Abs(GetPanelOffsetFromViewportCenter(i).x) <= _viewport.rect.width / 2f + iLScrollSnapPanel.Size.x && Mathf.Abs(GetPanelOffsetFromViewportCenter(i).y) <= _viewport.rect.height / 2f + iLScrollSnapPanel.Size.y);
				}
			}
		}

		private void UpdateInfiniteScrolling()
		{
			if (!_useInfiniteScrolling || (!ScrollRect.Horizontal && !ScrollRect.Vertical))
			{
				return;
			}
			if (ScrollRect.Horizontal && ScrollRect.Vertical)
			{
				throw new NotSupportedException("[LScrollSnap.UpdateInfiniteScrolling] 目前無限捲動不支援水平和垂直捲動同時啟用。");
			}
			Vector2 zero = Vector2.zero;
			for (int i = 0; i < _panels.Count; i++)
			{
				ILScrollSnapPanel iLScrollSnapPanel = _panels[i];
				if (ScrollRect.Horizontal)
				{
					zero.x = InfiniteScrollingContentSize.x;
					while (GetPanelOffsetFromViewportCenter(i).x > _content.rect.width / 2f)
					{
						iLScrollSnapPanel.SnapPosition -= zero;
					}
					while (GetPanelOffsetFromViewportCenter(i).x < _content.rect.width / -2f)
					{
						iLScrollSnapPanel.SnapPosition += zero;
					}
				}
				else if (ScrollRect.Vertical)
				{
					zero.y = InfiniteScrollingContentSize.y;
					while (GetPanelOffsetFromViewportCenter(i).y > _content.rect.height / 2f)
					{
						iLScrollSnapPanel.SnapPosition -= zero;
					}
					while (GetPanelOffsetFromViewportCenter(i).y < _content.rect.height / -2f)
					{
						iLScrollSnapPanel.SnapPosition += zero;
					}
				}
			}
		}

		private void UpdateTransitionEffects()
		{
			for (int i = 0; i < _panels.Count; i++)
			{
				ILScrollSnapPanel iLScrollSnapPanel = _panels[i];
				if (iLScrollSnapPanel.HasTransition())
				{
					Vector2 panelOffsetFromViewportCenter = GetPanelOffsetFromViewportCenter(i);
					float offsetFromViewportCenter;
					if (!ScrollRect.Horizontal || !ScrollRect.Vertical)
					{
						offsetFromViewportCenter = (ScrollRect.Horizontal ? panelOffsetFromViewportCenter.x : panelOffsetFromViewportCenter.y);
					}
					else
					{
						offsetFromViewportCenter = panelOffsetFromViewportCenter.magnitude;
					}
					iLScrollSnapPanel.OnTransition(offsetFromViewportCenter);
				}
			}
		}

		public void RebuildLayout()
		{
			if (_panelLayoutGroup != null || _contentSizeFitter != null)
			{
				if ((bool)_panelLayoutGroup)
				{
					_panelLayoutGroup.enabled = true;
				}
				if ((bool)_contentSizeFitter)
				{
					_contentSizeFitter.enabled = true;
				}
				LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
				if ((bool)_panelLayoutGroup)
				{
					_panelLayoutGroup.enabled = false;
				}
				if ((bool)_contentSizeFitter)
				{
					_contentSizeFitter.enabled = false;
				}
				ScrollRect.Rebuild(CanvasUpdate.PostLayout);
			}
			if (UseInfiniteScrolling)
			{
				_content.localPosition = new Vector2(_content.localPosition.x % InfiniteScrollingContentSize.x, _content.localPosition.y % InfiniteScrollingContentSize.y);
			}
			UpdateOcclusionCulling();
			UpdateInfiniteScrolling();
		}
	}
}
