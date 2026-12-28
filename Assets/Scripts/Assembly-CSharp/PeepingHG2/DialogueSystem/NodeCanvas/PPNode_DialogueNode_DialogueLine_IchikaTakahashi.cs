using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("高橋一花 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓高橋一花 說話。")]
	public class PPNode_DialogueNode_DialogueLine_IchikaTakahashi : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_IchikaTakahashi()
		{
			Actor = new DialogueActorId("IchikaTakahashi");
		}
	}
}
