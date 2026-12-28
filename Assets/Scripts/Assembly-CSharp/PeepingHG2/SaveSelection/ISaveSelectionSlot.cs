using System;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.SaveSelection
{
	public interface ISaveSelectionSlot
	{
		bool IsInteractable { get; }

		GameObject ConfirmButton { get; }

		void SetSlotInfo(SaveSelectionInfo slotInfo);

		void SetConfirmButton(bool interactable, Action<SaveSelectionInfo> clickAction);

		void ResetConfirmButton();

		void SetDeleteButton(bool active, Action<SaveSelectionInfo> clickAction);

		void ResetDeleteButton();

		void SetRecordLastSelectable(IRecordLastSelectable lastSelectable);
	}
}
