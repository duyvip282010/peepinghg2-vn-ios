using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public abstract class RewardSystem : MonoBehaviour
	{
		[Tooltip("Probability that this reward system will give a reward, where 0 is never and 1 is always.")]
		[Range(0f, 1f)]
		[SerializeField]
		public float probability = 1f;

		public virtual int DetermineReward(int points, Quest quest, EntityType entityType)
		{
			return DetermineReward(points, quest);
		}

		public virtual int DetermineReward(int points, Quest quest)
		{
			return points;
		}
	}
}
