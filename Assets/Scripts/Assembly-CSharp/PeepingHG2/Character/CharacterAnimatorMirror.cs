using UnityEngine;

namespace PeepingHG2.Character
{
	public class CharacterAnimatorMirror : MonoBehaviour
	{
		[SerializeField]
		private Animator _source;

		[SerializeField]
		private Animator _target;

		[Header("Bool Parameters")]
		[SerializeField]
		private string _paramMove = "Move";

		[SerializeField]
		private string _paramSit = "Sit";

		[Header("Float Parameters")]
		[SerializeField]
		private string _paramMoveSpeed = "MoveSpeed";

		[SerializeField]
		private string _paramDirectionH = "Direction_Horizontal";

		[SerializeField]
		private string _paramDirectionV = "Direction_Vertical";

		private void LateUpdate()
		{
			if (!(_source == null) && !(_target == null))
			{
				_target.SetBool(_paramMove, _source.GetBool(_paramMove));
				_target.SetBool(_paramSit, _source.GetBool(_paramSit));
				_target.SetFloat(_paramMoveSpeed, _source.GetFloat(_paramMoveSpeed));
				_target.SetFloat(_paramDirectionH, _source.GetFloat(_paramDirectionH));
				_target.SetFloat(_paramDirectionV, _source.GetFloat(_paramDirectionV));
			}
		}
	}
}
