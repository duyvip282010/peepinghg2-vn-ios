using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("獲得內衣：女上司 中野 凜", 0)]
	[Category("物品/內衣")]
	[Description("隨機給予中野 凜 的內衣（不排除已取得的，會拿到重複的）。")]
	public class PPNode_GetUnderwear_RinNakano : PPNode_GetUnderwearBase
	{
		private static readonly DialogueActorId s_ActorId = new DialogueActorId("RinNakano");

		protected override DialogueActorId TargetActorId => s_ActorId;

		protected override string DisplayName => "中野 凜";
	}
}
