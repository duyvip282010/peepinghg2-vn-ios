using Common.Utilities;
using PeepingHG2.Model;

namespace PeepingHG2.View
{
	public class PPMenuView_RinShower : PPPageViewBase
	{
		public PPShowCharacterCGSetting CGSetting = new PPShowCharacterCGSetting();

		public bool IsLooping;

		public float Duration;

		public void UpdateView()
		{
			Singleton<PPNodeAction>.Instance.ShowCGView(CGSetting, IsLooping, Duration);
		}

		public override void OnCancel()
		{
			Singleton<PPNodeAction>.Instance.HideCGView();
			base.OnCancel();
		}
	}
}
