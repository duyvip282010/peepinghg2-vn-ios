using UnityEngine;

namespace LuXuan.Character
{
	[SelectionBase]
	public abstract class CharacterView_Mono : MonoBehaviour, ICharacterView
	{
		private CharacterID _idRuntime;

		[SerializeField]
		private CharacterEnum _id;

		private Transform _rootTrans;

		private ICharacter _model;

		public CharacterID ID
		{
			get
			{
				if ((int)_idRuntime == 0)
				{
					_idRuntime = _id;
				}
				return _idRuntime;
			}
			set
			{
				_idRuntime = value;
			}
		}

		[field: SerializeField]
		protected GameObject RootGameObj { get; private set; }

		[field: SerializeField]
		protected Animator Animator { get; private set; }

		[field: SerializeField]
		protected Rigidbody2D Rigidbody { get; private set; }

		[field: SerializeField]
		protected Collider2D Collision { get; private set; }

		public Transform RootTrans
		{
			get
			{
				if (_rootTrans == null)
				{
					_rootTrans = RootGameObj.transform;
				}
				return _rootTrans;
			}
		}

		protected virtual void Reset()
		{
			RootGameObj = gameObject;
			Animator = GetComponent<Animator>();
			Rigidbody = GetComponent<Rigidbody2D>();
			Collision = GetComponent<Collider2D>();
		}

		protected virtual void Awake()
		{
			Animator.enabled = false;
		}

		protected virtual void OnDestroy()
		{
			ResetModel();
		}

		public void SetModel(ICharacter model)
		{
			_model = model;
			_model.OnEnterState += EnterState;
			_model.OnExecuteState += ExecuteState;
			_model.OnExitState += ExitState;
			Animator.enabled = true;
		}

		public void ResetModel()
		{
			if (_model != null)
			{
				_model.OnEnterState -= EnterState;
				_model.OnExecuteState -= ExecuteState;
				_model.OnExitState -= ExitState;
				_model = null;
			}
			Animator.enabled = false;
		}

		public ICharacter GetModel()
		{
			return _model;
		}

		protected abstract void EnterState(ICharacterState state);

		protected abstract void ExecuteState(ICharacterState state);

		protected abstract void ExitState(ICharacterState state);

		public virtual void SetParent_Root(Transform parent)
		{
			if (RootTrans.parent != parent)
			{
				RootTrans.parent = parent;
			}
		}

		public virtual void SetPosition_Root(Vector3 pos, bool isLocal)
		{
			if (isLocal)
			{
				if (RootTrans.localPosition != pos)
				{
					RootTrans.localPosition = pos;
				}
			}
			else if (RootTrans.position != pos)
			{
				RootTrans.position = pos;
			}
		}

		public virtual void SetVelocity(Vector2 velocity)
		{
			if (Rigidbody.linearVelocity != velocity)
			{
				Rigidbody.linearVelocity = velocity;
			}
		}

		public virtual void SetCollision(bool enable, Vector2 offset)
		{
			Collision.enabled = enable;
			Collision.offset = offset;
		}
	}
}
