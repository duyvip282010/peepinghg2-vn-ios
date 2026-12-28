using System;

namespace LuXuan.InteractSystem
{
	public interface IInteractable
	{
		bool IsInteractable { get; set; }

		bool IsInteracting { get; }

		IInteractor Interactor { get; }

		event Action<IInteractor> OnStartInteractEvent;

		event Action<IInteractor> OnUpdateInteractEvent;

		event Action<IInteractor> OnStopInteractEvent;

		void OnStartInteract(IInteractor interactor);

		void OnUpdateInteract(IInteractor interactor);

		void OnStopInteract(IInteractor interactor);
	}
}
