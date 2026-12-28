using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestConditionSet
	{
		[Tooltip("Conditions in this condition set.")]
		[SerializeField]
		private List<QuestCondition> m_conditionList = new List<QuestCondition>();

		[Tooltip("How many conditions need to be true.")]
		[SerializeField]
		private ConditionCountMode m_conditionCountMode;

		[Tooltip("If the Condition Count Mode is Min, at least this many conditions must be true.")]
		[SerializeField]
		private int m_minConditionCount;

		[HideInInspector]
		[SerializeField]
		private int m_numTrueConditions;

		private System.Action m_trueAction = () =>
		{
		};

		private bool m_isChecking;

		public List<QuestCondition> conditionList
		{
			get
			{
				return m_conditionList;
			}
			set
			{
				m_conditionList = value;
			}
		}

		public ConditionCountMode conditionCountMode
		{
			get
			{
				return m_conditionCountMode;
			}
			set
			{
				m_conditionCountMode = value;
			}
		}

		public int minConditionCount
		{
			get
			{
				return m_minConditionCount;
			}
			set
			{
				m_minConditionCount = value;
			}
		}

		public int numTrueConditions
		{
			get
			{
				return m_numTrueConditions;
			}
			set
			{
				m_numTrueConditions = value;
			}
		}

		public bool areConditionsMet
		{
			get
			{
				if (conditionList == null || conditionList.Count == 0)
				{
					return true;
				}
				switch (conditionCountMode)
				{
				case ConditionCountMode.All:
					return numTrueConditions >= conditionList.Count;
				case ConditionCountMode.Any:
					return numTrueConditions > 0;
				case ConditionCountMode.Min:
					return numTrueConditions >= minConditionCount;
				default:
					if (Debug.isDebugBuild)
					{
						Debug.LogWarning("Quest Machine: Internal error. Unrecognized condition count mode '" + conditionCountMode.ToString() + "'. Please contact the developer.");
					}
					return false;
				}
			}
		}

		public void SetRuntimeReferences(Quest quest, QuestNode questNode)
		{
			if (conditionList == null)
			{
				return;
			}
			for (int i = 0; i < conditionList.Count; i++)
			{
				if (conditionList[i] != null)
				{
					conditionList[i].SetRuntimeReferences(quest, questNode);
				}
			}
		}

		public void CloneSubassetsInto(QuestConditionSet copy, Quest quest = null)
		{
			if (copy == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: QuestConditionSet.CloneSubassetsInto() failed because copy is invalid.");
				}
			}
			else
			{
				copy.conditionList = QuestSubasset.CloneList(conditionList, quest);
			}
		}

		public void DestroySubassets()
		{
			QuestSubasset.DestroyList(conditionList);
		}

		public void StartChecking(System.Action trueAction)
		{
			if (m_isChecking || conditionList == null)
			{
				return;
			}
			m_isChecking = true;
			m_trueAction = trueAction;
			for (int i = 0; i < conditionList.Count; i++)
			{
				if (conditionList[i] != null && !conditionList[i].alreadyTrue)
				{
					conditionList[i].StartChecking(OnTrueCondition);
				}
			}
		}

		public void StopChecking()
		{
			if (!m_isChecking || conditionList == null)
			{
				return;
			}
			for (int i = 0; i < conditionList.Count; i++)
			{
				if (conditionList[i] != null)
				{
					conditionList[i].StopChecking();
				}
			}
			m_isChecking = false;
		}

		public void ResetConditions()
		{
			StopChecking();
			for (int i = 0; i < conditionList.Count; i++)
			{
				if (conditionList[i] != null)
				{
					conditionList[i].ResetState();
				}
			}
			m_isChecking = false;
			numTrueConditions = 0;
		}

		public bool RecheckConditions()
		{
			if (!areConditionsMet)
			{
				return false;
			}
			int num = 0;
			foreach (QuestCondition condition in conditionList)
			{
				if (condition.Recheck())
				{
					num++;
					if (conditionCountMode == ConditionCountMode.Any)
					{
						return true;
					}
					if (conditionCountMode == ConditionCountMode.Min && num >= minConditionCount)
					{
						return true;
					}
				}
				else if (conditionCountMode == ConditionCountMode.All)
				{
					return false;
				}
			}
			return true;
		}

		private void OnTrueCondition()
		{
			numTrueConditions++;
			if (areConditionsMet)
			{
				SetTrue();
			}
		}

		private void SetTrue()
		{
			m_trueAction();
		}

		public static int ConditionCount(QuestConditionSet conditionSet)
		{
			if (conditionSet == null || conditionSet.conditionList == null)
			{
				return 0;
			}
			return conditionSet.conditionList.Count;
		}
	}
}
