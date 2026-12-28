using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("女同事閨蜜 清水 杏 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓女同事閨蜜 清水 杏 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_AnnShimizu : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_AnnShimizu()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("AnnShimizu");
		}
	}
}
