using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMODUnity;
using LuXuan.DialogueSystem;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace PeepingHG2.Manager
{
	public class PPGameManager : PPMangerBase
	{
		private readonly IDialogueTextFormatter m_DialogueTextFormatter;

		private PPLocationType m_TeleportEntranceOverrideLocation;

		private string m_TeleportEntranceOverrideName;

		private CancellationTokenSource m_LocationStoryCheckCts;

		public PPGameModel GameModel { get; private set; }

		public PPUnderwearModel UnderwearModel { get; private set; }

		public bool IsDemo { get; private set; }

		public string PlayerName => GameModel.PlayerName;

		public PPWorkState CurrentWorkState => GameModel.WorkState;

		public int CurrentWorkPerformance => GameModel.WorkPerformance;

		public int CurrentGold => GameModel.Gold;

		public List<PPItemModel> ItemList { get; private set; }

		public Dictionary<string, PPItemModel> ItemDic { get; private set; }

		public Dictionary<string, PPBagItemModel> BagItemDic { get; private set; }

		public List<PPButtonShopEntryModel> ButtonShopEntries { get; private set; }

		public List<string> ButtonShopCurrencyItemIds { get; private set; }

		public HashSet<string> CollectedPlantIds { get; private set; }

		public PPLocationType ElevatorHackOriginLocation { get; set; }

		public event PPSimpleEvent OnItemListUpdated;

		public event PPSimpleEvent OnBagItemListUpdated;

		public event Action<string, int> OnItemAdded;

		public event Action<string, int> OnItemRemoved;

		public event Action<string, int> OnHornyValueAdded;

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			if (data != null)
			{
				GameModel.Reload(data.PlayerName, data.Gold, data.WorkPerformance, (PPWorkState)data.WorkState, (PPLocationType)data.CurrentLocationType, data.CharacterHornyValues, ParseVisitedLocations(data.VisitedLocationNames));
				UpdatePlayerName(data.PlayerName);
				BagItemDic.Clear();
				for (int i = 0; i < data.Inventory.BagItemIds.Count; i++)
				{
					string key = data.Inventory.BagItemIds[i];
					int number = data.Inventory.BagItemCounts[i];
					if (ItemDic.TryGetValue(key, out var value))
					{
						BagItemDic.Add(key, PPBagItemModel.Create(value, number));
					}
				}
				foreach (PPItemModel item in ItemList)
				{
					item.ReloadSoldNumber(0);
				}
				for (int j = 0; j < data.Inventory.SoldItemIds.Count; j++)
				{
					string key2 = data.Inventory.SoldItemIds[j];
					int number2 = data.Inventory.SoldItemCounts[j];
					if (ItemDic.TryGetValue(key2, out var value2))
					{
						value2.ReloadSoldNumber(number2);
					}
				}
				CollectedPlantIds.Clear();
				if (data.CollectedPlantIds != null)
				{
					foreach (string collectedPlantId in data.CollectedPlantIds)
					{
						CollectedPlantIds.Add(collectedPlantId);
					}
				}
				UnderwearModel.Reload(data.IoriUnderwearCount, data.RinUnderwearCount, data.HimariUnderwearCount, data.CollectedUnderwearIds, data.PendingUnderwearIds, data.CompleteConditionIds?.Contains("get_RinStockings") ?? false);
				OnItemListUpdated?.Invoke();
				OnBagItemListUpdated?.Invoke();
			}
			base.Reload(data, finish);
			m_GameTimeManager.OnTimeOfDayChanged -= HandleTimeChanged;
			m_GameTimeManager.OnTimeOfDayChanged += HandleTimeChanged;
			m_GameTimeManager.OnWeekdayChanged -= HandleWeekdayChanged;
			m_GameTimeManager.OnWeekdayChanged += HandleWeekdayChanged;
			m_StoryManager.OnConditionIdChangedWithId -= HandleConditionIdChanged;
			m_StoryManager.OnConditionIdChangedWithId += HandleConditionIdChanged;
		}

		private void HandleWeekdayChanged()
		{
			CollectedPlantIds.Clear();
			UnderwearModel.ResetDailyPending();
			HandleTimeChanged();
		}

		private static List<PPLocationType> ParseVisitedLocations(List<string> names)
		{
			List<PPLocationType> list = new List<PPLocationType>();
			if (names == null)
			{
				return list;
			}
			foreach (string name in names)
			{
				if (Enum.TryParse<PPLocationType>(name, out var result))
				{
					list.Add(result);
				}
			}
			return list;
		}

		public static PPGameManager Create(IDialogueTextFormatter dialogueTextFormatter, PPBuildConfig buildConfig, PPGameModelSettingsMeta gameModelSettingsMeta, PPItemsMeta itemsMeta, PPButtonShopMeta buttonShopMeta)
		{
			return new PPGameManager(dialogueTextFormatter, buildConfig, gameModelSettingsMeta, itemsMeta, buttonShopMeta);
		}

		private PPGameManager(IDialogueTextFormatter dialogueTextFormatter, PPBuildConfig buildConfig, PPGameModelSettingsMeta gameModelSettingsMeta, PPItemsMeta itemsMeta, PPButtonShopMeta buttonShopMeta)
		{
			if (buildConfig == null)
			{
				PPLog.Warning("[GameManager] PPSceneFinder 沒有指定 PPBuildConfig，IsDemo 視為 false（正式版）。請把 Assets/Main/Metas/build_config.asset 拉進 scene-finder。");
			}
			IsDemo = buildConfig != null && buildConfig.IsDemo;
			GameModel = PPGameModel.Create(gameModelSettingsMeta);
			UnderwearModel = PPUnderwearModel.Create();
			m_DialogueTextFormatter = dialogueTextFormatter;
			GameModel.OnWorkStateChanged += UpdateWorkStateArgument;
			LocalizationSettings.SelectedLocaleChanged += HandleSelectedLocaleChanged;
			UpdateWorkStateArgument();
			ItemList = new List<PPItemModel>();
			ItemDic = new Dictionary<string, PPItemModel>();
			foreach (PPItemMeta item in itemsMeta.Items)
			{
				PPItemModel pPItemModel = PPItemModel.Create(item);
				ItemDic.Add(pPItemModel.ItemId, pPItemModel);
				ItemList.Add(pPItemModel);
			}
			ButtonShopEntries = CreateButtonShopEntries(buttonShopMeta);
			ButtonShopCurrencyItemIds = ((buttonShopMeta != null && buttonShopMeta.CurrencyItemIds != null) ? new List<string>(buttonShopMeta.CurrencyItemIds) : new List<string>());
			BagItemDic = new Dictionary<string, PPBagItemModel>();
			CollectedPlantIds = new HashSet<string>();
		}

		public void UpdatePlayerName(string playerName)
		{
			GameModel.UpdatePlayerName(playerName);
			m_MessengerManager.UpdateDisplayedName(playerName);
			m_DialogueTextFormatter.AddArgumentsToDic("ProtagonistName", playerName);
		}

		public void UpdateWorkStateArgument()
		{
			string value = new LocalizedString("UI", CurrentWorkState.ToLocalizedKey()).GetLocalizedString();
			if (PPExtension.IsMissingLocalizedText(value))
			{
				PPLog.Warning(string.Format("[PPGameManager] 找不到職級 {0} 的翻譯（{1}），{{{2}}} 先以 key 代替。", CurrentWorkState, CurrentWorkState.ToLocalizedKey(), "ProtagonistJobTitle"));
				value = CurrentWorkState.ToLocalizedKey();
			}
			m_DialogueTextFormatter.AddArgumentsToDic("ProtagonistJobTitle", value);
		}

		private void HandleSelectedLocaleChanged(Locale locale)
		{
			UpdateWorkStateArgument();
		}

		public void Dispose()
		{
			if (GameModel != null)
			{
				GameModel.OnWorkStateChanged -= UpdateWorkStateArgument;
			}
			LocalizationSettings.SelectedLocaleChanged -= HandleSelectedLocaleChanged;
		}

		public void AddWorkPerformance(int performance)
		{
			GameModel.AddWorkPerformance(performance);
		}

		public void AddHornyValue(string actorId, int amount)
		{
			int hornyValue = GameModel.GetHornyValue(actorId);
			GameModel.AddHornyValue(actorId, amount);
			if (amount > 0)
			{
				OnHornyValueAdded?.Invoke(actorId, amount);
			}
			if (hornyValue <= 0 && GameModel.GetHornyValue(actorId) > 0)
			{
				Singleton<PPMainApplication>.Instance?.KeywordManager?.MarkHornyValueNew(actorId);
			}
		}

		public int GetHornyValue(string actorId)
		{
			return GameModel.GetHornyValue(actorId);
		}

		public void UpdateGold(int amount)
		{
			GameModel.UpdateGold(amount);
		}

		public PPCamera UpdateCurrentLocationType(PPLocationType locationType)
		{
			GameModel.UpdateCurrentLocationType(locationType);
			return m_InteractableManager.UpdateCurrentLocationType(locationType);
		}

		public void SetTeleportEntranceOverride(PPLocationType locationType, string entranceName)
		{
			m_TeleportEntranceOverrideLocation = locationType;
			m_TeleportEntranceOverrideName = entranceName;
		}

		public void ClearTeleportEntranceOverride()
		{
			m_TeleportEntranceOverrideLocation = PPLocationType.None;
			m_TeleportEntranceOverrideName = null;
		}

		private bool TryConsumeTeleportEntranceOverride(PPLocationType toLocationType, out Vector3 position)
		{
			position = default;
			PPLocationType teleportEntranceOverrideLocation = m_TeleportEntranceOverrideLocation;
			string teleportEntranceOverrideName = m_TeleportEntranceOverrideName;
			ClearTeleportEntranceOverride();
			if (teleportEntranceOverrideLocation == PPLocationType.None || teleportEntranceOverrideLocation != toLocationType || string.IsNullOrEmpty(teleportEntranceOverrideName))
			{
				return false;
			}
			PPLocationModel locationModel = m_InteractableManager.GetLocationModel(toLocationType);
			if (locationModel == null)
			{
				return false;
			}
			position = locationModel.GetEntrancePosition(teleportEntranceOverrideName);
			return true;
		}

		public void TeleportToLocation(PPLocationType toLocationType, Vector3 toPosition, PPSimpleEvent onTeleportComplete, PPSimpleEvent onShowComplete = null, bool hasCustomDuration = false, float customDuration = 0.5f, TeleportSfxMode sfxMode = TeleportSfxMode.Default, EventReference customSfx = default(EventReference))
		{
			m_InteractableManager.StopPlayerSearchPath();
			PlayTeleportSfx(sfxMode, customSfx);
			float holdDuration = (hasCustomDuration ? customDuration : 0.5f);
			Singleton<PPTransitionView>.Instance.Open(() =>
			{
				UpdateCurrentLocationType(toLocationType);
				List<PPCharacterPositionSettingModel> currentEventProtagonistPositionSettingModels = m_MainApplication.GetCurrentEventProtagonistPositionSettingModels();
				bool flag = false;
				foreach (PPCharacterPositionSettingModel item in currentEventProtagonistPositionSettingModels)
				{
					if (item.LocationType == PPLocationType.None)
					{
						flag = true;
						break;
					}
				}
				Vector3 vector = toPosition;
				if (TryConsumeTeleportEntranceOverride(toLocationType, out var position))
				{
					vector = position;
				}
				m_InteractableManager.UpdateProtagonistPosition((!flag) ? toLocationType : PPLocationType.None, vector);
				onShowComplete?.Invoke();
				StartLocationStoryCheck(hasCurtain: true, holdDuration, onTeleportComplete);
			});
		}

		private void StartLocationStoryCheck(bool hasCurtain, float holdDuration = 0f, PPSimpleEvent onTeleportComplete = null)
		{
			m_LocationStoryCheckCts?.Cancel();
			m_LocationStoryCheckCts?.Dispose();
			m_LocationStoryCheckCts = new CancellationTokenSource();
			CheckLocationStoryAfterDialogueAsync(hasCurtain, holdDuration, onTeleportComplete, m_LocationStoryCheckCts).Forget();
		}

		private async UniTaskVoid CheckLocationStoryAfterDialogueAsync(bool hasCurtain, float holdDuration, PPSimpleEvent onTeleportComplete, CancellationTokenSource cts)
		{
			CancellationToken token = cts.Token;
			float holdStartTime = Time.time;
			bool isCurtainPending = hasCurtain;
			try
			{
				if (isCurtainPending)
				{
					await UniTask.WaitUntil(() => Singleton<PPMainApplication>.Instance == null || !Singleton<PPMainApplication>.Instance.IsDialogueRunning || Time.time - holdStartTime >= holdDuration, PlayerLoopTiming.Update, token);
					if (Singleton<PPMainApplication>.Instance != null && Singleton<PPMainApplication>.Instance.IsDialogueRunning)
					{
						Singleton<PPTransitionView>.Instance.Close(onTeleportComplete);
						isCurtainPending = false;
					}
				}
				await UniTask.WaitUntil(() => Singleton<PPMainApplication>.Instance == null || !Singleton<PPMainApplication>.Instance.IsDialogueRunning, PlayerLoopTiming.Update, token);
				await UniTask.Yield(PlayerLoopTiming.Update, token);
				if (Singleton<PPMainApplication>.Instance == null)
				{
					return;
				}
				float delay = Mathf.Max(0f, holdDuration - (Time.time - holdStartTime));
				if (m_MainApplication.IsDialogueRunning)
				{
					if (isCurtainPending)
					{
						if (Singleton<PPTransitionView>.Instance.IsPlaying)
						{
							onTeleportComplete?.Invoke();
						}
						else
						{
							Singleton<PPTransitionView>.Instance.Close(onTeleportComplete, delay);
						}
					}
					return;
				}
				PPStoryModel pPStoryModel = TryGetDuePartyStoryModel() ?? m_StoryManager.TryGetStoryModelByTriggerId(GameModel.CurrentLocationType.ToString());
				if (pPStoryModel == null)
				{
					if (isCurtainPending)
					{
						Singleton<PPTransitionView>.Instance.Close(onTeleportComplete, delay);
					}
					return;
				}
				if (isCurtainPending)
				{
					onTeleportComplete?.Invoke();
					Singleton<PPTransitionView>.Instance.Close(null, delay);
				}
				m_MainApplication.TriggerStoryByModel(pPStoryModel);
			}
			finally
			{
				if (m_LocationStoryCheckCts == cts)
				{
					m_LocationStoryCheckCts = null;
				}
				cts.Dispose();
			}
		}

		public void TeleportToLocation(PPTeleportLocationModel teleportLocationModel, PPSimpleEvent onTeleportComplete, PPSimpleEvent onShowComplete = null, bool hasCustomDuration = false, float customDuration = 0.5f, TeleportSfxMode sfxMode = TeleportSfxMode.Default, EventReference customSfx = default(EventReference))
		{
			TeleportToLocation(teleportLocationModel.ToLocationType, teleportLocationModel.ToPosition, onTeleportComplete, onShowComplete, hasCustomDuration, customDuration, sfxMode, customSfx);
		}

		private void PlayTeleportSfx(TeleportSfxMode sfxMode, EventReference customSfx)
		{
			if (sfxMode == TeleportSfxMode.None)
			{
				return;
			}
			PPAudioManager pPAudioManager = ((m_MainApplication != null) ? m_MainApplication.AudioManager : null);
			if (pPAudioManager == null)
			{
				return;
			}
			if (sfxMode == TeleportSfxMode.Custom)
			{
				if (customSfx.IsNull)
				{
					PPLog.Warning("[PPGameManager] 傳送音效設為「自訂」但沒有給有效的 FMOD event，這次不播。");
				}
				else
				{
					pPAudioManager.PlayOneShot(customSfx);
				}
				return;
			}
			PPTransitionView instance = Singleton<PPTransitionView>.Instance;
			if (!(instance == null) && !instance.TeleportDefaultSfx.IsNull)
			{
				pPAudioManager.PlayOneShot(instance.TeleportDefaultSfx);
			}
		}

		public void TryTriggerLocationStory()
		{
			if (m_LocationStoryCheckCts != null)
			{
				return;
			}
			if (m_MainApplication.IsDialogueRunning)
			{
				StartLocationStoryCheck(hasCurtain: false);
				return;
			}
			PPLocationType currentLocationType = GameModel.CurrentLocationType;
			PPStoryModel pPStoryModel = TryGetDuePartyStoryModel() ?? m_StoryManager.TryGetStoryModelByTriggerId(currentLocationType.ToString());
			if (pPStoryModel != null)
			{
				m_MainApplication.TriggerStoryByModel(pPStoryModel);
			}
		}

		public PPStoryModel TryGetDuePartyStoryModel()
		{
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			PPPartySettingsMeta pPPartySettingsMeta = ((instance != null) ? instance.PartySettingsMeta : null);
			if (pPPartySettingsMeta == null)
			{
				return null;
			}
			if (!pPPartySettingsMeta.IsUnlocked(m_StoryManager))
			{
				return null;
			}
			PPMagneticManager magneticManager = m_MainApplication.MagneticManager;
			if (magneticManager == null)
			{
				return null;
			}
			PPGameTimeModel gameTime = m_GameTimeManager.GameTime;
			foreach (PPPartySetting party in pPPartySettingsMeta.Parties)
			{
				if (string.IsNullOrEmpty(party.PartyId) || string.IsNullOrEmpty(party.MagnetId))
				{
					continue;
				}
				PPMagneticModel magnetic = magneticManager.GetMagnetic(party.MagnetId);
				if (magnetic != null && !magnetic.IsOutOfTimeslot && magnetic.WeekDay == gameTime.WeekDay && magnetic.TimeOfDay == gameTime.TimeOfDay)
				{
					PPStoryModel pPStoryModel = m_StoryManager.TryGetStoryModelByTriggerId(party.PartyId);
					if (pPStoryModel != null)
					{
						return pPStoryModel;
					}
				}
			}
			return null;
		}

		private void HandleTimeChanged()
		{
			TryTriggerLocationStory();
		}

		private void HandleConditionIdChanged(string conditionId)
		{
			if (!PPAudioTrackManagerBase.IsAudioOnlyCondition(conditionId))
			{
				TryTriggerLocationStory();
			}
		}

		public PPItemModel GetItemModel(string itemId)
		{
			if (ItemDic.TryGetValue(itemId, out var value))
			{
				return value;
			}
			return null;
		}

		public bool HasItemInBag(string itemId)
		{
			return BagItemDic.ContainsKey(itemId);
		}

		public PPBagItemModel GetBagItemModel(string itemId)
		{
			if (BagItemDic.TryGetValue(itemId, out var value))
			{
				return value;
			}
			return null;
		}

		public bool IsItemUnlocked(string itemId)
		{
			PPItemModel itemModel = GetItemModel(itemId);
			if (itemModel == null)
			{
				return false;
			}
			return itemModel.NeedWorkState <= CurrentWorkState;
		}

		public bool CanBuyItem(string itemId)
		{
			PPItemModel itemModel = GetItemModel(itemId);
			if (itemModel == null)
			{
				return false;
			}
			if (!IsItemUnlocked(itemId))
			{
				return false;
			}
			if (itemModel.IsSoldOut)
			{
				return false;
			}
			int price = itemModel.Price;
			return CurrentGold >= price;
		}

		public bool BuyItem(string itemId)
		{
			if (!CanBuyItem(itemId))
			{
				return false;
			}
			PPItemModel itemModel = GetItemModel(itemId);
			PPBagItemModel pPBagItemModel = GetBagItemModel(itemId);
			if (pPBagItemModel == null)
			{
				pPBagItemModel = PPBagItemModel.Create(itemModel, 0);
				BagItemDic.Add(itemId, pPBagItemModel);
			}
			UpdateGold(-itemModel.Price);
			pPBagItemModel.AddNumber(1);
			itemModel.AddSoldNumber(1);
			OnItemAdded?.Invoke(itemId, 1);
			OnItemListUpdated?.Invoke();
			OnBagItemListUpdated?.Invoke();
			return true;
		}

		public bool AddItem(string itemId)
		{
			if (!TryAddItemToBag(itemId))
			{
				return false;
			}
			NotifyItemAdded(itemId);
			return true;
		}

		internal void GiveStoryItem(string itemId)
		{
			if (TryAddItemToBag(itemId))
			{
				UnderwearModel.RecordStoryReward(itemId);
				NotifyItemAdded(itemId);
			}
		}

		private bool TryAddItemToBag(string itemId)
		{
			PPItemModel itemModel = GetItemModel(itemId);
			if (itemModel == null)
			{
				PPLog.Error("[PPGameManager] AddItem Failed: Item " + itemId + " not found.");
				return false;
			}
			PPBagItemModel pPBagItemModel = GetBagItemModel(itemId);
			if (pPBagItemModel == null)
			{
				pPBagItemModel = PPBagItemModel.Create(itemModel, 0);
				BagItemDic.Add(itemId, pPBagItemModel);
			}
			pPBagItemModel.AddNumber(1);
			return true;
		}

		private void NotifyItemAdded(string itemId)
		{
			OnItemAdded?.Invoke(itemId, 1);
			OnBagItemListUpdated?.Invoke();
		}

		public void GiveUnderwear(string actorId)
		{
			string nextUnderwearId = UnderwearModel.GetNextUnderwearId(actorId);
			if (string.IsNullOrEmpty(nextUnderwearId))
			{
				PPLog.Error("[PPGameManager] GiveUnderwear Failed: unknown actorId " + actorId);
			}
			else if (TryAddItemToBag(nextUnderwearId))
			{
				UnderwearModel.RecordLaundryPickup(actorId, nextUnderwearId);
				NotifyItemAdded(nextUnderwearId);
			}
		}

		public void RemoveItem(string itemId)
		{
			RemoveItem(itemId, 1);
		}

		public void RemoveItem(string itemId, int count)
		{
			if (count <= 0)
			{
				return;
			}
			PPBagItemModel bagItemModel = GetBagItemModel(itemId);
			if (bagItemModel != null)
			{
				int num = Mathf.Min(count, bagItemModel.Number);
				bagItemModel.AddNumber(-num);
				if (bagItemModel.Number <= 0)
				{
					BagItemDic.Remove(itemId);
				}
				OnItemRemoved?.Invoke(itemId, num);
				OnBagItemListUpdated?.Invoke();
			}
		}

		public int GetItemNumberInBag(string itemId)
		{
			return GetBagItemModel(itemId)?.Number ?? 0;
		}

		public List<PPBagItemModel> GetBagItemList()
		{
			List<PPBagItemModel> list = BagItemDic.Values.ToList();
			list.Sort((PPBagItemModel a, PPBagItemModel b) => ItemList.IndexOf(a.Item) - ItemList.IndexOf(b.Item));
			return list;
		}

		public List<PPItemModel> GetShopItemList()
		{
			return ItemList.Where((PPItemModel item) => item.IsShopItem).ToList();
		}

		private List<PPButtonShopEntryModel> CreateButtonShopEntries(PPButtonShopMeta buttonShopMeta)
		{
			List<PPButtonShopEntryModel> list = new List<PPButtonShopEntryModel>();
			if (buttonShopMeta == null || buttonShopMeta.Entries == null)
			{
				return list;
			}
			foreach (PPButtonShopEntryMeta entry in buttonShopMeta.Entries)
			{
				if (entry != null)
				{
					PPItemModel value2;
					if (!ItemDic.TryGetValue(entry.ItemId, out var value))
					{
						PPLog.Error("[PPGameManager] 按鈕商店商品 " + entry.ItemId + " 不存在於物品設定，已略過");
					}
					else if (!ItemDic.TryGetValue(entry.CostItemId, out value2))
					{
						PPLog.Error("[PPGameManager] 按鈕商店商品 " + entry.ItemId + " 的售價按鈕 " + entry.CostItemId + " 不存在於物品設定，已略過");
					}
					else
					{
						list.Add(PPButtonShopEntryModel.Create(entry, value, value2));
					}
				}
			}
			return list;
		}

		public List<PPButtonShopEntryModel> GetButtonShopList()
		{
			return ButtonShopEntries.ToList();
		}

		public PPButtonShopEntryModel GetButtonShopEntry(string itemId)
		{
			return ButtonShopEntries.FirstOrDefault((PPButtonShopEntryModel entry) => entry.ItemId == itemId);
		}

		public bool CanBuyButtonShopItem(PPButtonShopEntryModel entry)
		{
			if (entry == null)
			{
				return false;
			}
			if (entry.IsSoldOut)
			{
				return false;
			}
			if (!IsButtonShopItemBuyConditionMet(entry))
			{
				return false;
			}
			if (!IsButtonShopItemWorkStateMet(entry))
			{
				return false;
			}
			return GetItemNumberInBag(entry.CostItemId) >= entry.CostNumber;
		}

		public bool IsButtonShopItemUnlocked(PPButtonShopEntryModel entry)
		{
			if (entry == null)
			{
				return false;
			}
			return m_StoryManager.AreAllConditionsMet(entry.ConditionIds);
		}

		public bool IsButtonShopItemBuyConditionMet(PPButtonShopEntryModel entry)
		{
			if (entry == null)
			{
				return false;
			}
			return m_StoryManager.AreAllConditionsMet(entry.BuyConditionIds);
		}

		public bool IsButtonShopItemWorkStateMet(PPButtonShopEntryModel entry)
		{
			if (entry == null)
			{
				return false;
			}
			return entry.NeedWorkState <= CurrentWorkState;
		}

		public bool BuyButtonShopItem(PPButtonShopEntryModel entry)
		{
			if (!CanBuyButtonShopItem(entry))
			{
				return false;
			}
			RemoveItem(entry.CostItemId, entry.CostNumber);
			AddItem(entry.ItemId);
			entry.Item.AddSoldNumber(1);
			OnItemListUpdated?.Invoke();
			return true;
		}

		public bool IsPlantCollected(string itemId)
		{
			return CollectedPlantIds.Contains(itemId);
		}

		public bool CollectPlant(string itemId)
		{
			if (IsPlantCollected(itemId))
			{
				return false;
			}
			if (!AddItem(itemId))
			{
				return false;
			}
			CollectedPlantIds.Add(itemId);
			return true;
		}
	}
}
