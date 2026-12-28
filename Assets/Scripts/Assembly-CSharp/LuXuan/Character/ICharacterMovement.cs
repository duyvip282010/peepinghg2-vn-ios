using System;
using UnityEngine;

namespace LuXuan.Character
{
	public interface ICharacterMovement : ICharacterModule, IDisposable
	{
		Vector3 Position { get; }

		Vector3 MoveDirection { get; }

		void SetPosition(Vector3 position);

		void SetFacingDirection(Vector3 direction);

		void Move(Vector3 moveVector);

		void StopMove();

		void StartUpdateMovement();

		void StopUpdateMovement();
	}
}
