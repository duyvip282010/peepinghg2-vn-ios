using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "achievement_meta", menuName = "PeepingHG2/成就設定")]
	public class PPAchievementMeta : ScriptableObject
	{
		[Serializable]
		public class ActorGalleryIds
		{
			[Tooltip("畫廊角色資料夾的 DialogueActorId（IoriSato、AnnShimizu…）")]
			public string ActorId;

			[Tooltip("該資料夾裡 Type=CG 的項目 id（同一個項目可能同時在兩個角色資料夾裡）")]
			public List<string> CgIds = new List<string>();
		}

		[Header("自動產生，不要手改（來源：gallery_stories_meta）")]
		public List<ActorGalleryIds> CgIdsByActor = new List<ActorGalleryIds>();

		[Tooltip("所有 Type=CG 的項目 id")]
		public List<string> AllCgIds = new List<string>();

		[Tooltip("所有 Type=Sprite 的項目 id（含 Party 動圖）")]
		public List<string> SpriteIds = new List<string>();

		public IReadOnlyList<string> GetCgIds(string actorId)
		{
			foreach (ActorGalleryIds item in CgIdsByActor)
			{
				if (item != null && item.ActorId == actorId)
				{
					return item.CgIds;
				}
			}
			return Array.Empty<string>();
		}
	}
}
