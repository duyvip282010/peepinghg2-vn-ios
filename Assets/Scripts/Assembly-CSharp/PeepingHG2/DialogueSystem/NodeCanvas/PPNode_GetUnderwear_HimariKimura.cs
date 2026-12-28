using LuXuan.DialogueSystem;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("獲得內衣：經理妻子 木村 陽葵", 0)]
	[Category("物品/內衣")]
	[Description("隨機給予木村 陽葵 的內衣（不排除已取得的，會拿到重複的）。")]
	public class PPNode_GetUnderwear_HimariKimura : PPNode_GetUnderwearBase
	{
		private static readonly DialogueActorId s_ActorId = new DialogueActorId("HimariKimura");

		protected override DialogueActorId TargetActorId => s_ActorId;

		protected override string DisplayName => "木村 陽葵";
	}
}
