namespace LuXuan.PopupWindow
{
	public class PopupWindowProgressBarSetting
	{
		public delegate float UpdateProgressHandler();

		public delegate void OnFinishHandler();

		public event UpdateProgressHandler UpdateProgress;

		public event OnFinishHandler OnFinish;

		public PopupWindowProgressBarSetting(UpdateProgressHandler updateProgress, OnFinishHandler onFinish)
		{
			if (updateProgress != null)
			{
				UpdateProgress += updateProgress;
			}
			if (onFinish != null)
			{
				OnFinish += onFinish;
			}
		}

		public float GetUpdateProgress()
		{
			if (UpdateProgress != null)
			{
				return UpdateProgress();
			}
			return 0f;
		}

		public void InvokeOnFinishEvent()
		{
			OnFinish?.Invoke();
		}
	}
}
