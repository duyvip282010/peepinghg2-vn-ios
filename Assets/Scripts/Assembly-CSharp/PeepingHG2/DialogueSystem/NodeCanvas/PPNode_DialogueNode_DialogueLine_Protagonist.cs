using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("主角對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓主角說話。")]
	public class PPNode_DialogueNode_DialogueLine_Protagonist : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_Protagonist()
		{
			Actor = new DialogueActorId("Protagonist");
		}
	}
}
