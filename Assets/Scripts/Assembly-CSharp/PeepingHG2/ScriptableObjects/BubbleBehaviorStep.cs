using System;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.ScriptableObjects
{
	[Serializable]
	public class BubbleBehaviorStep
	{
		public BubbleBehaviorType Type;

		public float Duration;

		public LocalizedString TextContent;

		public Sprite EmojiSprite;
	}
}
