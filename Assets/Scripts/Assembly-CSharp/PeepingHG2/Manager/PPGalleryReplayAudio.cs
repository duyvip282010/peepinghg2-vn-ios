using System;
using System.Collections.Generic;
using FMODUnity;
using PeepingHG2.Model;

namespace PeepingHG2.Manager
{
	public class PPGalleryReplayAudio
	{
		private readonly PPAudioManager m_AudioManager;

		private readonly PPBgmSettingsMeta m_BgmMeta;

		private readonly PPAmbienceSettingsMeta m_AmbienceMeta;

		private readonly EventReference m_GalleryMusic;

		private readonly HashSet<string> m_Conditions = new HashSet<string>();

		private readonly Func<string, bool> m_HasCondition;

		private PPGalleryEntry m_Entry;

		private PPTimeOfDay m_TimeOfDay;

		private bool IsActive => m_Entry != null;

		public static PPGalleryReplayAudio Create(PPAudioManager audioManager, PPBgmSettingsMeta bgmMeta, PPAmbienceSettingsMeta ambienceMeta, EventReference galleryMusic)
		{
			return new PPGalleryReplayAudio(audioManager, bgmMeta, ambienceMeta, galleryMusic);
		}

		private PPGalleryReplayAudio(PPAudioManager audioManager, PPBgmSettingsMeta bgmMeta, PPAmbienceSettingsMeta ambienceMeta, EventReference galleryMusic)
		{
			m_AudioManager = audioManager;
			m_BgmMeta = bgmMeta;
			m_AmbienceMeta = ambienceMeta;
			m_GalleryMusic = galleryMusic;
			m_HasCondition = m_Conditions.Contains;
		}

		public void Begin(PPGalleryEntry entry, IEnumerable<string> inferredConditions)
		{
			m_Entry = entry;
			m_Conditions.Clear();
			if (inferredConditions != null)
			{
				foreach (string inferredCondition in inferredConditions)
				{
					if (!string.IsNullOrEmpty(inferredCondition))
					{
						m_Conditions.Add(inferredCondition);
					}
				}
			}
			if (entry.ReplayStartAudioConditions != null)
			{
				foreach (string replayStartAudioCondition in entry.ReplayStartAudioConditions)
				{
					if (!string.IsNullOrEmpty(replayStartAudioCondition))
					{
						m_Conditions.Add(replayStartAudioCondition);
					}
				}
			}
			m_TimeOfDay = entry.ReplaySceneTimeOfDay;
			Resolve();
		}

		public void End()
		{
			if (IsActive)
			{
				m_Entry = null;
				m_Conditions.Clear();
				m_AudioManager.StopLoop("ambience", 1.5f);
			}
		}

		public void AddCondition(string conditionId)
		{
			if (IsActive && PPAudioTrackManagerBase.IsAudioOnlyCondition(conditionId) && m_Conditions.Add(conditionId))
			{
				Resolve();
			}
		}

		public void RemoveCondition(string conditionId)
		{
			if (IsActive && PPAudioTrackManagerBase.IsAudioOnlyCondition(conditionId) && m_Conditions.Remove(conditionId))
			{
				Resolve();
			}
		}

		public void JumpToTime(bool isTimeOfDayChanged, PPTimeOfDay timeOfDay, bool isWeekdayChanged)
		{
			if (IsActive)
			{
				if (isTimeOfDayChanged)
				{
					m_TimeOfDay = timeOfDay;
				}
				ApplyTimeChanged(isTimeOfDayChanged, isWeekdayChanged);
			}
		}

		public void AdvanceTime()
		{
			if (IsActive)
			{
				bool isWeekdayChanged = false;
				switch (m_TimeOfDay)
				{
				case PPTimeOfDay.Morning:
					m_TimeOfDay = PPTimeOfDay.Afternoon;
					break;
				case PPTimeOfDay.Afternoon:
					m_TimeOfDay = PPTimeOfDay.Evening;
					break;
				case PPTimeOfDay.Evening:
					m_TimeOfDay = PPTimeOfDay.Night;
					break;
				case PPTimeOfDay.Night:
					m_TimeOfDay = PPTimeOfDay.Morning;
					isWeekdayChanged = true;
					break;
				}
				ApplyTimeChanged(isTimeOfDayChanged: true, isWeekdayChanged);
			}
		}

		public void AdvanceWeekday()
		{
			if (IsActive)
			{
				ApplyTimeChanged(isTimeOfDayChanged: false, isWeekdayChanged: true);
			}
		}

		private void ApplyTimeChanged(bool isTimeOfDayChanged, bool isWeekdayChanged)
		{
			if (!isTimeOfDayChanged && !isWeekdayChanged)
			{
				return;
			}
			m_Conditions.RemoveWhere((string id) => id.StartsWith("scenario_"));
			if (isWeekdayChanged)
			{
				m_Conditions.RemoveWhere((string id) => id.StartsWith("weekly_"));
			}
			Resolve();
		}

		private void Resolve()
		{
			if (IsActive)
			{
				ResolveBgm();
				ResolveAmbience();
			}
		}

		private void ResolveBgm()
		{
			if (!m_Entry.ReplayMusic.IsNull)
			{
				m_AudioManager.PlayLoop("bgm", m_Entry.ReplayMusic);
				return;
			}
			if (TryResolveTrack(m_BgmMeta, out var audio, out var fadeInDuration))
			{
				m_AudioManager.PlayLoop("bgm", audio, 0.5f, fadeInDuration);
				return;
			}
			EventReference eventRef = ((m_Entry.UseSceneFallbackAudio && m_BgmMeta != null) ? m_BgmMeta.GetTimePhaseMusic(m_TimeOfDay) : m_GalleryMusic);
			m_AudioManager.PlayLoop("bgm", eventRef, 0.5f, 1f);
		}

		private void ResolveAmbience()
		{
			TryResolveTrack(m_AmbienceMeta, out var audio, out var fadeInDuration);
			m_AudioManager.PlayLoop("ambience", audio, 1.5f, fadeInDuration);
		}

		private bool TryResolveTrack(PPAudioTrackSettingsMetaBase meta, out EventReference audio, out float fadeInDuration)
		{
			if (meta != null)
			{
				if (meta.TryGetActiveConditionTrack(m_HasCondition, out var track))
				{
					audio = track.Audio;
					fadeInDuration = track.FadeInDuration;
					return true;
				}
				if (m_Entry.UseSceneFallbackAudio && meta.TryGetLocationTrack(m_Entry.ReplaySceneLocation, m_TimeOfDay, out var track2))
				{
					audio = track2.Audio;
					fadeInDuration = track2.FadeInDuration;
					return true;
				}
			}
			audio = default;
			fadeInDuration = 1f;
			return false;
		}
	}
}
