namespace LuXuan.Character
{
	public interface ICharacterState
	{
		void Reset();

		void Enter();

		void Execute();

		void Exit();
	}
}
