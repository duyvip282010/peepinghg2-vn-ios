using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class ParentQuestCondition : QuestCondition
	{
		[Tooltip("How many parents must be true.")]
		[SerializeField]
		private ConditionCountMode m_parentCountMode = ConditionCountMode.All;

		[Tooltip("If Parent Count Mode is Min, at least this many parents must be true.")]
		[SerializeField]
		private int m_minParentCount;

		public ConditionCountMode parentCountMode
		{
			get
			{
				return m_parentCountMode;
			}
			set
			{
				m_parentCountMode = value;
			}
		}

		public int minParentCount
		{
			get
			{
				return m_minParentCount;
			}
			set
			{
				m_minParentCount = value;
			}
		}

		public override string GetEditorName()
		{
			return parentCountMode switch
			{
				ConditionCountMode.All => "Parents: All True", 
				ConditionCountMode.Any => "Parents: Any True", 
				ConditionCountMode.Min => "Parents: At Least " + minParentCount + " True", 
				_ => base.GetEditorName(), 
			};
		}

		public override void StartChecking(System.Action trueAction)
		{
			base.StartChecking(trueAction);
			ConnectToParentNodes(add: true);
			CheckTrueParentCount();
		}

		public override void StopChecking()
		{
			base.StopChecking();
			ConnectToParentNodes(add: false);
		}

		protected void ConnectToParentNodes(bool add)
		{
			if (QuestMachine.debug)
			{
				Debug.Log("Quest Machine: ParentCountQuestCondition.ConnectToParentNodes(" + (add ? "listen for parent changes" : "stop listening for parent changes") + ")", quest);
			}
			if (quest == null || quest.nodeList == null || base.questNode == null || base.questNode.parentList == null)
			{
				return;
			}
			for (int i = 0; i < base.questNode.parentList.Count; i++)
			{
				QuestNode questNode = base.questNode.parentList[i];
				if (questNode != null)
				{
					questNode.stateChanged -= OnParentStateChange;
					if (add)
					{
						questNode.stateChanged += OnParentStateChange;
					}
				}
			}
		}

		protected void OnParentStateChange(QuestNode parentNode)
		{
			if (QuestMachine.debug)
			{
				Debug.Log("Quest Machine: ParentCountQuestCondition.OnParentStateChange(" + ((parentNode != null) ? parentNode.GetEditorName() : "null") + ")", quest);
			}
			if (parentNode != null && parentNode.GetState() == QuestNodeState.True)
			{
				CheckTrueParentCount();
			}
		}

		protected void CheckTrueParentCount()
		{
			CountTrueParents(QuestNodeState.True, out var nonoptionalCount, out var _, out var totalCount);
			switch (parentCountMode)
			{
			case ConditionCountMode.Any:
				if (totalCount >= 1)
				{
					SetTrue();
				}
				break;
			case ConditionCountMode.All:
				if (questNode != null && questNode.nonoptionalParentList != null && nonoptionalCount >= questNode.nonoptionalParentList.Count)
				{
					SetTrue();
				}
				break;
			case ConditionCountMode.Min:
				if (totalCount >= minParentCount)
				{
					SetTrue();
				}
				break;
			default:
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: Unrecognized ConditionCountMode '" + parentCountMode.ToString() + "'. Please contact the developer.", quest);
				}
				break;
			}
		}

		protected void CountTrueParents(QuestNodeState requiredState, out int nonoptionalCount, out int optionalCount, out int totalCount)
		{
			nonoptionalCount = 0;
			optionalCount = 0;
			if (base.questNode != null && base.questNode.parentList != null)
			{
				for (int i = 0; i < base.questNode.parentList.Count; i++)
				{
					QuestNode questNode = base.questNode.parentList[i];
					if (questNode != null && questNode.GetState() == requiredState)
					{
						if (questNode.isOptional)
						{
							optionalCount++;
						}
						else
						{
							nonoptionalCount++;
						}
					}
				}
			}
			totalCount = nonoptionalCount + optionalCount;
		}
	}
}
