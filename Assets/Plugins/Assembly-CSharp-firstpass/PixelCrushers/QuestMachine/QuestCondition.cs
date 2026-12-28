using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public abstract class QuestCondition : QuestSubasset
	{
		protected System.Action trueAction = () =>
		{
		};

		private bool m_isChecking;

		[HideInInspector]
		[SerializeField]
		private bool m_alreadyTrue;

		protected virtual bool isChecking
		{
			get
			{
				return m_isChecking;
			}
			set
			{
				m_isChecking = value;
			}
		}

		public virtual bool alreadyTrue
		{
			get
			{
				return m_alreadyTrue;
			}
			set
			{
				m_alreadyTrue = value;
			}
		}

		public override void SetRuntimeReferences(Quest quest, QuestNode questNode)
		{
			base.SetRuntimeReferences(quest, questNode);
			isChecking = false;
		}

		public virtual void StartChecking(System.Action trueAction)
		{
			isChecking = true;
			this.trueAction = trueAction;
		}

		public virtual void StopChecking()
		{
			isChecking = false;
		}

		public virtual void SetTrue()
		{
			if (!alreadyTrue)
			{
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: " + GetType().Name + ".SetTrue()", quest);
				}
				alreadyTrue = true;
				StopChecking();
				trueAction();
			}
		}

		public virtual void ResetState()
		{
			StopChecking();
			alreadyTrue = false;
		}

		public virtual bool Recheck()
		{
			return m_alreadyTrue;
		}
	}
}
