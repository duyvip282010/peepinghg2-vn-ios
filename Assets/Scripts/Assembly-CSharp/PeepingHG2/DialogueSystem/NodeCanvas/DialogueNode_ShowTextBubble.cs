using Common.Utilities;
using LuXuan.DialogueSystem;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.ScriptableObjects;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("對話泡泡", 0)]
	[Category("對話框")]
	[Description("在指定的角色位置顯示對話氣泡。")]
	public class DialogueNode_ShowTextBubble : ActionBasedDTNode
	{
		[ParamLabel("角色 ID")]
		public DialogueActorId Actor = new DialogueActorId();

		[ParamLabel("泡泡框配置")]
		public DialogueBubbleConfig Config;

		public override string name
		{
			get
			{
				if (!DialogueActorId.IsNullOrEmpty(Actor))
				{
					return $"Bubble: {Actor}";
				}
				return "Show Text Bubble";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (Config == null)
			{
				PPLog.Error("[DialogueNode_ShowTextBubble] Config is null on node " + name);
				return Status.Failure;
			}
			Singleton<PPNodeAction>.Instance.ShowBubble(Actor.Id, Config, OnNodeComplete);
			return Status.Running;
		}

		private void OnNodeComplete()
		{
			NodeEnd();
		}
	}
}
