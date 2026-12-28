using DG.Tweening;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPSecondaryCGTweenSetting
	{
		public float Duration;

		public Ease Ease = Ease.OutQuad;

		public bool UseStartValues;

		public float StartScale = 1f;

		public Vector2 StartOffset = Vector2.zero;
	}
}
