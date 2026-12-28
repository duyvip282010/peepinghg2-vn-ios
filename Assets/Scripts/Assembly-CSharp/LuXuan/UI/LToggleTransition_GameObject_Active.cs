using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("GameObject/Active", 0)]
	public class LToggleTransition_GameObject_Active : IToggleTransition
	{
		public GameObject gameObject;

		public bool onActive;

		public bool offActive = true;

		public bool hoverOnActive;

		public bool hoverOffActive = true;

		public bool disabledOnActive;

		[FormerlySerializedAs("disabledActive")]
		public bool disabledOffActive;

		[Tooltip("要不要在按住時切換？關掉時按住維持原本畫面（舊資料預設）。")]
		public bool usePressed;

		public bool pressedOnActive;

		public bool pressedOffActive;

		private bool toActive;

		public void DoTransition(ToggleTranstionState state, bool instant)
		{
			switch (state)
			{
			case ToggleTranstionState.On:
				toActive = onActive;
				break;
			case ToggleTranstionState.Off:
				toActive = offActive;
				break;
			case ToggleTranstionState.HoverOn:
				toActive = hoverOnActive;
				break;
			case ToggleTranstionState.HoverOff:
				toActive = hoverOffActive;
				break;
			case ToggleTranstionState.DisabledOn:
				toActive = disabledOnActive;
				break;
			case ToggleTranstionState.DisabledOff:
				toActive = disabledOffActive;
				break;
			case ToggleTranstionState.PressedOn:
				if (!usePressed)
				{
					return;
				}
				toActive = pressedOnActive;
				break;
			case ToggleTranstionState.PressedOff:
				if (!usePressed)
				{
					return;
				}
				toActive = pressedOffActive;
				break;
			}
			if (gameObject.activeSelf != toActive)
			{
				gameObject.SetActive(toActive);
			}
		}

		public void KillTransition(bool killAfterCompleted)
		{
		}
	}
}
