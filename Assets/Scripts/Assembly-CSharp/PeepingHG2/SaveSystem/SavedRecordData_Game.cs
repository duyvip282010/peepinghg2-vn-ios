using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using LuXuan.SaveSystem;
using Newtonsoft.Json;

namespace PeepingHG2.SaveSystem
{
	public class SavedRecordData_Game : SavedRecordData
	{
		public string PlayerName;

		public int Gold;

		public int WorkPerformance;

		public int WorkState;

		public int CurrentLocationType;

		public float PlayerPositionX;

		public float PlayerPositionY;

		public float PlayerPositionZ;

		public int WeekDay;

		public int TimeOfDay;

		public string CurrentEventId;

		public string CurrentIoriEventId;

		public string CurrentRinEventId;

		public string CurrentHimariEventId;

		public List<string> CompletedEventIds = new List<string>();

		public List<string> CompleteConditionIds = new List<string>();

		public Dictionary<string, int> RevealedHintCounts = new Dictionary<string, int>();

		public List<SavedKeywordData> AcquiredKeywords = new List<SavedKeywordData>();

		public List<SavedMonitorData> Monitors = new List<SavedMonitorData>();

		public List<string> SeenMonitorStoryIds = new List<string>();

		public List<string> WatchedPetCameraVideoIds = new List<string>();

		public List<string> CompletedTaskIds = new List<string>();

		public List<string> CurrentDailyTaskIds = new List<string>();

		public List<string> PriorityDailyTaskIds = new List<string>();

		public List<string> ReadTaskIds = new List<string>();

		public Dictionary<string, List<string>> LikedPostsByTimeline = new Dictionary<string, List<string>>();

		public List<string> FollowedCharacterIds = new List<string>();

		public List<string> SubscribedWebpageIds = new List<string>();

		public List<string> LikedWebpagePostIds = new List<string>();

		public SavedInventoryData Inventory = new SavedInventoryData();

		public SavedMessengerData Messenger = new SavedMessengerData();

		public List<SavedMagneticData> Magnetics = new List<SavedMagneticData>();

		public List<string> UnlockedManualIds = new List<string>();

		public List<string> ReadManualIds = new List<string>();

		public List<string> RemovedTransportationTokenKeys = new List<string>();

		public List<string> InstalledObjectIds = new List<string>();

		public List<SavedAccessControlData> AccessControls = new List<SavedAccessControlData>();

		public List<string> CollectedPlantIds = new List<string>();

		public List<string> LearnedSkillIds = new List<string>();

		public List<string> ClozeCompletedSentenceKeys = new List<string>();

		public Dictionary<string, List<string>> ClozeBlankAnswers = new Dictionary<string, List<string>>();

		public Dictionary<string, int> CharacterHornyValues = new Dictionary<string, int>();

		public int ShameValue = 100;

		public bool IsShameValueUnlocked;

		public bool IsShameValueNew;

		public List<string> NewHornyValueActorIds = new List<string>();

		public int IoriUnderwearCount;

		public int RinUnderwearCount;

		public int HimariUnderwearCount;

		public List<string> CollectedUnderwearIds = new List<string>();

		public List<string> PendingUnderwearIds = new List<string>();

		public bool HasSeenOpeningCinematic;

		public List<string> VisitedLocationNames = new List<string>();

		public static readonly Version ReleaseVersion = new Version(1, 0, 0);

		public DateTime SaveTime { get; set; }

		public string SaveOnSceneName { get; set; } = "";

		public string SaveGameVersion { get; set; } = "";

		[JsonIgnore]
		public bool IsMissingReleaseFields { get; private set; }

		public SavedRecordData_Game()
		{
		}

		public SavedRecordData_Game(DateTime saveTime, string saveOnSceneName)
		{
			SaveTime = saveTime;
			SaveOnSceneName = saveOnSceneName;
		}

		public bool IsPreReleaseSave()
		{
			if (!string.IsNullOrEmpty(SaveGameVersion))
			{
				if (System.Version.TryParse(SaveGameVersion, out var result))
				{
					return result < ReleaseVersion;
				}
				return false;
			}
			return IsMissingReleaseFields;
		}

		[OnDeserializing]
		private void OnDeserializingMarkReleaseFields(StreamingContext context)
		{
			PriorityDailyTaskIds = null;
			SubscribedWebpageIds = null;
			LikedWebpagePostIds = null;
			NewHornyValueActorIds = null;
		}

		[OnDeserialized]
		private void OnDeserializedCheckReleaseFields(StreamingContext context)
		{
			IsMissingReleaseFields = PriorityDailyTaskIds == null && SubscribedWebpageIds == null && LikedWebpagePostIds == null && NewHornyValueActorIds == null;
			if (PriorityDailyTaskIds == null)
			{
				PriorityDailyTaskIds = new List<string>();
			}
			if (SubscribedWebpageIds == null)
			{
				SubscribedWebpageIds = new List<string>();
			}
			if (LikedWebpagePostIds == null)
			{
				LikedWebpagePostIds = new List<string>();
			}
			if (NewHornyValueActorIds == null)
			{
				NewHornyValueActorIds = new List<string>();
			}
		}

		public override void Clear()
		{
			base.Clear();
			SaveTime = default;
			SaveOnSceneName = "";
			SaveGameVersion = "";
			PlayerName = null;
			Gold = 0;
			WorkPerformance = 0;
			WorkState = 0;
			CurrentLocationType = 0;
			PlayerPositionX = 0f;
			PlayerPositionY = 0f;
			PlayerPositionZ = 0f;
			WeekDay = 0;
			TimeOfDay = 0;
			CurrentEventId = null;
			CurrentIoriEventId = null;
			CurrentRinEventId = null;
			CurrentHimariEventId = null;
			CompletedEventIds.Clear();
			CompleteConditionIds.Clear();
			RevealedHintCounts.Clear();
			AcquiredKeywords.Clear();
			Monitors.Clear();
			WatchedPetCameraVideoIds.Clear();
			CompletedTaskIds.Clear();
			CurrentDailyTaskIds.Clear();
			PriorityDailyTaskIds.Clear();
			ReadTaskIds.Clear();
			LikedPostsByTimeline.Clear();
			FollowedCharacterIds.Clear();
			SubscribedWebpageIds.Clear();
			LikedWebpagePostIds.Clear();
			Magnetics.Clear();
			UnlockedManualIds.Clear();
			ReadManualIds.Clear();
			RemovedTransportationTokenKeys.Clear();
			InstalledObjectIds.Clear();
			AccessControls.Clear();
			CollectedPlantIds.Clear();
			ClozeCompletedSentenceKeys.Clear();
			ClozeBlankAnswers.Clear();
			CharacterHornyValues.Clear();
			ShameValue = 100;
			IsShameValueUnlocked = false;
			IsShameValueNew = false;
			NewHornyValueActorIds.Clear();
			IoriUnderwearCount = 0;
			RinUnderwearCount = 0;
			HimariUnderwearCount = 0;
			CollectedUnderwearIds.Clear();
			PendingUnderwearIds.Clear();
			HasSeenOpeningCinematic = false;
			VisitedLocationNames.Clear();
			Inventory = new SavedInventoryData();
			Messenger = new SavedMessengerData();
		}
	}
}
