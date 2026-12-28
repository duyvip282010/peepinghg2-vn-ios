using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class AnimatorQuestAction : QuestAction
	{
		[Tooltip("Name of GameObject that has Animator.")]
		[SerializeField]
		private StringField m_gameObjectName;

		[Tooltip("How to control Animator.")]
		[SerializeField]
		private AnimatorControlAction m_action;

		[Tooltip("State or parameter to control.")]
		[SerializeField]
		private StringField m_target;

		[Tooltip("Boolean value.")]
		[SerializeField]
		private bool m_boolValue;

		[Tooltip("Float value.")]
		[SerializeField]
		private float m_floatValue;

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

		public AnimatorControlAction action
		{
			get
			{
				return m_action;
			}
			set
			{
				m_action = value;
			}
		}

		public StringField target
		{
			get
			{
				return m_target;
			}
			set
			{
				m_target = value;
			}
		}

		public bool boolValue
		{
			get
			{
				return m_boolValue;
			}
			set
			{
				m_boolValue = value;
			}
		}

		public float floatValue
		{
			get
			{
				return m_floatValue;
			}
			set
			{
				m_floatValue = value;
			}
		}

		public override string GetEditorName()
		{
			if (StringField.IsNullOrEmpty(gameObjectName))
			{
				return "Control Animator";
			}
			return action switch
			{
				AnimatorControlAction.Play => "Animator on " + gameObjectName?.ToString() + ": Play state " + target, 
				AnimatorControlAction.SetTrigger => "Animator on " + gameObjectName?.ToString() + ": Set " + target, 
				AnimatorControlAction.SetBool => "Animator on " + gameObjectName?.ToString() + ": Set " + target?.ToString() + " to " + boolValue, 
				AnimatorControlAction.SetFloat => "Animator on " + gameObjectName?.ToString() + ": Set " + target?.ToString() + " to " + floatValue, 
				_ => "Animator on " + gameObjectName?.ToString() + ": Action not set yet", 
			};
		}

		public override void Execute()
		{
			if (StringField.IsNullOrEmpty(gameObjectName) || StringField.IsNullOrEmpty(target))
			{
				return;
			}
			GameObject gameObject = GameObjectUtility.GameObjectHardFind(StringField.GetStringValue(gameObjectName));
			if (gameObject == null)
			{
				if (QuestMachine.debug)
				{
					Debug.LogWarning("Quest Machine: AnimatorQuestAction can't find a GameObject named '" + gameObjectName?.ToString() + "'.");
				}
				return;
			}
			Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
			if (componentInChildren == null)
			{
				if (QuestMachine.debug)
				{
					Debug.LogWarning("Quest Machine: AnimatorQuestAction: " + gameObjectName?.ToString() + " doesn't have an Animator.");
				}
				return;
			}
			switch (action)
			{
			case AnimatorControlAction.Play:
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: " + gameObjectName?.ToString() + ": Crossfading to state '" + target?.ToString() + "'.", gameObject);
				}
				componentInChildren.CrossFade(StringField.GetStringValue(target), floatValue);
				break;
			case AnimatorControlAction.SetTrigger:
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: " + gameObjectName?.ToString() + ": Setting trigger '" + target?.ToString() + "'.", gameObject);
				}
				componentInChildren.SetTrigger(StringField.GetStringValue(target));
				break;
			case AnimatorControlAction.SetBool:
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: " + gameObjectName?.ToString() + ": Setting '" + target?.ToString() + "' to " + boolValue, gameObject);
				}
				componentInChildren.SetBool(StringField.GetStringValue(target), boolValue);
				break;
			case AnimatorControlAction.SetFloat:
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: " + gameObjectName?.ToString() + ": Setting '" + target?.ToString() + "' to " + floatValue, gameObject);
				}
				componentInChildren.SetFloat(StringField.GetStringValue(target), floatValue);
				break;
			}
		}
	}
}
