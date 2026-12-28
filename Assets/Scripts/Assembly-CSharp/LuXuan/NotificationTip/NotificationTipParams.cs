using System;
using LuXuan.Localization;
using UnityEngine;

namespace LuXuan.NotificationTip
{
	public readonly struct NotificationTipParams : IEquatable<NotificationTipParams>
	{
		public readonly NotificationTipTabStyle TabStyle;

		public readonly LocalizedTextProperty LocalizedMessage;

		public readonly Sprite Icon;

		public readonly bool IsStackable;

		public readonly int StackNumbers;

		public readonly int StackLimit;

		public readonly string StackId;

		public readonly Func<int, string> MessageBuilder;

		public NotificationTipParams(NotificationTipTabStyle tabStyle, LocalizedTextProperty localizedMessage, Sprite icon, bool isStackable, int stackNumbers, int stackLimit)
			: this(tabStyle, localizedMessage, icon, isStackable, stackNumbers, stackLimit, null, null)
		{
		}

		public NotificationTipParams(NotificationTipTabStyle tabStyle, LocalizedTextProperty localizedMessage, Sprite icon, bool isStackable, int stackNumbers, int stackLimit, string stackId, Func<int, string> messageBuilder)
		{
			TabStyle = tabStyle;
			LocalizedMessage = localizedMessage;
			Icon = icon;
			IsStackable = isStackable;
			StackNumbers = stackNumbers;
			StackLimit = stackLimit;
			StackId = stackId;
			MessageBuilder = messageBuilder;
		}

		public override bool Equals(object obj)
		{
			if (obj is NotificationTipParams other)
			{
				return Equals(other);
			}
			return false;
		}

		public bool Equals(NotificationTipParams other)
		{
			if (TabStyle == other.TabStyle && LocalizedMessage == other.LocalizedMessage && Icon == other.Icon && IsStackable == other.IsStackable && StackNumbers == other.StackNumbers && StackLimit == other.StackLimit && StackId == other.StackId)
			{
				return MessageBuilder == other.MessageBuilder;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(TabStyle, LocalizedMessage, Icon, IsStackable, StackNumbers, StackLimit, StackId, MessageBuilder);
		}

		public bool IsSame(NotificationTipParams other)
		{
			if (TabStyle != other.TabStyle)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(StackId) || !string.IsNullOrEmpty(other.StackId))
			{
				if (StackId == other.StackId && IsStackable == other.IsStackable)
				{
					return StackLimit == other.StackLimit;
				}
				return false;
			}
			if (LocalizedMessage.Text == other.LocalizedMessage.Text && CompareSpriteByName(Icon, other.Icon) && IsStackable == other.IsStackable)
			{
				return StackLimit == other.StackLimit;
			}
			return false;
			static bool CompareSpriteByName(Sprite a, Sprite b)
			{
				if (!a && !b)
				{
					return true;
				}
				if (!a || !b)
				{
					return false;
				}
				return a.name == b.name;
			}
		}
	}
}
