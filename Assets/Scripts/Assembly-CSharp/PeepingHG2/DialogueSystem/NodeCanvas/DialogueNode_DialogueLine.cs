using System;
using LuXuan.DialogueSystem;
using LuXuan.Localization;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("Dialogue Line", 0)]
	[Category("LuXuan")]
	[Description("讓指定的角色講話。\n這邊不會設置立繪，所以立繪會保持之前所設置的狀態，也就是說不會根據角色切換。\n如果希望立繪根據角色切換，請用 Dialogue Line with Portrait。")]
	public class DialogueNode_DialogueLine : ActionBasedDTNode, IDialogueNode
	{
		private IDialogueNodeEditorMediator _mediator;

		public DialogueActorId Actor = new DialogueActorId();

		public DialogueNodeLineParams DialogueLine = new DialogueNodeLineParams();

		public override string name
		{
			get
			{
				if (!DialogueActorId.IsNullOrEmpty(Actor))
				{
					return Actor;
				}
				return "None";
			}
		}

		public void SetMediator(IDialogueNodeEditorMediator mediator)
		{
			_mediator = mediator;
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			DialogueLine.LocalizedString.Arguments = new object[1] { blackboard };
			DialogueStringParams dialogueLineParams = new DialogueStringParams(new LocalizationKey((Guid)DialogueLine.LocalizedString.TableReference, (long)DialogueLine.LocalizedString.TableEntryReference), DialogueLine.GetArguments());
			_mediator.StartDialogueLine(Actor, dialogueLineParams, OnDialogueLineFinish);
			return Status.Running;
		}

		private void OnDialogueLineFinish()
		{
			NodeEnd();
		}
	}
}
