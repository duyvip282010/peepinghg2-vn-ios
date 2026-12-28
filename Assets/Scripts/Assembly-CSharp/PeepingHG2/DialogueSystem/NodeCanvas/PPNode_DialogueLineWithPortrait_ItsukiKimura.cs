using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("木村 樹 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓木村 樹 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_ItsukiKimura : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_ItsukiKimura()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("ItsukiKimura");
		}
	}
}
