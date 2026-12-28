using System;
using R3;
using UnityEngine;

namespace LuXuan.PopupWindow
{
	public class PopupWindow_ProgressBar : PopupWindow
	{
		[Tooltip("表示現在進度的進度條。")]
		[SerializeField]
		private ProgressBar_PopupWindow _progressBar;

		private IDisposable _progressBarUpdateDisposable;

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			_progressBar.SetBar01(0f);
			_progressBarUpdateDisposable = Observable.EveryUpdate().Subscribe((Unit _) =>
			{
				_progressBar.OnUpdate();
			});
			_progressBarUpdateDisposable.RegisterTo(destroyCancellationToken);
		}

		protected override void OnBeforeClosed()
		{
			base.OnBeforeClosed();
			_progressBarUpdateDisposable?.Dispose();
		}

		public override void SetSetting<TSetting>(TSetting setting)
		{
			if (!(setting is PopupWindowSetting_ProgressBar))
			{
				throw new Exception($"[PopupWindow_MutiOptions.SetContent] 傳入的設定類型 {setting.GetType()} 不是 {typeof(PopupWindowSetting_ProgressBar)}。");
			}
			base.SetSetting(setting);
			PopupWindowSetting_ProgressBar popupWindowSetting_ProgressBar = setting as PopupWindowSetting_ProgressBar;
			_progressBar.SetSetting(popupWindowSetting_ProgressBar.ProgressBarSetting);
		}

		public override void ResetSetting()
		{
			base.ResetSetting();
			_progressBar.ResetSetting();
		}
	}
}
