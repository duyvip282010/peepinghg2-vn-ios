using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("經理妻子 木村 陽葵 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓經理妻子 木村 陽葵 說話。")]
	public class PPNode_DialogueNode_DialogueLine_HimariKimura : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_HimariKimura()
		{
			Actor = new DialogueActorId("HimariKimura");
		}
	}
}
