using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("前輩 田所浩二 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("前輩 田所浩二 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_Tadokoro : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_Tadokoro()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("Tadokoro");
		}
	}
}
