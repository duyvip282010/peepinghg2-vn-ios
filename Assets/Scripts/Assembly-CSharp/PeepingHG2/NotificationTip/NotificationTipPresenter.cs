using System;
using LuXuan.NotificationTip;

namespace PeepingHG2.NotificationTip
{
	public class NotificationTipPresenter : IDisposable
	{
		private readonly INotificationTip _tip;

		private readonly INotificationTipUI _tipUI;

		public NotificationTipPresenter(INotificationTip tip, NotificationTipUIProvider tipUIProvider)
		{
			_tip = tip;
			_tipUI = tipUIProvider.Get();
			_tip.OnAdded += _tipUI.AddTab;
			_tip.OnClear += _tipUI.ClearTab;
		}

		public void Dispose()
		{
			_tip.OnAdded -= _tipUI.AddTab;
			_tip.OnClear -= _tipUI.ClearTab;
		}
	}
}
