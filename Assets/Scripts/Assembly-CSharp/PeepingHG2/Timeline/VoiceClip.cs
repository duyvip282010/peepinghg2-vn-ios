using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.Timeline
{
	[DisplayName("Voice Clip")]
	public sealed class VoiceClip : PlayableAsset, ITimelineClipAsset
	{
		[SerializeField]
		[Tooltip("FMOD Audio Table key shared by all voice languages. Use the filename without its extension.")]
		private string _voiceKey;

		public ClipCaps clipCaps => ClipCaps.None;

		public override double duration => 1.5;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<VoiceClipBehaviour> scriptPlayable = ScriptPlayable<VoiceClipBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().VoiceKey = _voiceKey;
			return scriptPlayable;
		}
	}
}
