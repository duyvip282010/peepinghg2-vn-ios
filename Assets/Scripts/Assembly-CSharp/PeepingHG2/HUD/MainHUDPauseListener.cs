using LuXuan.Pause;
using PeepingHG2.Pause;

namespace PeepingHG2.HUD
{
	public class MainHUDPauseListener : IPauseListener
	{
		public bool IsCGPaused { get; private set; }

		public void OnPause(PauseDetails details)
		{
		}

		public void OnResume(PauseDetails details)
		{
		}

		public void OnPauseLayer(PauseLayer layer)
		{
			if (layer == PauseLayerConstants.CG)
			{
				IsCGPaused = true;
			}
		}

		public void OnResumeLayer(PauseLayer layer)
		{
			if (layer == PauseLayerConstants.CG)
			{
				IsCGPaused = false;
			}
		}
	}
}
