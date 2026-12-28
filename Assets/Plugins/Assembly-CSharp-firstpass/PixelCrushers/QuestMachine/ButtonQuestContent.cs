using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class ButtonQuestContent : IconQuestContent
	{
		public const int NoGroup = -1;

		[Tooltip("Group number this button belongs to, or -1 if none. When one button in group is clicked, all buttons in group become non-interactable.")]
		[SerializeField]
		private int m_groupNumber = -1;

		[Tooltip("The actions to run when the button is clicked.")]
		[SerializeField]
		private List<QuestAction> m_actionList = new List<QuestAction>();

		[HideInInspector]
		[SerializeField]
		public QuestActionProxyContainer m_actionsProxy;

		public int groupNumber
		{
			get
			{
				return m_groupNumber;
			}
			set
			{
				m_groupNumber = value;
			}
		}

		public List<QuestAction> actionList
		{
			get
			{
				return m_actionList;
			}
			set
			{
				m_actionList = value;
			}
		}

		public virtual bool interactable
		{
			get
			{
				if (actionList != null)
				{
					return actionList.Count > 0;
				}
				return false;
			}
		}

		public override string GetEditorName()
		{
			if (StringField.IsNullOrEmpty(caption))
			{
				if (!(image != null))
				{
					return "Button";
				}
				return "Button: " + image.name;
			}
			return "Button: " + ((count > 1) ? (count + " ") : string.Empty) + caption;
		}

		public override void SetRuntimeReferences(Quest quest, QuestNode questNode)
		{
			base.SetRuntimeReferences(quest, questNode);
			if (actionList == null)
			{
				return;
			}
			for (int i = 0; i < actionList.Count; i++)
			{
				if (!(actionList[i] == null))
				{
					actionList[i].SetRuntimeReferences(quest, questNode);
				}
			}
		}

		public override void OnBeforeProxySerialization()
		{
			base.OnBeforeProxySerialization();
			m_actionsProxy = new QuestActionProxyContainer(actionList);
		}

		public override void OnAfterProxyDeserialization()
		{
			base.OnAfterProxyDeserialization();
			actionList = QuestActionProxyContainer.CreateList(m_actionsProxy);
			m_actionsProxy = null;
		}

		public override void CloneSubassetsInto(QuestSubasset copy)
		{
			base.CloneSubassetsInto(copy);
			ButtonQuestContent buttonQuestContent = copy as ButtonQuestContent;
			if (!(buttonQuestContent == null))
			{
				buttonQuestContent.actionList = QuestSubasset.CloneList(actionList, quest);
			}
		}
	}
}
