using System;

namespace LuXuan.Character
{
	public interface ICharacter
	{
		CharacterID ID { get; }

		string Name { get; }

		ICharacterState State { get; }

		event Action<ICharacterState> OnEnterState;

		event Action<ICharacterState> OnExecuteState;

		event Action<ICharacterState> OnExitState;

		void ResetState();

		void EnterState(Enum state);

		void ExecuteState(Enum state);

		void ExitState(Enum state);
	}
}
