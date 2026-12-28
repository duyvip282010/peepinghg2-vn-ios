using LuXuan.UI;

namespace PeepingHG2.GameConfiguration
{
	public class MuteToggle : LToggle
	{
		private IGameConfig _gameConfig;

		public void Initialize(IGameConfig gameConfig)
		{
			_gameConfig = gameConfig;
			Switch(_gameConfig.Audio.Mute, notifyEvent: false, playAudio: false, instantTransition: true);
			SetOnSwitchAction(OnMuteSwitched);
		}

		private void OnMuteSwitched(bool isOn)
		{
			if (_gameConfig?.Audio != null && _gameConfig.Audio.Mute != isOn)
			{
				_gameConfig.Audio.Mute = isOn;
			}
		}
	}
}
