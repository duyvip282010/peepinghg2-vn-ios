using PeepingHG2.Event;
using PeepingHG2.Messenger;

namespace PeepingHG2.Manager
{
	public class PPComputerUnreadState
	{
		private readonly PPMessengerManager m_MessengerManager;

		private readonly PPTaskManager m_TaskManager;

		private readonly PPMonitorRedDot m_MonitorRedDot;

		public bool HasUnreadMessages => m_MessengerManager.HasUnreadMessages;

		public bool HasUnreadTasks => m_TaskManager.HasUnreadTasks;

		public bool HasNewMonitorContent => m_MonitorRedDot.HasAny;

		public bool HasAny
		{
			get
			{
				if (!HasUnreadMessages && !HasUnreadTasks)
				{
					return HasNewMonitorContent;
				}
				return true;
			}
		}

		public event PPSimpleEvent OnChanged;

		public PPComputerUnreadState(PPMessengerManager messengerManager, PPTaskManager taskManager, PPMonitorRedDot monitorRedDot)
		{
			m_MessengerManager = messengerManager;
			m_TaskManager = taskManager;
			m_MonitorRedDot = monitorRedDot;
			m_MessengerManager.OnUnreadStatusChanged += HandleSourceChanged;
			m_TaskManager.OnUnreadStatusChanged += HandleSourceChanged;
			m_MonitorRedDot.OnChanged += HandleSourceChanged;
		}

		private void HandleSourceChanged()
		{
			OnChanged?.Invoke();
		}
	}
}
