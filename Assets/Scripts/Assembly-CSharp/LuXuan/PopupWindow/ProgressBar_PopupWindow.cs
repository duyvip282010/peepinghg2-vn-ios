using LuXuan.UI;

namespace LuXuan.PopupWindow
{
	public class ProgressBar_PopupWindow : ProgressBar
	{
		private PopupWindowProgressBarSetting _currentSetting;

		public bool IsFnished { get; private set; }

		public override void OnUpdate()
		{
			if (enabled)
			{
				base.OnUpdate();
				OnUpdate_PopupWindow();
			}
		}

		public virtual void SetSetting(PopupWindowProgressBarSetting setting)
		{
			_currentSetting = setting;
		}

		public virtual void ResetSetting()
		{
			_currentSetting = null;
			IsFnished = false;
			SetBar01(0f);
		}

		public virtual void OnUpdate_PopupWindow()
		{
			if (IsFull)
			{
				if (!IsFnished)
				{
					IsFnished = true;
					_currentSetting.InvokeOnFinishEvent();
				}
			}
			else
			{
				UpdateBar01(_currentSetting.GetUpdateProgress());
			}
		}
	}
}
