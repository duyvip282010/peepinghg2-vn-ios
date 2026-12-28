using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("畫廊回放：開始", 0)]
	[Category("劇情")]
	[Color("4a90d9")]
	[Description("畫廊回放從這裡開始播（主線遊玩時直接通過）。\n畫廊項目的對話樹指向這棵主線樹，回放會跳過前面的節點、直接從這個標記開始，播到同一個畫廊ID的「畫廊回放：結束」為止。")]
	public class PPNode_GalleryReplayStart : PPNode_GalleryReplayMarkerBase
	{
		public override string name => "▶ 畫廊回放開始：" + GalleryId;
	}
}
