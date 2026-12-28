using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("經理妻子 木村 陽葵 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓經理妻子 木村 陽葵 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_HimariKimura : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_HimariKimura()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("HimariKimura");
		}
	}
}
