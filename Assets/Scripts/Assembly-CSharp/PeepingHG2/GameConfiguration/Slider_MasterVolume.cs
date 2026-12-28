using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.GameConfiguration
{
	[RequireComponent(typeof(Slider))]
	public class Slider_MasterVolume : MonoBehaviour
	{
		private Slider _slider;

		private IGameConfig _gameConfig;

		public Slider Slider
		{
			get
			{
				if (_slider == null)
				{
					_slider = GetComponent<Slider>();
				}
				return _slider;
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
			Slider.SetValueWithoutNotify(_gameConfig.Audio.MasterVolume);
		}

		private void OnSliderValueChanged(float value)
		{
			if (_gameConfig?.Audio != null)
			{
				_gameConfig.Audio.MasterVolume = value;
			}
		}
	}
}
