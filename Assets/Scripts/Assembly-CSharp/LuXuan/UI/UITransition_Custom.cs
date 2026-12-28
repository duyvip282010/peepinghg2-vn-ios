using System;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Custom", 0)]
	public class UITransition_Custom : IUITransition
	{
		public UITransitionCustomController customController;

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			customController.DoTransition(selectable, state, instant);
		}

		public void KillTransition(bool killAfterCompleted)
		{
			customController.KillTransition(killAfterCompleted);
		}
	}
}
