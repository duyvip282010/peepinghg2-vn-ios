using ParadoxNotion.Design;
using PeepingHG2.Model;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("多煉 立繪對話框", 0)]
	[Category("對話框/立繪")]
	[Description("讓多煉 說話，並一併設置立繪。")]
	public class PPNode_DialogueLineWithPortrait_TarenSaikyuu : DialogueNode_DialogueLineWithPortrait
	{
		public PPNode_DialogueLineWithPortrait_TarenSaikyuu()
		{
			ShowSpineSetting = PPShowSpineSettingModel.Create("TarenSaikyuu");
		}
	}
}
