using LuXuan.InteractSystem;
using LuXuan.NotificationTip;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class InteractableMono_Test : InteractableMono
	{
		[Inject]
		private readonly INotificationTip _notificationTipUI;

		public override void OnStartInteract(IInteractor interactor)
		{
			_notificationTipUI.Add(NotificationTipTabStyle.Normal, "Normal Notification");
			_notificationTipUI.Add(NotificationTipTabStyle.Normal, "Stackable Notification 1", isStackable: true);
			_notificationTipUI.Add(NotificationTipTabStyle.Test, "Different Style Notification");
		}

		public override void OnUpdateInteract(IInteractor interactor)
		{
		}

		public override void OnStopInteract(IInteractor interactor)
		{
		}
	}
}
