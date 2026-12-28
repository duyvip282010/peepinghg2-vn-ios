using System;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Image/Sprite", 0)]
	public class UITransition_Image_Sprite : IUITransition
	{
		public Graphic graphic;

		public Sprite normalSprite;

		public Sprite hightlightedSprite;

		public Sprite pressedSprite;

		public Sprite selectedSprite;

		public Sprite disabledSprite;

		private Sprite toSprite;

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			switch (state)
			{
			case UITranstionState.Normal:
				toSprite = normalSprite;
				break;
			case UITranstionState.Highlighted:
				toSprite = hightlightedSprite;
				break;
			case UITranstionState.Pressed:
				toSprite = pressedSprite;
				break;
			case UITranstionState.Selected:
				toSprite = selectedSprite;
				break;
			case UITranstionState.Disabled:
				toSprite = disabledSprite;
				break;
			}
			((Image)graphic).sprite = toSprite;
		}

		public void KillTransition(bool killAfterCompleted)
		{
		}
	}
}
