using System;
using UnityEngine;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("GameObject/Active", 0)]
	public class UITransition_GameObject_Active : IUITransition
	{
		public GameObject gameObject;

		public bool normalActive;

		public bool hightlightedActive = true;

		public bool pressedActive = true;

		public bool selectedActive = true;

		public bool disabledActive;

		private bool toActive;

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			switch (state)
			{
			case UITranstionState.Normal:
				toActive = normalActive;
				break;
			case UITranstionState.Highlighted:
				toActive = hightlightedActive;
				break;
			case UITranstionState.Pressed:
				toActive = pressedActive;
				break;
			case UITranstionState.Selected:
				toActive = selectedActive;
				break;
			case UITranstionState.Disabled:
				toActive = disabledActive;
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
