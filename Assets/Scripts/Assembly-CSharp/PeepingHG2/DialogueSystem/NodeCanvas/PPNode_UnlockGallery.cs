using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("解鎖畫廊", 0)]
	[Category("劇情")]
	[Description("解鎖畫廊中的特定項目")]
	public class PPNode_UnlockGallery : ActionBasedDTNode
	{
		[ParamLabel("畫廊ID")]
		public string GalleryId;

		public override string name => "解鎖畫廊：" + GalleryId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.UnlockGallery(GalleryId);
			HandlePlayComplete();
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
