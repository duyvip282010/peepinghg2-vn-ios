using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("女同事閨蜜 清水 杏 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓女同事閨蜜 清水 杏 說話。")]
	public class PPNode_DialogueNode_DialogueLine_AnnShimizu : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_AnnShimizu()
		{
			Actor = new DialogueActorId("AnnShimizu");
		}
	}
}
