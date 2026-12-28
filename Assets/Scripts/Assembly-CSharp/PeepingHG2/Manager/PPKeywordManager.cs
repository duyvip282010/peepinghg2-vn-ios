using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using UnityEngine;

namespace PeepingHG2.Manager
{
	public class PPKeywordManager : PPMangerBase
	{
		public List<PPCharacterKeywordModel> CharacterKeywords;

		public Dictionary<string, List<PPKeywordModel>> KeywordsDic;

		public Dictionary<string, List<PPKeywordModel>> AcquiredKeywordDic;

		public const int ShameValueDefault = 100;

		public const string ShameValueCharacterId = "RinNakano";

		public const string ShameValueKeyGroupType = "InvestigationNotes_InfoGroup_Information";

		public const string HornyValueKeyGroupType = "InvestigationNotes_InfoGroup_Information";

		private readonly HashSet<string> m_NewHornyValueActorIds = new HashSet<string>();

		public int ShameValue { get; private set; } = 100;

		public bool IsShameValueUnlocked { get; private set; }

		public bool IsShameValueNew { get; private set; }

		public IReadOnlyCollection<string> NewHornyValueActorIds => m_NewHornyValueActorIds;

		public event PPSimpleEvent OnKeywordUpdated;

		public event PPDataEvent<int> OnShameValueChanged;

		public static PPKeywordManager Create(PPKeywordsMeta keywordsMeta)
		{
			return new PPKeywordManager(keywordsMeta);
		}

		private PPKeywordManager(PPKeywordsMeta keywordsMeta)
		{
			CharacterKeywords = new List<PPCharacterKeywordModel>();
			KeywordsDic = new Dictionary<string, List<PPKeywordModel>>();
			AcquiredKeywordDic = new Dictionary<string, List<PPKeywordModel>>();
			foreach (PPCharacterKeywordMeta characterKeyword in keywordsMeta.CharacterKeywords)
			{
				PPCharacterKeywordModel pPCharacterKeywordModel = PPCharacterKeywordModel.Create(characterKeyword);
				CharacterKeywords.Add(pPCharacterKeywordModel);
				foreach (PPKeyGroupKeywordModel keyGroup in pPCharacterKeywordModel.KeyGroups)
				{
					foreach (PPKeywordModel keyword2 in keyGroup.Keywords)
					{
						string keyword = keyword2.Keyword;
						if (!string.IsNullOrEmpty(keyword))
						{
							if (!KeywordsDic.TryGetValue(keyword, out var value))
							{
								value = new List<PPKeywordModel>();
								KeywordsDic.Add(keyword, value);
							}
							value.Add(keyword2);
						}
					}
				}
			}
			if (KeywordsDic.Count == 0)
			{
				PPLog.Error("[Keyword] keywords_meta 中沒有任何關鍵字！所有關鍵字都無法獲得與顯示，請重新同步 Google Sheet 資料");
			}
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			if (data != null)
			{
				AcquiredKeywordDic.Clear();
				foreach (SavedKeywordData acquiredKeyword in data.AcquiredKeywords)
				{
					ReloadKeyword(acquiredKeyword);
				}
				ShameValue = data.ShameValue;
				IsShameValueUnlocked = data.IsShameValueUnlocked || data.ShameValue != 100;
				IsShameValueNew = data.IsShameValueNew;
				m_NewHornyValueActorIds.Clear();
				if (data.NewHornyValueActorIds != null)
				{
					m_NewHornyValueActorIds.UnionWith(data.NewHornyValueActorIds);
				}
				OnKeywordUpdated?.Invoke();
			}
			base.Reload(data, finish);
		}

		public void SetShameValue(int value)
		{
			int num = Mathf.Clamp(value, 0, 100);
			bool flag = num != ShameValue;
			ShameValue = num;
			OnShameValueChanged?.Invoke(ShameValue);
			if (flag && !IsShameValueUnlocked)
			{
				IsShameValueUnlocked = true;
				IsShameValueNew = true;
				OnKeywordUpdated?.Invoke();
			}
		}

		public void SetShameValueIsRead()
		{
			if (IsShameValueNew)
			{
				IsShameValueNew = false;
				OnKeywordUpdated?.Invoke();
			}
		}

		public bool ShouldShowShameValue(string characterId, string keyGroupType)
		{
			if (IsShameValueUnlocked && characterId == "RinNakano")
			{
				return keyGroupType == "InvestigationNotes_InfoGroup_Information";
			}
			return false;
		}

