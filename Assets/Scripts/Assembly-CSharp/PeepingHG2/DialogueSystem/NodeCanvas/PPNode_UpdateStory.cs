using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("推進劇情", 0)]
	[Category("劇情")]
	[Description("推進劇情，觸發特定的Event Id")]
	public class PPNode_UpdateStory : ActionBasedDTNode
	{
		[ParamLabel("描述")]
		public string Desc;

		[ParamLabel("FMOD 音樂路徑")]
		public string EventID;

		public override string name => "觸發劇情：" + EventID;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.UpdateEventId(EventID);
			HandlePlayComplete();
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
