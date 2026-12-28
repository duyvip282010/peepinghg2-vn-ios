using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("多煉 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓多煉 說話。")]
	public class PPNode_DialogueNode_DialogueLine_TarenSaikyuu : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_TarenSaikyuu()
		{
			Actor = new DialogueActorId("TarenSaikyuu");
		}
	}
}
