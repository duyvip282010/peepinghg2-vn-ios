using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class LiteralUrgencyFunction : UrgencyFunction
	{
		[Tooltip("The literal value returned by this urgency function.")]
		[SerializeField]
		private float m_value;

		public float value
		{
			get
			{
				return m_value;
			}
			set
			{
				m_value = value;
			}
		}

		public override string typeName => value.ToString();

		public override float Compute(WorldModel worldModel)
		{
			return value;
		}
	}
}
