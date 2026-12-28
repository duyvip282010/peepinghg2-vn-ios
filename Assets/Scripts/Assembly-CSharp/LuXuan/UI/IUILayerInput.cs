using System;
using UnityEngine;

namespace LuXuan.UI
{
	public interface IUILayerInput
	{
		bool IsUsingUIMap { get; }

		void SwitchToUIInputMap(bool value);

		void SetOnCancelAction(Action action);

		void ResetOnCancelAction();

		void FocusUI(GameObject target);
	}
}
