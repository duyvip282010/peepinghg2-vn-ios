using System;
using LuXuan.Character;
using LuXuan.Math;
using R3;
using UnityEngine;

namespace PeepingHG2.Character
{
	public class CharacterMovement_2DTopDown : ICharacterMovement, ICharacterModule, IDisposable
	{
		public float Speed = 5f;

		public float SpeedMultiplier = 1f;

		public string AnimationBoolName_Sit = "Sit";

		public string AnimationBoolName_Move = "Move";

		public string AnimationFloatName_MoveSpeed = "MoveSpeed";

		public string AnimationFloatName_Direction_Horizontal = "Direction_Horizontal";

		public string AnimationFloatName_Direction_Vertical = "Direction_Vertical";

		public float AnimationFloatDeadZone_Min = 0.1f;

		private readonly Transform _transform;

		private readonly Animator _animator;

		private readonly Rigidbody2D _rigidbody;

		private readonly IDisposable _updateDisposable;

		public bool IsUpdateMoving { get; private set; }

		public Vector3 Position => _transform.position;

		public Vector3 MoveDirection { get; private set; }

		public CharacterMovement_2DTopDown(Transform transform, Animator animator, Rigidbody2D rigidbody, CharacterMovementArgs_2DTopDown args)
		{
			_transform = transform;
			_animator = animator;
			_rigidbody = rigidbody;
			Speed = args.Speed;
			AnimationBoolName_Move = args.AnimationBoolName_Move;
			AnimationFloatName_MoveSpeed = args.AnimationFloatName_MoveSpeed;
			AnimationFloatName_Direction_Horizontal = args.AnimationFloatName_Direction_Horizontal;
			AnimationFloatName_Direction_Vertical = args.AnimationFloatName_Direction_Vertical;
			AnimationFloatDeadZone_Min = args.AnimationFloatDeadZone_Min;
			_updateDisposable = Observable.EveryUpdate(UnityFrameProvider.FixedUpdate).Subscribe((Unit _) =>
			{
				OnFixedUpdate();
			});
		}

		public void Dispose()
		{
			_updateDisposable.Dispose();
		}

		public void Move(Vector3 moveVector)
		{
			moveVector = moveVector.Remap(-1f, 1f, -1f, 1f);
			float num = Mathf.Abs(moveVector.magnitude);
			if (AnimationFloatDeadZone_Min < num)
			{
				SetMoveAnimation(isMoving: true);
				SetFacingDirection(moveVector);
			}
			else
			{
				SetMoveAnimation(isMoving: false);
			}
			MoveDirection = moveVector;
		}

		public void StopMove()
		{
			Move(Vector3.zero);
		}

		private void SetMoveAnimation(bool isMoving)
		{
			if (_animator.GetBool(AnimationBoolName_Move) != isMoving)
			{
				_animator.SetBool(AnimationBoolName_Move, isMoving);
			}
			if (_animator.GetBool(AnimationBoolName_Sit) & isMoving)
			{
				_animator.SetBool(AnimationBoolName_Sit, value: false);
			}
		}

		public void SetPosition(Vector3 position)
		{
			_transform.position = (Vector2)position;
		}

		public void SetFacingDirection(Vector3 direction)
		{
			_animator.SetFloat(AnimationFloatName_Direction_Horizontal, direction.x);
			_animator.SetFloat(AnimationFloatName_Direction_Vertical, direction.y);
		}

		public void StartUpdateMovement()
		{
			IsUpdateMoving = true;
		}

		public void StopUpdateMovement()
		{
			IsUpdateMoving = false;
			MovementUpdate(Vector2.zero);
		}

		private void OnFixedUpdate()
		{
			if (IsUpdateMoving)
			{
				MovementUpdate(MoveDirection);
			}
		}

		private void MovementUpdate(Vector3 moveVector)
		{
			float num = Speed * SpeedMultiplier;
			moveVector *= num;
			_animator.SetFloat(AnimationFloatName_MoveSpeed, MathHelper.Remap(moveVector.magnitude, 0f, num, 0.5f, 1f) * SpeedMultiplier);
			_rigidbody.MovePosition(_rigidbody.position + (Vector2)(moveVector * Time.fixedDeltaTime));
		}
	}
}
