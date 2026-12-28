using UnityEngine;
using UnityEngine.Events;

namespace PixelCrushers.QuestMachine
{
	public class UnityEventQuestAction : QuestAction
	{
		[SerializeField]
		private UnityEvent m_onExecute = new UnityEvent();

		public UnityEvent onExecute => m_onExecute;

		public override string GetEditorName()
		{
			return "UnityEvent";
		}

		public override void Execute()
		{
			if (m_onExecute != null)
			{
				m_onExecute.Invoke();
			}
		}
	}
}
