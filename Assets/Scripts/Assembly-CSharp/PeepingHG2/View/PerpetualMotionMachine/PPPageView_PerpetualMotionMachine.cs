using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PeepingHG2.View.PerpetualMotionMachine
{
	public class PPPageView_PerpetualMotionMachine : PPPageViewBase
	{
		[Header("物品槽")]
		[SerializeField]
		private PPPerpetualMotionMachineSlot[] m_Slots;

		[Header("按鈕")]
		[SerializeField]
		private LButton m_StartButton;

		[SerializeField]
		[Tooltip("關閉／返回按鈕，可留空（ESC 一樣能關）")]
		private LButton m_CloseButton;

		[Header("劇情")]
		[SerializeField]
		[Tooltip("物品沒收齊時按啟動要播的對話樹 ID（NodeCanvas 樹名）")]
		private string m_MissingItemsDialogueId;

		[SerializeField]
		[Tooltip("演出播完、頁面關閉後發的 condition。劇情表用它接後續劇情")]
		[PPConditionIdDropdown]
		private string m_CompleteConditionId = "perpetual_motion_machine_started";

		[Header("演出")]
		[SerializeField]
		[Tooltip("啟動演出 prefab（根物件掛 PPPerpetualMotionMachineSequence＋Animator），必須登記在 Addressables 的 MiniGameSequences 群組。留空 = 不演出，直接完成")]
		private AssetReferenceGameObject m_SequencePrefab;

		[SerializeField]
		[Tooltip("演出生成在哪個物件底下。留空 = 頁面根物件（排在最後，蓋在所有頁面 UI 上面）")]
		private RectTransform m_SequenceParent;

		[Header("音效")]
		[SerializeField]
		[Tooltip("按啟動且三樣齊了（判定成功）時播，開頭已含按鈕聲。走循環軌道 perpetual_motion_machine，不綁頁面／演出物件：關頁、演出銷毀都不會切掉，會一路循環到後續劇情 Timeline 的 StopLoopSfxClip 把它停掉。event 要放全域載入的 bank（SFX），不要放 CG 的 bank（CG 結束卸 bank 會切掉）。留空 = 不播")]
		private EventReference m_SfxRef_StartSuccess;

		[SerializeField]
		[Tooltip("按啟動但物品沒收齊（判定失敗）時播，接著播提示對話樹。留空 = 不播")]
		private EventReference m_SfxRef_StartFail;

		[SerializeField]
		[Tooltip("按啟動且三樣齊了（判定成功）時發的純音訊 condition，bgm_settings 的 ConditionTracks 用它換曲。跟啟動音效同一刻發；收掉交給後續劇情的「移除條件」節點（scenario_ 前綴在時段推進時也會自動清除）。必須帶 bgm_ 段，才不會觸發劇情檢查與角色擺位重算。留空 = 不換曲")]
		[PPConditionIdDropdown]
		private string m_StartBgmConditionId = "scenario_bgm_GeneratorActivation";

		public const string LoopTrackId = "perpetual_motion_machine";

		private bool m_IsPlayingSequence;

		private bool m_IsSaveSuspendedBySequence;

		private AsyncOperationHandle<GameObject> m_SequenceHandle;

		private PPPerpetualMotionMachineSequence m_SequenceInstance;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			if (m_StartButton != null)
			{
				m_StartButton.OnClick += HandleStartButtonClick;
			}
			if (m_CloseButton != null)
			{
				m_CloseButton.OnClick += OnCancel;
			}
		}

		public override void OpenPage()
		{
			base.OpenPage();
			UpdateView();
			if (HasAllItems())
			{
				PreloadSequence();
			}
		}

		public void UpdateView()
		{
			if (m_Slots == null)
			{
				return;
			}
			PPPerpetualMotionMachineSlot[] slots = m_Slots;
			foreach (PPPerpetualMotionMachineSlot pPPerpetualMotionMachineSlot in slots)
			{
				if (!(pPPerpetualMotionMachineSlot?.OwnedObject == null))
				{
					pPPerpetualMotionMachineSlot.OwnedObject.SetActive(HasItem(pPPerpetualMotionMachineSlot));
				}
			}
		}

		public void HandleStartButtonClick()
		{
			if (m_IsPlayingSequence)
			{
				return;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null || instance.IsDialogueRunning)
			{
				return;
			}
			UpdateView();
			if (!HasAllItems())
			{
				instance.AudioManager.PlayOneShot(m_SfxRef_StartFail);
				if (string.IsNullOrEmpty(m_MissingItemsDialogueId))
				{
					Debug.LogWarning("[PerpetualMotionMachine] 物品沒收齊，但沒有設定提示對話樹 ID");
				}
				else
				{
					instance.StartDialogue(m_MissingItemsDialogueId);
				}
				return;
			}
			m_IsPlayingSequence = true;
			LockInteractable = true;
			SetInteractable(interactable: false);
			instance.AudioManager.PlayLoop("perpetual_motion_machine", m_SfxRef_StartSuccess);
			m_IsSaveSuspendedBySequence = true;
			instance.SaveLoadManager.SetSaveSuspended(isSuspended: true);
			if (!string.IsNullOrEmpty(m_StartBgmConditionId))
			{
				if (!PPAudioTrackManagerBase.IsAudioOnlyCondition(m_StartBgmConditionId))
				{
					Debug.LogWarning("[PerpetualMotionMachine] 啟動 BGM condition '" + m_StartBgmConditionId + "' 沒有 bgm_ 段，會觸發劇情檢查");
				}
				instance.StoryManager.AddUnsavedConditionId(m_StartBgmConditionId);
			}
			PlaySequenceAsync().Forget();
		}

		private void PreloadSequence()
		{
			if (!m_SequenceHandle.IsValid() && m_SequencePrefab != null && m_SequencePrefab.RuntimeKeyIsValid())
			{
				m_SequenceHandle = Addressables.LoadAssetAsync<GameObject>(m_SequencePrefab);
			}
		}

		private async UniTaskVoid PlaySequenceAsync()
		{
			if (m_SequencePrefab == null || !m_SequencePrefab.RuntimeKeyIsValid())
			{
				OnStartSequenceFinished();
				return;
			}
			PreloadSequence();
			await m_SequenceHandle;
			if (this == null)
			{
				return;
			}
			if (m_SequenceHandle.Status != AsyncOperationStatus.Succeeded || m_SequenceHandle.Result == null)
			{
				PPLog.Error("[PerpetualMotionMachine] 啟動演出 prefab 載入失敗，請確認已登記 Addressables 且內容有重建；略過演出直接完成");
				OnStartSequenceFinished();
				return;
			}
			Transform parent = ((m_SequenceParent != null) ? m_SequenceParent : transform);
			GameObject gameObject = Object.Instantiate(m_SequenceHandle.Result, parent, worldPositionStays: false);
			gameObject.transform.SetAsLastSibling();
			KeepSequenceVisibleWhenPageHidden(gameObject);
			PPPerpetualMotionMachineSequence component = gameObject.GetComponent<PPPerpetualMotionMachineSequence>();
			if (component == null)
			{
				PPLog.Error("[PerpetualMotionMachine] 啟動演出 prefab 根物件上沒有 PPPerpetualMotionMachineSequence；略過演出直接完成");
				OnStartSequenceFinished();
			}
			else
			{
				m_SequenceInstance = component;
				component.Play(OnStartSequenceFinished, HidePageBehindSequence);
			}
		}

		private static void KeepSequenceVisibleWhenPageHidden(GameObject sequenceInstance)
		{
			CanvasGroup canvasGroup = sequenceInstance.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = sequenceInstance.AddComponent<CanvasGroup>();
			}
			canvasGroup.ignoreParentGroups = true;
		}

		private void HidePageBehindSequence()
		{
			if (!(this == null) && _canvasGroup != null)
			{
				_canvasGroup.alpha = 0f;
			}
		}

		private void OnStartSequenceFinished()
		{
			if (!m_IsPlayingSequence)
			{
				return;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null)
			{
				return;
			}
			m_IsPlayingSequence = false;
			PPPerpetualMotionMachineSlot[] slots = m_Slots;
			foreach (PPPerpetualMotionMachineSlot pPPerpetualMotionMachineSlot in slots)
			{
				if (pPPerpetualMotionMachineSlot != null && !string.IsNullOrEmpty(pPPerpetualMotionMachineSlot.ItemId))
				{
					instance.GameManager.RemoveItem(pPPerpetualMotionMachineSlot.ItemId);
				}
			}
			string completeConditionId = m_CompleteConditionId;
			base.OnCancel();
			if (string.IsNullOrEmpty(completeConditionId))
			{
				Debug.LogWarning("[PerpetualMotionMachine] 沒有設定完成 condition，關頁後不會觸發後續劇情");
			}
			else
			{
				instance.StoryManager.AddCompletedConditionId(completeConditionId);
			}
			ResumeSaving();
		}

		private void ResumeSaving()
		{
			if (m_IsSaveSuspendedBySequence)
			{
				m_IsSaveSuspendedBySequence = false;
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				if (instance != null && instance.SaveLoadManager != null)
				{
					instance.SaveLoadManager.SetSaveSuspended(isSuspended: false);
				}
			}
		}

		public override void OnCancel()
		{
			if (!m_IsPlayingSequence)
			{
				base.OnCancel();
			}
		}

		public void HandleBackButtonClick()
		{
			OnCancel();
		}

		protected override void OnDestroy()
		{
			ResumeSaving();
			ReleaseSequence();
			base.OnDestroy();
		}

		private void ReleaseSequence()
		{
			if (m_SequenceHandle.IsValid())
			{
				AsyncOperationHandle<GameObject> sequenceHandle = m_SequenceHandle;
				m_SequenceHandle = default;
				if (m_SequenceInstance != null && m_SequenceInstance.IsDetached)
				{
					m_SequenceInstance.TakeAssetHandle(sequenceHandle);
				}
				else
				{
					ReleaseNextFrame(sequenceHandle).Forget();
				}
			}
		}

		internal static async UniTaskVoid ReleaseNextFrame(AsyncOperationHandle<GameObject> handle)
		{
			await UniTask.NextFrame();
			if (handle.IsValid())
			{
				Addressables.Release(handle);
			}
		}

		private bool HasAllItems()
		{
			if (m_Slots == null || m_Slots.Length == 0)
			{
				return false;
			}
			PPPerpetualMotionMachineSlot[] slots = m_Slots;
			for (int i = 0; i < slots.Length; i++)
			{
				if (!HasItem(slots[i]))
				{
					return false;
				}
			}
			return true;
		}

		private static bool HasItem(PPPerpetualMotionMachineSlot slot)
		{
			if (slot == null || string.IsNullOrEmpty(slot.ItemId))
			{
				return false;
			}
			return (Singleton<PPMainApplication>.Instance?.GameManager)?.HasItemInBag(slot.ItemId) ?? false;
		}
	}
}