		public bool IsShameValueNewFor(string characterId, string keyGroupType = null)
		{
			if (!IsShameValueNew || characterId != "RinNakano")
			{
				return false;
			}
			if (keyGroupType != null)
			{
				return keyGroupType == "InvestigationNotes_InfoGroup_Information";
			}
			return true;
		}

		public void MarkHornyValueNew(string actorId)
		{
			if (!string.IsNullOrEmpty(actorId) && m_NewHornyValueActorIds.Add(actorId))
			{
				OnKeywordUpdated?.Invoke();
			}
		}

		public void SetHornyValueIsRead(string actorId)
		{
			if (!string.IsNullOrEmpty(actorId) && m_NewHornyValueActorIds.Remove(actorId))
			{
				OnKeywordUpdated?.Invoke();
			}
		}

		public bool IsHornyValueNew(string actorId)
		{
			if (!string.IsNullOrEmpty(actorId))
			{
				return m_NewHornyValueActorIds.Contains(actorId);
			}
			return false;
		}

		public bool IsHornyValueNewFor(string characterId, string keyGroupType = null)
		{
			if (!IsHornyValueNew(characterId))
			{
				return false;
			}
			if (keyGroupType != null)
			{
				return keyGroupType == "InvestigationNotes_InfoGroup_Information";
			}
			return true;
		}

		public void ReloadKeyword(SavedKeywordData keywordData)
		{
			string keywordId = keywordData.KeywordId;
			if (!KeywordsDic.TryGetValue(keywordId, out var value))
			{
				PPLog.Warning($"[Keyword] ReloadKeyword 略過：存檔中的 {keywordId} 不在 keywords_meta 中（meta 共 {KeywordsDic.Count} 個關鍵字），請確認 meta 已同步");
			}
			else
			{
				if (AcquiredKeywordDic.ContainsKey(keywordId))
				{
					return;
				}
				AcquiredKeywordDic.Add(keywordId, value);
				foreach (PPKeywordModel entry in value)
				{
					SavedKeywordEntryData savedKeywordEntryData = keywordData.Entries?.Find((SavedKeywordEntryData x) => x.CharacterId == entry.KeyGroup.CharacterKeyword.CharacterId && x.KeyGroupType == entry.KeyGroup.KeyGroupType);
					entry.SetIsNew(savedKeywordEntryData?.IsNew ?? keywordData.IsNew);
				}
			}
		}

		public void AddKeyword(string keyword, bool notify = true)
		{
			if (!KeywordsDic.TryGetValue(keyword, out var value))
			{
				PPLog.Warning($"[Keyword] AddKeyword 失敗：{keyword} 不在 keywords_meta 中（meta 共 {KeywordsDic.Count} 個關鍵字），調查紀錄不會顯示。請確認 Google Sheet 已同步、key 沒有拼錯");
			}
			else
			{
				if (AcquiredKeywordDic.ContainsKey(keyword))
				{
					return;
				}
				AcquiredKeywordDic.Add(keyword, value);
				foreach (PPKeywordModel item in value)
				{
					item.SetIsNew(isNew: true);
				}
				OnKeywordUpdated?.Invoke();
			}
		}

		public void RemoveKeyword(string keyword, bool notify = true)
		{
			if (AcquiredKeywordDic.ContainsKey(keyword))
			{
				if (notify)
				{
					OnKeywordUpdated?.Invoke();
				}
				AcquiredKeywordDic.Remove(keyword);
			}
		}

		public bool HasCompletedKeyId(string keyword)
		{
			return AcquiredKeywordDic.ContainsKey(keyword);
		}

		public void ClearKeywords()
		{
			AcquiredKeywordDic.Clear();
		}

		public void SetKeywordIsRead(string keyword)
		{
			if (!AcquiredKeywordDic.TryGetValue(keyword, out var value))
			{
				return;
			}
			foreach (PPKeywordModel item in value)
			{
				item.SetIsNew(isNew: false);
			}
			OnKeywordUpdated?.Invoke();
		}

		public void SetKeywordIsRead(PPKeywordModel entry)
		{
			if (entry != null && AcquiredKeywordDic.ContainsKey(entry.Keyword))
			{
				entry.SetIsNew(isNew: false);
				OnKeywordUpdated?.Invoke();
			}
		}

