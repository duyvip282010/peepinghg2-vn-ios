using System;
using LuXuan.Localization;
using UnityEngine;

namespace LuXuan.NotificationTip
{
	public sealed class NotificationTip : INotificationTip
	{
		public event Action<NotificationTipParams> OnAdded;

		public event Action OnClear;

		public void Add(NotificationTipTabStyle tabStyle, string message, bool isStackable = false, int stackNumbers = 1, int stackLimit = 999)
		{
			Add(new NotificationTipParams(tabStyle, new LocalizedTextProperty(message, null), null, isStackable, stackNumbers, stackLimit));
		}

		public void Add(NotificationTipTabStyle tabStyle, string message, Sprite sprite, bool isStackable = false, int stackNumbers = 1, int stackLimit = 999)
		{
			Add(new NotificationTipParams(tabStyle, new LocalizedTextProperty(message, null), sprite, isStackable, stackNumbers, stackLimit));
		}

		public void Add(NotificationTipTabStyle tabStyle, string stackId, Func<int, string> messageBuilder, int stackNumbers = 1, int stackLimit = 999, Sprite sprite = null)
		{
			Add(new NotificationTipParams(tabStyle, new LocalizedTextProperty(messageBuilder(stackNumbers), null), sprite, isStackable: true, stackNumbers, stackLimit, stackId, messageBuilder));
		}

		public void Add(NotificationTipParams tParams)
		{
			OnAdded?.Invoke(tParams);
		}

		public void Clear()
		{
			OnClear?.Invoke();
		}
	}
}
