using System;
using R3;
using UnityEngine;

namespace LuXuan.InteractSystem
{
	public abstract class InteractableMono : MonoBehaviour, IInteractable
	{
		[Header("Detect")]
		[SerializeField]
		private InteractionDetectorMono[] _detectors;

		[Header("Behavior")]
		[SerializeField]
		private LogicGateChecker _behaviorChecker;

		[SerializeReference]
		[SubclassSelector]
		private IInteractionBehavior[] _behaviors;

		private bool[] _behaviorMatchResults;

		private IDisposable _updateDisposable;

		public bool IsInteractable
		{
			get
			{
				bool flag = false;
				InteractionDetectorMono[] detectors = _detectors;
				foreach (InteractionDetectorMono interactionDetectorMono in detectors)
				{
					flag &= interactionDetectorMono.IsDetectable;
				}
				return flag;
			}
			set
			{
				InteractionDetectorMono[] detectors = _detectors;
				for (int i = 0; i < detectors.Length; i++)
				{
					detectors[i].IsDetectable = value;
				}
			}
		}

		public bool IsInteracting { get; protected set; }

		public IInteractor Interactor { get; protected set; }

		public event Action<IInteractor> OnStartInteractEvent;

		public event Action<IInteractor> OnUpdateInteractEvent;

		public event Action<IInteractor> OnStopInteractEvent;

		private void Awake()
		{
			_behaviorMatchResults = new bool[_behaviors.Length];
		}

		private void OnEnable()
		{
			InteractionDetectorMono[] detectors = _detectors;
			foreach (InteractionDetectorMono obj in detectors)
			{
				obj.OnStartDetect += OnInteractChange;
				obj.OnStopDetect += OnInteractChange;
			}
		}

		private void OnDisable()
		{
			InteractionDetectorMono[] detectors = _detectors;
			foreach (InteractionDetectorMono obj in detectors)
			{
				obj.OnStartDetect -= OnInteractChange;
				obj.OnStopDetect -= OnInteractChange;
			}
		}

		private void OnInteractChange(IInteractor interactor)
		{
			bool flag = true;
			InteractionDetectorMono[] detectors = _detectors;
			foreach (InteractionDetectorMono interactionDetectorMono in detectors)
			{
				flag &= interactionDetectorMono.IsDectected;
			}
			if (flag)
			{
				OnAllDetected();
			}
			else
			{
				OnNotAllDetected();
			}
		}

		private void OnAllDetected()
		{
			IInteractor interactor = null;
			InteractionDetectorMono[] detectors = _detectors;
			foreach (InteractionDetectorMono interactionDetectorMono in detectors)
			{
				if (interactor == null)
				{
					interactor = interactionDetectorMono.Interactor;
				}
				else if (interactor != interactionDetectorMono.Interactor)
				{
					return;
				}
			}
			Interactor = interactor;
			_updateDisposable = Observable.EveryUpdate(UnityFrameProvider.Update).Subscribe((Unit _) =>
			{
				InteractableUpdate();
			}).AddTo(this);
		}

		private void OnNotAllDetected()
		{
			if (IsInteracting)
			{
				StopInteract();
			}
			Interactor = null;
			_updateDisposable?.Dispose();
		}

		private void InteractableUpdate()
		{
			if (Interactor != null && Interactor.IsInteractable)
			{
				if (IsMatchInteractorBehaviors(Interactor))
				{
					if (!IsInteracting)
					{
						IsInteracting = true;
						OnStartInteract(Interactor);
						OnStartInteractEvent?.Invoke(Interactor);
					}
					else
					{
						OnUpdateInteract(Interactor);
						OnUpdateInteractEvent?.Invoke(Interactor);
					}
				}
				else if (IsInteracting)
				{
					StopInteract();
				}
			}
			else if (IsInteracting)
			{
				StopInteract();
			}
		}

		private void StopInteract()
		{
			IsInteracting = false;
			OnStopInteract(Interactor);
			OnStopInteractEvent?.Invoke(Interactor);
		}

		private bool IsMatchInteractorBehaviors(IInteractor interactor)
		{
			for (int i = 0; i < _behaviors.Length; i++)
			{
				_behaviorMatchResults[i] = interactor.ContainsInteractionBehavior(_behaviors[i]);
			}
			return _behaviorChecker.Check(_behaviorMatchResults);
		}

		public abstract void OnStartInteract(IInteractor interactor);

		public abstract void OnUpdateInteract(IInteractor interactor);

		public abstract void OnStopInteract(IInteractor interactor);
	}
}
