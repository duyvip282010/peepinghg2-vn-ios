using System;
using System.Collections.Generic;
using LuXuan.Character;

namespace PeepingHG2.Character
{
	public class Character_Protagonist : ICharacter
	{
		private readonly CharacterID _id;

		private readonly string _name;

		private ICharacterState _state;

		private readonly Dictionary<Enum, ICharacterState> _stateDic = new Dictionary<Enum, ICharacterState>();

		public CharacterID ID => _id;

		public string Name => _name;

		public ICharacterState State => _state;

		public event Action<ICharacterState> OnEnterState;

		public event Action<ICharacterState> OnExecuteState;

		public event Action<ICharacterState> OnExitState;

		public Character_Protagonist(CharacterID id, string name)
		{
			_id = id;
			_name = name;
			_stateDic[CharacterStateID_Protagonist.Idle] = new CharacterState_Idle();
			_stateDic[CharacterStateID_Protagonist.Move] = new CharacterState_Move();
		}

		public void ResetState()
		{
			_state = _stateDic[CharacterStateID_Protagonist.Idle];
			_state.Reset();
		}

		public void EnterState(Enum stateID)
		{
			_state = _stateDic[stateID];
			_state.Enter();
			OnEnterState?.Invoke(_state);
		}

		public void ExecuteState(Enum stateID)
		{
			_state = _stateDic[stateID];
			_state.Execute();
			OnExecuteState?.Invoke(_state);
		}

		public void ExitState(Enum stateID)
		{
			_state = _stateDic[stateID];
			_state.Exit();
			OnExitState?.Invoke(_state);
		}
	}
}
