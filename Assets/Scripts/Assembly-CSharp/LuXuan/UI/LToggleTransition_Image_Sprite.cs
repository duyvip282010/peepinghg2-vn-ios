using System;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Image/Sprite", 0)]
	public class LToggleTransition_Image_Sprite : IToggleTransition
	{
		public Graphic graphic;

		public Sprite onSprite;

		public Sprite offSprite;

		public Sprite hoverOnSprite;

		public Sprite hoverOffSprite;

		public Sprite disabledSprite;

		[Tooltip("（選填）按住時的圖，沒設就按住不換圖。")]
		public Sprite pressedOnSprite;

		[Tooltip("（選填）按住時的圖，沒設就按住不換圖。")]
		public Sprite pressedOffSprite;

		private Sprite toSprite;

		public void DoTransition(ToggleTranstionState state, bool instant)
		{
			switch (state)
			{
			case ToggleTranstionState.On:
				toSprite = onSprite;
				break;
			case ToggleTranstionState.Off:
				toSprite = offSprite;
				break;
			case ToggleTranstionState.HoverOn:
				toSprite = ((hoverOnSprite != null) ? hoverOnSprite : onSprite);
				break;
			case ToggleTranstionState.HoverOff:
				toSprite = ((hoverOffSprite != null) ? hoverOffSprite : offSprite);
				break;
			case ToggleTranstionState.DisabledOn:
			case ToggleTranstionState.DisabledOff:
				toSprite = ((disabledSprite != null) ? disabledSprite : offSprite);
				break;
			case ToggleTranstionState.PressedOn:
				if (pressedOnSprite == null)
				{
					return;
				}
				toSprite = pressedOnSprite;
				break;
			case ToggleTranstionState.PressedOff:
				if (pressedOffSprite == null)
				{
					return;
				}
				toSprite = pressedOffSprite;
				break;
			}
			((Image)graphic).sprite = toSprite;
		}

		public void KillTransition(bool killAfterCompleted)
		{
		}
	}
}
