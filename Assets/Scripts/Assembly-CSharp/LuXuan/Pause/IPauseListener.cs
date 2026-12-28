namespace LuXuan.Pause
{
	public interface IPauseListener
	{
		void OnPause(PauseDetails details);

		void OnResume(PauseDetails details);

		void OnPauseLayer(PauseLayer layer);

		void OnResumeLayer(PauseLayer layer);
	}
}
