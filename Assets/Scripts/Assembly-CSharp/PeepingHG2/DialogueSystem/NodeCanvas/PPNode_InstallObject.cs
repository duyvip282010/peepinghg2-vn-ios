using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("安裝物件", 0)]
	[Category("物品")]
	[Description("安裝場景中的可安裝物件（如水泵）。消耗道具與更新條件由安裝物自己處理，前面不需要再接「收回物品」節點。")]
	public class PPNode_InstallObject : ActionBasedDTNode
	{
		[ParamLabel("安裝物ID")]
		public string InstallableId;

		public override string name => "安裝物件：" + InstallableId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.InstallObject(InstallableId, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
