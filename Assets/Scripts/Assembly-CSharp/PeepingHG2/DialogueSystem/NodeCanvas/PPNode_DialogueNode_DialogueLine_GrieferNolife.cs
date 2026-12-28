using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("三季韜 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓三季韜 說話。")]
	public class PPNode_DialogueNode_DialogueLine_GrieferNolife : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_GrieferNolife()
		{
			Actor = new DialogueActorId("GrieferNolife");
		}
	}
}
