using System;
using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LuXuan.DialogueSystem;
using LuXuan.DialogueSystem.SinglePortrait;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPCharacterCGView : Singleton<PPCharacterCGView>
	{
		private struct FreeHTrackSnapshot
		{
			public string Animation;

			public bool Loop;

			public float Speed;
		}

		[SerializeField]
		private RectTransform m_ViewContainer;

		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		private Dictionary<string, PPCharacterCGSettingModel> m_SettingsDic;

		private PPCharacterCGSettingModel m_CurrentSettings;

		private PPSpinePlayer m_CurrentPlayer;

		private AsyncOperationHandle<GameObject> m_CurrentPrefabHandle;

		private const float INIT_WAIT_TIMEOUT = 10f;

		private readonly List<AsyncOperationHandle<GameObject>> m_PreloadHandles = new List<AsyncOperationHandle<GameObject>>();

		private bool m_IsInitialized;

		private bool m_IsPreloading;

		private PPSimpleEvent m_OnComplete;

		private bool m_CanInteract;

		private bool m_IsInteractiveMode;

		private DG.Tweening.Sequence m_WaitCanInteractSequence;

		private Tween m_ClimaxDelayTween;

		private Tween m_FreeHTransitionTween;

		private PPFreeHPositionSetting m_PendingPosition;

		private PPFreeHAccessorySetting m_PendingAccessory;

		private int m_PendingAccessoryState;

		private CanvasGroup m_FinishButtonCanvasGroup;

		private bool m_ForceShowClimaxButton;

		[Header("Free H UI")]
		[SerializeField]
		private GameObject m_FreeHPanel;

		[SerializeField]
		private Slider m_SpeedSlider;

		[SerializeField]
		private Slider m_SecondarySlider;

		[SerializeField]
		private GameObject m_SecondarySliderParent;

		[SerializeField]
		private GameObject m_OutfitButtonParent;

		[SerializeField]
		private RectTransform m_PositionButtonContainer;

		[SerializeField]
		private RectTransform m_AccessoryButtonContainer;

		[SerializeField]
		private LButton m_FinishButton;

		[Header("Post-Climax UI")]
		[SerializeField]
		private GameObject m_PostClimaxPanel;

		[SerializeField]
		private LButton m_ReplayButton;

		[SerializeField]
		private LButton m_ExitButton;

		[Header("Global UI Control")]
		[SerializeField]
		private CanvasGroup m_HUDRootCanvasGroup;

		[SerializeField]
		private LButton m_ToggleHUDButton;

		[SerializeField]
		private LButton m_FullScreenCompleteButton;

		[Header("Prefabs")]
		[Tooltip("體位 3 個以上時用的分頁鈕（剛好 2 個時改用 m_AccessoryButtonPrefab 的單顆循環鈕）")]
		[SerializeField]
		private PPFreeHPositionButton m_PositionButtonPrefab;

		[Tooltip("分頁鈕的第一顆（可不填，沒填就用 m_PositionButtonPrefab）")]
		[SerializeField]
		private PPFreeHPositionButton m_PositionButtonPrefab_First;

		[SerializeField]
		private PPFreeHButton m_AccessoryButtonPrefab;

		[Header("CG Dialogue UI")]
		[Tooltip("HCG 展示期間使用的精簡版對話 UI，會在 Init 時註冊到對話系統。")]
		[SerializeField]
		private DialogueCanvasUI_SinglePortrait m_DialogueCanvasUI;

		[Header("Gallery Replay")]
		[Tooltip("（可選填）Gallery 回放專用的離開鈕，只在 Gallery 場景顯示；按下後中斷回放並回到畫廊選單。")]
		[SerializeField]
		private LButton m_ReplayExitButton;

		[Tooltip("（可選填）精簡對話框上的 LOG 鈕，場景裡沒有 LOG 視窗（PPDialogueHistory）時隱藏。點擊行為由 Inspector 接到 DialoguePlaybackToggleView.HandleLogClick。")]
		[SerializeField]
		private LButton m_HistoryButton;

		[Header("Onomatopoeia")]
		[Tooltip("（可選填）HCG 狀聲詞（cg-view 的 onomatopoeia-root）。ShowCG 依 CG 設定開始跳字、Hide 收掉。")]
		[SerializeField]
		private PPOnomatopoeiaView m_Onomatopoeia;

		private int m_CurrentSkinIndex;

		private readonly PPCGOutfitState m_Outfit = new PPCGOutfitState();

		private PPFreeHButton m_VariantButton;

		private PPFreeHPositionSetting m_CurrentActivePosition;

		private int m_StartPositionIndex;

		private bool m_IsRepeatable;

		private bool m_IsHUDVisible = true;

		private readonly Dictionary<int, FreeHTrackSnapshot> m_FreeHEntrySnapshot = new Dictionary<int, FreeHTrackSnapshot>();

		private string m_FreeHEntrySnapshotCGId;

		private float m_TargetDragProgress;

		private float m_SmoothDragProgress;

		private bool m_IsSmoothingDrag;

		private bool m_IsDragSuccess;

		private Tween m_RegressionTween;

		private PPDragInteractionArea m_ActiveDragArea;

		private bool m_IsDragPoseActive;

		private PPSimpleEvent m_OnDragRebound;

		private Dictionary<int, int> m_TrackSpeedRangeIndices = new Dictionary<int, int>();

		private bool IsFreeHTransitionPlaying
		{
			get
			{
				if (m_PendingPosition == null)
				{
					return m_PendingAccessory != null;
				}
				return true;
			}
		}

		public DialogueUiType DialogueUIType
		{
			get
			{
				if (!(m_DialogueCanvasUI != null))
				{
					return null;
				}
				return m_DialogueCanvasUI.UIType;
			}
		}

		public bool IsShowing { get; private set; }

		public PPSpinePlayer CurrentPlayer => m_CurrentPlayer;

		public string CurrentCGId => m_CurrentSettings?.CGId;

		public PPCGOutfitState Outfit => m_Outfit;

		private void Update()
		{
			if (m_IsSmoothingDrag && !m_IsDragSuccess)
			{
				m_SmoothDragProgress = Mathf.Lerp(m_SmoothDragProgress, m_TargetDragProgress, Time.deltaTime * 15f);
				if (Mathf.Abs(m_SmoothDragProgress - m_TargetDragProgress) < 0.001f)
				{
					m_SmoothDragProgress = m_TargetDragProgress;
				}
				ApplyScrubbing(m_SmoothDragProgress);
			}
		}

		private void SetFullScreenButtonActive(bool active)
		{
			if (m_FullScreenCompleteButton != null)
			{
				m_FullScreenCompleteButton.gameObject.SetActive(active);
			}
		}

		private void ResetFreeHUI()
		{
			if (m_FreeHPanel != null)
			{
				m_FreeHPanel.SetActive(value: false);
			}
			if (m_PostClimaxPanel != null)
			{
				m_PostClimaxPanel.SetActive(value: false);
			}
			if (m_ToggleHUDButton != null)
			{
				m_ToggleHUDButton.gameObject.SetActive(value: false);
			}
			m_IsInteractiveMode = false;
			m_IsSmoothingDrag = false;
			m_IsDragSuccess = false;
			m_TargetDragProgress = 0f;
			m_SmoothDragProgress = 0f;
			if (m_RegressionTween != null && m_RegressionTween.IsActive())
			{
				m_RegressionTween.Kill();
			}
			m_ClimaxDelayTween?.Kill();
			m_ClimaxDelayTween = null;
			CancelFreeHTransition();
			m_IsDragPoseActive = false;
			m_OnDragRebound = null;
			SetSfxSliderValue(m_CurrentPlayer, null);
			if (Singleton<PPSecondaryCGView>.Instance != null)
			{
				SetSfxSliderValue(Singleton<PPSecondaryCGView>.Instance.CurrentPlayer, null);
			}
			if (m_Onomatopoeia != null)
			{
				m_Onomatopoeia.SetIntensity(null);
			}
			if (m_ActiveDragArea != null)
			{
				UnbindDragArea();
				m_ActiveDragArea.gameObject.SetActive(value: false);
				m_ActiveDragArea = null;
			}
		}

		public void Init(PPCharacterCGSettingsMeta meta, bool loadOnDemand)
		{
			m_SettingsDic = new Dictionary<string, PPCharacterCGSettingModel>();
			foreach (PPCharacterCGSetting characterCGSetting in meta.CharacterCGSettings)
			{
				foreach (PPCGSetting cGSetting in characterCGSetting.CGSettings)
				{
					m_SettingsDic[cGSetting.CGId] = PPCharacterCGSettingModel.Create(characterCGSetting.Actor, cGSetting);
				}
			}
			ReleasePreloadHandles();
			if (!loadOnDemand)
			{
				PreloadAllAsync().Forget();
			}
			m_IsInitialized = true;
			if (m_DialogueCanvasUI != null && Singleton<PPCoreApplication>.Instance != null && Singleton<PPCoreApplication>.Instance.DialogueService != null)
			{
				Singleton<PPCoreApplication>.Instance.DialogueService.RegisterDialogueSubUI(m_DialogueCanvasUI);
			}
			SetupReplayExitButton();
			SetupHistoryButton();
		}

		private void SetupReplayExitButton()
		{
			if (!(m_ReplayExitButton == null))
			{
				bool flag = Singleton<PPGalleryApplication>.Instance != null;
				m_ReplayExitButton.ClearOnClick();
				m_ReplayExitButton.gameObject.SetActive(flag);
				if (flag)
				{
					m_ReplayExitButton.OnClick += HandleReplayExitClicked;
				}
			}
		}

		private void SetupHistoryButton()
		{
			if (!(m_HistoryButton == null))
			{
				m_HistoryButton.gameObject.SetActive(PPDialogueHistory.Instance != null);
			}
		}

		private void HandleReplayExitClicked()
		{
			if (!(Singleton<PPGalleryApplication>.Instance == null))
			{
				Singleton<PPGalleryApplication>.Instance.StopReplayDialogue();
			}
		}

		protected override void OnDestroy()
		{
			if (m_DialogueCanvasUI != null && Singleton<PPCoreApplication>.Instance != null && Singleton<PPCoreApplication>.Instance.DialogueService != null)
			{
				Singleton<PPCoreApplication>.Instance.DialogueService.UnregisterDialogueSubUI(m_DialogueCanvasUI);
			}
			PPSpinePrefabLoader.Release(ref m_CurrentPrefabHandle);
			ReleasePreloadHandles();
			base.OnDestroy();
		}

		public static async UniTask WaitForPreloadAsync()
		{
			PPCharacterCGView view = Singleton<PPCharacterCGView>.Instance;
			if (view == null)
			{
				return;
			}
			float deadline = Time.realtimeSinceStartup + 10f;
			while (view != null && !view.m_IsInitialized)
			{
				if (Time.realtimeSinceStartup > deadline)
				{
					PPLog.Warning("[PPCharacterCGView] 等不到 Init，略過 CG 預載的等待。");
					return;
				}
				await UniTask.Yield();
			}
			while (view != null && view.m_IsPreloading)
			{
				await UniTask.Yield();
			}
		}

		private async UniTaskVoid PreloadAllAsync()
		{
			m_IsPreloading = true;
			foreach (PPCharacterCGSettingModel value in m_SettingsDic.Values)
			{
				if (PPSpinePrefabLoader.HasValidReference(value.PrefabReference))
				{
					m_PreloadHandles.Add(PPSpinePrefabLoader.LoadAsync(value.PrefabReference));
				}
			}
			for (int i = 0; i < m_PreloadHandles.Count; i++)
			{
				while (this != null && i < m_PreloadHandles.Count && m_PreloadHandles[i].IsValid() && !m_PreloadHandles[i].IsDone)
				{
					await UniTask.Yield();
				}
				if (this == null)
				{
					return;
				}
			}
			m_IsPreloading = false;
		}

		private void ReleasePreloadHandles()
		{
			for (int i = 0; i < m_PreloadHandles.Count; i++)
			{
				AsyncOperationHandle<GameObject> handle = m_PreloadHandles[i];
				PPSpinePrefabLoader.Release(ref handle);
			}
			m_PreloadHandles.Clear();
			m_IsPreloading = false;
		}

		public void ShowCG(string cgId, string animation, bool isLooping, float duration = 0f, PPSimpleEvent onComplete = null)
		{
			ShowCG(new PPShowCharacterCGSetting
			{
				CGId = cgId,
				Animation = animation
			}, isLooping, duration, onComplete);
		}

		public void ShowCG(PPShowCharacterCGSetting cgSetting, bool isLooping, float duration = 0f, PPSimpleEvent onComplete = null)
		{
			m_OnComplete = onComplete;
			m_CanvasGroup.SetInteract(active: true, 1f);
			IsShowing = true;
			m_CanInteract = false;
			ResetFreeHUI();
			UpdateCurrentCG(cgSetting, isLooping);
			if (m_Onomatopoeia != null)
			{
				m_Onomatopoeia.Play(m_CurrentSettings?.Onomatopoeia, MatchesTrackConditions);
			}
			if (duration == -1f)
			{
				duration = m_CurrentSettings != null ? m_CurrentSettings.GetAnimationDuration(cgSetting.Animation) : 0f;
			}
			WaitCanInteract(duration, () =>
			{
				HandleCompleteClick();
			});
		}

		private void UpdateCurrentCG(PPShowCharacterCGSetting cgSetting, bool isLooping)
		{
			bool isNewPlayer = false;
			if (m_CurrentPlayer == null || m_CurrentSettings.CGId != cgSetting.CGId)
			{
				if (m_CurrentPlayer != null)
				{
					ResetView();
				}
				if (!m_SettingsDic.TryGetValue(cgSetting.CGId, out m_CurrentSettings))
				{
					return;
				}
				if (!PPSpinePrefabLoader.TryLoad(m_CurrentSettings.PrefabReference, m_CurrentSettings.CGId, out m_CurrentPrefabHandle))
				{
					m_CurrentSettings = null;
					return;
				}
				m_CurrentPlayer = UnityEngine.Object.Instantiate(m_CurrentPrefabHandle.Result, m_ViewContainer).GetComponent<PPSpinePlayer>();
				if (m_CurrentPlayer.transform is RectTransform rectTransform)
				{
					rectTransform.anchoredPosition += m_CurrentSettings.SpawnOffset;
				}
				m_CurrentPlayer.ClearStartingAnimation(cgSetting.Animation);
				isNewPlayer = true;
			}
			m_Outfit.ApplyRequest(m_CurrentSettings, m_CurrentPlayer, cgSetting.Outfit, cgSetting.OutfitVariant, isNewPlayer);
			SyncSecondaryOutfit();
			m_CurrentPlayer.PlayMainAnimation(cgSetting.Animation, isLooping, -1f, keepLoopIfSame: true);
			PPSpineTrackApplier.Apply(m_CurrentPlayer, cgSetting.AdditionalAnimations, -1f, cgSetting.HoldClearedTracksUntilMixEnd);
			UpdateAnimationSpeed(1f);
		}

		private void WaitCanInteract(float duration, PPSimpleEvent onInteractable = null)
		{
			m_WaitCanInteractSequence?.Kill();
			m_WaitCanInteractSequence = DOTween.Sequence();
			m_WaitCanInteractSequence.AppendInterval(duration);
			m_WaitCanInteractSequence.AppendCallback(() =>
			{
				m_CanInteract = true;
				onInteractable?.Invoke();
			});
			m_WaitCanInteractSequence.Play();
		}

		private void ResetView()
		{
			if (m_CurrentPlayer != null)
			{
				UnityEngine.Object.Destroy(m_CurrentPlayer.gameObject);
			}
			if (m_CurrentSettings != null)
			{
				m_CurrentSettings = null;
			}
			m_Outfit.Clear();
			PPSpinePrefabLoader.Release(ref m_CurrentPrefabHandle);
		}

		public void HandleCompleteClick()
		{
			if (!m_IsInteractiveMode && m_CanInteract)
			{
				m_CanInteract = false;
				m_OnComplete?.Invoke();
			}
		}

		public void Hide(PPSimpleEvent onHideComplete = null)
		{
			m_CanvasGroup.SetInteract(active: false, 0f);
			IsShowing = false;
			ResetFreeHUI();
			SetFullScreenButtonActive(active: true);
			if (m_Onomatopoeia != null)
			{
				m_Onomatopoeia.Stop();
			}
			UpdateAnimationSpeed(0f);
			if (m_CurrentPlayer != null && m_CurrentPlayer.TryGetComponent<PPSpineSfxBinder>(out var component))
			{
				component.FadeOutAllSfx();
			}
			onHideComplete?.Invoke();
		}

		public void Clear()
		{
			m_WaitCanInteractSequence?.Kill();
			m_WaitCanInteractSequence = null;
			m_OnComplete = null;
			m_CanInteract = false;
			Hide();
			m_IsHUDVisible = true;
			UpdateHUDVisibility();
			ResetView();
			m_CurrentActivePosition = null;
			m_IsRepeatable = false;
			m_FreeHEntrySnapshot.Clear();
			m_FreeHEntrySnapshotCGId = null;
		}

		public void UpdateAnimationSpeed(float speed)
		{
			if (m_CurrentPlayer != null)
			{
				m_CurrentPlayer.UpdateAnimationSpeed(speed);
			}
		}

		public void StartFreeH(PPSimpleEvent onFinish = null, bool isRepeatable = false, int startPosition = 0)
		{
			if (m_CurrentSettings == null || m_CurrentSettings.FreeHSetting == null || !m_CurrentSettings.FreeHSetting.EnableFreeH)
			{
				onFinish?.Invoke();
				return;
			}
			List<PPFreeHPositionSetting> positions = m_CurrentSettings.FreeHSetting.Positions;
			if (startPosition < 0 || (startPosition > 0 && startPosition >= positions.Count))
			{
				PPLog.Warning($"[FreeH] {m_CurrentSettings.CGId} 只有 {positions.Count} 個體位，起始體位 {startPosition + 1} 不存在，從第一個體位開始");
				startPosition = 0;
			}
			m_StartPositionIndex = startPosition;
			CaptureFreeHEntrySnapshot();
			m_IsRepeatable = isRepeatable;
			m_OnComplete = onFinish;
			m_IsInteractiveMode = true;
			m_WaitCanInteractSequence?.Kill();
			Singleton<PPCoreApplication>.Instance?.SetDialoguePlaybackMode(DialoguePlaybackMode.Manual);
			SetFullScreenButtonActive(active: false);
			PPFreeHSetting freeHSetting = m_CurrentSettings.FreeHSetting;
			CancelFreeHTransition();
			if (freeHSetting.Positions.Count > 0)
			{
				m_CurrentActivePosition = freeHSetting.Positions[m_StartPositionIndex];
			}
			m_ForceShowClimaxButton = freeHSetting.Positions.Count > 0 && freeHSetting.Positions.TrueForAll((PPFreeHPositionSetting p) => p.HideClimaxButton);
			if (m_ForceShowClimaxButton)
			{
				PPLog.Warning("[FreeH] " + m_CurrentSettings.CGId + " 所有體位都勾了「隱藏射精鈕」，FreeH 會沒有出口，這裡強制顯示射精鈕");
			}
			UpdateClimaxButtonVisibility(m_CurrentActivePosition);
			m_TrackSpeedRangeIndices.Clear();
			if (m_FreeHPanel != null)
			{
				m_FreeHPanel.SetActive(value: true);
			}
			if (m_PostClimaxPanel != null)
			{
				m_PostClimaxPanel.SetActive(value: false);
			}
			if (m_SpeedSlider != null)
			{
				m_SpeedSlider.minValue = 0f;
				m_SpeedSlider.maxValue = freeHSetting.SliderMax;
				m_SpeedSlider.value = freeHSetting.SliderMax * Mathf.Clamp01(freeHSetting.SliderStartPercent / 100f);
				m_SpeedSlider.onValueChanged.RemoveListener(HandleSliderChanged);
				m_SpeedSlider.onValueChanged.AddListener(HandleSliderChanged);
				HandleSliderChanged(m_SpeedSlider.value);
			}
			PPSecondarySliderSetting secondarySlider = freeHSetting.SecondarySlider;
			if (m_SecondarySlider != null)
			{
				bool flag = secondarySlider?.Enabled ?? false;
				m_SecondarySliderParent.SetActive(flag);
				if (flag)
				{
					m_SecondarySlider.minValue = 0f;
					m_SecondarySlider.maxValue = secondarySlider.SliderMax;
					m_SecondarySlider.value = 0f;
					m_SecondarySlider.onValueChanged.RemoveListener(HandleSecondarySliderChanged);
					m_SecondarySlider.onValueChanged.AddListener(HandleSecondarySliderChanged);
					HandleSecondarySliderChanged(m_SecondarySlider.value);
				}
			}
			PPCGOutfitSetting outfitSetting = m_CurrentSettings.OutfitSetting;
			bool flag2 = outfitSetting?.HasOutfits ?? false;
			m_OutfitButtonParent.gameObject.SetActive(flag2 ? (outfitSetting.Outfits.Count > 1) : (freeHSetting.AvailableSkins.Count > 1));
			int count = freeHSetting.Positions.Count;
			m_PositionButtonContainer.gameObject.SetActive(count > 1);
			ClearContainer(m_PositionButtonContainer);
			if (count == 2)
			{
				PPFreeHButton positionButton = UnityEngine.Object.Instantiate(m_AccessoryButtonPrefab, m_PositionButtonContainer);
				positionButton.InitCycleMode(m_CurrentActivePosition?.Icon);
				positionButton.Toggle.onValueChanged.RemoveAllListeners();
				positionButton.Toggle.onValueChanged.AddListener((bool _) =>
				{
					if (!IsFreeHTransitionPlaying)
					{
						List<PPFreeHPositionSetting> positions2 = m_CurrentSettings.FreeHSetting.Positions;
						PPFreeHPositionSetting pPFreeHPositionSetting = positions2[(positions2.IndexOf(m_CurrentActivePosition) + 1) % positions2.Count];
						positionButton.SetIcon(pPFreeHPositionSetting.Icon);
						RequestPosition(pPFreeHPositionSetting);
					}
				});
			}
			else if (count >= 3)
			{
				ToggleGroup toggleGroup = m_PositionButtonContainer.GetComponent<ToggleGroup>();
				if (toggleGroup == null)
				{
					toggleGroup = m_PositionButtonContainer.gameObject.AddComponent<ToggleGroup>();
				}
				bool flag3 = true;
				foreach (PPFreeHPositionSetting position in freeHSetting.Positions)
				{
					PPFreeHPositionButton pPFreeHPositionButton = UnityEngine.Object.Instantiate((flag3 && m_PositionButtonPrefab_First != null) ? m_PositionButtonPrefab_First : m_PositionButtonPrefab, m_PositionButtonContainer);
					flag3 = false;
					pPFreeHPositionButton.Toggle.isOn = false;
					pPFreeHPositionButton.Init(position.Icon, toggleGroup);
					pPFreeHPositionButton.Toggle.isOn = position == m_CurrentActivePosition;
					PPFreeHPositionSetting currentPos = position;
					pPFreeHPositionButton.Toggle.onValueChanged.AddListener((bool isOn) =>
					{
						if (isOn)
						{
							RequestPosition(currentPos);
						}
					});
				}
			}
			ClearContainer(m_AccessoryButtonContainer);
			m_VariantButton = null;
			if (flag2 && outfitSetting.Variants.Count > 1)
			{
				m_VariantButton = UnityEngine.Object.Instantiate(m_AccessoryButtonPrefab, m_AccessoryButtonContainer);
				m_VariantButton.InitCycleMode(GetVariantIcon(outfitSetting, m_Outfit.Variant));
				m_VariantButton.Toggle.onValueChanged.RemoveAllListeners();
				m_VariantButton.Toggle.onValueChanged.AddListener((bool _) =>
				{
					if (m_Outfit.CycleVariant(m_CurrentSettings.OutfitSetting, m_CurrentPlayer))
					{
						OnFreeHOutfitChanged();
					}
				});
				UpdateVariantButton();
			}
			foreach (PPFreeHAccessorySetting accessory in freeHSetting.Accessories)
			{
				if (accessory?.States == null || accessory.States.Count == 0)
				{
					continue;
				}
				PPFreeHButton pPFreeHButton = UnityEngine.Object.Instantiate(m_AccessoryButtonPrefab, m_AccessoryButtonContainer);
				int stateIndex = Mathf.Clamp(accessory.DefaultState, 0, accessory.States.Count - 1);
				pPFreeHButton.InitCycleMode(GetAccessoryIcon(accessory, stateIndex));
				ApplyAccessoryState(accessory, stateIndex);
				PPFreeHAccessorySetting currentAcc = accessory;
				PPFreeHButton currentBtn = pPFreeHButton;
				pPFreeHButton.Toggle.onValueChanged.RemoveAllListeners();
				pPFreeHButton.Toggle.onValueChanged.AddListener((bool _) =>
				{
					if (!IsFreeHTransitionPlaying)
					{
						stateIndex = (stateIndex + 1) % currentAcc.States.Count;
						currentBtn.SetIcon(GetAccessoryIcon(currentAcc, stateIndex));
						RequestAccessoryState(currentAcc, stateIndex);
					}
				});
			}
			m_FinishButton.ClearOnClick();
			m_FinishButton.OnClick += StartClimaxSequence;
			if (m_ReplayButton != null)
			{
				m_ReplayButton.ClearOnClick();
				m_ReplayButton.OnClick += HandleReplay;
			}
			if (m_ExitButton != null)
			{
				m_ExitButton.ClearOnClick();
				m_ExitButton.OnClick += HandleExit;
			}
			m_IsHUDVisible = true;
			UpdateHUDVisibility();
			if (m_ToggleHUDButton != null)
			{
				m_ToggleHUDButton.gameObject.SetActive(value: true);
				m_ToggleHUDButton.ClearOnClick();
				m_ToggleHUDButton.OnClick += ToggleHUDVisibility;
			}
		}

		private void StartClimaxSequence()
		{
			if (m_CurrentActivePosition == null || ShouldHideClimaxButton(m_CurrentActivePosition))
			{
				return;
			}
			m_FreeHPanel.SetActive(value: false);
			SetFullScreenButtonActive(active: true);
			if (!m_IsRepeatable)
			{
				m_IsInteractiveMode = false;
				CloseFreeHUI();
				m_OnComplete?.Invoke();
				return;
			}
			PlayClimaxInternal(() =>
			{
				m_IsInteractiveMode = false;
				if (m_PostClimaxPanel != null)
				{
					m_PostClimaxPanel.SetActive(value: true);
				}
			});
		}

		public void PlayClimax(PPSimpleEvent onFinished = null)
		{
			m_WaitCanInteractSequence?.Kill();
			m_OnComplete = null;
			m_CanInteract = false;
			PlayClimaxInternal(onFinished);
		}

		private void PlayClimaxInternal(PPSimpleEvent onFinished)
		{
			PPClimaxSetting setting = m_CurrentSettings?.ClimaxSetting;
			if (setting == null || m_CurrentPlayer == null)
			{
				PPLog.Warning("[Climax] 目前沒有可播射精的 CG（" + (m_CurrentSettings?.CGId ?? "未顯示 CG") + "）");
				onFinished?.Invoke();
				return;
			}
			PPClimaxEntry entry = ResolveClimax(setting, out var source);
			bool num = entry != null && entry.ClimaxTracks.Count > 0;
			bool flag = entry != null && entry.AfterglowTracks.Count > 0;
			if (!num && !flag)
			{
				PPLog.Warning("[Climax] " + m_CurrentSettings.CGId + " 沒有符合的射精設定（" + source + "），略過");
				onFinished?.Invoke();
			}
			else
			{
				float delay = ApplyClimaxTracks(entry.ClimaxTracks, loop: false, setting.MixDuration);
				m_ClimaxDelayTween?.Kill();
				m_ClimaxDelayTween = DOVirtual.DelayedCall(delay, () =>
				{
					m_ClimaxDelayTween = null;
					ApplyClimaxTracks(entry.AfterglowTracks, loop: true, setting.MixDuration);
					onFinished?.Invoke();
				});
			}
		}

		private PPClimaxEntry ResolveClimax(PPClimaxSetting setting, out string source)
		{
			if (setting.Rules != null)
			{
				for (int i = 0; i < setting.Rules.Count; i++)
				{
					PPClimaxRule pPClimaxRule = setting.Rules[i];
					if (pPClimaxRule != null && ClimaxRuleMatches(pPClimaxRule))
					{
						source = $"規則 {i + 1}";
						return pPClimaxRule.Climax;
					}
				}
			}
			source = "預設";
			return setting.Default;
		}

		private bool ClimaxRuleMatches(PPClimaxRule rule)
		{
			if (!ClimaxOutfitMatches(rule))
			{
				return false;
			}
			return MatchesTrackConditions(rule.Conditions);
		}

		public bool MatchesTrackConditions(List<PPClimaxCondition> conditions)
		{
			if (m_CurrentPlayer == null)
			{
				return false;
			}
			if (conditions == null)
			{
				return true;
			}
			foreach (PPClimaxCondition condition in conditions)
			{
				if (condition == null)
				{
					continue;
				}
				string text = m_CurrentPlayer.GetAnimationNameOnTrack(condition.TrackIndex);
				if (text == null || text == "<empty>")
				{
					text = string.Empty;
				}
				bool flag = false;
				if (condition.Animations != null)
				{
					foreach (string animation in condition.Animations)
					{
						if ((animation ?? string.Empty) == text)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		private float ApplyClimaxTracks(List<PPClimaxTrack> tracks, bool loop, float mixDuration)
		{
			float num = 0f;
			if (tracks == null)
			{
				return num;
			}
			foreach (PPClimaxTrack track in tracks)
			{
				if (track == null)
				{
					continue;
				}
				if (string.IsNullOrEmpty(track.AnimationName))
				{
					m_CurrentPlayer.ClearTrack(track.TrackIndex);
					continue;
				}
				m_CurrentPlayer.SetAnimation(track.TrackIndex, track.AnimationName, loop, mixDuration, !loop);
				m_CurrentPlayer.UpdateTrackTimeScale(track.TrackIndex, 1f);
				if (!loop)
				{
					num = Mathf.Max(num, GetAnimationDurationSafe(track.AnimationName));
				}
			}
			return num;
		}

		private void CloseFreeHUI()
		{
			if (m_FreeHPanel != null)
			{
				m_FreeHPanel.SetActive(value: false);
			}
			if (m_PostClimaxPanel != null)
			{
				m_PostClimaxPanel.SetActive(value: false);
			}
			if (m_ToggleHUDButton != null)
			{
				m_ToggleHUDButton.gameObject.SetActive(value: false);
			}
			m_IsHUDVisible = true;
			UpdateHUDVisibility();
		}

		private void HandleReplay()
		{
			if (m_PostClimaxPanel != null)
			{
				m_PostClimaxPanel.SetActive(value: false);
			}
			Singleton<PPTransitionView>.Instance.Show(() =>
			{
				StartFreeH(m_OnComplete, m_IsRepeatable, m_StartPositionIndex);
				PPFreeHSetting freeHSetting = m_CurrentSettings.FreeHSetting;
				if (freeHSetting.Positions.Count > 0)
				{
					ApplyPosition(freeHSetting.Positions[m_StartPositionIndex]);
				}
			}, null);
		}

		public bool ShowRematchPrompt(PPSimpleEvent onRematch, PPSimpleEvent onExit)
		{
			if (!IsShowing || m_CurrentPlayer == null || m_PostClimaxPanel == null)
			{
				return false;
			}
			m_IsInteractiveMode = true;
			m_PostClimaxPanel.SetActive(value: true);
			if (m_ReplayButton != null)
			{
				m_ReplayButton.ClearOnClick();
				m_ReplayButton.OnClick += () =>
				{
					m_PostClimaxPanel.SetActive(value: false);
					m_IsInteractiveMode = false;
					onRematch?.Invoke();
				};
			}
			if (m_ExitButton != null)
			{
				m_ExitButton.ClearOnClick();
				m_ExitButton.OnClick += () =>
				{
					m_PostClimaxPanel.SetActive(value: false);
					m_IsInteractiveMode = false;
					onExit?.Invoke();
				};
			}
			return true;
		}

		private void CaptureFreeHEntrySnapshot()
		{
			m_FreeHEntrySnapshot.Clear();
			m_FreeHEntrySnapshotCGId = null;
			if (m_CurrentPlayer == null || m_CurrentSettings == null)
			{
				return;
			}
			m_FreeHEntrySnapshotCGId = m_CurrentSettings.CGId;
			int trackCount = m_CurrentPlayer.TrackCount;
			for (int i = 0; i < trackCount; i++)
			{
				if (m_CurrentPlayer.TryGetTrackState(i, out var animationName, out var loop))
				{
					m_FreeHEntrySnapshot[i] = new FreeHTrackSnapshot
					{
						Animation = animationName,
						Loop = loop,
						Speed = m_CurrentPlayer.GetTrackSpeed(i)
					};
				}
			}
		}

		public void RestoreFreeHEntrySnapshot()
		{
			if (m_CurrentPlayer == null || m_CurrentSettings == null || m_FreeHEntrySnapshotCGId != m_CurrentSettings.CGId)
			{
				PPLog.Warning("[Rematch] 目前的 CG（" + (m_CurrentSettings?.CGId ?? "未顯示 CG") + "）沒有進 FreeH 時的快照（" + (m_FreeHEntrySnapshotCGId ?? "無") + "），畫面不還原");
				return;
			}
			m_ClimaxDelayTween?.Kill();
			m_ClimaxDelayTween = null;
			int num = m_CurrentPlayer.TrackCount;
			foreach (int key in m_FreeHEntrySnapshot.Keys)
			{
				num = Mathf.Max(num, key + 1);
			}
			for (int i = 0; i < num; i++)
			{
				string animationName;
				bool loop;
				if (m_FreeHEntrySnapshot.TryGetValue(i, out var value))
				{
					m_CurrentPlayer.SetAnimation(i, value.Animation, value.Loop, 0f, restartIfSame: true);
					m_CurrentPlayer.UpdateTrackTimeScale(i, value.Speed);
				}
				else if (m_CurrentPlayer.TryGetTrackState(i, out animationName, out loop))
				{
					m_CurrentPlayer.ClearTrack(i);
				}
			}
		}

		public void StartDragH(PPSimpleEvent onFinish = null, PPSimpleEvent onRebound = null)
		{
			if (m_CurrentSettings == null || m_CurrentSettings.DragHSetting == null || !m_CurrentSettings.DragHSetting.Enabled)
			{
				onFinish?.Invoke();
				return;
			}
			m_OnComplete = onFinish;
			m_OnDragRebound = onRebound;
			m_IsInteractiveMode = true;
			m_WaitCanInteractSequence?.Kill();
			Singleton<PPCoreApplication>.Instance?.SetDialoguePlaybackMode(DialoguePlaybackMode.Manual);
			SetFullScreenButtonActive(active: false);
			PPDragHSetting dragHSetting = m_CurrentSettings.DragHSetting;
			m_ActiveDragArea = m_CurrentPlayer.GetDragArea(dragHSetting.AreaId);
			if (m_ActiveDragArea != null)
			{
				m_ActiveDragArea.gameObject.SetActive(value: true);
				m_ActiveDragArea.Init(dragHSetting.DragDirection, dragHSetting.TargetDistance, dragHSetting.HoverCursor);
				m_ActiveDragArea.ResetProgress();
				UnbindDragArea();
				m_ActiveDragArea.OnDragProgress += HandleDragProgress;
				m_ActiveDragArea.OnDragEnd += HandleDragEnd;
				m_ActiveDragArea.OnPress += HandleDragPress;
				m_ActiveDragArea.OnReleaseWithoutDrag += HandleDragEnd;
			}
			m_IsDragPoseActive = false;
			foreach (PPDragTrackSetting targetTrack in dragHSetting.TargetTracks)
			{
				m_CurrentPlayer.ClearTrack(targetTrack.TrackIndex);
				if (string.IsNullOrEmpty(targetTrack.IdleAnimation))
				{
					m_CurrentPlayer.SetAnimation(targetTrack.TrackIndex, targetTrack.AnimationName, loop: false);
					m_CurrentPlayer.UpdateTrackTimeScale(targetTrack.TrackIndex, 0f);
				}
				else
				{
					m_CurrentPlayer.SetAnimation(targetTrack.TrackIndex, targetTrack.IdleAnimation, loop: true);
					m_CurrentPlayer.UpdateTrackTimeScale(targetTrack.TrackIndex, 1f);
				}
			}
			m_TargetDragProgress = 0f;
			m_SmoothDragProgress = 0f;
			m_IsDragSuccess = false;
			m_IsSmoothingDrag = true;
		}

		private void UnbindDragArea()
		{
			if (!(m_ActiveDragArea == null))
			{
				m_ActiveDragArea.OnDragProgress -= HandleDragProgress;
				m_ActiveDragArea.OnDragEnd -= HandleDragEnd;
				m_ActiveDragArea.OnPress -= HandleDragPress;
				m_ActiveDragArea.OnReleaseWithoutDrag -= HandleDragEnd;
			}
		}

		private void HandleDragPress()
		{
			if (!m_IsDragSuccess)
			{
				if (m_RegressionTween != null && m_RegressionTween.IsActive())
				{
					m_RegressionTween.Kill();
				}
				m_TargetDragProgress = m_SmoothDragProgress;
				m_IsSmoothingDrag = true;
				EnterDragPose();
			}
		}

		private void HandleDragProgress(float progress)
		{
			if (!m_IsDragSuccess)
			{
				if (m_RegressionTween != null && m_RegressionTween.IsActive())
				{
					m_RegressionTween.Kill();
				}
				EnterDragPose();
				m_IsSmoothingDrag = true;
				m_TargetDragProgress = progress;
			}
		}

		private void HandleDragEnd()
		{
			if (m_IsDragSuccess)
			{
				return;
			}
			PPDragHSetting dragHSetting = m_CurrentSettings.DragHSetting;
			if (m_SmoothDragProgress >= dragHSetting.RegressionThreshold)
			{
				m_IsDragSuccess = true;
				m_IsSmoothingDrag = false;
				if (m_ActiveDragArea != null)
				{
					UnbindDragArea();
					m_ActiveDragArea.FadeOutAndDeactivate();
				}
				StartAutoComplete();
				return;
			}
			m_IsSmoothingDrag = false;
			if (m_SmoothDragProgress <= 0.0001f)
			{
				m_SmoothDragProgress = 0f;
				m_TargetDragProgress = 0f;
				ExitDragPose();
				if (m_ActiveDragArea != null)
				{
					m_ActiveDragArea.SetHintIdle();
				}
				return;
			}
			m_RegressionTween = DOTween.To(() => m_SmoothDragProgress, (float x) =>
			{
				m_SmoothDragProgress = x;
				ApplyScrubbing(x);
				if (m_ActiveDragArea != null)
				{
					m_ActiveDragArea.ForceSetProgress(x);
				}
			}, 0f, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
			{
				m_TargetDragProgress = 0f;
				ExitDragPose();
				if (m_OnDragRebound != null)
				{
					SuspendDragForRebound();
				}
				else if (m_ActiveDragArea != null)
				{
					m_ActiveDragArea.SetHintIdle();
				}
			});
		}

		private void SuspendDragForRebound()
		{
			PPSimpleEvent onDragRebound = m_OnDragRebound;
			m_OnDragRebound = null;
			m_OnComplete = null;
			m_CanInteract = false;
			m_IsSmoothingDrag = false;
			if (m_ActiveDragArea != null)
			{
				UnbindDragArea();
				m_ActiveDragArea.gameObject.SetActive(value: false);
				m_ActiveDragArea = null;
			}
			m_IsInteractiveMode = false;
			SetFullScreenButtonActive(active: true);
			onDragRebound();
		}

		private void EnterDragPose()
		{
			if (m_IsDragPoseActive || m_CurrentSettings == null || m_CurrentPlayer == null)
			{
				return;
			}
			m_IsDragPoseActive = true;
			foreach (PPDragTrackSetting targetTrack in m_CurrentSettings.DragHSetting.TargetTracks)
			{
				if (!string.IsNullOrEmpty(targetTrack.IdleAnimation))
				{
					m_CurrentPlayer.SetAnimation(targetTrack.TrackIndex, targetTrack.AnimationName, loop: false, 0f, restartIfSame: true);
					m_CurrentPlayer.UpdateTrackTimeScale(targetTrack.TrackIndex, 0f);
				}
			}
			ApplyScrubbing(m_SmoothDragProgress);
		}

		private void ExitDragPose()
		{
			if (!m_IsDragPoseActive || m_CurrentSettings == null || m_CurrentPlayer == null)
			{
				return;
			}
			m_IsDragPoseActive = false;
			foreach (PPDragTrackSetting targetTrack in m_CurrentSettings.DragHSetting.TargetTracks)
			{
				if (!string.IsNullOrEmpty(targetTrack.IdleAnimation))
				{
					m_CurrentPlayer.SetAnimation(targetTrack.TrackIndex, targetTrack.IdleAnimation, loop: true, 0f, restartIfSame: true);
					m_CurrentPlayer.UpdateTrackTimeScale(targetTrack.TrackIndex, 1f);
				}
			}
		}

		private void ApplyScrubbing(float progress)
		{
			if (m_CurrentSettings == null || m_CurrentPlayer == null)
			{
				return;
			}
			if (m_ActiveDragArea != null)
			{
				m_ActiveDragArea.UpdateHintProgress(progress);
			}
			PPDragHSetting dragHSetting = m_CurrentSettings.DragHSetting;
			foreach (PPDragTrackSetting targetTrack in dragHSetting.TargetTracks)
			{
				if (m_IsDragPoseActive || string.IsNullOrEmpty(targetTrack.IdleAnimation))
				{
					float animationDuration = m_CurrentSettings.GetAnimationDuration(targetTrack.AnimationName);
					float time = progress * (animationDuration * dragHSetting.RegressionThreshold);
					m_CurrentPlayer.SetTrackTime(targetTrack.TrackIndex, time);
				}
			}
		}

		private void StartAutoComplete()
		{
			PPDragHSetting dragHSetting = m_CurrentSettings.DragHSetting;
			float num = 0f;
			foreach (PPDragTrackSetting targetTrack in dragHSetting.TargetTracks)
			{
				m_CurrentPlayer.UpdateTrackTimeScale(targetTrack.TrackIndex, 1f);
				num = Mathf.Max(num, m_CurrentSettings.GetAnimationDuration(targetTrack.AnimationName));
			}
			float num2 = m_SmoothDragProgress * (num * dragHSetting.RegressionThreshold);
			m_ClimaxDelayTween?.Kill();
			m_ClimaxDelayTween = DOVirtual.DelayedCall(num - num2, StartDragClimaxChain);
		}

		private void StartDragClimaxChain()
		{
			PPDragHSetting dragHSetting = m_CurrentSettings.DragHSetting;
			string climaxAnimation = dragHSetting.ClimaxAnimation;
			string climaxLoop = dragHSetting.ClimaxLoopAnimation;
			if (string.IsNullOrEmpty(climaxAnimation))
			{
				FinishDragClimax(climaxLoop, 0.2f);
				return;
			}
			m_CurrentPlayer.SetAnimation(0, climaxAnimation, loop: false, 0.2f);
			m_ClimaxDelayTween?.Kill();
			m_ClimaxDelayTween = DOVirtual.DelayedCall(m_CurrentSettings.GetAnimationDuration(climaxAnimation), () =>
			{
				FinishDragClimax(climaxLoop, 0.2f);
			});
		}

		private void FinishDragClimax(string loopAnim, float mix)
		{
			m_IsInteractiveMode = false;
			SetFullScreenButtonActive(active: true);
			if (!string.IsNullOrEmpty(loopAnim))
			{
				m_CurrentPlayer.SetAnimation(0, loopAnim, loop: true, mix);
			}
			m_OnComplete?.Invoke();
		}

		private void HandleExit()
		{
			m_IsInteractiveMode = false;
			CloseFreeHUI();
			m_OnComplete?.Invoke();
		}

		public void CycleSkin()
		{
			if (m_CurrentSettings == null || m_CurrentPlayer == null)
			{
				return;
			}
			PPCGOutfitSetting outfitSetting = m_CurrentSettings.OutfitSetting;
			if (outfitSetting != null && outfitSetting.HasOutfits)
			{
				if (m_Outfit.CycleOutfit(outfitSetting, m_CurrentPlayer))
				{
					OnFreeHOutfitChanged();
				}
				return;
			}
			List<string> availableSkins = m_CurrentSettings.FreeHSetting.AvailableSkins;
			if (availableSkins.Count != 0)
			{
				m_CurrentSkinIndex = (m_CurrentSkinIndex + 1) % availableSkins.Count;
				m_CurrentPlayer.ApplySkin(availableSkins[m_CurrentSkinIndex]);
			}
		}

		private void OnFreeHOutfitChanged()
		{
			UpdateVariantButton();
			SyncSecondaryOutfit();
		}

		private void UpdateVariantButton()
		{
			if (!(m_VariantButton == null) && m_CurrentSettings != null)
			{
				PPCGOutfitSetting outfitSetting = m_CurrentSettings.OutfitSetting;
				m_VariantButton.SetIcon(GetVariantIcon(outfitSetting, m_Outfit.Variant));
				m_VariantButton.Toggle.interactable = PPCGOutfitState.CountVariantsOf(outfitSetting, m_Outfit.Outfit) > 1;
			}
		}

		private static Sprite GetVariantIcon(PPCGOutfitSetting setting, string variant)
		{
			if (setting == null || !setting.HasVariants)
			{
				return null;
			}
			int num = setting.IndexOfVariant(variant);
			Sprite sprite = ((num < 0) ? null : setting.Variants[num]?.Icon);
			if (!(sprite != null))
			{
				return setting.Variants[0]?.Icon;
			}
			return sprite;
		}

		private void SyncSecondaryOutfit()
		{
			PPSecondaryCGView instance = Singleton<PPSecondaryCGView>.Instance;
			if (!(instance == null) && m_CurrentSettings != null)
			{
				instance.SyncOutfit(m_CurrentSettings.CGId, m_Outfit);
			}
		}

		private bool ClimaxOutfitMatches(PPClimaxRule rule)
		{
			return MatchesOutfitConditions(rule.Outfits, rule.OutfitVariants);
		}

		public bool MatchesOutfitConditions(List<string> outfits, List<string> variants)
		{
			if (outfits != null && outfits.Count > 0 && !outfits.Contains(m_Outfit.Outfit))
			{
				return false;
			}
			if (variants != null && variants.Count > 0 && !variants.Contains(m_Outfit.Variant))
			{
				return false;
			}
			return true;
		}

		private void ApplyPosition(PPFreeHPositionSetting positionSetting)
		{
			ApplyPosition(positionSetting, m_CurrentSettings.FreeHSetting.MixDuration, null);
		}

		private void ApplyPosition(PPFreeHPositionSetting positionSetting, float mixDuration, HashSet<int> keepTracks)
		{
			if (m_CurrentActivePosition != null)
			{
				foreach (PPFreeHTrackSpeedSetting trackSpeed in m_CurrentActivePosition.TrackSpeeds)
				{
					int trackIndex = trackSpeed.TrackIndex;
					if ((keepTracks == null || !keepTracks.Contains(trackIndex)) && !IsTrackManagedByPosition(positionSetting, trackIndex) && !IsAccessoryTrack(trackIndex))
					{
						FreeHClearTrack(trackIndex);
					}
				}
			}
			m_CurrentActivePosition = positionSetting;
			foreach (int item in new List<int>(m_TrackSpeedRangeIndices.Keys))
			{
				m_TrackSpeedRangeIndices[item] = -1;
			}
			if (m_SpeedSlider != null)
			{
				ApplySpeedSlider(m_SpeedSlider.value, mixDuration);
			}
			UpdateClimaxButtonVisibility(positionSetting);
		}

		private bool ShouldHideClimaxButton(PPFreeHPositionSetting position)
		{
			if (position != null && position.HideClimaxButton)
			{
				return !m_ForceShowClimaxButton;
			}
			return false;
		}

		private void UpdateClimaxButtonVisibility(PPFreeHPositionSetting position)
		{
			SetClimaxButtonVisible(!ShouldHideClimaxButton(position));
		}

		private void SetClimaxButtonVisible(bool visible)
		{
			if (!(m_FinishButton == null))
			{
				if (m_FinishButtonCanvasGroup == null && !m_FinishButton.TryGetComponent<CanvasGroup>(out m_FinishButtonCanvasGroup))
				{
					m_FinishButtonCanvasGroup = m_FinishButton.gameObject.AddComponent<CanvasGroup>();
				}
				m_FinishButtonCanvasGroup.alpha = (visible ? 1f : 0f);
				m_FinishButtonCanvasGroup.interactable = visible;
				m_FinishButtonCanvasGroup.blocksRaycasts = visible;
			}
		}

		private void RequestPosition(PPFreeHPositionSetting target)
		{
			if (IsFreeHTransitionPlaying)
			{
				return;
			}
			PPFreeHPositionTransition pPFreeHPositionTransition = FindTransition(m_CurrentActivePosition, target);
			if (pPFreeHPositionTransition == null)
			{
				ApplyPosition(target);
				return;
			}
			m_PendingPosition = target;
			SetFreeHSwitchLocked(locked: true);
			if (ShouldHideClimaxButton(target))
			{
				SetClimaxButtonVisible(visible: false);
			}
			PlayTransitionStep(pPFreeHPositionTransition, 0, new HashSet<int>(), FinishPositionTransition);
		}

		private PPFreeHPositionTransition FindTransition(PPFreeHPositionSetting from, PPFreeHPositionSetting target)
		{
			if (target?.Transitions == null || target.Transitions.Count == 0)
			{
				return null;
			}
			int num = ((from != null) ? m_CurrentSettings.FreeHSetting.Positions.IndexOf(from) : (-1));
			PPFreeHPositionTransition pPFreeHPositionTransition = null;
			foreach (PPFreeHPositionTransition transition in target.Transitions)
			{
				if (transition?.Steps != null && transition.Steps.Count != 0)
				{
					if (num >= 0 && transition.FromPosition == num)
					{
						return transition;
					}
					if (transition.FromPosition < 0 && pPFreeHPositionTransition == null)
					{
						pPFreeHPositionTransition = transition;
					}
				}
			}
			return pPFreeHPositionTransition;
		}

		private void PlayTransitionStep(PPFreeHPositionTransition transition, int stepIndex, HashSet<int> touchedTracks, Action<PPFreeHPositionTransition, HashSet<int>> onFinished)
		{
			if (stepIndex >= transition.Steps.Count)
			{
				onFinished(transition, touchedTracks);
				return;
			}
			PPFreeHTransitionStep pPFreeHTransitionStep = transition.Steps[stepIndex];
			float num = 0f;
			if (pPFreeHTransitionStep?.Tracks != null)
			{
				foreach (PPFreeHTransitionTrack track in pPFreeHTransitionStep.Tracks)
				{
					if (track != null && !string.IsNullOrEmpty(track.AnimationName))
					{
						FreeHSetAnimation(track.TrackIndex, track.AnimationName, track.IsLoop, transition.MixDuration, !track.IsLoop);
						touchedTracks.Add(track.TrackIndex);
						if (!track.IsLoop)
						{
							num = Mathf.Max(num, GetAnimationDurationSafe(track.AnimationName));
						}
					}
				}
			}
			float delay = ((pPFreeHTransitionStep != null && pPFreeHTransitionStep.Duration > 0f) ? pPFreeHTransitionStep.Duration : num);
			m_FreeHTransitionTween?.Kill();
			m_FreeHTransitionTween = DOVirtual.DelayedCall(delay, () =>
			{
				PlayTransitionStep(transition, stepIndex + 1, touchedTracks, onFinished);
			});
		}

		private void FinishPositionTransition(PPFreeHPositionTransition transition, HashSet<int> touchedTracks)
		{
			PPFreeHPositionSetting pendingPosition = m_PendingPosition;
			m_PendingPosition = null;
			m_FreeHTransitionTween = null;
			SetFreeHSwitchLocked(locked: false);
			if (m_SecondarySlider != null)
			{
				HandleSecondarySliderChanged(m_SecondarySlider.value);
			}
			ApplyPosition(pendingPosition, transition.MixDuration, touchedTracks);
		}

		private void RequestAccessoryState(PPFreeHAccessorySetting acc, int stateIndex)
		{
			PPFreeHPositionTransition pPFreeHPositionTransition = FindAccessoryTransition(acc.States[stateIndex]);
			if (pPFreeHPositionTransition == null)
			{
				ApplyAccessoryState(acc, stateIndex);
				return;
			}
			m_PendingAccessory = acc;
			m_PendingAccessoryState = stateIndex;
			SetFreeHSwitchLocked(locked: true);
			PlayTransitionStep(pPFreeHPositionTransition, 0, new HashSet<int>(), FinishAccessoryTransition);
		}

		private static PPFreeHPositionTransition FindAccessoryTransition(PPFreeHAccessoryState state)
		{
			if (state?.Transitions == null)
			{
				return null;
			}
			foreach (PPFreeHPositionTransition transition in state.Transitions)
			{
				if (transition?.Steps != null && transition.Steps.Count > 0)
				{
					return transition;
				}
			}
			return null;
		}

		private void FinishAccessoryTransition(PPFreeHPositionTransition transition, HashSet<int> touchedTracks)
		{
			PPFreeHAccessorySetting pendingAccessory = m_PendingAccessory;
			int pendingAccessoryState = m_PendingAccessoryState;
			m_PendingAccessory = null;
			m_FreeHTransitionTween = null;
			SetFreeHSwitchLocked(locked: false);
			if (m_CurrentActivePosition != null)
			{
				foreach (int touchedTrack in touchedTracks)
				{
					if (IsTrackManagedByPosition(m_CurrentActivePosition, touchedTrack))
					{
						m_TrackSpeedRangeIndices[touchedTrack] = -1;
					}
				}
			}
			if (m_SecondarySlider != null)
			{
				HandleSecondarySliderChanged(m_SecondarySlider.value);
			}
			if (m_SpeedSlider != null)
			{
				ApplySpeedSlider(m_SpeedSlider.value, transition.MixDuration);
			}
			ApplyAccessoryState(pendingAccessory, pendingAccessoryState, transition.MixDuration);
		}

		private void CancelFreeHTransition()
		{
			m_FreeHTransitionTween?.Kill();
			m_FreeHTransitionTween = null;
			if (IsFreeHTransitionPlaying)
			{
				m_PendingPosition = null;
				m_PendingAccessory = null;
				SetFreeHSwitchLocked(locked: false);
			}
		}

		private void SetFreeHSwitchLocked(bool locked)
		{
			if (m_PositionButtonContainer != null)
			{
				Toggle[] componentsInChildren = m_PositionButtonContainer.GetComponentsInChildren<Toggle>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].interactable = !locked;
				}
			}
			if (m_AccessoryButtonContainer != null)
			{
				Toggle[] componentsInChildren = m_AccessoryButtonContainer.GetComponentsInChildren<Toggle>(includeInactive: true);
				foreach (Toggle toggle in componentsInChildren)
				{
					if (!(m_VariantButton != null) || !(toggle == m_VariantButton.Toggle))
					{
						toggle.interactable = !locked;
					}
				}
			}
			if (m_FinishButton != null)
			{
				m_FinishButton.interactable = !locked;
			}
		}

		private float GetAnimationDurationSafe(string animationName)
		{
			if (m_CurrentSettings?.MainAnimations == null || !m_CurrentSettings.MainAnimations.Contains(animationName))
			{
				PPLog.Warning("[CG] 找不到動畫長度：" + animationName + "（CG 設定的動畫清單要按 Refresh 更新）");
				return 0f;
			}
			return m_CurrentSettings.GetAnimationDuration(animationName);
		}

		private bool IsTrackManagedByPosition(PPFreeHPositionSetting pos, int trackIndex)
		{
			foreach (PPFreeHTrackSpeedSetting trackSpeed in pos.TrackSpeeds)
			{
				if (trackSpeed.TrackIndex == trackIndex)
				{
					return true;
				}
			}
			return false;
		}

		private void ApplyAccessoryState(PPFreeHAccessorySetting acc, int stateIndex, float mixDuration = -1f)
		{
			string text = acc.States[stateIndex]?.AnimationName;
			if (string.IsNullOrEmpty(text))
			{
				FreeHClearTrack(acc.TrackIndex);
				return;
			}
			FreeHSetAnimation(acc.TrackIndex, text, loop: true, mixDuration);
			ApplySecondarySpeedIfManaged(acc.TrackIndex);
		}

		private static Sprite GetAccessoryIcon(PPFreeHAccessorySetting acc, int stateIndex)
		{
			Sprite sprite = acc.States[stateIndex]?.Icon;
			if (!(sprite != null))
			{
				return acc.States[0]?.Icon;
			}
			return sprite;
		}

		private bool IsAccessoryTrack(int trackIndex)
		{
			if (m_CurrentSettings?.FreeHSetting?.Accessories == null)
			{
				return false;
			}
			foreach (PPFreeHAccessorySetting accessory in m_CurrentSettings.FreeHSetting.Accessories)
			{
				if (accessory.TrackIndex == trackIndex)
				{
					return true;
				}
			}
			return false;
		}

		private void HandleSecondarySliderChanged(float value)
		{
			if (m_CurrentSettings == null || m_CurrentSettings.FreeHSetting == null || m_CurrentPlayer == null || IsFreeHTransitionPlaying)
			{
				return;
			}
			PPSecondarySliderSetting secondarySlider = m_CurrentSettings.FreeHSetting.SecondarySlider;
			if (secondarySlider == null || !secondarySlider.Enabled)
			{
				return;
			}
			float t = ((secondarySlider.SliderMax > 0f) ? (value / secondarySlider.SliderMax) : 0f);
			float speed = Mathf.Lerp(secondarySlider.MinSpeed, secondarySlider.MaxSpeed, t);
			foreach (int targetTrack in secondarySlider.TargetTracks)
			{
				FreeHSetTimeScale(targetTrack, speed);
			}
		}

		private void ApplySecondarySpeedIfManaged(int trackIndex)
		{
			if (m_CurrentSettings != null && m_CurrentSettings.FreeHSetting != null && !(m_SecondarySlider == null))
			{
				PPSecondarySliderSetting secondarySlider = m_CurrentSettings.FreeHSetting.SecondarySlider;
				if (secondarySlider != null && secondarySlider.Enabled && secondarySlider.TargetTracks.Contains(trackIndex))
				{
					float t = ((secondarySlider.SliderMax > 0f) ? (m_SecondarySlider.value / secondarySlider.SliderMax) : 0f);
					float speed = Mathf.Lerp(secondarySlider.MinSpeed, secondarySlider.MaxSpeed, t);
					FreeHSetTimeScale(trackIndex, speed);
				}
			}
		}

		private PPSpinePlayer GetSyncedSecondaryPlayer()
		{
			PPFreeHPositionSetting pPFreeHPositionSetting = m_PendingPosition ?? m_CurrentActivePosition;
			if (pPFreeHPositionSetting == null || !pPFreeHPositionSetting.SyncSecondaryHCG)
			{
				return null;
			}
			PPSecondaryCGView instance = Singleton<PPSecondaryCGView>.Instance;
			if (instance == null || !instance.IsShowing)
			{
				return null;
			}
			PPSpinePlayer currentPlayer = instance.CurrentPlayer;
			if (!(currentPlayer != null))
			{
				return null;
			}
			return currentPlayer;
		}

		private void FreeHSetAnimation(int track, string animationName, bool loop, float mixDuration = -1f, bool restartIfSame = false)
		{
			m_CurrentPlayer.SetAnimation(track, animationName, loop, mixDuration, restartIfSame);
			PPSpinePlayer syncedSecondaryPlayer = GetSyncedSecondaryPlayer();
			if (syncedSecondaryPlayer != null)
			{
				syncedSecondaryPlayer.SetAnimation(track, animationName, loop, mixDuration, restartIfSame);
			}
		}

		private void FreeHClearTrack(int track)
		{
			m_CurrentPlayer.ClearTrack(track);
			PPSpinePlayer syncedSecondaryPlayer = GetSyncedSecondaryPlayer();
			if (syncedSecondaryPlayer != null)
			{
				syncedSecondaryPlayer.ClearTrack(track);
			}
		}

		private void FreeHSetTimeScale(int track, float speed)
		{
			m_CurrentPlayer.UpdateTrackTimeScale(track, speed);
			PPSpinePlayer syncedSecondaryPlayer = GetSyncedSecondaryPlayer();
			if (syncedSecondaryPlayer != null)
			{
				syncedSecondaryPlayer.UpdateTrackTimeScale(track, speed);
			}
		}

		private void ClearContainer(RectTransform container)
		{
			foreach (Transform item in container)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		private void HandleSliderChanged(float value)
		{
			if (m_CurrentSettings != null && !IsFreeHTransitionPlaying)
			{
				ApplySpeedSlider(value, m_CurrentSettings.FreeHSetting.MixDuration);
			}
		}

		private void ApplySpeedSlider(float value, float mixDuration)
		{
			if (m_CurrentSettings == null || m_CurrentActivePosition == null || m_CurrentPlayer == null)
			{
				return;
			}
			SetSfxSliderValue(m_CurrentPlayer, value);
			SetSfxSliderValue(GetSyncedSecondaryPlayer(), value);
			if (m_Onomatopoeia != null)
			{
				float sliderMax = m_CurrentSettings.FreeHSetting.SliderMax;
				m_Onomatopoeia.SetIntensity((sliderMax > 0f) ? (value / sliderMax) : 0f);
			}
			foreach (PPFreeHTrackSpeedSetting trackSpeed in m_CurrentActivePosition.TrackSpeeds)
			{
				int trackIndex = trackSpeed.TrackIndex;
				List<PPSpeedRangeSetting> speedStages = trackSpeed.SpeedStages;
				if (!m_TrackSpeedRangeIndices.ContainsKey(trackIndex))
				{
					m_TrackSpeedRangeIndices[trackIndex] = -1;
				}
				for (int i = 0; i < speedStages.Count; i++)
				{
					PPSpeedRangeSetting pPSpeedRangeSetting = speedStages[i];
					if (!(value >= pPSpeedRangeSetting.RangeStart) || !(value <= pPSpeedRangeSetting.RangeEnd))
					{
						continue;
					}
					if (m_TrackSpeedRangeIndices[trackIndex] != i)
					{
						m_TrackSpeedRangeIndices[trackIndex] = i;
						if (!string.IsNullOrEmpty(pPSpeedRangeSetting.AnimationName))
						{
							FreeHSetAnimation(trackIndex, pPSpeedRangeSetting.AnimationName, loop: true, mixDuration);
							ApplySecondarySpeedIfManaged(trackIndex);
						}
					}
					float num = pPSpeedRangeSetting.RangeEnd - pPSpeedRangeSetting.RangeStart;
					float t = ((num > 0f) ? ((value - pPSpeedRangeSetting.RangeStart) / num) : 0f);
					float speed = Mathf.Lerp(pPSpeedRangeSetting.MinSpeed, pPSpeedRangeSetting.MaxSpeed, t);
					FreeHSetTimeScale(trackIndex, speed);
					break;
				}
			}
		}

		private static void SetSfxSliderValue(PPSpinePlayer player, float? value)
		{
			if (player != null && player.TryGetComponent<PPSpineSfxBinder>(out var component))
			{
				component.SpeedSliderValue = value;
			}
		}

		private void UpdateHUDVisibility()
		{
			if (m_HUDRootCanvasGroup != null)
			{
				m_HUDRootCanvasGroup.alpha = (m_IsHUDVisible ? 1f : 0f);
				m_HUDRootCanvasGroup.blocksRaycasts = m_IsHUDVisible;
				m_HUDRootCanvasGroup.interactable = m_IsHUDVisible;
			}
		}

		private void ToggleHUDVisibility()
		{
			m_IsHUDVisible = !m_IsHUDVisible;
			UpdateHUDVisibility();
		}
	}
}
