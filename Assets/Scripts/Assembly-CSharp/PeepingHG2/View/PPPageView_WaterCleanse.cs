using LuXuan.UI;
using PeepingHG2.Event;

namespace PeepingHG2.View
{
	public class PPPageView_WaterCleanse : PPPageViewBase
	{
		private PPSimpleEvent m_OnComplete;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
		}

		public void UpdateView(PPSimpleEvent onComplete = null)
		{
			m_OnComplete = onComplete;
		}

		public override void OnCancel()
		{
			base.OnCancel();
			m_OnComplete?.Invoke();
		}

		public void HandleBackButtonClick()
		{
			OnCancel();
		}
	}
}
