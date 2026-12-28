using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("電梯傳送", 0)]
	[Category("電梯")]
	[Description("電梯傳送")]
	public class PPNode_ElevatorTeleport : ActionBasedDTNode
	{
		[ParamLabel("要傳送到哪個空間")]
		public PPLocationType ToLocationType;

		public override string name => $"電梯傳送到 {ToLocationType}";

		private PPPageView_Elevator GetElevatorPage()
		{
			return PPPage.Instance.CurrentPage as PPPageView_Elevator;
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			PPLocationModel locationModel = Singleton<PPMainApplication>.Instance.InteractableManager.GetLocationModel(ToLocationType);
			if (locationModel == null)
			{
				PPLog.Error($"電梯切換到場景 {ToLocationType} 沒有對應的 model，請檢查劇情設定");
				return Status.Failure;
			}
			Vector3 localPosition = locationModel.EntranceTransform.localPosition;
			PPPageView_Elevator elevatorPage = GetElevatorPage();
			if (elevatorPage == null)
			{
				Singleton<PPMainApplication>.Instance.GameManager.TeleportToLocation(ToLocationType, localPosition, null, () =>
				{
					NodeEnd();
				});
				return Status.Running;
			}
			elevatorPage.ShowElevatorTeleportAnim();
			Singleton<PPMainApplication>.Instance.GameManager.TeleportToLocation(ToLocationType, localPosition, HandleOnTeleportComplete, HandleTransitionShowComplete, elevatorPage.HasCustomDuration, elevatorPage.CustomDuration, TeleportSfxMode.Custom, elevatorPage.ElevatorTeleportSfx);
			return Status.Running;
		}

		private void HandleOnTeleportComplete()
		{
			PPPageView_Elevator elevatorPage = GetElevatorPage();
			if (!(elevatorPage == null))
			{
				elevatorPage.HandleTransitionTeleportComplete();
			}
		}

		private void HandleTransitionShowComplete()
		{
			NodeEnd();
			PPPageView_Elevator elevatorPage = GetElevatorPage();
			if (!(elevatorPage == null))
			{
				elevatorPage.HandleTransitionShowComplete();
			}
		}
	}
}
