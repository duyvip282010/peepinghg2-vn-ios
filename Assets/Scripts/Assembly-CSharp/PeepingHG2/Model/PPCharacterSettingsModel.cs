using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPCharacterSettingsModel
	{
		public Dictionary<string, PPCharacterSettingModel> CharacterSettingsDic { get; private set; }

		public static PPCharacterSettingsModel Create(PPDefaultCharacterSettingsMeta defaultMeta, PPEventCharacterSettingsMeta eventMeta)
		{
			return new PPCharacterSettingsModel(defaultMeta, eventMeta);
		}

		private PPCharacterSettingsModel(PPDefaultCharacterSettingsMeta defaultMeta, PPEventCharacterSettingsMeta eventMeta)
		{
			CharacterSettingsDic = new Dictionary<string, PPCharacterSettingModel>();
			foreach (PPDefaultCharacterSetting defaultCharacterSetting in defaultMeta.DefaultCharacterSettings)
			{
				CharacterSettingsDic.Add(ChapterToString(defaultCharacterSetting.Chapter, defaultCharacterSetting.Part), new PPCharacterSettingModel(defaultCharacterSetting.WeekdaySettings));
			}
			foreach (PPEventCharacterSetting eventCharacterSetting in eventMeta.EventCharacterSettings)
			{
				CharacterSettingsDic.Add(eventCharacterSetting.EventId, new PPCharacterSettingModel(eventCharacterSetting.WeekdaySettings));
			}
		}

		public static string ChapterToString(int chapter, int part)
		{
			return $"{chapter}-{part}";
		}

		private PPCharacterSettingModel TryGetCharacterSettingModel(string key)
		{
			if (!CharacterSettingsDic.TryGetValue(key, out var value))
			{
				return null;
			}
			return value;
		}

		public PPCharacterSettingModel GetSettingByChapter(int chapter, int part)
		{
			return TryGetCharacterSettingModel(ChapterToString(chapter, part));
		}

		public PPCharacterSettingModel GetSettingByEvent(string eventId)
		{
			return TryGetCharacterSettingModel(eventId);
		}
	}
}
