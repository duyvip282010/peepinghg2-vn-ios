using System.Collections.Generic;
using LuXuan.DialogueSystem;
using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("Set Portrait", 0)]
	[Category("LuXuan")]
	[Description("顯示立繪。\n呼叫後便會馬上執行下個節點，不會等待。\n通常是在執行對話節點前，事先設置立繪用。")]
	[Color("66B3FF")]
	public class DialogueNode_SetPortrait : DTNode, IDialogueNode
	{
		private IDialogueNodeEditorMediator _mediator;

		public List<DialogueNodeActorPortraitParams> ActorPortraits = new List<DialogueNodeActorPortraitParams>
		{
			new DialogueNodeActorPortraitParams(new DialogueActorId(), new DialogueNodePortraitParams())
		};

		public override string name => "Set Portrait";

		public void SetMediator(IDialogueNodeEditorMediator mediator)
		{
			_mediator = mediator;
		}

		protected override Status OnExecute(Component agent, IBlackboard blackboard)
		{
			foreach (DialogueNodeActorPortraitParams actorPortrait in ActorPortraits)
			{
				DialogueNodePortraitParams portrait = actorPortrait.Portrait;
				DialoguePortraitParams portraitParams = new DialoguePortraitParams(portrait.Id, portrait.DisplayType, portrait.SkinId, portrait.EmotionIds);
				_mediator.SetDialoguePortrait(actorPortrait.Actor, portraitParams);
			}
			DLGTree.Continue();
			return Status.Success;
		}
	}
}
