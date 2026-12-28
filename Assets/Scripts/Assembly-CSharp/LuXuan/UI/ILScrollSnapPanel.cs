using UnityEngine;

namespace LuXuan.UI
{
	public interface ILScrollSnapPanel
	{
		Vector2 SnapPosition { get; set; }

		Vector2 SnapWorldPosition { get; }

		Vector2 Size { get; }

		void Activate(bool active);

		void SetParent(Transform parent, int siblingIndex = -1);

		bool HasTransition();

		void OnTransition(float offsetFromViewportCenter);
	}
}
