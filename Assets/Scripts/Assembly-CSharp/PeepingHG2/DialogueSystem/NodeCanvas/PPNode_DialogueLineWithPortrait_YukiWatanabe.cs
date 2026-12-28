using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("渡邊 有希 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓渡邊 有希 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_YukiWatanabe : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_YukiWatanabe()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("YukiWatanabe");
		}
	}
}
