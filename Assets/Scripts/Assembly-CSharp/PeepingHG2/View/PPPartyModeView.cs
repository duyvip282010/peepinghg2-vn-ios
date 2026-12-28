using System.Collections;
using System.Collections.Generic;
using Common.Utilities;
using DG.Tweening;
using LuXuan.DialogueSystem;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPPartyModeView : Singleton<PPPartyModeView>
	{
		public const string PartyStateName = "party";

		[Header("UI Root")]
		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[Tooltip("體位鈕 + 速度 slider + 量表的群組，有對象時才顯示，Climax 播放期間鎖住")]
		[SerializeField]
		private CanvasGroup m_ControlPanelGroup;

		[Tooltip("結束派對鈕：沒有對象（主角 Idle）時才顯示")]
		[SerializeField]
		private LButton m_EndButton;

		[Tooltip("離開當前對象鈕：有對象時才顯示，Climax 播放期間鎖住")]
		[SerializeField]
		private LButton m_LeaveButton;

		[Tooltip("射精鈕：有對象時顯示（同離開鈕），量表滿了才可按，按下才進入 Climax（量表滿不會自動射精）")]
		[SerializeField]
		private LButton m_ClimaxButton;

		[Header("Controls")]
		[SerializeField]
		private Slider m_SpeedSlider;

		[Tooltip("高潮量表，純顯示用（Slider 設為不可互動）")]
		[SerializeField]
		private Slider m_GaugeSlider;

		[SerializeField]
		private RectTransform m_PositionButtonContainer;

		[SerializeField]
		private PPPartyPositionButton m_PositionButtonPrefab;

		private PPPartySettingsMeta m_Meta;

		private PPPartySetting m_PartySetting;

		private readonly List<PPPartyCharacterView> m_Characters = new List<PPPartyCharacterView>();

		private readonly Dictionary<string, PPPartyCharacterView> m_CharacterDic = new Dictionary<string, PPPartyCharacterView>();

		private readonly List<PPPartyPositionButton> m_PositionButtons = new List<PPPartyPositionButton>();

		private PPPartyCharacterView m_ActiveCharacter;

		private PPSimpleEvent m_OnFinish;

		private PPPartyCharacterView m_DuoIdleA;

		private PPPartyCharacterView m_DuoIdleB;

		private Vector3 m_DuoIdleWorldPosA;

		private Vector3 m_DuoIdleWorldPosB;

		private PPPartyCumStages m_CumStages;

		private bool m_IsPartyActive;

		private bool m_IsClimaxPlaying;

		private bool m_IsEnding;

		private float m_Gauge;

		private Tween m_GaugeDrainTween;

		private Coroutine m_IntroRoutine;

		public bool IsPartyActive => m_IsPartyActive;

		private bool IsGaugeFull
		{
			get
			{
				if (m_Meta != null)
				{
					return m_Gauge >= m_Meta.GaugeMax;
				}
				return false;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			if (m_CanvasGroup != null)
			{
				m_CanvasGroup.SetInteract(active: false, 0f);
			}
		}

		private void Update()
		{
			if (m_IsPartyActive && !m_IsClimaxPlaying && !m_IsEnding && !(m_ActiveCharacter == null) && m_ActiveCharacter.State == PPPartyCharacterState.Active && !IsGaugeFull)
			{
				m_Gauge = Mathf.Min(m_Gauge + m_Meta.GetFillRate(m_SpeedSlider.normalizedValue) * Time.deltaTime, m_Meta.GaugeMax);
				UpdateGaugeUI();
				if (IsGaugeFull)
				{
					UpdateClimaxButton();
				}
			}
		}

		public void StartParty(string partyId, PPSimpleEvent onFinish)
		{
			if (m_IsPartyActive)
			{
				PPLog.Error("[Party] StartParty 被呼叫，但 party 已在進行中");
				onFinish?.Invoke();
				return;
			}
			m_Meta = Singleton<PPSceneFinder>.Instance.PartySettingsMeta;
			if (m_Meta == null)
			{
				PPLog.Error("[Party] PPSceneFinder 沒有掛 PartySettingsMeta，無法開始 party");
				onFinish?.Invoke();
				return;
			}
			PPPartySetting partySetting = m_Meta.GetPartySetting(partyId);
			if (partySetting == null)
			{
				PPLog.Error("[Party] 找不到 party 設定：" + partyId);
				onFinish?.Invoke();
				return;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			PPInteractableManager interactableManager = instance.InteractableManager;
			PPLocationModel locationModel = interactableManager.GetLocationModel(partySetting.LocationType);
			if (locationModel == null || locationModel.Location == null)
			{
				PPLog.Error($"[Party] 找不到派對場地 {partySetting.LocationType} 的 LocationModel，請確認場地 prefab 的 LocationType 正確且已登錄進 SceneFinder.Locations");
				onFinish?.Invoke();
				return;
			}
			Transform transform = locationModel.Location.transform;
			m_Characters.Clear();
			m_CharacterDic.Clear();
			foreach (DialogueActorId participantActorId in partySetting.ParticipantActorIds)
			{
				if (DialogueActorId.IsNullOrEmpty(participantActorId) || !m_Meta.CanParticipate(participantActorId.Id, instance.StoryManager))
				{
					continue;
				}
				PPInteractableObjModel interactableObjModel = interactableManager.GetInteractableObjModel(participantActorId.Id);
				if (interactableObjModel == null)
				{
					PPLog.Error("[Party] 找不到角色 " + participantActorId.Id + " 的 InteractableObjModel");
					continue;
				}
				string text = "PartyAnchor_" + participantActorId.Id;
				Transform transform2 = FindAnchor(transform, text);
				if (transform2 == null)
				{
					PPLog.Error($"[Party] 場地 {partySetting.LocationType} 的 prefab 內找不到錨點「{text}」，角色 {participantActorId.Id} 不參加這場");
					continue;
				}
				Vector2 localPosition = (Vector2)transform2.position - locationModel.Position;
				interactableManager.UpdateCharacterPosition(participantActorId.Id, partySetting.LocationType, localPosition, "party");
				PPPartyCharacterView componentInChildren = interactableObjModel.View.GetComponentInChildren<PPPartyCharacterView>(includeInactive: true);
				if (componentInChildren == null)
				{
					PPLog.Error("[Party] 角色 " + participantActorId.Id + " 身上找不到 PPPartyCharacterView，請確認 prefab 有名為「party」的 StateView 並掛上元件");
					continue;
				}
				componentInChildren.ValidateAnimatorStates();
				componentInChildren.OnClicked += HandleCharacterClicked;
				componentInChildren.EnterParty();
				componentInChildren.SetClickable(clickable: false);
				m_Characters.Add(componentInChildren);
				m_CharacterDic[participantActorId.Id] = componentInChildren;
			}
			if (m_Characters.Count == 0)
			{
				PPLog.Error("[Party] party " + partyId + " 沒有任何可用的參與角色，直接結束");
				instance.UpdateSceneCharacterBySetting();
				onFinish?.Invoke();
				return;
			}
			m_PartySetting = partySetting;
			m_OnFinish = onFinish;
			m_IsPartyActive = true;
			m_IsClimaxPlaying = false;
			m_IsEnding = false;
			m_ActiveCharacter = null;
			m_Gauge = 0f;
			m_CumStages = transform.GetComponentInChildren<PPPartyCumStages>(includeInactive: true);
			if (m_CumStages != null)
			{
				m_CumStages.ResetStages();
			}
			else
			{
				PPLog.Warning($"[Party] 場地 {partySetting.LocationType} 的 prefab 內沒有 PPPartyCumStages，射精後不會有場景精液素材");
			}
			interactableManager.UpdateCurrentLocationType(partySetting.LocationType);
			Singleton<PPHUD>.Instance.SetVisible(visible: false);
			SetupDuoIdle(partySetting, transform);
			EvaluateDuoIdle();
			StopIntroRoutine();
			m_IntroRoutine = StartCoroutine(IntroRoutine());
		}

		private IEnumerator IntroRoutine()
		{
			PPTransitionView transition = Singleton<PPTransitionView>.Instance;
			while (transition != null && transition.IsPlaying)
			{
				yield return null;
			}
			string animationName = m_Meta.IntroPortraitAnimation;
			PPDialoguePortraitView portraitView = Singleton<PPDialoguePortraitView>.Instance;
			if (!string.IsNullOrEmpty(animationName) && portraitView != null && !DialogueActorId.IsNullOrEmpty(m_Meta.IntroPortraitActor))
			{
				PPShowSpineSettingModel pPShowSpineSettingModel = PPShowSpineSettingModel.Create(m_Meta.IntroPortraitActor.Id);
				pPShowSpineSettingModel.Animation = animationName;
				pPShowSpineSettingModel.IsLoop = false;
				portraitView.Show(pPShowSpineSettingModel);
				float waited = 0f;
				while (!portraitView.IsMainAnimationFinished(animationName))
				{
					waited += Time.deltaTime;
					if (waited >= m_Meta.IntroPortraitTimeout)
					{
						PPLog.Error($"[Party] 開場立繪動畫「{animationName}」等了 {m_Meta.IntroPortraitTimeout} 秒還沒播完，直接進派對");
						break;
					}
					yield return null;
				}
				portraitView.Hide();
			}
			m_IntroRoutine = null;
			BeginInteraction();
		}

		private void BeginInteraction()
		{
			if (m_IsPartyActive && !m_IsEnding)
			{
				SetupUI();
				SetAllCharactersClickable(clickable: true);
			}
		}

		private void StopIntroRoutine()
		{
			if (m_IntroRoutine != null)
			{
				StopCoroutine(m_IntroRoutine);
				m_IntroRoutine = null;
			}
		}

		public void EndParty()
		{
			if (m_IsPartyActive && !m_IsEnding && !(m_ActiveCharacter != null) && !m_IsClimaxPlaying)
			{
				m_IsEnding = true;
				m_CanvasGroup.SetInteract(active: false, 0f);
				SetAllCharactersClickable(clickable: false);
				Singleton<PPTransitionView>.Instance.Open(FinishPartyUnderCurtain);
			}
		}

		private void FinishPartyUnderCurtain()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			m_IsPartyActive = false;
			m_IsClimaxPlaying = false;
			m_IsEnding = false;
			KillGaugeDrainTween();
			StopIntroRoutine();
			foreach (PPPartyCharacterView character in m_Characters)
			{
				character.OnClicked -= HandleCharacterClicked;
				character.ExitParty();
			}
			m_Characters.Clear();
			m_CharacterDic.Clear();
			m_ActiveCharacter = null;
			m_DuoIdleA = null;
			m_DuoIdleB = null;
			if (m_CumStages != null)
			{
				m_CumStages.ResetStages();
			}
			m_CumStages = null;
			ClearPositionButtons();
			instance.InteractableManager.UpdateCurrentLocationType(instance.GameManager.GameModel.CurrentLocationType);
			Singleton<PPHUD>.Instance.Hide();
			PPPartySetting partySetting = m_PartySetting;
			m_PartySetting = null;
			if (partySetting != null)
			{
				if (!string.IsNullOrEmpty(partySetting.MagnetId))
				{
					instance.MagneticManager.ResetToHome(partySetting.MagnetId);
				}
				if (!string.IsNullOrEmpty(partySetting.ConditionId))
				{
					instance.StoryManager.RemoveCompletedConditionId(partySetting.ConditionId);
				}
			}
			instance.GameTimeManager.AdvanceTime(ignoreGate: true);
			PPSimpleEvent onFinish = m_OnFinish;
			m_OnFinish = null;
			onFinish?.Invoke();
		}

		private static Transform FindAnchor(Transform root, string anchorName)
		{
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.name == anchorName)
				{
					return transform;
				}
			}
			return null;
		}

		private void HandleCharacterClicked(PPPartyCharacterView clickedCharacter)
		{
			if (!m_IsPartyActive || m_IsClimaxPlaying || m_IsEnding)
			{
				return;
			}
			if (clickedCharacter == m_ActiveCharacter)
			{
				if (clickedCharacter.State == PPPartyCharacterState.PostClimax)
				{
					RestartActive(clickedCharacter.CurrentPositionIndex);
				}
				return;
			}
			ReleaseActiveCharacter();
			m_ActiveCharacter = clickedCharacter;
			ResetSpeedSliderToDefault();
			m_ActiveCharacter.EnterActive(m_ActiveCharacter.CurrentPositionIndex, GetCurrentAnimSpeed());
			RebuildPositionButtons();
			SetControlPanelVisible(visible: true);
			UpdateModeButtons();
			EvaluateDuoIdle();
		}

		private void HandleLeaveClicked()
		{
			if (m_IsPartyActive && !m_IsClimaxPlaying && !m_IsEnding && !(m_ActiveCharacter == null))
			{
				ReleaseActiveCharacter();
				m_ActiveCharacter = null;
				ClearPositionButtons();
				SetControlPanelVisible(visible: false);
				UpdateModeButtons();
				EvaluateDuoIdle();
			}
		}

		private void ReleaseActiveCharacter()
		{
			PPPartyCharacterView activeCharacter = m_ActiveCharacter;
			if (!(activeCharacter == null))
			{
				if (activeCharacter.State == PPPartyCharacterState.PostClimax)
				{
					EnterBreakAndReleaseOthers(activeCharacter);
				}
				else
				{
					activeCharacter.EnterIdle();
				}
			}
		}

		private void EnterBreakAndReleaseOthers(PPPartyCharacterView entering)
		{
			foreach (PPPartyCharacterView character in m_Characters)
			{
				if (character != entering && character.State == PPPartyCharacterState.Break)
				{
					character.EnterIdle();
				}
			}
			entering.EnterBreak();
		}

		private void RestartActive(int positionIndex)
		{
			if (!(m_ActiveCharacter == null))
			{
				m_ActiveCharacter.EnterActive(positionIndex, GetCurrentAnimSpeed());
				SetPositionButtonsEmphasis(emphasis: false);
				UpdatePositionButtonsSelection();
				UpdateClimaxButton();
			}
		}

		private void HandlePositionClicked(int positionIndex)
		{
			if (!m_IsPartyActive || m_IsClimaxPlaying || m_IsEnding || m_ActiveCharacter == null)
			{
				return;
			}
			switch (m_ActiveCharacter.State)
			{
			case PPPartyCharacterState.PostClimax:
				RestartActive(positionIndex);
				break;
			case PPPartyCharacterState.Active:
				if (positionIndex != m_ActiveCharacter.CurrentPositionIndex)
				{
					m_ActiveCharacter.EnterActive(positionIndex, GetCurrentAnimSpeed());
					UpdatePositionButtonsSelection();
				}
				break;
			}
		}

		private void HandleClimaxClicked()
		{
			if (CanStartClimax())
			{
				StartClimax();
			}
		}

		private bool CanStartClimax()
		{
			if (m_IsPartyActive && !m_IsClimaxPlaying && !m_IsEnding && IsGaugeFull && m_ActiveCharacter != null)
			{
				return m_ActiveCharacter.State == PPPartyCharacterState.Active;
			}
			return false;
		}

		private void StartClimax()
		{
			if (!(m_ActiveCharacter == null))
			{
				m_IsClimaxPlaying = true;
				SetControlPanelInteractable(interactable: false);
				SetAllCharactersClickable(clickable: false);
				UpdateModeButtons();
				m_ActiveCharacter.EnterClimax(HandleClimaxDurationKnown, HandleClimaxComplete);
			}
		}

		private void HandleClimaxDurationKnown(float duration)
		{
			KillGaugeDrainTween();
			if (duration <= 0f)
			{
				m_Gauge = 0f;
				UpdateGaugeUI();
				return;
			}
			m_GaugeDrainTween = DOTween.To(() => m_Gauge, (float x) =>
			{
				m_Gauge = x;
				UpdateGaugeUI();
			}, 0f, duration).SetEase(Ease.Linear);
		}

		private void HandleClimaxComplete()
		{
			KillGaugeDrainTween();
			m_Gauge = 0f;
			UpdateGaugeUI();
			m_IsClimaxPlaying = false;
			UnlockGalleryOf(m_ActiveCharacter);
			if (m_CumStages != null)
			{
				m_CumStages.Advance();
			}
			SetControlPanelInteractable(interactable: true);
			SetAllCharactersClickable(clickable: true);
			SetPositionButtonsEmphasis(emphasis: true);
			UpdateModeButtons();
		}

		private void UnlockGalleryOf(PPPartyCharacterView character)
		{
			if (character == null || m_Meta == null)
			{
				return;
			}
			foreach (KeyValuePair<string, PPPartyCharacterView> item in m_CharacterDic)
			{
				if (!(item.Value != character))
				{
					List<string> galleryUnlockIds = m_Meta.GetGalleryUnlockIds(item.Key);
					if (galleryUnlockIds.Count > 0)
					{
						Singleton<PPNodeAction>.Instance.UnlockGalleries(galleryUnlockIds);
					}
					break;
				}
			}
		}

		private void SetupDuoIdle(PPPartySetting partySetting, Transform locationRoot)
		{
			m_DuoIdleA = null;
			m_DuoIdleB = null;
			PPPartyDuoIdleSetting duoIdle = partySetting.DuoIdle;
			if (duoIdle == null || DialogueActorId.IsNullOrEmpty(duoIdle.ActorA) || DialogueActorId.IsNullOrEmpty(duoIdle.ActorB))
			{
				return;
			}
			if (!m_CharacterDic.TryGetValue(duoIdle.ActorA.Id, out var value) || !m_CharacterDic.TryGetValue(duoIdle.ActorB.Id, out var value2))
			{
				PPLog.Error("[Party] 雙人 Idle 彩蛋設定的角色 " + duoIdle.ActorA.Id + " / " + duoIdle.ActorB.Id + " 不在參與者清單中");
				return;
			}
			Transform transform = FindAnchor(locationRoot, "DuoAnchor_A");
			Transform transform2 = FindAnchor(locationRoot, "DuoAnchor_B");
			if (transform == null || transform2 == null)
			{
				PPLog.Error(string.Format("[Party] 場地 {0} 的 prefab 內缺少雙人 Idle 錨點「{1}」/「{2}」，這場不演彩蛋", partySetting.LocationType, "DuoAnchor_A", "DuoAnchor_B"));
				return;
			}
			m_DuoIdleA = value;
			m_DuoIdleB = value2;
			m_DuoIdleWorldPosA = transform.position;
			m_DuoIdleWorldPosB = transform2.position;
		}

		private void EvaluateDuoIdle()
		{
			if (m_DuoIdleA == null || m_DuoIdleB == null)
			{
				return;
			}
			if (m_DuoIdleA.State == PPPartyCharacterState.Idle && m_DuoIdleB.State == PPPartyCharacterState.Idle)
			{
				if (!m_DuoIdleA.IsInDuoIdle || !m_DuoIdleB.IsInDuoIdle)
				{
					m_DuoIdleA.EnterDuoIdle(m_DuoIdleWorldPosA);
					m_DuoIdleB.EnterDuoIdle(m_DuoIdleWorldPosB);
				}
			}
			else
			{
				m_DuoIdleA.ExitDuoIdle();
				m_DuoIdleB.ExitDuoIdle();
			}
		}

		private void SetupUI()
		{
			m_CanvasGroup.SetInteract(active: true, 1f);
			m_SpeedSlider.minValue = 0f;
			m_SpeedSlider.maxValue = 1f;
			m_SpeedSlider.onValueChanged.RemoveListener(HandleSpeedSliderChanged);
			m_SpeedSlider.onValueChanged.AddListener(HandleSpeedSliderChanged);
			ResetSpeedSliderToDefault();
			if (m_GaugeSlider != null)
			{
				m_GaugeSlider.minValue = 0f;
				m_GaugeSlider.maxValue = 1f;
			}
			UpdateGaugeUI();
			m_EndButton.ClearOnClick();
			m_EndButton.OnClick += EndParty;
			if (m_LeaveButton != null)
			{
				m_LeaveButton.ClearOnClick();
				m_LeaveButton.OnClick += HandleLeaveClicked;
			}
			else
			{
				PPLog.Error("[Party] PPPartyModeView 沒有指定離開鈕（m_LeaveButton），玩家將無法主動離開對象");
			}
			if (m_ClimaxButton != null)
			{
				m_ClimaxButton.ClearOnClick();
				m_ClimaxButton.OnClick += HandleClimaxClicked;
			}
			else
			{
				PPLog.Error("[Party] PPPartyModeView 沒有指定射精鈕（m_ClimaxButton），量表滿了也無法射精");
			}
			ClearPositionButtons();
			SetControlPanelVisible(visible: false);
			UpdateModeButtons();
		}

		private void UpdateModeButtons()
		{
			bool flag = m_ActiveCharacter != null;
			if (m_EndButton != null)
			{
				m_EndButton.gameObject.SetActive(!flag);
			}
			if (m_LeaveButton != null)
			{
				m_LeaveButton.gameObject.SetActive(flag);
				m_LeaveButton.interactable = !m_IsClimaxPlaying;
			}
			UpdateClimaxButton();
		}

		private void UpdateClimaxButton()
		{
			if (!(m_ClimaxButton == null))
			{
				m_ClimaxButton.gameObject.SetActive(m_ActiveCharacter != null);
				m_ClimaxButton.interactable = CanStartClimax();
			}
		}

		private void HandleSpeedSliderChanged(float value)
		{
			if (m_IsPartyActive && !m_IsClimaxPlaying && !(m_ActiveCharacter == null) && m_ActiveCharacter.State == PPPartyCharacterState.Active)
			{
				m_ActiveCharacter.SetAnimatorSpeed(GetCurrentAnimSpeed());
			}
		}

		private float GetCurrentAnimSpeed()
		{
			return m_Meta.GetAnimSpeed(m_SpeedSlider.normalizedValue);
		}

		private void ResetSpeedSliderToDefault()
		{
			m_SpeedSlider.SetValueWithoutNotify(m_Meta.GetDefaultSliderNormalizedValue());
		}

		private void UpdateGaugeUI()
		{
			if (m_GaugeSlider != null && m_Meta != null && m_Meta.GaugeMax > 0f)
			{
				m_GaugeSlider.value = m_Gauge / m_Meta.GaugeMax;
			}
		}

		private void SetControlPanelVisible(bool visible)
		{
			if (!(m_ControlPanelGroup == null))
			{
				m_ControlPanelGroup.SetInteract(visible, visible ? 1 : 0);
			}
		}

		private void SetControlPanelInteractable(bool interactable)
		{
			if (!(m_ControlPanelGroup == null))
			{
				m_ControlPanelGroup.interactable = interactable;
			}
		}

		private void SetAllCharactersClickable(bool clickable)
		{
			foreach (PPPartyCharacterView character in m_Characters)
			{
				character.SetClickable(clickable);
			}
		}

		private void RebuildPositionButtons()
		{
			ClearPositionButtons();
			if (m_ActiveCharacter == null)
			{
				return;
			}
			IReadOnlyList<PPPartyPositionSetting> positions = m_ActiveCharacter.Positions;
			bool flag = positions.Count > 1;
			if (m_PositionButtonContainer != null)
			{
				m_PositionButtonContainer.gameObject.SetActive(flag);
			}
			if (!flag)
			{
				return;
			}
			for (int i = 0; i < positions.Count; i++)
			{
				int positionIndex = i;
				PPPartyPositionButton pPPartyPositionButton = Object.Instantiate(m_PositionButtonPrefab, m_PositionButtonContainer);
				pPPartyPositionButton.Init(positions[i].Icon, () =>
				{
					HandlePositionClicked(positionIndex);
				});
				m_PositionButtons.Add(pPPartyPositionButton);
			}
			UpdatePositionButtonsSelection();
		}

		private void UpdatePositionButtonsSelection()
		{
			if (!(m_ActiveCharacter == null))
			{
				for (int i = 0; i < m_PositionButtons.Count; i++)
				{
					m_PositionButtons[i].SetSelected(i == m_ActiveCharacter.CurrentPositionIndex);
				}
			}
		}

		private void SetPositionButtonsEmphasis(bool emphasis)
		{
			foreach (PPPartyPositionButton positionButton in m_PositionButtons)
			{
				positionButton.SetEmphasis(emphasis);
			}
		}

		private void ClearPositionButtons()
		{
			foreach (PPPartyPositionButton positionButton in m_PositionButtons)
			{
				if (positionButton != null)
				{
					Object.Destroy(positionButton.gameObject);
				}
			}
			m_PositionButtons.Clear();
		}

		private void KillGaugeDrainTween()
		{
			if (m_GaugeDrainTween != null && m_GaugeDrainTween.IsActive())
			{
				m_GaugeDrainTween.Kill();
			}
			m_GaugeDrainTween = null;
		}
	}
}
