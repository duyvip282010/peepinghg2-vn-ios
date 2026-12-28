using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("木村 樹 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓木村 樹 說話。")]
	public class PPNode_DialogueNode_DialogueLine_ItsukiKimura : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_ItsukiKimura()
		{
			Actor = new DialogueActorId("ItsukiKimura");
		}
	}
}
