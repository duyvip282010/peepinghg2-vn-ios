using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("畫廊回放：結束", 0)]
	[Category("劇情")]
	[Color("4a90d9")]
	[Description("畫廊回放播到這裡就結束（主線遊玩時直接通過）。")]
	public class PPNode_GalleryReplayEnd : PPNode_GalleryReplayMarkerBase
	{
		public override string name => "■ 畫廊回放結束：" + GalleryId;
	}
}
