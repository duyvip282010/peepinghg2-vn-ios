using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.UI
{
	public class ScrollRectScrollingNeededReactor_ActivateGameObject : ScrollRectScrollingNeededReactor
	{
		[Header("Generic")]
		[SerializeField]
		private List<GameObject> _gameObjects = new List<GameObject>();

		[Header("Horizontal")]
		[SerializeField]
		private bool _reactHorizontal;

		public bool HorizontalNeededActive_Middle;

		public bool HorizontalNeededActive_Leftmost;

		public bool HorizontalNeededActive_Rightmost;

		public bool HorizontalNoNeededActive;

		[Header("Vertical")]
		[SerializeField]
		private bool _reactVertical;

		public bool VerticalNeededActive_Middle;

		public bool VerticalNeededActive_Leftmost;

		public bool VerticalNeededActive_Rightmost;

		public bool VerticalNoNeededActive;

		public override bool ReactHorizontal => _reactHorizontal;

		public override bool ReactVertical => _reactVertical;

		public void Activate(bool activate)
		{
			for (int i = 0; i < _gameObjects.Count; i++)
			{
				if (_gameObjects[i].activeSelf != activate)
				{
					_gameObjects[i].SetActive(activate);
				}
			}
		}

		public override void OnScrollToHorizontalMiddle(Vector2 normalizedPosition)
		{
			Activate(HorizontalNeededActive_Middle);
		}

		public override void OnScrollToHorizontalRightmost(Vector2 normalizedPosition)
		{
			Activate(HorizontalNeededActive_Rightmost);
		}

		public override void OnScrollToHorizontalLeftmost(Vector2 normalizedPosition)
		{
			Activate(HorizontalNeededActive_Leftmost);
		}

		public override void OnHorizontalScrollingNoNeeded()
		{
			Activate(HorizontalNoNeededActive);
		}

		public override void OnScrollToVerticalMiddle(Vector2 normalizedPosition)
		{
			Activate(VerticalNeededActive_Middle);
		}

		public override void OnScrollToVerticalTop(Vector2 normalizedPosition)
		{
			Activate(VerticalNeededActive_Leftmost);
		}

		public override void OnScrollToVerticalBottom(Vector2 normalizedPosition)
		{
			Activate(VerticalNeededActive_Rightmost);
		}

		public override void OnVerticalScrollingNoNeeded()
		{
			Activate(VerticalNoNeededActive);
		}
	}
}
