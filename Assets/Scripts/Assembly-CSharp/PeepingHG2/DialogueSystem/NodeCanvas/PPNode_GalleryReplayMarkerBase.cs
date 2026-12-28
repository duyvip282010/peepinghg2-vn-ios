using NodeCanvas.Framework;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	public abstract class PPNode_GalleryReplayMarkerBase : ActionBasedDTNode
	{
		[ParamLabel("畫廊ID")]
		public string GalleryId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			NodeEnd();
			return Status.Running;
		}
	}
}
