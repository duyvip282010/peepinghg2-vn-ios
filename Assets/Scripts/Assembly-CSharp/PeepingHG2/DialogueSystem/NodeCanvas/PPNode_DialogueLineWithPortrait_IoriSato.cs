using LuXuan.DialogueSystem;
using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("女同事 佐藤 伊織 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓女同事 佐藤 伊織 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_IoriSato : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_IoriSato()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create(new DialogueActorId("IoriSato"));
		}
	}
}
