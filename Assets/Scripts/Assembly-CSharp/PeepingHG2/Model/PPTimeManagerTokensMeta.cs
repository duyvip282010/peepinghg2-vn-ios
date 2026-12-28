using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "time_manager_tokens", menuName = "PeepingHG2/時間/時間管理器條件設定")]
	public class PPTimeManagerTokensMeta : ScriptableObject
	{
		[SerializeField]
		private PPConditionGroup m_DefaultAdvanceTimeConditions = new PPConditionGroup();

		public PPConditionGroup DefaultAdvanceTimeConditions => m_DefaultAdvanceTimeConditions;
	}
}
