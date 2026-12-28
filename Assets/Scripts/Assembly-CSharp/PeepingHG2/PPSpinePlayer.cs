using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using PeepingHG2.View;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace PeepingHG2
{
	[RequireComponent(typeof(SkeletonGraphic))]
	public class PPSpinePlayer : MonoBehaviour
	{
		[Header("References")]
		[SerializeField]
		private SkeletonGraphic skeletonGraphic;

		[SerializeField]
		private RectTransform rectTransform;

		[SerializeField]
		private SyncSkeletonAnimation syncSkeleton;

		[Header("Interaction Areas")]
		public List<PPDragInteractionArea> DragAreas;

		[Header("Multi-Track Settings")]
		[SerializeField]
		private int mainAnimationTrack;

		[SerializeField]
		private int emotionTrack = 1;

		[SerializeField]
		private bool mainAnimationLoop = true;

		[SerializeField]
		private bool emotionLoop;

		[Header("Runtime Selection - Main Animation")]
		[SerializeField]
		private int selectedMainAnimationIndex;

		[SerializeField]
		private int selectedSkinIndex;

		[Header("Runtime Selection - Emotion (Expression/)")]
		[SerializeField]
		private int selectedEmotionIndex = -1;

		private List<string> _mainAnimationNames = new List<string>();

		private List<string> _emotionAnimationNames = new List<string>();

		private List<string> _skinNames = new List<string>();

		private int _lastMainAnimationIndex = -1;

		private int _lastEmotionIndex = -2;

		private int _lastSkinIndex = -1;

		private bool _spineEventSubscribed;

		private readonly Dictionary<string, Skin> _combinedSkinCache = new Dictionary<string, Skin>();

		private readonly Dictionary<string, Skin> _slaveCombinedSkinCache = new Dictionary<string, Skin>();

		public List<string> MainAnimationNames => _mainAnimationNames;

		public List<string> EmotionAnimationNames => _emotionAnimationNames;

		public List<string> SkinNames => _skinNames;

		public int SelectedMainAnimationIndex
		{
			get
			{
				return selectedMainAnimationIndex;
			}
			set
			{
				selectedMainAnimationIndex = value;
			}
		}

		public int SelectedEmotionIndex
		{
			get
			{
				return selectedEmotionIndex;
			}
			set
			{
				selectedEmotionIndex = value;
			}
		}

		public int SelectedSkinIndex
		{
			get
			{
				return selectedSkinIndex;
			}
			set
			{
				selectedSkinIndex = value;
			}
		}

		public int TrackCount => (skeletonGraphic?.AnimationState?.Tracks?.Count).GetValueOrDefault();

		public event Action<TrackEntry, Spine.Event> OnSpineEvent;

		public PPDragInteractionArea GetDragArea(string areaId)
		{
			if (DragAreas == null || DragAreas.Count == 0)
			{
				return null;
			}
			if (string.IsNullOrEmpty(areaId))
			{
				return DragAreas[0];
			}
			return DragAreas.Find((PPDragInteractionArea a) => a != null && a.AreaId == areaId);
		}

		private void Reset()
		{
			skeletonGraphic = GetComponent<SkeletonGraphic>();
		}

		private void OnValidate()
		{
			if (skeletonGraphic == null)
			{
				skeletonGraphic = GetComponent<SkeletonGraphic>();
			}
			if (rectTransform == null)
			{
				rectTransform = GetComponent<RectTransform>();
			}
			skeletonGraphic.PhysicsPositionInheritanceFactor = new Vector2(0f, 0f);
			skeletonGraphic.PhysicsRotationInheritanceFactor = 0f;
		}

		private void Start()
		{
			Initialize();
		}

		public void Initialize()
		{
			if (skeletonGraphic == null)
			{
				skeletonGraphic = GetComponent<SkeletonGraphic>();
			}
			if (!(skeletonGraphic == null) && skeletonGraphic.SkeletonData != null)
			{
				RefreshAnimationLists();
				RefreshSkinList();
				SubscribeSpineEvents();
				_lastMainAnimationIndex = selectedMainAnimationIndex;
				_lastEmotionIndex = selectedEmotionIndex;
				_lastSkinIndex = selectedSkinIndex;
			}
		}

		private void SubscribeSpineEvents()
		{
			if (!_spineEventSubscribed && skeletonGraphic?.AnimationState != null)
			{
				skeletonGraphic.AnimationState.Event += HandleSpineEvent;
				_spineEventSubscribed = true;
			}
		}

		private void OnDestroy()
		{
			if (_spineEventSubscribed && skeletonGraphic?.AnimationState != null)
			{
				skeletonGraphic.AnimationState.Event -= HandleSpineEvent;
			}
		}

		private void HandleSpineEvent(TrackEntry trackEntry, Spine.Event e)
		{
			OnSpineEvent?.Invoke(trackEntry, e);
		}

		public void RefreshAnimationLists()
		{
			_mainAnimationNames.Clear();
			_emotionAnimationNames.Clear();
			if (skeletonGraphic?.SkeletonData == null)
			{
				return;
			}
			foreach (Spine.Animation animation in skeletonGraphic.SkeletonData.Animations)
			{
				string text = animation.Name;
				bool flag = false;
				if (text.StartsWith("Expression/"))
				{
					flag = true;
				}
				else if (Regex.IsMatch(text, "^\\d{2}_") && !text.StartsWith("00_"))
				{
					flag = true;
				}
				if (flag)
				{
					_emotionAnimationNames.Add(text);
				}
				else
				{
					_mainAnimationNames.Add(text);
				}
			}
		}

		public void RefreshSkinList()
		{
			_skinNames.Clear();
			if (skeletonGraphic?.SkeletonData == null)
			{
				return;
			}
			foreach (Skin skin in skeletonGraphic.SkeletonData.Skins)
			{
				_skinNames.Add(skin.Name);
			}
		}

		private void Update()
		{
		}

		public void PlaySelectedMainAnimation()
		{
			if (_mainAnimationNames.Count != 0 && selectedMainAnimationIndex >= 0 && selectedMainAnimationIndex < _mainAnimationNames.Count)
			{
				string animationName = _mainAnimationNames[selectedMainAnimationIndex];
				PlayMainAnimation(animationName, mainAnimationLoop);
			}
		}

		public void PlaySelectedEmotion()
		{
			if (selectedEmotionIndex == -1)
			{
				ClearEmotion();
			}
			else if (_emotionAnimationNames.Count != 0 && selectedEmotionIndex >= 0 && selectedEmotionIndex < _emotionAnimationNames.Count)
			{
				string emotionName = _emotionAnimationNames[selectedEmotionIndex];
				PlayEmotion(emotionName);
			}
		}

		public void ClearStartingAnimation(string nextAnimationName)
		{
			ClearStartingAnimation(skeletonGraphic, nextAnimationName);
			if (syncSkeleton != null)
			{
				ClearStartingAnimation(syncSkeleton.slave, nextAnimationName);
			}
		}

		private void ClearStartingAnimation(SkeletonGraphic graphic, string nextAnimationName)
		{
			if (!(graphic == null) && graphic.AnimationState != null && !string.IsNullOrEmpty(nextAnimationName) && graphic.SkeletonData.FindAnimation(nextAnimationName) != null)
			{
				graphic.AnimationState.ClearTrack(mainAnimationTrack);
			}
		}

		public void PlayMainAnimation(string animationName, bool loop, float mixDuration = -1f, bool keepLoopIfSame = false)
		{
			if (skeletonGraphic?.AnimationState == null || !HasAnimation(animationName))
			{
				return;
			}
			if (keepLoopIfSame & loop)
			{
				TrackEntry current = skeletonGraphic.AnimationState.GetCurrent(mainAnimationTrack);
				if (current != null && current.Loop && current.Animation != null && current.Animation.Name == animationName)
				{
					return;
				}
			}
			TrackEntry trackEntry = skeletonGraphic.AnimationState.SetAnimation(mainAnimationTrack, animationName, loop);
			if (mixDuration >= 0f)
			{
				trackEntry.MixDuration = mixDuration;
			}
			if (syncSkeleton != null)
			{
				syncSkeleton.SetAnimation(mainAnimationTrack, animationName, loop, mixDuration, restartIfSame: true);
			}
		}

		public void PlayMainAnimation(string animationName)
		{
			PlayMainAnimation(animationName, mainAnimationLoop);
		}

		public void PlayEmotion(string emotionName, float mixDuration = -1f)
		{
			if (skeletonGraphic?.AnimationState != null && HasAnimation(emotionName))
			{
				TrackEntry trackEntry = skeletonGraphic.AnimationState.SetAnimation(emotionTrack, emotionName, emotionLoop);
				if (mixDuration >= 0f)
				{
					trackEntry.MixDuration = mixDuration;
				}
				if (syncSkeleton != null)
				{
					syncSkeleton.SetAnimation(emotionTrack, emotionName, emotionLoop, mixDuration);
				}
			}
		}

		public void SetAnimation(int track, string animationName, bool loop, float mixDuration = -1f, bool restartIfSame = false)
		{
			if (skeletonGraphic?.AnimationState == null)
			{
				return;
			}
			Spine.Animation animation = skeletonGraphic.SkeletonData.FindAnimation(animationName);
			if (animation == null)
			{
				PPLog.Warning("[SpinePlayer] 找不到動畫: " + animationName);
				return;
			}
			TrackEntry current = skeletonGraphic.AnimationState.GetCurrent(track);
			_ = current?.Animation?.Name;
			if (!restartIfSame && current != null && current.Animation != null && current.Animation.Name == animationName)
			{
				current.Loop = loop;
				return;
			}
			if (mixDuration >= 0f && current != null && current.Animation != null)
			{
				skeletonGraphic.AnimationState.Data.SetMix(current.Animation, animation, mixDuration);
			}
			TrackEntry trackEntry = skeletonGraphic.AnimationState.SetAnimation(track, animation, loop);
			if (mixDuration >= 0f)
			{
				trackEntry.MixDuration = mixDuration;
			}
			if (syncSkeleton != null)
			{
				syncSkeleton.SetAnimation(track, animationName, loop, mixDuration, restartIfSame);
			}
		}

		public void ClearTracksFrom(int firstTrack, bool holdUntilMainMixEnd = false)
		{
			if (skeletonGraphic?.AnimationState != null)
			{
				for (int i = Mathf.Max(0, firstTrack); i < TrackCount; i++)
				{
					ClearTrackIfPlaying(i, holdUntilMainMixEnd);
				}
			}
		}

		public void ClearTrackIfPlaying(int track, bool holdUntilMainMixEnd = false)
		{
			if (skeletonGraphic?.AnimationState != null && skeletonGraphic.AnimationState.GetCurrent(track) != null)
			{
				if (holdUntilMainMixEnd)
				{
					ClearTrackAfterMainMix(track);
				}
				else
				{
					ClearTrack(track);
				}
			}
		}

		public void ClearTrackAfterMainMix(int track)
		{
			if (skeletonGraphic?.AnimationState != null)
			{
				if (!TryQueueClearAfterMainMix(skeletonGraphic, track, mainAnimationTrack))
				{
					ClearTrack(track);
				}
				else if (syncSkeleton != null && syncSkeleton.slave != null && syncSkeleton.slave.AnimationState != null && !TryQueueClearAfterMainMix(syncSkeleton.slave, track, mainAnimationTrack))
				{
					ClearTrackClean(syncSkeleton.slave, track);
				}
			}
		}

		private static bool TryQueueClearAfterMainMix(SkeletonGraphic graphic, int track, int mainTrack)
		{
			Spine.AnimationState animationState = graphic.AnimationState;
			TrackEntry current = animationState.GetCurrent(mainTrack);
			TrackEntry current2 = animationState.GetCurrent(track);
			if (current == null || current.MixingFrom == null || current2 == null)
			{
				return false;
			}
			float num = current.MixDuration - current.MixTime;
			if (num <= 0f)
			{
				return false;
			}
			float num2 = ((current.TimeScale > 0f) ? current.TimeScale : 1f);
			float num3 = current2.TrackTime + num / num2 * current2.TimeScale;
			if (num3 <= 0f)
			{
				return false;
			}
			animationState.ClearNext(current2);
			animationState.AddEmptyAnimation(track, 0f, num3).Start += (TrackEntry _) =>
			{
				ClearTrackClean(graphic, track);
			};
			return true;
		}

		private static void ClearTrackClean(SkeletonGraphic graphic, int track)
		{
			Spine.AnimationState animationState = graphic?.AnimationState;
			TrackEntry trackEntry = animationState?.GetCurrent(track);
			if (trackEntry != null)
			{
				List<(Spine.Animation animation, float time)> outgoing = new List<(Spine.Animation, float)>();
				for (TrackEntry trackEntry2 = trackEntry; trackEntry2 != null; trackEntry2 = trackEntry2.MixingFrom)
				{
					outgoing.Add((trackEntry2.Animation, trackEntry2.AnimationTime));
				}
				animationState.ClearTrack(track);
				UpdateBonesDelegate restore = null;
				restore = (ISkeletonAnimation _) =>
				{
					graphic.UpdateLocal -= restore;
					ResetUnkeyedToSetup(graphic.Skeleton, graphic.AnimationState, outgoing);
				};
				graphic.UpdateLocal += restore;
			}
		}

		private static void ResetUnkeyedToSetup(Skeleton skeleton, Spine.AnimationState state, List<(Spine.Animation animation, float time)> outgoing)
		{
			if (skeleton == null || state == null)
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>();
			ExposedList<TrackEntry> tracks = state.Tracks;
			for (int i = 0; i < tracks.Count; i++)
			{
				for (TrackEntry trackEntry = tracks.Items[i]; trackEntry != null; trackEntry = trackEntry.MixingFrom)
				{
					ExposedList<Spine.Timeline> timelines = trackEntry.Animation.Timelines;
					for (int j = 0; j < timelines.Count; j++)
					{
						hashSet.UnionWith(timelines.Items[j].PropertyIds);
					}
				}
			}
			foreach (var item3 in outgoing)
			{
				Spine.Animation item = item3.animation;
				float item2 = item3.time;
				ExposedList<Spine.Timeline> timelines2 = item.Timelines;
				for (int k = 0; k < timelines2.Count; k++)
				{
					Spine.Timeline timeline = timelines2.Items[k];
					if (!(timeline is EventTimeline) && !(timeline is PhysicsConstraintResetTimeline) && !AnyKeyed(timeline.PropertyIds, hashSet))
					{
						timeline.Apply(skeleton, item2, item2, null, 0f, MixBlend.Setup, MixDirection.Out);
					}
				}
			}
		}

		private static bool AnyKeyed(string[] propertyIds, HashSet<string> keyed)
		{
			for (int i = 0; i < propertyIds.Length; i++)
			{
				if (keyed.Contains(propertyIds[i]))
				{
					return true;
				}
			}
			return false;
		}

		public void SetTrackLoop(int track, bool loop)
		{
			TrackEntry trackEntry = skeletonGraphic?.AnimationState?.GetCurrent(track);
			if (trackEntry != null)
			{
				trackEntry.Loop = loop;
			}
			if (syncSkeleton != null)
			{
				syncSkeleton.SetTrackLoop(track, loop);
			}
		}

		public void ClearTrack(int track)
		{
			if (skeletonGraphic?.AnimationState != null)
			{
				ClearTrackClean(skeletonGraphic, track);
				if (syncSkeleton != null && syncSkeleton.slave != null)
				{
					ClearTrackClean(syncSkeleton.slave, track);
				}
			}
		}

		public void ClearEmotion()
		{
			ClearTrack(emotionTrack);
		}

		private bool HasAnimation(string animationName)
		{
			if (skeletonGraphic?.SkeletonData == null)
			{
				return false;
			}
			return skeletonGraphic.SkeletonData.FindAnimation(animationName) != null;
		}

		private bool HasSkin(string skinName)
		{
			if (skeletonGraphic?.SkeletonData == null)
			{
				return false;
			}
			return skeletonGraphic.SkeletonData.FindSkin(skinName) != null;
		}

		public void ApplySelectedSkin()
		{
			if (_skinNames.Count != 0 && selectedSkinIndex >= 0 && selectedSkinIndex < _skinNames.Count)
			{
				string skinName = _skinNames[selectedSkinIndex];
				ApplySkin(skinName);
			}
		}

		public void ApplySkin(string skinName)
		{
			if (skeletonGraphic?.Skeleton != null && HasSkin(skinName))
			{
				skeletonGraphic.Skeleton.SetSkin(skinName);
				skeletonGraphic.Skeleton.SetSlotsToSetupPose();
				skeletonGraphic.LateUpdate();
				if (syncSkeleton != null && syncSkeleton.slave != null)
				{
					syncSkeleton.slave.Skeleton.SetSkin(skinName);
					syncSkeleton.slave.Skeleton.SetSlotsToSetupPose();
					syncSkeleton.slave.LateUpdate();
				}
			}
		}

		public void ApplySkins(IReadOnlyList<string> skinNames)
		{
			if (skeletonGraphic?.Skeleton == null || skinNames == null || skinNames.Count == 0)
			{
				return;
			}
			if (skinNames.Count == 1)
			{
				if (!HasSkin(skinNames[0]))
				{
					PPLog.Warning("[PPSpinePlayer] " + name + " 找不到 Skin：" + skinNames[0]);
				}
				ApplySkin(skinNames[0]);
				return;
			}
			string key = string.Join("+", skinNames);
			Skin combinedSkin = GetCombinedSkin(skeletonGraphic.SkeletonData, skinNames, key, _combinedSkinCache, warnMissing: true);
			if (combinedSkin == null)
			{
				return;
			}
			skeletonGraphic.Skeleton.SetSkin(combinedSkin);
			skeletonGraphic.Skeleton.SetSlotsToSetupPose();
			skeletonGraphic.LateUpdate();
			if (syncSkeleton != null && syncSkeleton.slave != null)
			{
				Skin combinedSkin2 = GetCombinedSkin(syncSkeleton.slave.SkeletonData, skinNames, key, _slaveCombinedSkinCache, warnMissing: false);
				if (combinedSkin2 != null)
				{
					syncSkeleton.slave.Skeleton.SetSkin(combinedSkin2);
					syncSkeleton.slave.Skeleton.SetSlotsToSetupPose();
					syncSkeleton.slave.LateUpdate();
				}
			}
		}

		private Skin GetCombinedSkin(SkeletonData data, IReadOnlyList<string> skinNames, string key, Dictionary<string, Skin> cache, bool warnMissing)
		{
			if (data == null)
			{
				return null;
			}
			if (cache.TryGetValue(key, out var value))
			{
				return value;
			}
			Skin skin = new Skin(key);
			int num = 0;
			foreach (string skinName in skinNames)
			{
				Skin skin2 = (string.IsNullOrEmpty(skinName) ? null : data.FindSkin(skinName));
				if (skin2 == null)
				{
					if (warnMissing)
					{
						PPLog.Warning("[PPSpinePlayer] " + name + " 找不到 Skin：" + skinName + "（略過）");
					}
				}
				else
				{
					skin.AddSkin(skin2);
					num++;
				}
			}
			if (num == 0)
			{
				return null;
			}
			cache[key] = skin;
			return skin;
		}

		public void SetPosition(Vector2 position)
		{
			rectTransform.anchoredPosition = position;
		}

		public string GetCurrentMainAnimationName()
		{
			return (skeletonGraphic?.AnimationState?.GetCurrent(mainAnimationTrack))?.Animation?.Name ?? "None";
		}

		public bool IsMainAnimationFinished(string animationName)
		{
			TrackEntry trackEntry = skeletonGraphic?.AnimationState?.GetCurrent(mainAnimationTrack);
			if (trackEntry?.Animation == null || trackEntry.Animation.Name != animationName)
			{
				return true;
			}
			return trackEntry.IsComplete;
		}

		public string GetCurrentEmotionName()
		{
			return (skeletonGraphic?.AnimationState?.GetCurrent(emotionTrack))?.Animation?.Name ?? "None";
		}

		public string GetCurrentSkinName()
		{
			return skeletonGraphic?.Skeleton?.Skin?.Name ?? "None";
		}

		public List<string> GetAllAnimationNames()
		{
			List<string> list = new List<string>();
			SkeletonData skeletonData = skeletonGraphic?.SkeletonData;
			if (skeletonData == null)
			{
				return list;
			}
			foreach (Spine.Animation animation in skeletonData.Animations)
			{
				list.Add(animation.Name);
			}
			return list;
		}

		public bool TryGetTrackState(int trackIndex, out string animationName, out bool loop)
		{
			TrackEntry trackEntry = skeletonGraphic?.AnimationState?.GetCurrent(trackIndex);
			animationName = trackEntry?.Animation?.Name;
			loop = trackEntry?.Loop ?? false;
			if (string.IsNullOrEmpty(animationName) || animationName == "<empty>")
			{
				animationName = null;
				return false;
			}
			return true;
		}

		public void RestartFromSetupPose()
		{
			if (skeletonGraphic?.AnimationState != null)
			{
				skeletonGraphic.AnimationState.ClearTracks();
				skeletonGraphic.Skeleton?.SetToSetupPose();
				if (syncSkeleton != null && syncSkeleton.slave != null && syncSkeleton.slave.AnimationState != null)
				{
					syncSkeleton.slave.AnimationState.ClearTracks();
					syncSkeleton.slave.Skeleton?.SetToSetupPose();
				}
			}
		}

		public string GetAnimationNameOnTrack(int trackIndex)
		{
			return (skeletonGraphic?.AnimationState?.GetCurrent(trackIndex))?.Animation?.Name;
		}

		public bool TryGetTrackPlayback(int trackIndex, out float animationTime, out float duration)
		{
			animationTime = 0f;
			duration = 0f;
			TrackEntry trackEntry = skeletonGraphic?.AnimationState?.GetCurrent(trackIndex);
			if (trackEntry?.Animation == null)
			{
				return false;
			}
			duration = trackEntry.Animation.Duration;
			animationTime = ((duration > 0f) ? (trackEntry.TrackTime % duration) : trackEntry.TrackTime);
			return true;
		}

		public float GetTrackSpeed(int trackIndex)
		{
			Spine.AnimationState animationState = skeletonGraphic?.AnimationState;
			if (animationState == null)
			{
				return 1f;
			}
			TrackEntry current = animationState.GetCurrent(trackIndex);
			if (current == null)
			{
				return animationState.TimeScale;
			}
			return animationState.TimeScale * current.TimeScale;
		}

		public void UpdateAnimationSpeed(float speed)
		{
			if (skeletonGraphic?.AnimationState != null)
			{
				skeletonGraphic.AnimationState.TimeScale = speed;
				if (syncSkeleton != null)
				{
					syncSkeleton.UpdateAnimationSpeed(speed);
				}
			}
		}

		public void UpdateTrackTimeScale(int trackIndex, float speed)
		{
			if (skeletonGraphic?.AnimationState != null)
			{
				TrackEntry current = skeletonGraphic.AnimationState.GetCurrent(trackIndex);
				if (current != null)
				{
					current.TimeScale = speed;
				}
				if (syncSkeleton != null)
				{
					syncSkeleton.UpdateTrackTimeScale(trackIndex, speed);
				}
			}
		}

		public void SetTrackTime(int trackIndex, float time)
		{
			if (skeletonGraphic?.AnimationState == null)
			{
				return;
			}
			TrackEntry current = skeletonGraphic.AnimationState.GetCurrent(trackIndex);
			if (current != null)
			{
				float trackTime = current.TrackTime;
				current.TrackTime = time;
				if (time < trackTime)
				{
					current.AnimationLast = current.AnimationTime;
				}
				skeletonGraphic.Update(0f);
			}
			if (syncSkeleton != null)
			{
				syncSkeleton.SetTrackTime(trackIndex, time);
			}
		}
	}
}
