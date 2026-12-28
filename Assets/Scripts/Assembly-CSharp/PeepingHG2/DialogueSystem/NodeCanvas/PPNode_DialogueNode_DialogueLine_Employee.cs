using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("同事 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓同事 說話。")]
	public class PPNode_DialogueNode_DialogueLine_Employee : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_Employee()
		{
			Actor = new DialogueActorId("Employee");
		}
	}
}
