using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("女同事 佐藤 伊織 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓女同事 佐藤 伊織 說話。")]
	public class PPNode_DialogueNode_DialogueLine_IoriSato : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_IoriSato()
		{
			Actor = new DialogueActorId("IoriSato");
		}
	}
}
