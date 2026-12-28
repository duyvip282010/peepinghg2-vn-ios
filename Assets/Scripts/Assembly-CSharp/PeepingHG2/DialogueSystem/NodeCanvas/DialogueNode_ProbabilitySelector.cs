using System.Collections.Generic;
using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[ParadoxNotion.Design.Icon("ProbabilitySelector", false, "")]
	[Name("Probability Selector", 0)]
	[Category("LuXuan")]
	[Description("根據每個子節點的權重，隨機選擇一個執行。每個子節點都可以選擇設定一個條件，當條件為 false 時將其排除。")]
	[Color("b3ff7f")]
	public class DialogueNode_ProbabilitySelector : DTNode
	{
		public class Option
		{
			public BBParameter<float> Weight;

			public ConditionTask Condition;

			public Option(float weightValue, IBlackboard bbValue)
			{
				Weight = new BBParameter<float>
				{
					value = weightValue,
					bb = bbValue
				};
				Condition = null;
			}
		}

		[SerializeField]
		[AutoSortWithChildrenConnections]
		private List<Option> _options = new List<Option>();

		private List<int> _successIndeces;

		public int OptionCount => _options.Count;

		public override int maxOutConnections => -1;

		public Option GetOption(int i)
		{
			return _options[i];
		}

		public override void OnChildConnected(int index)
		{
			if (_options.Count < outConnections.Count)
			{
				_options.Insert(index, new Option(1f, graphBlackboard));
			}
		}

		public override void OnChildDisconnected(int index)
		{
			_options.RemoveAt(index);
		}

		protected override Status OnExecute(Component agent, IBlackboard blackboard)
		{
			_successIndeces = new List<int>();
			for (int i = 0; i < outConnections.Count; i++)
			{
				ConditionTask condition = _options[i].Condition;
				if (condition == null || condition.CheckOnce(finalActor.transform, blackboard))
				{
					_successIndeces.Add(i);
				}
			}
			float num = Random.Range(0f, GetTotal());
			for (int j = 0; j < outConnections.Count; j++)
			{
				if (_successIndeces.Contains(j))
				{
					if (!(num > _options[j].Weight.value))
					{
						DLGTree.Continue(j);
						return Status.Success;
					}
					num -= _options[j].Weight.value;
				}
			}
			return Status.Failure;
		}

		private float GetTotal()
		{
			float num = 0f;
			for (int i = 0; i < _options.Count; i++)
			{
				Option option = _options[i];
				if (_successIndeces == null || _successIndeces.Contains(i))
				{
					num += option.Weight.value;
				}
			}
			return num;
		}

		protected override void OnReset()
		{
			_successIndeces = null;
		}
	}
}
