using LuXuan.DialogueSystem;
using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("Set Dialouge UI Type", 0)]
	[Category("LuXuan")]
	[Description("設置對話 UI 所要套用的種類。舉例來說：Default、CG……等。")]
	[Color("FFFFFF")]
	public class DialogueNode_SetUIType : DTNode, IDialogueNode
	{
		private IDialogueNodeEditorMediator _mediator;

		public DialogueUiType UiType = new DialogueUiType("Default");

		public override string name => "Set UI Type";

		public void SetMediator(IDialogueNodeEditorMediator mediator)
		{
			_mediator = mediator;
		}

		protected override Status OnExecute(Component agent, IBlackboard blackboard)
		{
			_mediator.SetDialogueUIType(UiType);
			DLGTree.Continue();
			return Status.Success;
		}
	}
}
