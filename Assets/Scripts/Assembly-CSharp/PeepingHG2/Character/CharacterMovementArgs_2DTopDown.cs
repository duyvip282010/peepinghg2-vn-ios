using System;

namespace PeepingHG2.Character
{
	[Serializable]
	public struct CharacterMovementArgs_2DTopDown
	{
		public float Speed;

		public string AnimationBoolName_Move;

		public string AnimationFloatName_MoveSpeed;

		public string AnimationFloatName_Direction_Horizontal;

		public string AnimationFloatName_Direction_Vertical;

		public float AnimationFloatDeadZone_Min;

		public CharacterMovementArgs_2DTopDown(float speed, string animationBoolName_Move, string animationFloatName_MoveSpeed, string animationFloatName_Direction_Horizontal, string animationFloatName_Direction_Vertical, float animationFloatDeadZone_Min)
		{
			Speed = speed;
			AnimationBoolName_Move = animationBoolName_Move;
			AnimationFloatName_MoveSpeed = animationFloatName_MoveSpeed;
			AnimationFloatName_Direction_Horizontal = animationFloatName_Direction_Horizontal;
			AnimationFloatName_Direction_Vertical = animationFloatName_Direction_Vertical;
			AnimationFloatDeadZone_Min = animationFloatDeadZone_Min;
		}
	}
}
