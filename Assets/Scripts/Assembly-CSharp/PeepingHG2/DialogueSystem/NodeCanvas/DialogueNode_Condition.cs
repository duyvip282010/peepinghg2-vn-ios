using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[ParadoxNotion.Design.Icon("Condition", false, "")]
	[Name("Task Condition", 0)]
	[Category("LuXuan")]
	[Description("如果條件為 true，則由左至右執行第一個子節點，否則執行第二個子節點。")]
	[Color("b3ff7f")]
	public class DialogueNode_Condition : DTNode, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement
	{
		[SerializeField]
		private ConditionTask _condition;

		public Task task
		{
			get
			{
				return _condition;
			}
			set
			{
				_condition = (ConditionTask)value;
			}
		}

		public override int maxOutConnections => 2;

		public override bool requireActorSelection => true;

		public ConditionTask GetCondition()
		{
			return _condition;
		}

		protected override Status OnExecute(Component agent, IBlackboard bb)
		{
			if (outConnections.Count == 0)
			{
				return Error("條件節點上沒有連接任何節點。");
			}
			if (_condition == null)
			{
				return Error("條件節點上沒有設置條件。");
			}
			bool flag = _condition.CheckOnce(finalActor.transform, graphBlackboard);
			status = (flag ? Status.Success : Status.Failure);
			DLGTree.Continue((!flag) ? 1 : 0);
			return status;
		}
	}
}
