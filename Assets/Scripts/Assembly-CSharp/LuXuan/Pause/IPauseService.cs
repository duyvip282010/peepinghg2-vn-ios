namespace LuXuan.Pause
{
	public interface IPauseService
	{
		bool IsPaused { get; }

		void RegisterListener(IPauseListener listener, bool checkPauseStatus = true);

		void UnregisterListener(IPauseListener listener);

		void RegisterCondition(IPauseCondition condition);

		void UnregisterCondition(IPauseCondition condition);

		void TogglePause(PauseLayer layer);

		bool Pause(PauseLayer layer);

		bool Pause(PauseLayer layer, IPauseCondition registerCondition);

		void Resume(PauseLayer layer);

		void Resume(PauseLayer layer, IPauseCondition unregisterCondition);

		bool CanPause();
	}
}
