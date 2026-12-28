using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "keywords_meta", menuName = "PeepingHG2/關鍵字設定")]
	public class PPKeywordsMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		public List<PPCharacterKeywordMeta> CharacterKeywords;
	}
}
