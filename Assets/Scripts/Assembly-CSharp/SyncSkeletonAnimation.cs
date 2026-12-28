using PeepingHG2.Model;
using Spine;
using Spine.Unity;
using UnityEngine;

public class SyncSkeletonAnimation : MonoBehaviour
{
	public SkeletonGraphic master;

	public SkeletonGraphic slave;

	public void Sync(PPShowCharacterCGSetting setting)
	{
		if (slave == null || slave.AnimationState == null)
		{
			return;
		}
		if (master != null && slave.skeletonDataAsset != master.skeletonDataAsset)
		{
			slave.skeletonDataAsset = master.skeletonDataAsset;
			slave.Initialize(overwrite: true);
		}
		slave.AnimationState.SetAnimation(0, setting.Animation, loop: true);
		if (setting.AdditionalAnimations != null)
		{
			for (int i = 0; i < setting.AdditionalAnimations.Count; i++)
			{
				PPAnimationTrack pPAnimationTrack = setting.AdditionalAnimations[i];
				slave.AnimationState.SetAnimation(i + 1, pPAnimationTrack.AnimationName, pPAnimationTrack.IsLoop);
			}
		}
	}

	public void SetAnimation(int track, string animationName, bool loop, float mixDuration = -1f, bool restartIfSame = false)
	{
		if (slave == null || slave.AnimationState == null)
		{
			return;
		}
		Spine.Animation animation = slave.SkeletonData.FindAnimation(animationName);
		if (animation == null)
		{
			return;
		}
		TrackEntry current = slave.AnimationState.GetCurrent(track);
		if (!restartIfSame && current != null && current.Animation != null && current.Animation.Name == animationName)
		{
			current.Loop = loop;
			return;
		}
		if (mixDuration >= 0f && current != null && current.Animation != null)
		{
			slave.AnimationState.Data.SetMix(current.Animation, animation, mixDuration);
		}
		TrackEntry trackEntry = slave.AnimationState.SetAnimation(track, animation, loop);
		if (mixDuration >= 0f)
		{
			trackEntry.MixDuration = mixDuration;
		}
	}

	public void SetEmptyAnimation(int track, float mixDuration)
	{
		if (!(slave == null) && slave.AnimationState != null)
		{
			slave.AnimationState.SetEmptyAnimation(track, mixDuration);
		}
	}

	public void SetTrackLoop(int trackIndex, bool loop)
	{
		if (!(slave == null) && slave.AnimationState != null)
		{
			TrackEntry current = slave.AnimationState.GetCurrent(trackIndex);
			if (current != null)
			{
				current.Loop = loop;
			}
		}
	}

	public void UpdateAnimationSpeed(float speed)
	{
		if (!(slave == null) && slave.AnimationState != null)
		{
			slave.AnimationState.TimeScale = speed;
		}
	}

	public void UpdateTrackTimeScale(int trackIndex, float speed)
	{
		if (!(slave == null) && slave.AnimationState != null)
		{
			TrackEntry current = slave.AnimationState.GetCurrent(trackIndex);
			if (current != null)
			{
				current.TimeScale = speed;
			}
		}
	}

	public void SetTrackTime(int trackIndex, float time)
	{
		if (!(slave == null) && slave.AnimationState != null)
		{
			TrackEntry current = slave.AnimationState.GetCurrent(trackIndex);
			if (current != null)
			{
				current.TrackTime = time;
				slave.Update(0f);
			}
		}
	}
}
