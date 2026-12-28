using UnityEngine;

namespace LuXuan.UI
{
	public interface IScrollRectScrollingNeededReactor
	{
		bool ReactHorizontal { get; }

		bool ReactVertical { get; }

		void OnScrollToHorizontalMiddle(Vector2 normalizedPosition);

		void OnScrollToHorizontalRightmost(Vector2 normalizedPosition);

		void OnScrollToHorizontalLeftmost(Vector2 normalizedPosition);

		void OnHorizontalScrollingNoNeeded();

		void OnScrollToVerticalMiddle(Vector2 normalizedPosition);

		void OnScrollToVerticalTop(Vector2 normalizedPosition);

		void OnScrollToVerticalBottom(Vector2 normalizedPosition);

		void OnVerticalScrollingNoNeeded();
	}
}
