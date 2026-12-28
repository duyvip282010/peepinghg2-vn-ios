namespace LuXuan.UI
{
	public interface IUITransition
	{
		void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant);

		void KillTransition(bool killAfterCompleted);
	}
}
