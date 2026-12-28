using System;
using UnityEngine;

namespace HowTungTung
{
	public class InfiniteCell : MonoBehaviour
	{
		private RectTransform rectTransform;

		private InfiniteCellData cellData;

		public RectTransform RectTransform
		{
			get
			{
				if (rectTransform == null)
				{
					rectTransform = GetComponent<RectTransform>();
				}
				return rectTransform;
			}
		}

		public InfiniteCellData CellData
		{
			get
			{
				return cellData;
			}
			set
			{
				cellData = value;
				OnUpdate();
			}
		}

		public event Action<InfiniteCell> onSelected;

		public virtual void OnUpdate()
		{
		}

		public void InvokeSelected()
		{
			if (onSelected != null)
			{
				onSelected(this);
			}
		}
	}
}
