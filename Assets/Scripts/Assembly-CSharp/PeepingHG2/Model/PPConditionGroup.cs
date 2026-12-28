using System;
using System.Collections.Generic;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPConditionGroup
	{
		[Tooltip("放行條件：有任一放行條件滿足時，則放行 (OR 邏輯)")]
		[SerializeField]
		private List<PPConditionToken> m_RequiredConditions = new List<PPConditionToken>();

		[Tooltip("拒絕條件：有任一拒絕條件滿足時，即拒絕放行 (OR 邏輯)")]
		[SerializeField]
		private List<PPConditionToken> m_DenialConditions = new List<PPConditionToken>();

		public List<PPConditionToken> RequiredConditions => m_RequiredConditions;

		public List<PPConditionToken> DenialConditions => m_DenialConditions;

		public void AddCondition(PPConditionToken token, bool isDenial = true)
		{
			if (token != null)
			{
				if (isDenial)
				{
					m_DenialConditions.Add(token);
				}
				else
				{
					m_RequiredConditions.Add(token);
				}
			}
		}

		public void RemoveCondition(PPConditionToken token)
		{
			if (token != null)
			{
				m_RequiredConditions?.Remove(token);
				m_DenialConditions?.Remove(token);
			}
		}

		public bool Evaluate(out PPConditionToken failedToken)
		{
			failedToken = null;
			if (m_DenialConditions != null)
			{
				foreach (PPConditionToken denialCondition in m_DenialConditions)
				{
					if (PPConditionEvaluator.IsSatisfied(denialCondition))
					{
						failedToken = denialCondition;
						return false;
					}
				}
			}
			if (m_RequiredConditions != null && m_RequiredConditions.Count > 0)
			{
				bool flag = false;
				PPConditionToken pPConditionToken = null;
				foreach (PPConditionToken requiredCondition in m_RequiredConditions)
				{
					if (pPConditionToken == null)
					{
						pPConditionToken = requiredCondition;
					}
					if (PPConditionEvaluator.IsSatisfied(requiredCondition))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					failedToken = pPConditionToken;
					return false;
				}
			}
			return true;
		}

		public void RemoveTokenByKey(string key)
		{
			if (!string.IsNullOrEmpty(key))
			{
				m_RequiredConditions?.RemoveAll((PPConditionToken t) => t.TokenKey == key);
				m_DenialConditions?.RemoveAll((PPConditionToken t) => t.TokenKey == key);
			}
		}

		public void ResetState(PPInteractableManager interactableManager)
		{
			if (interactableManager != null)
			{
				m_RequiredConditions?.RemoveAll((PPConditionToken t) => !string.IsNullOrEmpty(t.TokenKey));
				m_DenialConditions?.RemoveAll((PPConditionToken t) => !string.IsNullOrEmpty(t.TokenKey));
			}
		}

		public void Clear()
		{
			m_RequiredConditions?.Clear();
			m_DenialConditions?.Clear();
		}
	}
}
