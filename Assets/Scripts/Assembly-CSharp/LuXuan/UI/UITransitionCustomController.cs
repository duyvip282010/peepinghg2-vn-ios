using UnityEngine;

namespace LuXuan.UI
{
	public abstract class UITransitionCustomController : MonoBehaviour
	{
		public abstract void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant);

		public abstract void KillTransition(bool killAfterCompleted);
	}
}
