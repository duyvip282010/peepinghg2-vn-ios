using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestAlertDisplayer : MonoBehaviour, IMessageHandler
	{
		[Tooltip("The Quest Alert UI to use. If unassigned, use the QuestMachine's default UI.")]
		[SerializeField]
		[IQuestAlertUIInspectorField]
		private Object m_questAlertUI;

		public IQuestAlertUI questAlertUI
		{
			get
			{
				if (!(m_questAlertUI != null))
				{
					return QuestMachine.defaultQuestAlertUI;
				}
				return m_questAlertUI as IQuestAlertUI;
			}
			set
			{
				m_questAlertUI = value as Object;
			}
		}

		private void OnEnable()
		{
			MessageSystem.AddListener(this, "Quest Alert", string.Empty);
		}

		private void OnDisable()
		{
			MessageSystem.RemoveListener(this);
		}

		public void OnMessage(MessageArgs messageArgs)
		{
			List<QuestContent> contents = ((messageArgs.values != null && messageArgs.values.Length != 0) ? (messageArgs.values[0] as List<QuestContent>) : null);
			questAlertUI.ShowAlert(messageArgs.parameter, contents);
		}
	}
}
