namespace LuXuan.NotificationTip
{
	public interface INotificationTipUI
	{
		void Init(INotificationTip tip);

		void AddTab(NotificationTipParams tParams);

		void ClearTab();
	}
}
