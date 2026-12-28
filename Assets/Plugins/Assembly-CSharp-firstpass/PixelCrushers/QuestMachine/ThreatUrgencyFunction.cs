using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class ThreatUrgencyFunction : UrgencyFunction
	{
		[Tooltip("Multiply the urgency by the value of this curve, where the keys indicate the number of entities the observer is aware of.")]
		[SerializeField]
		private AnimationCurve m_entityCountMultiplier = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f), new Keyframe(10f, 10f), new Keyframe(50f, 20f));

		public AnimationCurve entityCountMultiplier
		{
			get
			{
				return m_entityCountMultiplier;
			}
			set
			{
				m_entityCountMultiplier = value;
			}
		}

		public override string typeName => "By Threat";

		public override float Compute(WorldModel worldModel)
		{
			if (worldModel == null)
			{
				Debug.LogError("Quest Machine: Internal error - world model is null.");
			}
			else if (worldModel.observer == null)
			{
				Debug.LogError("Quest Machine: Internal error - world model observer is null.");
			}
			else if (worldModel.observer.entityType == null)
			{
				Debug.LogError("Quest Machine: Observer's entity type is null. Do you need to assign an entity type to it?");
			}
			else if (worldModel.observed == null)
			{
				Debug.LogError("Quest Machine: Internal error - world model observed entity is null.");
			}
			else if (worldModel.observed.entityType == null)
			{
				Debug.LogError("Quest Machine: Observed entity's entity type is null. Do you need to assign an entity type to it?");
			}
			else
			{
				Faction faction = worldModel.observer.entityType.GetFaction();
				Faction faction2 = worldModel.observed.entityType.GetFaction();
				if (faction == null)
				{
					Debug.LogError("Quest Machine: " + worldModel.observer.entityType.name + " faction is null. Do you need to assign a faction?");
				}
				else
				{
					if (!(faction2 == null))
					{
						return entityCountMultiplier.Evaluate(worldModel.observed.count) * Mathf.Max(0f, 0f - faction.GetAffinity(faction2));
					}
					Debug.LogError("Quest Machine: " + worldModel.observed.entityType.name + " faction is null. Do you need to assign a faction?");
				}
			}
			return 0f;
		}
	}
}
