using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("眾人 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓眾人 說話。")]
	public class PPNode_DialogueNode_DialogueLine_Crowd : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_Crowd()
		{
			Actor = new DialogueActorId("Crowd");
		}
	}
}
