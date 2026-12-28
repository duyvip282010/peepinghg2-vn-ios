using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class QuestDatabase : ScriptableObject
	{
		[Tooltip("This description field is for your internal reference. Not seen by the player.")]
		[TextArea]
		[SerializeField]
		private string m_description;

		[Tooltip("Quests to include in the database.")]
		[SerializeField]
		private List<Quest> m_questAssets = new List<Quest>();

		[Tooltip("Images used by EntityType assets. Click 'Collect Images' automatically fill list this from a folder of EntityTypes.")]
		[SerializeField]
		private List<Sprite> m_images;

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

		public List<Quest> questAssets => m_questAssets;

		public List<Sprite> images
		{
			get
			{
				return m_images;
			}
			set
			{
				m_images = value;
			}
		}

		public void RegisterImages()
		{
			for (int i = 0; i < images.Count; i++)
			{
				QuestMachine.RegisterImage(images[i]);
			}
		}
	}
}
