using System;
using System.Collections.Generic;
using R3;
using UnityEngine;

namespace LuXuan.UI
{
	[RequireComponent(typeof(LScrollRect))]
	public class ScrollRectScrollingNeededDetector : MonoBehaviour
	{
		[Tooltip("是否在 Start 時就偵測？開啟後會持續更新偵測。如果想省效能可以關閉，並自行控管何時要偵測。")]
		[SerializeField]
		private bool _detectOnStart = true;

		[Tooltip("靠近邊緣時，需要在多少範圍內就可以偵測到。建議不要設成 0，因為有時會很難精準地停在最邊緣的數值上。")]
		[SerializeField]
		private float _edgeDetectRange = 0.01f;

		[SerializeField]
		private ScrollRectScrollingNeededReactor[] _presetReactors;

		private IDisposable _detectDisposable;

		private LScrollRect _scrollRect;

		private readonly List<IScrollRectScrollingNeededReactor> _reactors = new List<IScrollRectScrollingNeededReactor>();

		private IScrollRectScrollingNeededReactor _reactorCache;

		public bool AutoDetectOnStart
		{
			get
			{
				return _detectOnStart;
			}
			set
			{
				_detectOnStart = value;
			}
		}

		public float EdgeDetectRange
		{
			get
			{
				return _edgeDetectRange;
			}
			set
			{
				_edgeDetectRange = value;
			}
		}

		public bool IsDetecting { get; private set; }

		public bool IsScrollingNeeded
		{
			get
			{
				if (!ScrollRect.IsHorizontalScrollingNeeded)
				{
					return ScrollRect.IsVerticalScrollingNeeded;
				}
				return true;
			}
		}

		public bool IsHorizontalScrollingNeeded => ScrollRect.IsHorizontalScrollingNeeded;

		public bool IsVerticalScrollingNeeded => ScrollRect.IsVerticalScrollingNeeded;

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
			if (_presetReactors != null)
			{
				ScrollRectScrollingNeededReactor[] presetReactors = _presetReactors;
				foreach (ScrollRectScrollingNeededReactor reactor in presetReactors)
				{
					AddReactor(reactor);
				}
			}
		}

		private void Start()
		{
			if (_detectOnStart)
			{
				StartDetect();
			}
		}

		public void StartDetect()
		{
			IsDetecting = true;
			_detectDisposable?.Dispose();
			_detectDisposable = Observable.EveryUpdate(UnityFrameProvider.PostLateUpdate).Subscribe((Unit _) =>
			{
				UpdateReactors();
			}).AddTo(this);
		}

		public void StopDetect()
		{
			IsDetecting = false;
			_detectDisposable?.Dispose();
		}

		public void AddReactor(IScrollRectScrollingNeededReactor reactor)
		{
			if (!_reactors.Contains(reactor))
			{
				_reactors.Add(reactor);
			}
		}

		public void AddReactorRange(IEnumerable<IScrollRectScrollingNeededReactor> reactors)
		{
			foreach (IScrollRectScrollingNeededReactor reactor in reactors)
			{
				AddReactor(reactor);
			}
		}

		public void RemoveReactor(IScrollRectScrollingNeededReactor reactor)
		{
			if (_reactors.Contains(reactor))
			{
				_reactors.Remove(reactor);
			}
		}

		public void RemoveReactorRange(IEnumerable<IScrollRectScrollingNeededReactor> reactors)
		{
			foreach (IScrollRectScrollingNeededReactor reactor in reactors)
			{
				RemoveReactor(reactor);
			}
		}

		public void ClearReactors()
		{
			_reactors.Clear();
		}

		public void UpdateReactors()
		{
			for (int i = 0; i < _reactors.Count; i++)
			{
				_reactorCache = _reactors[i];
				if (_reactorCache.ReactHorizontal)
				{
					if (IsHorizontalScrollingNeeded)
					{
						if (ScrollRect.HorizontalNormalizedPosition <= _edgeDetectRange)
						{
							_reactorCache.OnScrollToHorizontalLeftmost(ScrollRect.NormalizedPosition);
						}
						else if (ScrollRect.HorizontalNormalizedPosition >= 1f - _edgeDetectRange)
						{
							_reactorCache.OnScrollToHorizontalRightmost(ScrollRect.NormalizedPosition);
						}
						else
						{
							_reactorCache.OnScrollToHorizontalMiddle(ScrollRect.NormalizedPosition);
						}
					}
					else
					{
						_reactorCache.OnHorizontalScrollingNoNeeded();
					}
				}
				if (!_reactorCache.ReactVertical)
				{
					continue;
				}
				if (IsVerticalScrollingNeeded)
				{
					if (ScrollRect.VerticalNormalizedPosition <= _edgeDetectRange)
					{
						_reactorCache.OnScrollToVerticalBottom(ScrollRect.NormalizedPosition);
					}
					else if (ScrollRect.VerticalNormalizedPosition >= 1f - _edgeDetectRange)
					{
						_reactorCache.OnScrollToVerticalTop(ScrollRect.NormalizedPosition);
					}
					else
					{
						_reactorCache.OnScrollToVerticalMiddle(ScrollRect.NormalizedPosition);
					}
				}
				else
				{
					_reactorCache.OnVerticalScrollingNoNeeded();
				}
			}
		}
	}
}
