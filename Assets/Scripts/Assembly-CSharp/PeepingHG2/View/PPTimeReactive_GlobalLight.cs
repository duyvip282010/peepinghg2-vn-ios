using System.Collections.Generic;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PeepingHG2.View
{
	public class PPTimeReactive_GlobalLight : PPTimeReactiveView
	{
		[Header("Global Light Settings")]
		[SerializeField]
		private Light2D _globalLight;

		[SerializeField]
		private List<TimePhaseLightSettings> _lightSettings;

		private Dictionary<PPTimeOfDay, TimePhaseLightSettings> _settingsMap;

		public override void Init(PPGameTimeManager timeManager)
		{
			_settingsMap = new Dictionary<PPTimeOfDay, TimePhaseLightSettings>();
			foreach (TimePhaseLightSettings lightSetting in _lightSettings)
			{
				if (!_settingsMap.ContainsKey(lightSetting.TimeOfDay))
				{
					_settingsMap.Add(lightSetting.TimeOfDay, lightSetting);
				}
			}
			base.Init(timeManager);
		}

		protected override void OnTimeUpdate(PPTimeOfDay timeOfDay, PPWeekday weekday)
		{
			if (_settingsMap.TryGetValue(timeOfDay, out var value))
			{
				_globalLight.color = value.LightColor;
				_globalLight.intensity = value.LightIntensity;
			}
		}
	}
}
