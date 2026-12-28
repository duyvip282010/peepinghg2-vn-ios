using LuXuan.Sequence.Unity;
using UnityEngine;

namespace PeepingHG2.Sequence
{
	public class LSequence_UnlockCGReplay : LSequence_Mono
	{
		[Tooltip("要設置的 CG 名稱。")]
		[SerializeField]
		private string _cgName = "CG_";

		[Tooltip("是否要鎖住而非解鎖？")]
		[SerializeField]
		private bool _lockCG;

		protected override void OnStartPlaying()
		{
		}
	}
}
