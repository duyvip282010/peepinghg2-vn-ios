using FMODUnity;
using PeepingHG2.Model;

namespace PeepingHG2.Manager
{
	public class PPBgmManager : PPAudioTrackManagerBase
	{
		public const float FADE_DURATION = 0.5f;

		private readonly PPBgmSettingsMeta m_BgmMeta;

		public static PPBgmManager Create(PPBgmSettingsMeta meta)
		{
			return new PPBgmManager(meta);
		}

		private PPBgmManager(PPBgmSettingsMeta meta)
			: base(meta, "bgm", 0.5f)
		{
			m_BgmMeta = meta;
		}

		protected override EventReference GetFallbackAudio()
		{
			return m_BgmMeta.GetTimePhaseMusic(m_GameTimeManager.GameTime.TimeOfDay);
		}
	}
}
