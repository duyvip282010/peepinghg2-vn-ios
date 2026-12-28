using Common.Utilities;
using LuXuan.DialogueSystem;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("毛手毛腳", 0)]
	[Category("遊戲")]
	[Description("開啟毛手毛腳小遊戲。")]
	public class PPNode_TouchGame : ActionBasedDTNode
	{
		[ParamLabel("角色 ID")]
		public DialogueActorId Actor = new DialogueActorId();

		public override string name
		{
			get
			{
				if (!DialogueActorId.IsNullOrEmpty(Actor))
				{
					return $"Touch Game: {Actor}";
				}
				return "Touch Game: None";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ShowTouchGame(Actor, OnGameFinish);
			return Status.Running;
		}

		private void OnGameFinish()
		{
			NodeEnd();
		}
	}
}
