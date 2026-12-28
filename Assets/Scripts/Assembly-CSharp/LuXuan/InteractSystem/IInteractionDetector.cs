using System;

namespace LuXuan.InteractSystem
{
	public interface IInteractionDetector
	{
		bool IsDetectable { get; }

		bool IsDectected { get; }

		IInteractor Interactor { get; }

		event Action<IInteractor> OnStartDetect;

		event Action<IInteractor> OnUpdateDetect;

		event Action<IInteractor> OnStopDetect;
	}
}
