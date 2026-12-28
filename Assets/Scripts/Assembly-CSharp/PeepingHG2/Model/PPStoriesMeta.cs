using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "stories_meta", menuName = "PeepingHG2/劇情設定")]
	public class PPStoriesMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		public bool SyncedAsDemo;

		public List<PPChapterStoryMeta> ChapterStories;
	}
}
