using FMODUnity;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Manager
{
	public abstract class PPAudioTrackManagerBase : PPMangerBase
	{
		private readonly struct ResolvedTrack
		{
			public readonly EventReference Audio;

			public readonly float FadeInDuration;

			public ResolvedTrack(EventReference audio, float fadeInDuration)
			{
				Audio = audio;
				FadeInDuration = fadeInDuration;
			}
		}

		private readonly PPAudioTrackSettingsMetaBase m_Meta;

		private readonly string m_TrackId;

		private readonly float m_FadeDuration;

		private bool m_IsReady;

		private bool m_HasOverride;

		private EventReference m_OverrideAudio;

		private float m_OverrideFadeInDuration;

		private PPGameTimeManager m_SubscribedTimeManager;

		private PPGameModel m_SubscribedGameModel;

		private PPStoryManager m_SubscribedStoryManager;

		protected PPAudioTrackManagerBase(PPAudioTrackSettingsMetaBase meta, string trackId, float fadeDuration)
		{
			m_Meta = meta;
			m_TrackId = trackId;
			m_FadeDuration = fadeDuration;
		}

		public void SubscribeEvents()
		{
			m_SubscribedTimeManager = m_GameTimeManager;
			m_SubscribedGameModel = m_GameManager.GameModel;
			m_SubscribedStoryManager = m_StoryManager;
			m_SubscribedTimeManager.OnTimeOfDayChanged += Resolve;
			m_SubscribedTimeManager.OnWeekdayChanged += Resolve;
			m_SubscribedGameModel.OnLocationChanged += Resolve;
			m_SubscribedStoryManager.OnConditionIdChanged += Resolve;
		}

		public void UnsubscribeEvents()
		{
			if (m_SubscribedTimeManager != null)
			{
				m_SubscribedTimeManager.OnTimeOfDayChanged -= Resolve;
				m_SubscribedTimeManager.OnWeekdayChanged -= Resolve;
				m_SubscribedTimeManager = null;
			}
			if (m_SubscribedGameModel != null)
			{
				m_SubscribedGameModel.OnLocationChanged -= Resolve;
				m_SubscribedGameModel = null;
			}
			if (m_SubscribedStoryManager != null)
			{
				m_SubscribedStoryManager.OnConditionIdChanged -= Resolve;
				m_SubscribedStoryManager = null;
			}
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			m_IsReady = false;
			m_HasOverride = false;
			base.Reload(data, finish);
		}

		public void SetReadyAndResolve()
		{
			m_IsReady = true;
			Resolve();
		}

		public void Suspend()
		{
			m_IsReady = false;
			m_HasOverride = false;
		}

		public void SetOverride(EventReference audio, float fadeInDuration)
		{
			m_HasOverride = true;
			m_OverrideAudio = audio;
			m_OverrideFadeInDuration = fadeInDuration;
			Resolve();
		}

		public void ClearOverride()
		{
			if (m_HasOverride)
			{
				m_HasOverride = false;
				Resolve();
			}
		}

		public void Resolve()
		{
			if (m_IsReady && !(m_Meta == null))
			{
				ResolvedTrack resolvedTrack = ResolveAudio();
				m_MainApplication.AudioManager.PlayLoop(m_TrackId, resolvedTrack.Audio, m_FadeDuration, resolvedTrack.FadeInDuration);
			}
		}

		private ResolvedTrack ResolveAudio()
		{
			if (m_HasOverride)
			{
				return new ResolvedTrack(m_OverrideAudio, m_OverrideFadeInDuration);
			}
			if (m_Meta.TryGetActiveConditionTrack(m_StoryManager.HasCompletedConditionId, out var track))
			{
				return new ResolvedTrack(track.Audio, track.FadeInDuration);
			}
			PPLocationType currentLocationType = m_GameManager.GameModel.CurrentLocationType;
			PPTimeOfDay timeOfDay = m_GameTimeManager.GameTime.TimeOfDay;
			if (m_Meta.TryGetLocationTrack(currentLocationType, timeOfDay, out var track2))
			{
				return new ResolvedTrack(track2.Audio, track2.FadeInDuration);
			}
			return new ResolvedTrack(GetFallbackAudio(), 1f);
		}

		protected virtual EventReference GetFallbackAudio()
		{
			return default;
		}

		public static bool IsAudioOnlyCondition(string conditionId)
		{
			if (string.IsNullOrEmpty(conditionId))
			{
				return false;
			}
			string text = conditionId;
			if (text.StartsWith("scenario_"))
			{
				text = text.Substring("scenario_".Length);
			}
			else if (text.StartsWith("weekly_"))
			{
				text = text.Substring("weekly_".Length);
			}
			if (!text.StartsWith("bgm_"))
			{
				return text.StartsWith("amb_");
			}
			return true;
		}
	}
}
