using System;
using UnityEngine;

namespace LuXuan.Character
{
	public abstract class CharacterSMB<TEnumID> : StateMachineBehaviour where TEnumID : struct, Enum
	{
		private ICharacter _character;

		public sealed override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateEnter(animator, stateInfo, layerIndex);
			if (ValidateCharacter(animator))
			{
				OnStateEnter_Character(_character, animator, stateInfo, layerIndex);
			}
		}

		public sealed override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateExit(animator, stateInfo, layerIndex);
			if (ValidateCharacter(animator))
			{
				OnStateExit_Character(_character, animator, stateInfo, layerIndex);
			}
		}

		public sealed override void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateIK(animator, stateInfo, layerIndex);
			if (ValidateCharacter(animator))
			{
				OnStateIK_Character(_character, animator, stateInfo, layerIndex);
			}
		}

		public sealed override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateMove(animator, stateInfo, layerIndex);
			if (ValidateCharacter(animator))
			{
				OnStateMove_Character(_character, animator, stateInfo, layerIndex);
			}
		}

		public sealed override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateUpdate(animator, stateInfo, layerIndex);
			if (ValidateCharacter(animator))
			{
				OnStateUpdate_Character(_character, animator, stateInfo, layerIndex);
			}
		}

		public bool ValidateCharacter(Animator animator)
		{
			if (_character == null)
			{
				_character = animator.GetComponent<CharacterView_Mono>().GetModel();
				if (_character == null)
				{
					PPLog.Error($"[CharacterSMB] 在 Animator 所在的物件上找不到組件[{_character}]，請檢查是否設置有誤！");
					return false;
				}
			}
			return true;
		}

		protected abstract TEnumID GetCharacterState();

		public virtual void OnStateEnter_Character(ICharacter character, Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
		{
			character.EnterState(GetCharacterState());
		}

		public virtual void OnStateExit_Character(ICharacter character, Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
		{
			character.ExitState(GetCharacterState());
		}

		public virtual void OnStateIK_Character(ICharacter character, Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
		{
		}

		public virtual void OnStateMove_Character(ICharacter character, Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
		{
		}

		public virtual void OnStateUpdate_Character(ICharacter character, Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
		{
			character.ExecuteState(GetCharacterState());
		}
	}
}
