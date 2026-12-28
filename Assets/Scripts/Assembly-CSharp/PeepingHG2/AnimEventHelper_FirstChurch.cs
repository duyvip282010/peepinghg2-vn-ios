using System;
using Common.Utilities;
using FMODUnity;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2
{
	public class AnimEventHelper_FirstChurch : MonoBehaviour
	{
		public void StopBGM(float fadeoutDuration)
		{
			Singleton<PPMainApplication>.Instance.AudioManager.StopMusic(fadeoutDuration);
		}

		public void StarBGM_Dark()
		{
			PlayBGM("event:/BGM_Church_Dark");
		}

		public void StarBGM_Holy()
		{
			PlayBGM("event:/BGM_Church");
		}

		private void PlayBGM(string eventPath)
		{
			if (string.IsNullOrEmpty(eventPath))
			{
				return;
			}
			try
			{
				EventReference musicRef = RuntimeManager.PathToEventReference(eventPath);
				Singleton<PPMainApplication>.Instance.AudioManager.PlayMusic(musicRef);
			}
			catch (Exception ex)
			{
				PPLog.Error("[PPNodeAction] PlayMusic Failed: " + eventPath + ". Error: " + ex.Message);
			}
		}
	}
}
