using UnityEngine;

namespace LuXuan.UI
{
	public abstract class ScrollRectScrollingNeededReactor : MonoBehaviour, IScrollRectScrollingNeededReactor
	{
		public abstract bool ReactHorizontal { get; }

		public abstract bool ReactVertical { get; }

		public abstract void OnScrollToHorizontalMiddle(Vector2 normalizedPosition);

		public abstract void OnScrollToHorizontalRightmost(Vector2 normalizedPosition);

		public abstract void OnScrollToHorizontalLeftmost(Vector2 normalizedPosition);

		public abstract void OnHorizontalScrollingNoNeeded();

		public abstract void OnScrollToVerticalMiddle(Vector2 normalizedPosition);

		public abstract void OnScrollToVerticalTop(Vector2 normalizedPosition);

		public abstract void OnScrollToVerticalBottom(Vector2 normalizedPosition);

		public abstract void OnVerticalScrollingNoNeeded();
	}
}
