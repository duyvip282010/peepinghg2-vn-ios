using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class ActivateGameObjectQuestAction : QuestAction
	{
		[Tooltip("Name of GameObject to activate or deactivate.")]
		[SerializeField]
		private StringField m_gameObjectName;

		[Tooltip("Tick to activate, untick to deactivate.")]
		[SerializeField]
		private bool m_state;

		public StringField gameObjectName
		{
			get
			{
				return m_gameObjectName;
			}
			set
			{
				m_gameObjectName = value;
			}
		}

		public bool state
		{
			get
			{
				return m_state;
			}
			set
			{
				m_state = value;
			}
		}

		public override string GetEditorName()
		{
			if (StringField.IsNullOrEmpty(gameObjectName))
			{
				return "Activate GameObject";
			}
			return (state ? "Activate" : "Deactivate") + " GameObject: '" + gameObjectName?.ToString() + "'";
		}

		public override void Execute()
		{
			if (StringField.IsNullOrEmpty(gameObjectName))
			{
				return;
			}
			GameObject gameObject = GameObjectUtility.GameObjectHardFind(StringField.GetStringValue(gameObjectName));
			if (gameObject == null)
			{
				if (QuestMachine.debug)
				{
					Debug.LogWarning("Quest Machine: ActivateGameObjectQuestAction can't find a GameObject named '" + gameObjectName?.ToString() + "'.");
				}
				return;
			}
			if (QuestMachine.debug)
			{
				Debug.Log("Quest Machine: Setting GameObject '" + gameObjectName?.ToString() + "' " + (state ? "active." : "inactive."));
			}
			gameObject.SetActive(state);
		}
	}
}
