using Common.Utilities;
using LuXuan.DialogueSystem;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("隱藏角色", 0)]
	[Category("角色控制")]
	[Description("隱藏角色")]
	public class PPNode_HideCharacter : ActionBasedDTNode
	{
		public DialogueActorId ActorId = new DialogueActorId();

		public override string name
		{
			get
			{
				if (ActorId == null || string.IsNullOrEmpty(ActorId.Id))
				{
					return "沒有設定隱藏角色";
				}
				return "隱藏角色：" + ActorId.Id;
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.HideCharacter(ActorId, HandleHideComplete);
			return Status.Running;
		}

		private void HandleHideComplete()
		{
			NodeEnd();
		}
	}
}
