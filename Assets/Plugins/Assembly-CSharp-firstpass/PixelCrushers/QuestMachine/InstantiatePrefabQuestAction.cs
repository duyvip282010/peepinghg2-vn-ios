using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class InstantiatePrefabQuestAction : QuestAction
	{
		[Tooltip("Prefab to instantiate.")]
		[SerializeField]
		private GameObject m_prefab;

		[Tooltip("Name of GameObject (usually an empty GameObject) where prefab should be instantiated.")]
		[SerializeField]
		private StringField m_locationTransform;

		[Tooltip("Remove '(Clone)' from end of instantiated object's name.")]
		[SerializeField]
		private bool m_useOriginalName;

		public GameObject prefab
		{
			get
			{
				return m_prefab;
			}
			set
			{
				m_prefab = value;
			}
		}

		public StringField locationTransform
		{
			get
			{
				return m_locationTransform;
			}
			set
			{
				m_locationTransform = value;
			}
		}

		public bool useOriginalName
		{
			get
			{
				return m_useOriginalName;
			}
			set
			{
				m_useOriginalName = value;
			}
		}

		public override string GetEditorName()
		{
			if (prefab == null)
			{
				return "Instantiate";
			}
			if (locationTransform == null)
			{
				return "Instantiate: " + prefab.name;
			}
			return "Instantiate: " + prefab.name + " at " + locationTransform;
		}

		public override void Execute()
		{
			if (prefab == null)
			{
				return;
			}
			GameObject gameObject = null;
			GameObject gameObject2 = (StringField.IsNullOrEmpty(locationTransform) ? null : GameObjectUtility.GameObjectHardFind(StringField.GetStringValue(locationTransform)));
			if (gameObject2 == null)
			{
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: Instantiating prefab '" + prefab?.ToString() + "'.", prefab);
				}
				gameObject = Object.Instantiate(prefab);
			}
			else
			{
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: Instantiating prefab '" + prefab?.ToString() + "' at " + locationTransform?.ToString() + ".", prefab);
				}
				gameObject = Object.Instantiate(prefab, gameObject2.transform.position, gameObject2.transform.rotation);
			}
			if (gameObject != null && useOriginalName)
			{
				int num = gameObject.name.LastIndexOf("(Clone)");
				if (num != -1)
				{
					gameObject.name = gameObject.name.Substring(0, num).TrimEnd();
				}
			}
		}
	}
}
