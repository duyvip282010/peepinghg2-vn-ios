using System.Collections.Generic;
using Common.Utilities;
using LuXuan.DialogueSystem;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("更新當前的立繪", 0)]
	[Category("對話框")]
	[Description("更新當前的立繪。")]
	public class PPNode_DialogueLineWithPortrait_UpdatePortrait : ActionBasedDTNode
	{
		public PPShowSpineSettingModel ShowSpineSetting = PPShowSpineSettingModel.Create("");

		public override string name
		{
			get
			{
				if (DialogueActorId.IsNullOrEmpty(ShowSpineSetting.Actor))
				{
					return "更新當前的立繪";
				}
				List<PPAnimationTrack> additionalAnimations = ShowSpineSetting.AdditionalAnimations;
				string text = ((additionalAnimations != null && additionalAnimations.Count > 0) ? " (+Stacked)" : "");
				string text2 = ShowSpineSetting.Actor.ToString();
				string text3 = (string.IsNullOrEmpty(ShowSpineSetting.Variant) ? "" : ("［" + ShowSpineSetting.Variant + "］"));
				return "更新當前的立繪:" + text2 + text3 + text;
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ShowSpinePortrait(ShowSpineSetting, HandleShowComplete);
			return Status.Running;
		}

		private void HandleShowComplete()
		{
			NodeEnd();
		}
	}
}
