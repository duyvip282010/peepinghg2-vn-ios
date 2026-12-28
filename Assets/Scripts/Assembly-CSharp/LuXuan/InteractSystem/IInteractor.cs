namespace LuXuan.InteractSystem
{
	public interface IInteractor
	{
		bool IsInteractable { get; }

		bool ContainsInteractionBehavior(IInteractionBehavior behavior);
	}
}
