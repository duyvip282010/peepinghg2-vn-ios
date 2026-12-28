using System.Collections.Generic;
using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[ParadoxNotion.Design.Icon("Selector", false, "")]
	[Name("Multiple Task Condition", 0)]
	[Category("LuXuan")]
	[Description("可以判斷複數個條件，並由左至右執行第一個條件為 true 的子節點。")]
	[Color("b3ff7f")]
	public class DialogueNode_MultipleCondition : DTNode
	{
		[SerializeField]
		[AutoSortWithChildrenConnections]
		private List<ConditionTask> _conditions = new List<ConditionTask>();

		public int ConditionCount => _conditions.Count;

		public override int maxOutConnections => -1;

		public ConditionTask GetCondition(int index)
		{
			return _conditions[index];
		}

		public override void OnChildConnected(int index)
		{
			if (_conditions.Count < outConnections.Count)
			{
				_conditions.Insert(index, null);
			}
		}

		public override void OnChildDisconnected(int index)
		{
			_conditions.RemoveAt(index);
		}

		protected override Status OnExecute(Component agent, IBlackboard bb)
		{
			if (outConnections.Count == 0)
			{
				return Error("條件節點上沒有連接任何節點。");
			}
			for (int i = 0; i < outConnections.Count; i++)
			{
				if (_conditions[i] == null || _conditions[i].CheckOnce(finalActor.transform, graphBlackboard))
				{
					DLGTree.Continue(i);
					return Status.Success;
				}
			}
			DLGTree.Stop(success: false);
			return Status.Failure;
		}
	}
}