		public bool HasNewKeywords()
		{
			if (IsShameValueNew && IsCharacterVisible("RinNakano"))
			{
				return true;
			}
			if (m_NewHornyValueActorIds.Any(IsCharacterVisible))
			{
				return true;
			}
			return AcquiredKeywordDic.Any((KeyValuePair<string, List<PPKeywordModel>> x) => x.Value.Any((PPKeywordModel entry) => entry.IsNew && IsCharacterVisible(entry.KeyGroup.CharacterKeyword.CharacterId)));
		}

		private PPCharacterKeywordModel ResolveDisplayCharacterKeyword(PPCharacterKeywordModel characterKeyword)
		{
			foreach (PPCharacterMergeRule rule in PPCharacterMergeRules.Rules)
			{
				if (IsMergeCompleted(rule))
				{
					if (characterKeyword.CharacterId == rule.SourceCharacterIdA)
					{
						return CharacterKeywords.FirstOrDefault((PPCharacterKeywordModel x) => x.CharacterId == rule.MergedCharacterId);
					}
					if (characterKeyword.CharacterId == rule.SourceCharacterIdB)
					{
						return null;
					}
					if (characterKeyword.CharacterId == rule.MergedCharacterId)
					{
						return null;
					}
				}
				else if (characterKeyword.CharacterId == rule.MergedCharacterId)
				{
					return null;
				}
			}
			return characterKeyword;
		}

		public bool IsCharacterVisible(string characterId)
		{
			foreach (PPCharacterMergeRule rule in PPCharacterMergeRules.Rules)
			{
				if (IsMergeCompleted(rule))
				{
					if (rule.IsSourceCharacter(characterId))
					{
						return false;
					}
				}
				else if (rule.MergedCharacterId == characterId)
				{
					return false;
				}
			}
			return true;
		}

		public bool IsMergeCompleted(PPCharacterMergeRule rule)
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null || instance.StoryManager == null)
			{
				return false;
			}
			return instance.StoryManager.HasCompletedConditionId(rule.ConditionId);
		}

		public void CommitCharacterMerge(PPCharacterMergeRule rule)
		{
			if (rule == null || IsMergeCompleted(rule))
			{
				return;
			}
			Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId(rule.ConditionId);
			foreach (List<PPKeywordModel> value in AcquiredKeywordDic.Values)
			{
				List<PPKeywordModel> list = value.Where((PPKeywordModel x) => rule.IsSourceCharacter(x.KeyGroup.CharacterKeyword.CharacterId)).ToList();
				if (list.Count == 0)
				{
					continue;
				}
				bool isNew = list.Any((PPKeywordModel x) => x.IsNew);
				foreach (PPKeywordModel item in value)
				{
					if (item.KeyGroup.CharacterKeyword.CharacterId == rule.MergedCharacterId)
					{
						item.SetIsNew(isNew);
					}
				}
			}
			OnKeywordUpdated?.Invoke();
		}

		public List<PPCharacterKeywordModel> GetAcquiredCharacterKeywords()
		{
			List<PPCharacterKeywordModel> list = new List<PPCharacterKeywordModel>();
			foreach (PPCharacterKeywordModel characterKeyword in CharacterKeywords)
			{
				PPCharacterKeywordModel pPCharacterKeywordModel = ResolveDisplayCharacterKeyword(characterKeyword);
				if (pPCharacterKeywordModel == null)
				{
					continue;
				}
				PPCharacterKeywordModel pPCharacterKeywordModel2 = PPCharacterKeywordModel.Create(pPCharacterKeywordModel.CharacterId);
				foreach (PPKeyGroupKeywordModel keyGroup in pPCharacterKeywordModel.KeyGroups)
				{
					PPKeyGroupKeywordModel pPKeyGroupKeywordModel = PPKeyGroupKeywordModel.Create(keyGroup.KeyGroupType, pPCharacterKeywordModel2);
					foreach (PPKeywordModel keyword in keyGroup.Keywords)
					{
						if (AcquiredKeywordDic.ContainsKey(keyword.Keyword))
						{
							pPKeyGroupKeywordModel.Keywords.Add(keyword);
						}
					}
					pPCharacterKeywordModel2.KeyGroups.Add(pPKeyGroupKeywordModel);
				}
				if (pPCharacterKeywordModel2.KeyGroups.Count > 0)
				{
					list.Add(pPCharacterKeywordModel2);
				}
			}
			return list;
		}
	}
}
