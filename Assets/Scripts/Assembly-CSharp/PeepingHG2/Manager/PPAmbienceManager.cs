using PeepingHG2.Model;

namespace PeepingHG2.Manager
{
	public class PPAmbienceManager : PPAudioTrackManagerBase
	{
		public const float FADE_DURATION = 1.5f;

		public static PPAmbienceManager Create(PPAmbienceSettingsMeta meta)
		{
			return new PPAmbienceManager(meta);
		}

		private PPAmbienceManager(PPAmbienceSettingsMeta meta)
			: base(meta, "ambience", 1.5f)
		{
		}
	}
}
