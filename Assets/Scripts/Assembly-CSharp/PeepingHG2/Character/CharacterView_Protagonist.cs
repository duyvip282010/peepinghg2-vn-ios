using System;
using System.Collections.Generic;
using Common.Utilities;
using LuXuan.Character;
using LuXuan.InteractSystem;
using Pathfinding;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PeepingHG2.Character
{
	public class CharacterView_Protagonist : CharacterView_Mono, IInteractor, IPathfinder
	{
		public enum ProtagonistFacingDirection
		{
			None = 0,
			Up = 1,
			Down = 2,
			Left = 3,
			Right = 4
		}

		[SerializeField]
		private Seeker _seeker;

		[SerializeField]
		private CharacterMovementArgs_2DTopDown _movementArgs;

		[Header("Ai 路徑相關設定")]
		[SerializeField]
		private float _nextWaypointDistance = 0.1f;

		[SerializeField]
		private float _reachDistance = 0.1f;

		[SerializeField]
		private Transform m_BubbleAnchor;

		private readonly HashSet<IInteractionBehavior> _currentInteractionBehaviors = new HashSet<IInteractionBehavior>();

		private InputAction _moveInputAction;

		private InputAction _pointAndClickInputAction;

		public Transform BubbleAnchor => m_BubbleAnchor;

		public bool IsControllable { get; private set; } = true;

		public bool IsInteractable { get; private set; } = true;

		public ICharacterMovement Movement { get; private set; }

		public CharacterPathfinding_2DTopDown MoveAI { get; private set; }

		public event Action<bool> OnControllableChanged;

		public void SetMoveSpeedMultiplier(float multiplier)
		{
			if (Movement is CharacterMovement_2DTopDown characterMovement_2DTopDown)
			{
				characterMovement_2DTopDown.SpeedMultiplier = multiplier;
			}
		}

		protected override void Reset()
		{
			base.Reset();
			_movementArgs = new CharacterMovementArgs_2DTopDown(5f, "Move", "MoveSpeed", "Direction_Horizontal", "Direction_Vertical", 0.1f);
		}

		protected override void Awake()
		{
			base.Awake();
			Movement = new CharacterMovement_2DTopDown(RootTrans, Animator, Rigidbody, _movementArgs);
			MoveAI = new CharacterPathfinding_2DTopDown(Movement, _seeker, _nextWaypointDistance, _reachDistance);
			_moveInputAction = InputSystem.actions.FindAction("Move");
			_moveInputAction.started += OnInputActionStarted_Move;
			_moveInputAction.performed += OnInputActionPerformed_Move;
			_moveInputAction.canceled += OnInputActionCanceled_Move;
			_pointAndClickInputAction = InputSystem.actions.FindAction("Interact");
			_pointAndClickInputAction.started += OnInputActionStarted_PointAndClick;
			_pointAndClickInputAction.canceled += OnInputActionCanceled_PointAndClick;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			Movement.Dispose();
			MoveAI.Dispose();
			_moveInputAction.started -= OnInputActionStarted_Move;
			_moveInputAction.performed -= OnInputActionPerformed_Move;
			_moveInputAction.canceled -= OnInputActionCanceled_Move;
			_pointAndClickInputAction.started -= OnInputActionStarted_PointAndClick;
			_pointAndClickInputAction.canceled -= OnInputActionCanceled_PointAndClick;
		}

		public void SetControllable(bool controllable)
		{
			bool flag = controllable && gameObject.activeSelf;
			if (flag != IsControllable)
			{
				IsControllable = flag;
				if (!flag)
				{
					StopMove();
				}
				OnControllableChanged?.Invoke(flag);
			}
		}

		private void OnInputActionStarted_Move(InputAction.CallbackContext obj)
		{
			if (IsControllable)
			{
				_currentInteractionBehaviors.Add(new InteractionBehavior_Input("Move"));
			}
		}

		private void OnInputActionPerformed_Move(InputAction.CallbackContext obj)
		{
			if (IsControllable)
			{
				MoveAI.StopSearchPath();
				MoveWithInputAction();
			}
		}

		private void OnInputActionCanceled_Move(InputAction.CallbackContext obj)
		{
			Movement.StopMove();
			_currentInteractionBehaviors.Remove(new InteractionBehavior_Input("Move"));
		}

		public void MoveWithInputAction()
		{
			if (IsControllable)
			{
				Movement.Move(_moveInputAction.ReadValue<Vector2>());
			}
		}

		private void OnInputActionStarted_PointAndClick(InputAction.CallbackContext obj)
		{
			if (IsControllable)
			{
				_currentInteractionBehaviors.Add(new InteractionBehavior_Input("Interact"));
			}
			Singleton<PPMainApplication>.Instance.InteractableManager.TryInteractFromInput();
		}

		private void OnInputActionCanceled_PointAndClick(InputAction.CallbackContext obj)
		{
			_currentInteractionBehaviors.Remove(new InteractionBehavior_Input("Interact"));
		}

		protected override void EnterState(ICharacterState state)
		{
			if (!(state is CharacterState_Idle))
			{
				if (state is CharacterState_Move)
				{
					Movement.StartUpdateMovement();
				}
			}
			else
			{
				Movement.StopUpdateMovement();
			}
		}

		protected override void ExecuteState(ICharacterState state)
		{
		}

		protected override void ExitState(ICharacterState state)
		{
			if (state is CharacterState_Move)
			{
				Movement.StopUpdateMovement();
			}
		}

		public bool ContainsInteractionBehavior(IInteractionBehavior behavior)
		{
			return _currentInteractionBehaviors.Contains(behavior);
		}

		public void SearchPath(Vector3 targetPosition)
		{
			if (IsControllable)
			{
				SearchPath(targetPosition, null);
			}
		}

		public void SearchPath(Vector3 targetPosition, PPSimpleEvent onReachDestination)
		{
			if (IsControllable)
			{
				MoveAI.SearchPath(targetPosition, () =>
				{
					onReachDestination?.Invoke();
				});
			}
		}

		public void ForceSearchPath(Vector3 targetPosition, PPSimpleEvent onReachDestination = null)
		{
			MoveAI.SearchPath(targetPosition, () =>
			{
				onReachDestination?.Invoke();
			});
		}

		public void StopMove()
		{
			MoveAI.StopSearchPath();
			Movement.StopMove();
		}

		public void SetSit()
		{
			Animator.Play("Sit");
			Animator.SetBool("Sit", value: true);
		}

		public void StandUp()
		{
			Animator.SetBool("Sit", value: false);
			Animator.Play("Idle");
		}

		public void SetFacingDirection(ProtagonistFacingDirection direction)
		{
			Vector3 vector;
			switch (direction)
			{
			case ProtagonistFacingDirection.None:
				return;
			case ProtagonistFacingDirection.Up:
				vector = Vector3.up;
				break;
			case ProtagonistFacingDirection.Down:
				vector = Vector3.down;
				break;
			case ProtagonistFacingDirection.Left:
				vector = Vector3.left;
				break;
			case ProtagonistFacingDirection.Right:
				vector = Vector3.right;
				break;
			default:
				vector = Vector3.zero;
				break;
			}
			Vector3 facingDirection = vector;
			if (facingDirection.sqrMagnitude > 0.0001f)
			{
				Movement.SetFacingDirection(facingDirection);
			}
		}

		public void SetFacingDirectionByTargetPosition(Vector3 targetPosition)
		{
			Vector2 vector = Movement.Position;
			Vector2 vector2 = (Vector2)targetPosition - vector;
			if (!(vector2.sqrMagnitude < 0.0001f))
			{
				ProtagonistFacingDirection facingDirection;
				if (Mathf.Abs(vector2.x) > Mathf.Abs(vector2.y))
				{
					facingDirection = ((vector2.x > 0f) ? ProtagonistFacingDirection.Right : ProtagonistFacingDirection.Left);
				}
				else
				{
					facingDirection = ((vector2.y > 0f) ? ProtagonistFacingDirection.Up : ProtagonistFacingDirection.Down);
				}
				SetFacingDirection(facingDirection);
			}
		}
	}
}
