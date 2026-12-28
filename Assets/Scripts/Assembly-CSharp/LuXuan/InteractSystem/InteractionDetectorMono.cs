using System;
using UnityEngine;

namespace LuXuan.InteractSystem
{
	public abstract class InteractionDetectorMono : MonoBehaviour, IInteractionDetector
	{
		public abstract bool IsDetectable { get; set; }

		public abstract bool IsDectected { get; protected set; }

		public abstract IInteractor Interactor { get; protected set; }

		public abstract event Action<IInteractor> OnStartDetect;

		public abstract event Action<IInteractor> OnUpdateDetect;

		public abstract event Action<IInteractor> OnStopDetect;
	}
}
