using System;
using FMODUnity;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.CG
{
	[Serializable]
	public class CGTypewriterPlayableBehavior : PlayableBehaviour
	{
		[Tooltip("每秒打幾個字。會被「打字時間佔比」夾住：字太多時自動加速，確保在 clip 內打完。")]
		public float CharactersPerSecond = 30f;

		[Range(0.05f, 1f)]
		[Tooltip("打字要在 clip 長度的前百分之多少打完，剩下的時間是停留。用比例而不是固定秒數，換語言字數變多也不會超出 clip。")]
		public float TypeWindowRatio = 0.7f;

		[Tooltip("（選填）打字音效，用 SfxCooldown 節流。編輯器 scrub 預覽時不會發聲。")]
		public EventReference TypeSfx;

		[Tooltip("兩次打字音效之間的最短間隔（秒）。")]
		public float SfxCooldown = 0.05f;
	}
}
