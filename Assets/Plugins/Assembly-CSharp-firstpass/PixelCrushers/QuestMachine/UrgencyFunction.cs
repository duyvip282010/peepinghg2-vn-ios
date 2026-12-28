using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public abstract class UrgencyFunction : ScriptableObject
	{
		[Tooltip("Description of this urgency function.")]
		[TextArea]
		[SerializeField]
		private string m_description;

		public string description
		{
			get
			{
				return m_description;
			}
			set
			{
				m_description = value;
			}
		}

		public abstract string typeName { get; }

		public abstract float Compute(WorldModel worldModel);
	}
}
