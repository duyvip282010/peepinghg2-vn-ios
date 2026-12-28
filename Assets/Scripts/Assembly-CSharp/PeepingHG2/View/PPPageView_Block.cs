using LuXuan.UI;
using PeepingHG2.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPPageView_Block : PPPageViewBase
	{
		[SerializeField]
		private Button m_InteractableButton;

		private PPSimpleEvent m_OnClicked;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
		}

		public void SetClickCallback(PPSimpleEvent onClicked)
		{
			m_OnClicked = onClicked;
		}

		public void HandleClick()
		{
			m_OnClicked?.Invoke();
		}
	}
}
