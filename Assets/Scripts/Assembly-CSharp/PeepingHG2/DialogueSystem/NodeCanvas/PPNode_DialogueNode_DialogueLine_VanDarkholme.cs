using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("范・達克霍姆 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓范・達克霍姆 說話。")]
	public class PPNode_DialogueNode_DialogueLine_VanDarkholme : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_VanDarkholme()
		{
			Actor = new DialogueActorId("VanDarkholme");
		}
	}
}
