using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "PPPortraitDatabase", menuName = "PeepingHG2/聊天室/可換頭像設定")]
	public class PPPortraitDatabase : ScriptableObject
	{
		public List<PPPortraitData> Portraits;

		public PPPortraitData GetPortraitById(string id)
		{
			return Portraits.Find((PPPortraitData p) => p.Id == id);
		}

		public Sprite GetSpriteById(string id)
		{
			return GetPortraitById(id)?.sprite;
		}
	}
}
