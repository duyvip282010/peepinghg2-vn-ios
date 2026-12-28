using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("渡邊 有希 對話框", 0)]
	[Category("對話框/對話")]
	[Description("讓渡邊 有希 說話。")]
	public class PPNode_DialogueNode_DialogueLine_YukiWatanabe : DialogueNode_DialogueLine
	{
		public PPNode_DialogueNode_DialogueLine_YukiWatanabe()
		{
			Actor = new DialogueActorId("YukiWatanabe");
		}
	}
}
