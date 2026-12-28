using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.GameConfiguration
{
	public class FullScreenToggle : LToggle
	{
		protected override void AwakeIfApplicationPlaying()
		{
			Switch(Screen.fullScreen, notifyEvent: false, playAudio: false, instantTransition: true);
		}

		public void Initialize()
		{
			Switch(Screen.fullScreen, notifyEvent: false, playAudio: false, instantTransition: true);
		}

		public override void Switch(bool isOn, bool notifyEvent, bool playAudio = true, bool instantTransition = false)
		{
			base.Switch(isOn, notifyEvent, playAudio, instantTransition);
			if (Screen.fullScreen != isOn)
			{
				Screen.fullScreen = isOn;
			}
		}
	}
}
