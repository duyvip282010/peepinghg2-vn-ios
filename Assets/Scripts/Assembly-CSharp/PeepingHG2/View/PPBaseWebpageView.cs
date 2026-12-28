using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPBaseWebpageView : CanvasOpenClose
	{
		public override GameObject FirstFocusWhenInteractable => null;

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
		}

		public virtual void HandleOnCloseClick()
		{
			OnCancel();
		}

		public override void OnCancel()
		{
			Close();
			Object.Destroy(gameObject);
		}

		public virtual void UpdateView()
		{
		}
	}
}
