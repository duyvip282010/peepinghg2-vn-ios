using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("女上司 中野 凜 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓女上司 中野 凜 說話。")]
	public class PPNode_DialogueNode_DialogueLine_RinNakano : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_RinNakano()
		{
			Actor = new DialogueActorId("RinNakano");
		}
	}
}
