using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "social_media_settings", menuName = "PeepingHG2/社群媒體/社群內容設定")]
	public class PPXSettingsMeta : ScriptableObject
	{
		public string SheetId;

		public string ProfileSheetGid;

		public SocialMediaPhotoDataMeta PhotoLibrary;

		public LocalizedString AnonymousDisplayName;

		public Sprite AnonymousAvatar;

		public LocalizedString NumericUserDisplayName;

		public List<PPXCharacterSheetInfo> CharacterSheetsToSync;

		public List<PPXCharacterTimelineMeta> CharacterTimelines;

		public List<PPXCharacterProfileMeta> CharacterProfiles;

		public PPXSettingsMeta()
		{
			CharacterSheetsToSync = new List<PPXCharacterSheetInfo>();
			CharacterTimelines = new List<PPXCharacterTimelineMeta>();
			CharacterProfiles = new List<PPXCharacterProfileMeta>();
		}
	}
}
