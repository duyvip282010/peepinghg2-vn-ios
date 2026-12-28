using System.Collections.Generic;
using LuXuan.Localization;
using UnityEngine;

namespace LuXuan.NotificationTip
{
	public class NotificationTipUI : MonoBehaviour, INotificationTipUI
	{
		public enum TabQueueDirection
		{
			Down = 0,
			Up = 1
		}

		private class TabOrderComparer : IComparer<INotificationTipTab>
		{
			public int Compare(INotificationTipTab x, INotificationTipTab y)
			{
				if ((x.IsShowing || x.IsShowed) && (y.IsShowing || y.IsShowed))
				{
					return y.ShowingTime.CompareTo(x.ShowingTime);
				}
				if (x.IsShowing || x.IsShowed)
				{
					return -1;
				}
				if (y.IsShowing || y.IsShowed)
				{
					return 1;
				}
				return 0;
			}
		}

		[Tooltip("標籤的模板。")]
		[SerializeField]
		private NotificationTipTab _tabTemplate;

		[Tooltip("標籤所在的母群組。")]
		[SerializeField]
		private RectTransform _tabParent;

		[Tooltip("標籤顯示的上限，超過的部分會排隊等現在顯示的消失後再顯示。")]
		[SerializeField]
		private int _tabShownLimit = 5;

		[Tooltip("標籤顯示多久。")]
		[SerializeField]
		private float _tabShowDuration = 5f;

		[Tooltip("標籤的隊伍方向是往下還是往上。")]
		[SerializeField]
		private TabQueueDirection _tabQueueDirection;

		[Tooltip("標籤彼此的間隔。")]
		[SerializeField]
		private float _tabInterval = 5f;

		[Tooltip("標籤移動時需要多久。")]
		[SerializeField]
		private float _tabMoveDuration = 0.25f;

		[Tooltip("標籤移動時是否要切齊整數做移動。")]
		[SerializeField]
		private bool _tabMoveSnapping;

		private readonly Queue<NotificationTipParams> _currentQueue = new Queue<NotificationTipParams>();

		private readonly List<INotificationTipTab> _tabs = new List<INotificationTipTab>();

		private readonly List<INotificationTipTab> _tabOrders = new List<INotificationTipTab>();

		private readonly TabOrderComparer _tabOrderComparer = new TabOrderComparer();

		private readonly List<Vector2> _tabPositions = new List<Vector2>();

		private float _tabTemplateHeight;

		private ILocalizationService _localizationService;

		private INotificationTip _tip;

		private void Awake()
		{
			_tabTemplateHeight = _tabTemplate.GetComponent<RectTransform>().rect.height;
			for (int i = 0; i < _tabShownLimit; i++)
			{
				NotificationTipTab notificationTipTab = Object.Instantiate(_tabTemplate, _tabParent);
				notificationTipTab.name = $"{_tabTemplate.name} ({i.ToString()})";
				_tabs.Add(notificationTipTab);
				_tabOrders.Add(notificationTipTab);
				float y = ((_tabQueueDirection == TabQueueDirection.Down) ? (_tabParent.rect.height / 2f - _tabTemplateHeight / 2f - (float)i * _tabTemplateHeight - (float)i * _tabInterval) : (0f - _tabParent.rect.height / 2f + _tabTemplateHeight / 2f + (float)i * _tabTemplateHeight + (float)i * _tabInterval));
				_tabPositions.Add(new Vector2(0f, y));
			}
			foreach (INotificationTipTab tab in _tabs)
			{
				tab.OnHid += OnTabHid;
			}
		}

		private void OnDestroy()
		{
			foreach (INotificationTipTab tab in _tabs)
			{
				tab.OnHid -= OnTabHid;
			}
			if (_tip != null)
			{
				_tip.OnAdded -= AddTab;
				_tip.OnClear -= ClearTab;
			}
		}

		public void Init(INotificationTip tip)
		{
			if (_tip != null)
			{
				_tip.OnAdded -= AddTab;
				_tip.OnClear -= ClearTab;
			}
			_tip = tip;
			_tip.OnAdded += AddTab;
			_tip.OnClear += ClearTab;
		}

		private void OnTabHid()
		{
			if (_currentQueue.Count > 0)
			{
				ShowTab(GetIdleTab(), _currentQueue.Dequeue());
			}
			else
			{
				RepositionTabs();
			}
		}

		public void SetLocalizationService(ILocalizationService localizationService)
		{
			_localizationService = localizationService;
		}

		public void AddTab(NotificationTipParams tParams)
		{
			if (tParams.IsStackable)
			{
				foreach (INotificationTipTab tab in _tabs)
				{
					if (tab.IsStackable() && tParams.IsSame(tab.CurrentParams))
					{
						tab.AddStack(tParams.StackNumbers);
						tab.SetDuration(_tabShowDuration);
						return;
					}
				}
			}
			INotificationTipTab idleTab = GetIdleTab();
			if (idleTab != null)
			{
				ShowTab(idleTab, tParams);
			}
			else
			{
				_currentQueue.Enqueue(tParams);
			}
		}

		public void ClearTab()
		{
			_currentQueue.Clear();
			for (int i = 0; i < _tabShownLimit; i++)
			{
				_tabs[i].Hide();
			}
		}

		private INotificationTipTab GetIdleTab()
		{
			foreach (INotificationTipTab tab in _tabs)
			{
				if (tab.IsIdle())
				{
					return tab;
				}
			}
			return null;
		}

		private void ShowTab(INotificationTipTab tab, NotificationTipParams tPararms)
		{
			if (tab != null)
			{
				tab.Show(_localizationService, tPararms, _tabShowDuration);
				RepositionTabs(tab);
			}
		}

		private void RepositionTabs(INotificationTipTab instantMoveTab = null)
		{
			_tabOrders.Sort(_tabOrderComparer);
			for (int i = 0; i < _tabOrders.Count; i++)
			{
				INotificationTipTab notificationTipTab = _tabOrders[i];
				if (instantMoveTab != null && notificationTipTab == instantMoveTab)
				{
					notificationTipTab.Move(_tabPositions[i], 0f, _tabMoveSnapping);
				}
				else if (notificationTipTab.IsShowing || notificationTipTab.IsShowed)
				{
					notificationTipTab.Move(_tabPositions[i], _tabMoveDuration, _tabMoveSnapping);
				}
			}
		}
	}
}
