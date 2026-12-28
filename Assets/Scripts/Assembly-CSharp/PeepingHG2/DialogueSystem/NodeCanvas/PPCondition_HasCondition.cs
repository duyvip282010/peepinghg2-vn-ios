using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("持有條件", 0)]
	[Category("劇情")]
	[Description("檢查玩家是否持有列出的條件 ID。預設全部持有才為 True；勾「任一持有即可」則任一持有就為 True。")]
	public class PPCondition_HasCondition : ConditionTask
	{
		[ParamLabel("條件ID")]
		public string[] ConditionIdList = new string[0];

		[ParamLabel("任一持有即可")]
		public bool AnyOf;

		protected override string info
		{
			get
			{
				string text = string.Join(AnyOf ? " 或 " : ", ", ConditionIdList);
				if (!AnyOf)
				{
					return "持有條件：" + text;
				}
				return "持有任一條件：" + text;
			}
		}

		protected override bool OnCheck()
		{
			if (!AnyOf)
			{
				return Singleton<PPNodeAction>.Instance.HasCondition(ConditionIdList);
			}
			return Singleton<PPNodeAction>.Instance.HasAnyCondition(ConditionIdList);
		}
	}
}
