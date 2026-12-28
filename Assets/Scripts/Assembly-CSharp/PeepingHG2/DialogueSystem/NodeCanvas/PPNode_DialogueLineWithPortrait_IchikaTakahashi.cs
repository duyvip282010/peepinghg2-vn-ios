using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("高橋一花 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓高橋一花 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_IchikaTakahashi : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_IchikaTakahashi()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("IchikaTakahashi");
		}
	}
}
