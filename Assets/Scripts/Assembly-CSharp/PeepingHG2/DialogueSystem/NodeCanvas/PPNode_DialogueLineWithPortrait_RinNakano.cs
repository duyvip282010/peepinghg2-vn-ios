using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("女上司 中野 凜 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓女上司 中野 凜 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_RinNakano : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_RinNakano()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("RinNakano");
		}
	}
}
