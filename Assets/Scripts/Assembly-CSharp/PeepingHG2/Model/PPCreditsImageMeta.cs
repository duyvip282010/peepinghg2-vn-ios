using System;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCreditsImageMeta
	{
		public string Key;

		public Sprite Sprite;

		[Tooltip("顯示高度（px），寬度按 Sprite 比例")]
		public float Height = 200f;
	}
}
