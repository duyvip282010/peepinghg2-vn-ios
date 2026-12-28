using System;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LuXuan.InteractSystem
{
	[RequireComponent(typeof(Collider2D))]
	public class InteractionDetectorMono_MouseTriggerArea2D : InteractionDetectorMono, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		private bool _isDetectable = true;

		private IInteractor _player;

		private IDisposable _updateDisposable;

		public override bool IsDetectable
		{
			get
			{
				return _isDetectable;
			}
			set
			{
				_isDetectable = value;
				if (!value && IsDectected)
				{
					StopInteract();
				}
			}
		}

		public override bool IsDectected { get; protected set; }

		public override IInteractor Interactor { get; protected set; }

		public override event Action<IInteractor> OnStartDetect;

		public override event Action<IInteractor> OnUpdateDetect;

		public override event Action<IInteractor> OnStopDetect;

		private void Awake()
		{
			if (_player == null)
			{
				_player = GameObject.FindGameObjectWithTag("Player").GetComponent<IInteractor>();
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			Interactor = _player;
			if (Interactor != null)
			{
				_updateDisposable = Observable.EveryUpdate(UnityFrameProvider.Update).Subscribe((Unit _) =>
				{
					InteractableUpdate();
				}).AddTo(this);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (IsDectected)
			{
				StopInteract();
			}
			Interactor = null;
			_updateDisposable?.Dispose();
		}

		private void InteractableUpdate()
		{
			if (IsDetectable && Interactor != null && Interactor.IsInteractable)
			{
				if (!IsDectected)
				{
					IsDectected = true;
					OnStartDetect?.Invoke(Interactor);
				}
				else
				{
					OnUpdateDetect?.Invoke(Interactor);
				}
			}
			else if (IsDectected)
			{
				StopInteract();
			}
		}

		private void StopInteract()
		{
			IsDectected = false;
			OnStopDetect?.Invoke(Interactor);
		}
	}
}
