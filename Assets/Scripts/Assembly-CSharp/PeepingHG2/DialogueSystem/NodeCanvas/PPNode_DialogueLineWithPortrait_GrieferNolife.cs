using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("三季韜 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓三季韜 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_GrieferNolife : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_GrieferNolife()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("GrieferNolife");
		}
	}
}
