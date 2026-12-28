using System;
using LuXuan.Extensions;
using R3;
using UnityEngine;

namespace LuXuan.InteractSystem
{
	[RequireComponent(typeof(Collider2D))]
	public class InteractionDetectorMono_ColliderTriggerArea2D : InteractionDetectorMono
	{
		[SerializeField]
		private bool _isDetectable = true;

		[SerializeField]
		private LayerMask _detectableLayer = 1;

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

		private void OnTriggerEnter2D(Collider2D collision)
		{
			if (!_detectableLayer.CotainLayerMask(collision.gameObject.layer))
			{
				return;
			}
			Interactor = collision.GetComponent<IInteractor>();
			if (Interactor != null)
			{
				_updateDisposable = Observable.EveryUpdate(UnityFrameProvider.Update).Subscribe((Unit _) =>
				{
					InteractableUpdate();
				}).AddTo(this);
			}
		}

		private void OnTriggerExit2D(Collider2D collision)
		{
			if (_detectableLayer.CotainLayerMask(collision.gameObject.layer))
			{
				if (IsDectected)
				{
					StopInteract();
				}
				Interactor = null;
				_updateDisposable?.Dispose();
			}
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
