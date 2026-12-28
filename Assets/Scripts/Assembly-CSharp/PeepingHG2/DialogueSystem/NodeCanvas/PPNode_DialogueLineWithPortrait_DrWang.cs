using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("王醫生 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("王醫生 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_DrWang : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_DrWang()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("DrWang");
		}
	}
}
