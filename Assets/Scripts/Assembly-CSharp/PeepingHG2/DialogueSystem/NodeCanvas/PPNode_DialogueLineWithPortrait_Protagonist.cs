using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("主角立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓主角說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_Protagonist : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_Protagonist()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("Protagonist");
		}
	}
}
