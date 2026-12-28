using PeepingHG2.Event;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.Model
{
	public class PPInteractableObjModel
	{
		public PPSimpleEvent OnModelUpdated;

		public string Id { get; private set; }

		public bool IsShow => LocationType.IsShow();

		public bool HasBeenUpdated { get; private set; }

		public bool IsHiddenBySetting
		{
			get
			{
				if (HasBeenUpdated)
				{
					return !IsShow;
				}
				return false;
			}
		}

		public Vector2 Position { get; private set; }

		public PPLocationType LocationType { get; private set; }

		public string State { get; private set; }

		public PPInteractableObjViewBase View { get; private set; }

		public PPInteractableObjModel(PPInteractableObjViewBase view)
		{
			Id = view.TriggerId;
			View = view;
		}

		public void UpdateModelToHide()
		{
			UpdateModel(Vector2.zero, string.Empty, PPLocationType.None);
		}

		public void UpdateModel(Vector2 position, string state, PPLocationType locationType)
		{
			Position = position;
			State = state;
			LocationType = locationType;
			HasBeenUpdated = true;
			OnModelUpdated?.Invoke();
		}
	}
}
