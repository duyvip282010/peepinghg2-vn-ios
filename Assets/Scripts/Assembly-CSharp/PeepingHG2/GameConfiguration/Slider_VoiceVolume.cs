using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.GameConfiguration
{
	[RequireComponent(typeof(Slider))]
	public class Slider_VoiceVolume : MonoBehaviour
	{
		private Slider _Slider;

		private IGameConfig _gameConfig;

		public Slider Slider
		{
			get
			{
				if (_Slider == null)
				{
					_Slider = GetComponent<Slider>();
				}
				return _Slider;
			}
		}

		protected void OnEnable()
		{
			Slider.onValueChanged.AddListener(OnSliderValueChanged);
		}

		protected void OnDisable()
		{
			Slider.onValueChanged.RemoveListener(OnSliderValueChanged);
		}

		public void Initialize(IGameConfig gameConfig)
		{
			_gameConfig = gameConfig;
			Slider.SetValueWithoutNotify(_gameConfig.Audio.VoiceVolume);
		}

		private void OnSliderValueChanged(float value)
		{
			if (_gameConfig?.Audio != null)
			{
				_gameConfig.Audio.VoiceVolume = value;
			}
		}
	}
}
