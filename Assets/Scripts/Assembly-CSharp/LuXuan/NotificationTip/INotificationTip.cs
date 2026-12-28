using System;
using UnityEngine;

namespace LuXuan.NotificationTip
{
	public interface INotificationTip
	{
		event Action<NotificationTipParams> OnAdded;

		event Action OnClear;

		void Add(NotificationTipTabStyle tabStyle, string message, bool isStackable = false, int stackNumbers = 1, int stackLimit = 999);

		void Add(NotificationTipTabStyle tabStyle, string message, Sprite sprite, bool isStackable = false, int stackNumbers = 1, int stackLimit = 999);

		void Add(NotificationTipTabStyle tabStyle, string stackId, Func<int, string> messageBuilder, int stackNumbers = 1, int stackLimit = 999, Sprite sprite = null);

		void Add(NotificationTipParams tParams);

		void Clear();
	}
}
