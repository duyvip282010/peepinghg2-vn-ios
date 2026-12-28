using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class Drive : ScriptableObject
	{
		[Tooltip("Description of this drive.")]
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
	}
}
