using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("旁白 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓旁白 說話。")]
	public class PPNode_DialogueNode_DialogueLine_Narration : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_Narration()
		{
			Actor = new DialogueActorId("Narration");
		}
	}
}
