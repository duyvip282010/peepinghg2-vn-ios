using System;
using System.Collections.Generic;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPCheatView : MonoBehaviour
	{
		[Header("數值")]
		[SerializeField]
		private TextMeshProUGUI m_GoldText;

		[SerializeField]
		private TextMeshProUGUI m_PerformanceText;

		[SerializeField]
		[Tooltip("升級進度那一行（目前/門檻，差 N）")]
		private TextMeshProUGUI m_PromotionText;

		[SerializeField]
		private LButton m_AddGoldButton;

		[SerializeField]
		private LButton m_AddGoldLargeButton;

		[SerializeField]
		private LButton m_AddPerformanceSmallButton;

		[SerializeField]
		private LButton m_AddPerformanceButton;

		[SerializeField]
		[Tooltip("按一次加多少金錢")]
		private int m_GoldStep = 100;

		[SerializeField]
		[Tooltip("大顆金錢鈕按一次加多少")]
		private int m_GoldLargeStep = 1000;

		[SerializeField]
		[Tooltip("小顆業績鈕按一次加多少")]
		private int m_PerformanceSmallStep = 10;

		[SerializeField]
		[Tooltip("按一次加多少業績")]
		private int m_PerformanceStep = 100;

		[Header("物品")]
		[SerializeField]
		private TMP_InputField m_ItemSearchInput;

		[SerializeField]
		private TMP_Dropdown m_ItemDropdown;

		[SerializeField]
		private LButton m_AddItemButton;

		[Header("關鍵字／條件")]
		[SerializeField]
		private TMP_InputField m_KeywordInput;

		[SerializeField]
		private LButton m_AddKeywordButton;

		[SerializeField]
		private TMP_InputField m_ConditionInput;

		[SerializeField]
		private LButton m_AddConditionButton;

		[Header("進度標籤")]
		[SerializeField]
		[Tooltip("標籤按鈕的父物件（GridLayoutGroup）")]
		private Transform m_SnapshotContainer;

		[SerializeField]
		[Tooltip("當模板的按鈕（保持停用），每個標籤複製一顆")]
		private LButton m_SnapshotButtonTemplate;

		[SerializeField]
		private TextMeshProUGUI m_SnapshotEmptyText;

		[Header("其他")]
		[SerializeField]
		private TextMeshProUGUI m_MessageText;

		[SerializeField]
		[Tooltip("訊息顯示幾秒後開始淡出（unscaled）")]
		private float m_MessageHoldSeconds = 2f;

		[SerializeField]
		[Tooltip("訊息淡出花幾秒")]
		private float m_MessageFadeSeconds = 0.5f;

		[SerializeField]
		private LButton m_CloseButton;

		[SerializeField]
		[Tooltip("（可選填）關掉面板、開啟 HCG 軌道工具（PPCheatHCGTrackTool）")]
		private LButton m_HCGTrackToolButton;

		[SerializeField]
		[Tooltip("（可選填）關掉面板、直接開雷射筆小遊戲頁（測試用，不走窗簾監控入口）")]
		private LButton m_LaserGameButton;

		[Header("倍速")]
		[SerializeField]
		[Tooltip("遊戲加速勾選框：沒勾就忽略滑桿（滑桿反灰），勾了平常遊玩就套滑桿倍率")]
		private Toggle m_GameSpeedToggle;

		[SerializeField]
		[Tooltip("遊戲加速倍率 1～12（整數）")]
		private Slider m_GameSpeedSlider;

		[SerializeField]
		[Tooltip("顯示「遊戲加速 x4」")]
		private TextMeshProUGUI m_GameSpeedText;

		[SerializeField]
		[Tooltip("劇情加速勾選框：勾了對話進行中改套劇情倍率，對話結束回到遊戲加速的值")]
		private Toggle m_StorySpeedToggle;

		[SerializeField]
		[Tooltip("劇情加速倍率 1～12（整數）")]
		private Slider m_StorySpeedSlider;

		[SerializeField]
		[Tooltip("顯示「劇情加速 x12」")]
		private TextMeshProUGUI m_StorySpeedText;

		[Header("Log")]
		[SerializeField]
		[Tooltip("PPLog 執行期門檻；選項由程式依這個 build 的編譯下限產生（正式包只有 Warning／Error）")]
		private TMP_Dropdown m_LogLevelDropdown;

		private PPProgressSnapshotCollection m_Snapshots;

		private readonly List<string> m_FilteredItemIds = new List<string>();

		private readonly List<LButton> m_SnapshotButtons = new List<LButton>();

		private bool m_IsInitialized;

		private bool m_IsLoadingSnapshot;

		private int m_ShownGold = int.MinValue;

		private int m_ShownPerformance = int.MinValue;

		private PPWorkState m_ShownWorkState = (PPWorkState)(-1);

		private float m_MessageShownAt = float.NegativeInfinity;

		private static PPMainApplication App => Singleton<PPMainApplication>.Instance;

		public bool IsShowing => gameObject.activeSelf;

		public event Action OnOpenHCGTrackTool;

		public void Init(PPProgressSnapshotCollection snapshots)
		{
			m_Snapshots = snapshots;
			if (!m_IsInitialized)
			{
				m_IsInitialized = true;
				m_AddGoldButton.OnClick += () =>
				{
					AddGold(m_GoldStep);
				};
				if (m_AddGoldLargeButton != null)
				{
					m_AddGoldLargeButton.OnClick += () =>
					{
						AddGold(m_GoldLargeStep);
					};
				}
				if (m_AddPerformanceSmallButton != null)
				{
					m_AddPerformanceSmallButton.OnClick += () =>
					{
						AddPerformance(m_PerformanceSmallStep);
					};
				}
				m_AddPerformanceButton.OnClick += () =>
				{
					AddPerformance(m_PerformanceStep);
				};
				m_AddItemButton.OnClick += HandleAddItem;
				if (m_AddKeywordButton != null)
				{
					m_AddKeywordButton.OnClick += HandleAddKeyword;
				}
				if (m_AddConditionButton != null)
				{
					m_AddConditionButton.OnClick += HandleAddCondition;
				}
				m_CloseButton.OnClick += Hide;
				if (m_HCGTrackToolButton != null)
				{
					m_HCGTrackToolButton.OnClick += () =>
					{
						Hide();
						OnOpenHCGTrackTool?.Invoke();
					};
				}
				if (m_LaserGameButton != null)
				{
					m_LaserGameButton.OnClick += HandleOpenLaserGame;
				}
				m_ItemSearchInput.onValueChanged.AddListener((string _) =>
				{
					RebuildItemOptions();
				});
				if (m_GameSpeedToggle != null)
				{
					m_GameSpeedToggle.onValueChanged.AddListener((bool _) =>
					{
						ApplySpeedCheat();
					});
				}
				if (m_GameSpeedSlider != null)
				{
					m_GameSpeedSlider.onValueChanged.AddListener((float _) =>
					{
						ApplySpeedCheat();
					});
				}
				if (m_StorySpeedToggle != null)
				{
					m_StorySpeedToggle.onValueChanged.AddListener((bool _) =>
					{
						ApplySpeedCheat();
					});
				}
				if (m_StorySpeedSlider != null)
				{
					m_StorySpeedSlider.onValueChanged.AddListener((float _) =>
					{
						ApplySpeedCheat();
					});
				}
				SetupLogLevelDropdown();
			}
			RebuildItemOptions();
			BuildSnapshotButtons();
			SetMessage(string.Empty);
			gameObject.SetActive(value: false);
		}

		public void Toggle()
		{
			if (IsShowing)
			{
				Hide();
			}
			else
			{
				Show();
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
			m_ShownGold = int.MinValue;
			RefreshValues();
			SyncSpeedCheatFromCore();
			SyncLogLevelDropdown();
			BuildSnapshotButtons();
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void SyncSpeedCheatFromCore()
		{
			PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
			if (!(instance == null))
			{
				SetupSpeedSlider(m_GameSpeedSlider);
				SetupSpeedSlider(m_StorySpeedSlider);
				if (m_GameSpeedToggle != null)
				{
					m_GameSpeedToggle.SetIsOnWithoutNotify(instance.IsGameSpeedCheatEnabled);
				}
				if (m_GameSpeedSlider != null)
				{
					m_GameSpeedSlider.SetValueWithoutNotify(instance.GameSpeedCheatScale);
				}
				if (m_StorySpeedToggle != null)
				{
					m_StorySpeedToggle.SetIsOnWithoutNotify(instance.IsStorySpeedCheatEnabled);
				}
				if (m_StorySpeedSlider != null)
				{
					m_StorySpeedSlider.SetValueWithoutNotify(instance.StorySpeedCheatScale);
				}
				RefreshSpeedCheatVisuals();
			}
		}

		private void ApplySpeedCheat()
		{
			PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
			if (!(instance == null))
			{
				bool flag = m_GameSpeedToggle != null && m_GameSpeedToggle.isOn;
				float scale = ((m_GameSpeedSlider != null) ? m_GameSpeedSlider.value : 1f);
				bool flag2 = m_StorySpeedToggle != null && m_StorySpeedToggle.isOn;
				float scale2 = ((m_StorySpeedSlider != null) ? m_StorySpeedSlider.value : 1f);
				instance.SetGameSpeedCheat(flag, scale);
				instance.SetStorySpeedCheat(flag2, scale2);
				RefreshSpeedCheatVisuals();
			}
		}

		private void RefreshSpeedCheatVisuals()
		{
			bool interactable = m_GameSpeedToggle != null && m_GameSpeedToggle.isOn;
			bool interactable2 = m_StorySpeedToggle != null && m_StorySpeedToggle.isOn;
			if (m_GameSpeedSlider != null)
			{
				m_GameSpeedSlider.interactable = interactable;
			}
			if (m_StorySpeedSlider != null)
			{
				m_StorySpeedSlider.interactable = interactable2;
			}
			if (m_GameSpeedText != null && m_GameSpeedSlider != null)
			{
				m_GameSpeedText.text = $"遊戲加速 x{m_GameSpeedSlider.value:0}";
			}
			if (m_StorySpeedText != null && m_StorySpeedSlider != null)
			{
				m_StorySpeedText.text = $"劇情加速 x{m_StorySpeedSlider.value:0}";
			}
		}

		private static void SetupSpeedSlider(Slider slider)
		{
			if (!(slider == null))
			{
				slider.wholeNumbers = true;
				slider.minValue = 1f;
				slider.maxValue = 12f;
			}
		}

		private void SetupLogLevelDropdown()
		{
			if (!(m_LogLevelDropdown == null))
			{
				List<string> list = new List<string>();
				for (PPLogLevel pPLogLevel = PPLogLevel.Warning; pPLogLevel <= PPLogLevel.Error; pPLogLevel++)
				{
					list.Add($"Log：{pPLogLevel}");
				}
				m_LogLevelDropdown.ClearOptions();
				m_LogLevelDropdown.AddOptions(list);
				m_LogLevelDropdown.onValueChanged.AddListener(HandleLogLevelChanged);
			}
		}

		private void SyncLogLevelDropdown()
		{
			if (!(m_LogLevelDropdown == null))
			{
				m_LogLevelDropdown.SetValueWithoutNotify((int)(PPLog.MinLevel - 3));
			}
		}

		private void HandleLogLevelChanged(int index)
		{
			PPLog.MinLevel = (PPLogLevel)(3 + index);
			SetMessage($"Log 門檻：{PPLog.MinLevel}（之後開遊戲也沿用）");
		}

		private void Update()
		{
			RefreshValues();
			UpdateMessageFade();
		}

		private void RefreshValues()
		{
			PPMainApplication app = App;
			if (app == null || app.GameManager == null)
			{
				return;
			}
			PPGameModel gameModel = app.GameManager.GameModel;
			if (gameModel.Gold != m_ShownGold)
			{
				m_ShownGold = gameModel.Gold;
				m_GoldText.text = $"金錢：{m_ShownGold}";
			}
			if (gameModel.WorkPerformance == m_ShownPerformance && gameModel.WorkState == m_ShownWorkState)
			{
				return;
			}
			m_ShownPerformance = gameModel.WorkPerformance;
			m_ShownWorkState = gameModel.WorkState;
			string text = m_ShownWorkState.ToLocalizedText();
			m_PerformanceText.text = $"業績：{m_ShownPerformance}";
			if (m_PromotionText != null)
			{
				if (m_ShownWorkState == PPWorkState.Boss)
				{
					m_PromotionText.text = text + "，職級已到頂";
					return;
				}
				int requiredPerformanceForNextState = gameModel.GetRequiredPerformanceForNextState(m_ShownWorkState);
				int num = Mathf.Max(0, requiredPerformanceForNextState - m_ShownPerformance);
				m_PromotionText.text = $"{text}\u3000{m_ShownPerformance}/{requiredPerformanceForNextState}，差 {num} 升級";
			}
		}

		private void HandleAddKeyword()
		{
			PPMainApplication app = App;
			if (app == null)
			{
				return;
			}
			string text = ((m_KeywordInput != null) ? m_KeywordInput.text.Trim() : string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				SetMessage("請先輸入關鍵字 id");
				return;
			}
			PPKeywordManager keywordManager = app.KeywordManager;
			if (keywordManager.HasCompletedKeyId(text))
			{
				SetMessage("關鍵字 " + text + " 已經獲得過");
				return;
			}
			keywordManager.AddKeyword(text);
			SetMessage(keywordManager.HasCompletedKeyId(text) ? ("已獲得關鍵字 " + text) : ("keywords_meta 找不到 " + text));
		}

		private void HandleAddCondition()
		{
			PPMainApplication app = App;
			if (!(app == null))
			{
				string text = ((m_ConditionInput != null) ? m_ConditionInput.text.Trim() : string.Empty);
				if (string.IsNullOrEmpty(text))
				{
					SetMessage("請先輸入條件 id");
					return;
				}
				if (app.StoryManager.HasCompletedConditionId(text))
				{
					SetMessage("條件 " + text + " 已經成立");
					return;
				}
				app.StoryManager.AddCompletedConditionId(text);
				SetMessage("已加入條件 " + text);
			}
		}

		private void HandleOpenLaserGame()
		{
			PPMainApplication app = App;
			if (app == null)
			{
				return;
			}
			if (app.IsDialogueRunning)
			{
				SetMessage("對話進行中不能開小遊戲");
				return;
			}
			PPPage instance = PPPage.Instance;
			if (instance == null)
			{
				SetMessage("找不到 PPPage，無法開啟");
				return;
			}
			Hide();
			instance.ShowLaserPointerGame();
		}

		private void AddGold(int amount)
		{
			PPMainApplication app = App;
			if (!(app == null))
			{
				app.GameManager.UpdateGold(amount);
				SetMessage($"金錢 +{amount}");
			}
		}

		private void AddPerformance(int amount)
		{
			PPMainApplication app = App;
			if (!(app == null))
			{
				app.GameManager.AddWorkPerformance(amount);
				SetMessage($"業績 +{amount}");
			}
		}

		private void RebuildItemOptions()
		{
			m_FilteredItemIds.Clear();
			List<string> list = new List<string>();
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			PPItemsMeta pPItemsMeta = ((instance != null) ? instance.ItemsMeta : null);
			string value = ((m_ItemSearchInput != null) ? m_ItemSearchInput.text.Trim().ToLowerInvariant() : string.Empty);
			if (pPItemsMeta != null && pPItemsMeta.Items != null)
			{
				foreach (PPItemMeta item in pPItemsMeta.Items)
				{
					if (item != null && !string.IsNullOrEmpty(item.ItemId))
					{
						string text = item.ItemName ?? string.Empty;
						if (string.IsNullOrEmpty(value) || item.ItemId.ToLowerInvariant().Contains(value) || text.ToLowerInvariant().Contains(value))
						{
							m_FilteredItemIds.Add(item.ItemId);
							list.Add(string.IsNullOrEmpty(text) ? item.ItemId : (item.ItemId + "  " + text));
						}
					}
				}
			}
			m_ItemDropdown.ClearOptions();
			if (list.Count == 0)
			{
				list.Add("（沒有符合的物品）");
			}
			m_ItemDropdown.AddOptions(list);
			m_ItemDropdown.value = 0;
			m_ItemDropdown.RefreshShownValue();
			m_AddItemButton.interactable = m_FilteredItemIds.Count > 0;
		}

		private void HandleAddItem()
		{
			PPMainApplication app = App;
			if (!(app == null))
			{
				int value = m_ItemDropdown.value;
				if (value >= 0 && value < m_FilteredItemIds.Count)
				{
					string text = m_FilteredItemIds[value];
					bool flag = app.GameManager.AddItem(text);
					SetMessage(flag ? ("已給予 " + text) : ("給予失敗：items_meta 找不到 " + text));
				}
			}
		}

		private void BuildSnapshotButtons()
		{
			foreach (LButton snapshotButton in m_SnapshotButtons)
			{
				if (snapshotButton != null)
				{
					UnityEngine.Object.Destroy(snapshotButton.gameObject);
				}
			}
			m_SnapshotButtons.Clear();
			List<PPProgressSnapshotCollection.Entry> list = ((m_Snapshots != null) ? m_Snapshots.Entries : null);
			int num = list?.Count ?? 0;
			if (m_SnapshotEmptyText != null)
			{
				m_SnapshotEmptyText.gameObject.SetActive(num == 0);
			}
			if (m_SnapshotButtonTemplate == null)
			{
				return;
			}
			m_SnapshotButtonTemplate.gameObject.SetActive(value: false);
			for (int i = 0; i < num; i++)
			{
				PPProgressSnapshotCollection.Entry entry = list[i];
				LButton lButton = UnityEngine.Object.Instantiate(m_SnapshotButtonTemplate, m_SnapshotContainer);
				lButton.name = $"snapshot-btn-{i}";
				TextMeshProUGUI componentInChildren = lButton.GetComponentInChildren<TextMeshProUGUI>(includeInactive: true);
				if (componentInChildren != null)
				{
					componentInChildren.text = (string.IsNullOrEmpty(entry.Label) ? $"標籤 {i + 1}" : entry.Label);
				}
				PPProgressSnapshotCollection.Entry captured = entry;
				lButton.OnClick += () =>
				{
					LoadSnapshot(captured);
				};
				lButton.gameObject.SetActive(value: true);
				m_SnapshotButtons.Add(lButton);
			}
			RefreshSnapshotButtons();
		}

		private void RefreshSnapshotButtons()
		{
			List<PPProgressSnapshotCollection.Entry> list = ((m_Snapshots != null) ? m_Snapshots.Entries : null);
			bool flag = !m_IsLoadingSnapshot && App != null && !App.IsDialogueRunning;
			for (int i = 0; i < m_SnapshotButtons.Count; i++)
			{
				bool flag2 = list != null && i < list.Count && list[i].HasSnapshot;
				m_SnapshotButtons[i].interactable = flag & flag2;
			}
		}

		private void LoadSnapshot(PPProgressSnapshotCollection.Entry entry)
		{
			if (m_IsLoadingSnapshot)
			{
				return;
			}
			PPMainApplication app = App;
			if (app == null)
			{
				return;
			}
			if (app.IsDialogueRunning)
			{
				SetMessage("對話進行中不能載入進度");
				return;
			}
			if (!app.CanReloadGameplayScene)
			{
				SetMessage("場景正在載入中，稍後再試");
				return;
			}
			if (!entry.HasSnapshot)
			{
				SetMessage("「" + entry.Label + "」還沒擷取進度");
				return;
			}
			SavedRecordData_Game savedRecordData_Game = PPProgressSnapshotSerializer.FromJson(entry.Json.text);
			if (savedRecordData_Game == null)
			{
				SetMessage("「" + entry.Label + "」的 JSON 解析失敗，看 Console");
				return;
			}
			m_IsLoadingSnapshot = true;
			SetMessage("載入「" + entry.Label + "」…");
			RefreshSnapshotButtons();
			app.SaveLoadManager.ApplySnapshot(savedRecordData_Game);
			app.ReloadGameplayScene();
		}

		private void SetMessage(string message)
		{
			if (!(m_MessageText == null))
			{
				m_MessageText.text = message;
				m_MessageText.alpha = 1f;
				m_MessageShownAt = (string.IsNullOrEmpty(message) ? float.NegativeInfinity : Time.unscaledTime);
			}
		}

		private void UpdateMessageFade()
		{
			if (m_MessageText == null || float.IsNegativeInfinity(m_MessageShownAt))
			{
				return;
			}
			float num = Time.unscaledTime - m_MessageShownAt - m_MessageHoldSeconds;
			if (!(num <= 0f))
			{
				float num2 = ((m_MessageFadeSeconds > 0f) ? Mathf.Clamp01(num / m_MessageFadeSeconds) : 1f);
				m_MessageText.alpha = 1f - num2;
				if (num2 >= 1f)
				{
					m_MessageText.text = string.Empty;
					m_MessageText.alpha = 1f;
					m_MessageShownAt = float.NegativeInfinity;
				}
			}
		}
	}
}
