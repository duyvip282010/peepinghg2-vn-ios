using System;
using System.Collections.Generic;
using Common.Utilities;
using LuXuan.DialogueSystem;
using LuXuan.Localization;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("Dialogue Line with Portrait", 0)]
	[Category("LuXuan")]
	[Description("讓指定的角色講話，並一併設置立繪。")]
	public class DialogueNode_DialogueLineWithPortrait : ActionBasedDTNode, IDialogueNode
	{
		private IDialogueNodeEditorMediator _mediator;

		public PPShowSpineSettingModel ShowSpineSetting = PPShowSpineSettingModel.Create("");

		public DialogueNodeLineParams DialogueLine = new DialogueNodeLineParams();

		public override string name
		{
			get
			{
				List<PPAnimationTrack> additionalAnimations = ShowSpineSetting.AdditionalAnimations;
				string text = ((additionalAnimations != null && additionalAnimations.Count > 0) ? " (+Stacked)" : "");
				string text2 = (DialogueActorId.IsNullOrEmpty(ShowSpineSetting.Actor) ? "None" : ShowSpineSetting.Actor.ToString());
				string text3 = (string.IsNullOrEmpty(ShowSpineSetting.Variant) ? "" : ("［" + ShowSpineSetting.Variant + "］"));
				return "立繪：" + text2 + text3 + text;
			}
		}

		public void SetMediator(IDialogueNodeEditorMediator mediator)
		{
			_mediator = mediator;
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			DialogueActorId actor = ShowSpineSetting.Actor;
			Singleton<PPNodeAction>.Instance.ShowSpinePortrait(ShowSpineSetting);
			DialogueLine.LocalizedString.Arguments = new object[1] { blackboard };
			DialogueStringParams dialogueLineParams = new DialogueStringParams(new LocalizationKey((Guid)DialogueLine.LocalizedString.TableReference, (long)DialogueLine.LocalizedString.TableEntryReference), DialogueLine.GetArguments());
			_mediator.StartDialogueLine(actor, dialogueLineParams, OnDialogueLineFinish);
			return Status.Running;
		}

		private void OnDialogueLineFinish()
		{
			NodeEnd();
		}
	}
}
