namespace LuXuan.UI
{
	public interface IToggleTransition
	{
		void DoTransition(ToggleTranstionState state, bool instant);

		void KillTransition(bool killAfterCompleted);
	}
}
