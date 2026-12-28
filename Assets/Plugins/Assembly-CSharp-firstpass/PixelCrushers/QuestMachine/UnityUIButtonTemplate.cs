using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIButtonTemplate : UnityUIIconTemplate
	{
		[Tooltip("Button UI element.")]
		[SerializeField]
		private Button m_button;

		private List<QuestAction> m_actions;

		private int m_groupNumber = -1;

		public Button button
		{
			get
			{
				return m_button;
			}
			set
			{
				m_button = value;
			}
		}

		protected List<QuestAction> actions
		{
			get
			{
				return m_actions;
			}
			set
			{
				m_actions = value;
			}
		}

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

		public override void Awake()
		{
			base.Awake();
			if (button == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: UI Button is unassigned.", this);
			}
		}

		public virtual void Assign(Sprite sprite, int count, string caption, List<QuestAction> actions)
		{
			Assign(sprite, Color.white, count, caption, actions);
		}

		public virtual void Assign(Sprite sprite, Color color, int count, string caption, List<QuestAction> actions)
		{
			base.Assign(sprite, color, count, caption);
			this.actions = actions;
			button.onClick.RemoveAllListeners();
			if (actions != null)
			{
				button.onClick.AddListener(ExecuteActions);
			}
		}

		public virtual void Assign(Sprite sprite, string caption, List<QuestAction> actions)
		{
			Assign(sprite, 1, caption, actions);
		}

		public virtual void Assign(Sprite sprite, int count, string caption, UnityAction unityAction)
		{
			Assign(sprite, count, caption);
			if (unityAction != null)
			{
				button.onClick.AddListener(unityAction);
			}
			else
			{
				button.interactable = false;
			}
		}

		public virtual void Assign(Sprite sprite, string caption, UnityAction unityAction)
		{
			Assign(sprite, 1, caption, unityAction);
		}

		protected virtual void ExecuteActions()
		{
			if (actions == null)
			{
				return;
			}
			for (int i = 0; i < actions.Count; i++)
			{
				if (actions[i] != null)
				{
					actions[i].Execute();
				}
			}
			if (groupNumber != -1)
			{
				MessageSystem.SendMessage(this, "Group Button Clicked", string.Empty, groupNumber);
			}
		}
	}
}
