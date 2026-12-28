using Common.Utilities;
using FMODUnity;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Attributes;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("傳送到指定空間", 0)]
	[Category("鏡頭控制")]
	[Description("傳送到指定空間")]
	public class PPNode_TeleportToLocation : ActionBasedDTNode
	{
		[ParamLabel("要傳送到哪個空間")]
		public PPLocationType ToLocationType;

		[ParamLabel("是否要傳送到場景的入口位置")]
		public bool IsToEntrancePosition;

		[EntranceName]
		[ParamLabel("入口名稱")]
		public string EntranceName;

		[ParamLabel("要傳送到哪個位置")]
		public Vector3 ToPosition;

		[ParamLabel("傳送音效")]
		public TeleportSfxMode SfxMode;

		[ParamLabel("自訂 FMOD 音效路徑")]
		public string CustomSfxPath_FMOD;

		[ParamLabel("是否自訂黑幕停留時間")]
		public bool HasCustomDuration;

		[ParamLabel("黑幕停留時間（秒）")]
		public float CustomDuration = 0.5f;

		public override string name
		{
			get
			{
				string text = (string.IsNullOrEmpty(EntranceName) ? "預設入口" : ("入口 " + EntranceName));
				string text2 = ((SfxMode == TeleportSfxMode.Default) ? "" : ("（音效：" + ((SfxMode == TeleportSfxMode.None) ? "無" : CustomSfxPath_FMOD) + "）"));
				string text3 = (HasCustomDuration ? $"（黑幕停留 {CustomDuration}s）" : "");
				return $"傳送到 {ToLocationType} 空間 {(IsToEntrancePosition ? text : $"指定位置 {ToPosition}")}{text2}{text3}";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Vector3 toPosition = ToPosition;
			if (IsToEntrancePosition)
			{
				PPInteractableLocation pPInteractableLocation = Singleton<PPSceneFinder>.Instance.Locations.Find((PPInteractableLocation l) => l.LocationType == ToLocationType);
				if (pPInteractableLocation != null)
				{
					if (!string.IsNullOrEmpty(EntranceName))
					{
						PPEntrance pPEntrance = pPInteractableLocation.Entrances.Find((PPEntrance e) => e.EntranceName == EntranceName);
						if (pPEntrance.EntranceTransform != null)
						{
							toPosition = pPEntrance.EntranceTransform.localPosition;
						}
						else
						{
							PPLog.Warning($"[PPNode_TeleportToLocation] 空間： {ToLocationType} 的入口點：{EntranceName} 定義錯誤!");
							toPosition = ((pPInteractableLocation.EntranceTransform != null) ? pPInteractableLocation.EntranceTransform.localPosition : Vector3.zero);
						}
					}
					else
					{
						toPosition = ((pPInteractableLocation.EntranceTransform != null) ? pPInteractableLocation.EntranceTransform.localPosition : Vector3.zero);
					}
				}
				else
				{
					PPLog.Warning($"[PPNode_TeleportToLocation] 在 PPSceneFinder 找不到空間： {ToLocationType} 的定義");
				}
			}
			PPTeleportLocationModel teleportLocationModel = PPTeleportLocationModel.Create(ToLocationType, toPosition);
			EventReference customSfx = ((SfxMode == TeleportSfxMode.Custom && !string.IsNullOrEmpty(CustomSfxPath_FMOD)) ? RuntimeManager.PathToEventReference(CustomSfxPath_FMOD) : default(EventReference));
			if (SfxMode == TeleportSfxMode.Custom && customSfx.IsNull)
			{
				PPLog.Warning("[PPNode_TeleportToLocation] 找不到傳送音效「" + CustomSfxPath_FMOD + "」，這次傳送不播音效。 請確認路徑正確（含 event:/ 前綴）且 bank 已 build。");
			}
			Singleton<PPMainApplication>.Instance.GameManager.TeleportToLocation(teleportLocationModel, null, HandleOnShowComplete, HasCustomDuration, CustomDuration, SfxMode, customSfx);
			return Status.Running;
		}

		private void HandleOnShowComplete()
		{
			NodeEnd();
		}
	}
}
