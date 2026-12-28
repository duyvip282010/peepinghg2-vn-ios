using UnityEngine;

namespace LuXuan.UI
{
	public interface IUILayer
	{
		int Priority { get; }

		bool ApplyUIInputMap { get; }

		bool IsInteractable { get; }

		GameObject FirstFocusWhenInteractable { get; }

		bool IsInputCancelable { get; }

		void SetInteractable(bool interactable);

		void OnCancel();
	}
}
