using Common.Utilities;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInstallableView_Pump : PPInstallableView
	{
		[SerializeField]
		private SpriteRenderer img_Pump;

		[SerializeField]
		private Sprite img_InstalledPump;

		protected override void OnInteractAfterInstalled()
		{
			PPPage.Instance.ShowPumpGame();
		}

		protected override void ExecuteInstallation()
		{
			img_Pump.sprite = img_InstalledPump;
			Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId("balcony_pump_off");
			base.ExecuteInstallation();
		}

		protected override void ExecuteUninstallation()
		{
			Singleton<PPMainApplication>.Instance.StoryManager.RemoveCompletedConditionId("balcony_pump_off");
			Singleton<PPMainApplication>.Instance.StoryManager.RemoveCompletedConditionId("balcony_pump_on");
			base.ExecuteUninstallation();
		}
	}
}
