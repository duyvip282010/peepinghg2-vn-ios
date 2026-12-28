using LuXuan.Character;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.Character
{
	[TrackColor(1f, 0.2f, 0.2f)]
	[TrackClipType(typeof(CharacterAstarPlayableAsset))]
	public class CharacterAstarTrack : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			CharacterAstarPlayableBehavior playableBehaviorTemplateClone = (clip.asset as CharacterAstarPlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetCharacterView(owener.GetComponent<CharacterView_Mono>());
			return ScriptPlayable<CharacterAstarPlayableBehavior>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
