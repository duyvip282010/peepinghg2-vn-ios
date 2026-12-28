using System;
using System.Collections.Generic;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FMOD.Studio;
using FMODUnity;
using LuXuan.DialogueSystem;
using PeepingHG2.Character;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using PeepingHG2.ScriptableObjects;
using PeepingHG2.View;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Video;

namespace PeepingHG2
{
	public class PPNodeAction : Singleton<PPNodeAction>
	{
		private CancellationTokenSource m_MissionCts;

		private bool HasMainApp => Singleton<PPMainApplication>.Instance != null;

		private PPGalleryReplayAudio GalleryReplayAudio
		{
			get
			{
				if (!(Singleton<PPGalleryApplication>.Instance != null))
				{
					return null;
				}
				return Singleton<PPGalleryApplication>.Instance.ReplayAudio;
			}
		}

		public bool IsMissionRunning { get; private set; }

		public void DelayAction(PPSimpleEvent onComplete)
		{
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			sequence.AppendInterval(Time.deltaTime);
			sequence.AppendCallback(() =>
			{
				onComplete?.Invoke();
			});
			sequence.Play();
		}

		public void ShowTempAction(string actionDesc, PPSimpleEvent onComplete = null)
		{
			PPTempActionView.Instance.Show(actionDesc, onComplete);
		}

		public void UpdateEventId(string eventId)
		{
			if (HasMainApp)
			{
				Singleton<PPMainApplication>.Instance.StoryManager.UpdateCurrentStoryModelByEventId(eventId);
			}
		}

		public void AddCondition(string conditionId)
		{
			if (!HasMainApp)
			{
				GalleryReplayAudio?.AddCondition(conditionId);
			}
			else
			{
				Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId(conditionId);
			}
		}

		public bool HasCondition(string[] conditionIdList)
		{
			if (!HasMainApp)
			{
				return false;
			}
			foreach (string conditionId in conditionIdList)
			{
				if (!Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(conditionId))
				{
					return false;
				}
			}
			return true;
		}

		public bool HasAnyCondition(string[] conditionIdList)
		{
			if (!HasMainApp)
			{
				return false;
			}
			foreach (string conditionId in conditionIdList)
			{
				if (Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(conditionId))
				{
					return true;
				}
			}
			return false;
		}

		public void RemoveCondition(string conditionId)
		{
			if (!HasMainApp)
			{
				GalleryReplayAudio?.RemoveCondition(conditionId);
			}
			else
			{
				Singleton<PPMainApplication>.Instance.StoryManager.RemoveCompletedConditionId(conditionId);
			}
		}

		public void HideDialogueUI(Action onFinish)
		{
			Singleton<PPCoreApplication>.Instance.DialogueService.HideDialogueUI(checkIfShowed: false, instant: false, onFinish);
		}

		public void ShowPageView(PPNodePageType pageType, PPSimpleEvent onComplete = null)
		{
			switch (pageType)
			{
			case PPNodePageType.Contract:
				PPPage.Instance.ShowContract(onComplete);
				break;
			case PPNodePageType.Elevator:
				PPPage.Instance.ShowElevator(onComplete);
				break;
			case PPNodePageType.ForceTo3FElevator:
				PPPage.Instance.ShowForceTo3FElevator(null, null, hasCustomDuration: true, 3f);
				DelayAction(onComplete);
				break;
			case PPNodePageType.Computer:
				PPPage.Instance.ShowComputer();
				DelayAction(onComplete);
				break;
			case PPNodePageType.TutorialComputer:
				PPPage.Instance.ShowTutorialComputer();
				DelayAction(onComplete);
				break;
			case PPNodePageType.Shop:
				PPMenu.Instance.ShowShopMenu();
				DelayAction(onComplete);
				break;
			case PPNodePageType.SkillShop:
			{
				PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
				if (pPGameDesignConfig != null && !pPGameDesignConfig.EnableSkillShop)
				{
					DelayAction(onComplete);
					break;
				}
				PPMenu.Instance.ShowSkillTreeMenu();
				DelayAction(onComplete);
				break;
			}
			case PPNodePageType.ButtonShop:
				PPMenu.Instance.ShowButtonShopMenu();
				DelayAction(onComplete);
				break;
			case PPNodePageType.HintBag:
				PPMenu.Instance.ShowHintBagMenu();
				DelayAction(onComplete);
				break;
			case PPNodePageType.FridgeCalender:
				PPPage.Instance.ShowFridgeCalender();
				DelayAction(onComplete);
				break;
			case PPNodePageType.Plants:
				PPPage.Instance.ShowPlants();
				DelayAction(onComplete);
				break;
			case PPNodePageType.DigitalLock:
				PPPage.Instance.ShowDigitalLock();
				DelayAction(onComplete);
				break;
			case PPNodePageType.Diagnosis:
				PPPage.Instance.ShowDiagnosis(onComplete);
				break;
			case PPNodePageType.WaterCleanse:
				PPPage.Instance.ShowWaterCleanse(onComplete);
				break;
			case PPNodePageType.AnnComputer:
				PPPage.Instance.ShowComputer("AnnShimizu");
				DelayAction(onComplete);
				break;
			case PPNodePageType.RinComputer:
				PPPage.Instance.ShowComputer("RinNakano");
				DelayAction(onComplete);
				break;
			case PPNodePageType.ManagerComputer:
				PPPage.Instance.ShowComputer("ItsukiKimura");
				DelayAction(onComplete);
				break;
			case PPNodePageType.TingComputer:
				PPPage.Instance.ShowComputer("TingTing");
				DelayAction(onComplete);
				break;
			case PPNodePageType.IchikaComputer:
				PPPage.Instance.ShowComputer("IchikaTakahashi");
				DelayAction(onComplete);
				break;
			case PPNodePageType.RoomComputer:
				PPPage.Instance.ShowRoomComputer();
				DelayAction(onComplete);
				break;
			case PPNodePageType.AnnRoomComputer:
				PPPage.Instance.ShowRoomComputer("AnnShimizu");
				DelayAction(onComplete);
				break;
			case PPNodePageType.RinShower:
				PPMenu.Instance.ShowRinShowerMenu(onComplete);
				break;
			case PPNodePageType.WaterPump:
				PPPage.Instance.ShowPumpGame(isClickValveAutomatically: true);
				DelayAction(onComplete);
				break;
			case PPNodePageType.LaserPointer:
				PPPage.Instance.ShowLaserPointerGame(() =>
				{
					DelayAction(onComplete);
				});
				break;
			case PPNodePageType.ScaleButtonGame:
				PPPage.Instance.ShowScaleButtonGame(onComplete);
				break;
			case PPNodePageType.PerpetualMotionMachine:
				PPPage.Instance.ShowPerpetualMotionMachine();
				DelayAction(onComplete);
				break;
			case PPNodePageType.BuildingSurveillance:
				PPPage.Instance.ShowBuildingSurveillance(onComplete);
				break;
			case PPNodePageType.Block:
				PPPage.Instance.ShowBlock(onComplete);
				break;
			}
		}

		public void PlayInvestigationFusion(string mergedCharacterId, PPSimpleEvent onComplete = null)
		{
			PPMenu.Instance.ShowInvestigationFusionMenu(mergedCharacterId, onComplete);
		}

		public void ShowManual(string Id, int pageIndex = 0, PPSimpleEvent onComplete = null)
		{
			if (string.IsNullOrEmpty(Id) || PPMenu.Instance == null)
			{
				DelayAction(onComplete);
			}
			else
			{
				PPMenu.Instance.ShowManual(Id, isForce: true, onComplete, pageIndex);
			}
		}

		public void ShowPageView_Elevator(PPSimpleEvent onTeleportComplete = null, PPSimpleEvent onShowComplete = null, bool hasCustomDuration = false, float customDuration = 0.5f)
		{
			PPPage.Instance.ShowElevator(onTeleportComplete, onShowComplete, hasCustomDuration, customDuration);
		}

		public void HidePageView(PPSimpleEvent onComplete = null)
		{
			PPPage.Instance.HideCurrentPage();
			DelayAction(onComplete);
		}

		public void EnableDialogueVirtualCamera(Vector2 targetPosition)
		{
			CinemachineCamera dialogueVirtualCamera = Singleton<PPSceneFinder>.Instance.DialogueVirtualCamera;
			if (dialogueVirtualCamera != null)
			{
				dialogueVirtualCamera.transform.position = new Vector3(targetPosition.x, targetPosition.y, dialogueVirtualCamera.transform.position.z);
				dialogueVirtualCamera.gameObject.SetActive(value: true);
			}
		}

		public void DisableDialogueVirtualCamera()
		{
			CinemachineCamera dialogueVirtualCamera = Singleton<PPSceneFinder>.Instance.DialogueVirtualCamera;
			if (dialogueVirtualCamera != null)
			{
				dialogueVirtualCamera.gameObject.SetActive(value: false);
			}
		}

		public void MoveStoryCamera(PPNodeMoveData[] moveDataList, bool isBack, float backDuration, PPSimpleEvent onMoveComplete = null)
		{
			CinemachineCamera dialogueVirtualCamera = Singleton<PPSceneFinder>.Instance.DialogueVirtualCamera;
			if (dialogueVirtualCamera == null)
			{
				onMoveComplete?.Invoke();
				return;
			}
			PPCamera component = dialogueVirtualCamera.GetComponent<PPCamera>();
			if (component == null)
			{
				PPLog.Error("DialogueVirtualCamera 身上沒有 PPCamera 元件，無法執行移動鏡頭。");
				onMoveComplete?.Invoke();
			}
			else
			{
				component.DoMove(moveDataList, isBack, backDuration, onMoveComplete);
			}
		}

		public void MoveCamera(PPLocationType locationType, PPNodeMoveData[] moveDataList, bool isBack, float backDuration, PPSimpleEvent onMoveComplete = null)
		{
			if (!HasMainApp)
			{
				onMoveComplete?.Invoke();
			}
			else
			{
				Singleton<PPMainApplication>.Instance.InteractableManager.GetLocationCamera(locationType).DoMove(moveDataList, isBack, backDuration, onMoveComplete);
			}
		}

		public void ResetFollowCamera(PPLocationType locationType, PPSimpleEvent onResetComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onResetComplete);
				return;
			}
			Singleton<PPMainApplication>.Instance.GameManager.UpdateCurrentLocationType(locationType);
			Singleton<PPMainApplication>.Instance.InteractableManager.GetLocationCamera(locationType).ResetFollow();
			DelayAction(onResetComplete);
		}

		public float ShakeCamera(float amplitude, Vector2 direction, float fadeIn, float duration, float fadeOut)
		{
			return PPCameraShake.Play(amplitude, direction, fadeIn, duration, fadeOut);
		}

		public void MoveCharacter(PPNodeMoveData[] moveDataList, PPSimpleEvent onMoveComplete = null)
		{
			DelayAction(onMoveComplete);
		}

		public void GetUnderWear(DialogueActorId actorId, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onComplete);
			}
			else if (DialogueActorId.IsNullOrEmpty(actorId))
			{
				PPLog.Error("[PPNodeAction] GetUnderWear Failed: actorId is null or empty.");
				DelayAction(onComplete);
			}
			else
			{
				Singleton<PPMainApplication>.Instance.GameManager.GiveUnderwear(actorId.Id);
				DelayAction(onComplete);
			}
		}

		public void UpdateProtagonistDirection(CharacterView_Protagonist.ProtagonistFacingDirection direction, PPSimpleEvent onUpdateComplete = null)
		{
			if (HasMainApp)
			{
				Singleton<PPMainApplication>.Instance.InteractableManager.SetProtagonistDirection(direction);
				DelayAction(onUpdateComplete);
			}
		}

		public void UpdateProtagonistPosition(PPLocationType locationType, Vector2 position, string state = "idle")
		{
			if (HasMainApp)
			{
				Singleton<PPMainApplication>.Instance.InteractableManager.UpdateProtagonistPosition(locationType, position, state);
			}
		}

		public void HideCharacter(DialogueActorId actorId, PPSimpleEvent onHideComplete = null)
		{
			if (!HasMainApp)
			{
				onHideComplete?.Invoke();
				return;
			}
			PPInteractableObjModel interactableObjModel = Singleton<PPMainApplication>.Instance.InteractableManager.GetInteractableObjModel(actorId.Id);
			if (interactableObjModel == null)
			{
				PPLog.Error("角色 " + actorId.Id + " 不存在");
				return;
			}
			interactableObjModel.UpdateModelToHide();
			Singleton<PPMainApplication>.Instance.InteractableManager.ClearPosTags(actorId.Id);
			onHideComplete?.Invoke();
		}

		public void ShowProtagonist(PPSimpleEvent onShowComplete = null)
		{
			if (!HasMainApp)
			{
				onShowComplete?.Invoke();
				return;
			}
			Singleton<PPMainApplication>.Instance.InteractableManager.ShowProtagonist();
			onShowComplete?.Invoke();
		}

		public void ShowFullImg(Sprite sprite, PPSimpleEvent onShowComplete = null)
		{
			PPPage.Instance.ShowFullImg(sprite);
			onShowComplete?.Invoke();
		}

		public void ShowCGView(PPShowCharacterCGSetting cgSetting, bool isLooping, float duration, PPSimpleEvent onShowComplete = null)
		{
			HideDialogueUI(null);
			SetCGDialogueUIType();
			Singleton<PPCharacterCGView>.Instance.ShowCG(cgSetting, isLooping, duration, onShowComplete);
		}

		private void SetCGDialogueUIType()
		{
			DialogueUiType dialogueUIType = Singleton<PPCharacterCGView>.Instance.DialogueUIType;
			if (!DialogueUiType.IsNullOrEmpty(dialogueUIType))
			{
				Singleton<PPCoreApplication>.Instance.DialogueService.SetDialogueUIType(dialogueUIType);
			}
		}

		private void ResetDialogueUIType()
		{
			if (!DialogueUiType.IsNullOrEmpty(Singleton<PPCharacterCGView>.Instance.DialogueUIType))
			{
				Singleton<PPCoreApplication>.Instance.DialogueService.SetDialogueUIType(new DialogueUiType("Default"));
			}
		}

		public void StartPartyMode(string partyId, PPSimpleEvent onFinish = null)
		{
			if (Singleton<PPPartyModeView>.Instance == null)
			{
				PPLog.Error("[PPNodeAction] StartPartyMode 失敗：場景中沒有 PPPartyModeView");
				DelayAction(onFinish);
			}
			else
			{
				Singleton<PPPartyModeView>.Instance.StartParty(partyId, onFinish);
			}
		}

		public void StartFreeH(PPSimpleEvent onFinish = null, bool isRepeatable = false, string cgId = null, int startPosition = 0)
		{
			PPCharacterCGView instance = Singleton<PPCharacterCGView>.Instance;
			if (startPosition != 0 && !string.IsNullOrEmpty(cgId) && instance.CurrentCGId != cgId)
			{
				PPLog.Warning("[FreeH] 節點設定的 CG 是 " + cgId + "，目前開著的是 " + instance.CurrentCGId + "，起始體位不套用，從第一個體位開始");
				startPosition = 0;
			}
			instance.StartFreeH(onFinish, isRepeatable, startPosition);
		}

		public bool ShowRematchPrompt(PPSimpleEvent onRematch, PPSimpleEvent onExit)
		{
			PPCharacterCGView instance = Singleton<PPCharacterCGView>.Instance;
			if (instance != null)
			{
				return instance.ShowRematchPrompt(onRematch, onExit);
			}
			return false;
		}

		public void PlayRematchTransition(PPSimpleEvent onBlack)
		{
			Singleton<PPTransitionView>.Instance.Show(() =>
			{
				Singleton<PPCharacterCGView>.Instance?.RestoreFreeHEntrySnapshot();
				onBlack?.Invoke();
			}, null);
		}

		public void StartDragH(PPSimpleEvent onFinish = null, PPSimpleEvent onRebound = null)
		{
			Singleton<PPCharacterCGView>.Instance.StartDragH(onFinish, onRebound);
		}

		public void PlayCGClimax(PPSimpleEvent onFinish = null)
		{
			Singleton<PPCharacterCGView>.Instance.PlayClimax(onFinish);
		}

		public int ResolveCGAnimationBranch(string cgId, List<PPCGAnimationBranch> branches)
		{
			PPCharacterCGView instance = Singleton<PPCharacterCGView>.Instance;
			if (instance == null || !instance.IsShowing)
			{
				if (!HasMainApp || !Singleton<PPMainApplication>.Instance.IsSkippingStory)
				{
					PPLog.Warning("[CGAnimationBranch] 目前沒有開著的 CG（節點設定 " + cgId + "），走「都不符合」");
				}
				return -1;
			}
			if (!string.IsNullOrEmpty(cgId) && instance.CurrentCGId != cgId)
			{
				PPLog.Warning("[CGAnimationBranch] 目前播的 CG 是 " + instance.CurrentCGId + "，不是節點設定的 " + cgId + "，走「都不符合」");
				return -1;
			}
			if (branches == null)
			{
				return -1;
			}
			for (int i = 0; i < branches.Count; i++)
			{
				PPCGAnimationBranch pPCGAnimationBranch = branches[i];
				if (pPCGAnimationBranch != null && instance.MatchesOutfitConditions(pPCGAnimationBranch.Outfits, pPCGAnimationBranch.OutfitVariants) && instance.MatchesTrackConditions(pPCGAnimationBranch.Conditions))
				{
					return i;
				}
			}
			return -1;
		}

		public void UpdateCGViewTimeScale(float toTimeScale, float duration, PPSimpleEvent onControlComplete = null)
		{
			Singleton<PPCharacterCGView>.Instance.UpdateAnimationSpeed(toTimeScale);
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			sequence.AppendInterval(duration);
			sequence.AppendCallback(() =>
			{
				onControlComplete?.Invoke();
			});
			sequence.Play();
		}

		public void UpdateCGViewAnim(string anim, PPSimpleEvent onControlComplete = null)
		{
		}

		public void HideCGView(PPSimpleEvent onHideComplete = null)
		{
			ResetDialogueUIType();
			HideDialogueUI(null);
			if (Singleton<PPSecondaryCGView>.Instance != null)
			{
				Singleton<PPSecondaryCGView>.Instance.Hide();
			}
			Singleton<PPCharacterCGView>.Instance.Hide(onHideComplete);
		}

		public void ShowSecondaryCGView(PPShowCharacterCGSetting cgSetting, bool isLooping, float scale, Vector2 offset, PPSecondaryCGTweenSetting tween, bool waitForTween, PPSimpleEvent onComplete = null, PPSecondaryCGMaskSetting mask = null, bool visible = true)
		{
			if (Singleton<PPSecondaryCGView>.Instance == null)
			{
				PPLog.Warning("[PPNodeAction] 略過開啟次要 HCG：場景中沒有 PPSecondaryCGView（cg-view prefab 的 cg-root-secondary）。");
				DelayAction(onComplete);
				return;
			}
			if (Singleton<PPCharacterCGView>.Instance == null || !Singleton<PPCharacterCGView>.Instance.IsShowing)
			{
				PPLog.Warning("[PPNodeAction] 開啟次要 HCG「" + cgSetting?.CGId + "」時主 HCG 沒有顯示，畫面上會看不到。");
			}
			if (waitForTween)
			{
				Singleton<PPSecondaryCGView>.Instance.Show(cgSetting, isLooping, scale, offset, tween, () =>
				{
					DelayAction(onComplete);
				}, mask, visible);
			}
			else
			{
				Singleton<PPSecondaryCGView>.Instance.Show(cgSetting, isLooping, scale, offset, tween, null, mask, visible);
				DelayAction(onComplete);
			}
		}

		public void SetSecondaryCGVisible(bool visible, float fadeDuration, bool waitForFade, PPSimpleEvent onComplete = null)
		{
			PPSecondaryCGView instance = Singleton<PPSecondaryCGView>.Instance;
			if (instance == null || !instance.IsShowing)
			{
				PPLog.Warning($"[PPNodeAction] 略過設定次要 HCG 顯示（{visible}）：次要 HCG 沒有開啟。");
				DelayAction(onComplete);
			}
			else if (waitForFade)
			{
				instance.SetVisible(visible, fadeDuration, () =>
				{
					DelayAction(onComplete);
				});
			}
			else
			{
				instance.SetVisible(visible, fadeDuration);
				DelayAction(onComplete);
			}
		}

		public void HideSecondaryCGView(PPSimpleEvent onHideComplete = null)
		{
			if (Singleton<PPSecondaryCGView>.Instance != null)
			{
				Singleton<PPSecondaryCGView>.Instance.Hide();
			}
			DelayAction(onHideComplete);
		}

		public void ShowItemShowcase(string showcaseId, float fadeInDuration)
		{
			if (Singleton<PPItemShowcaseView>.Instance == null)
			{
				PPLog.Error("[PPNodeAction] ShowItemShowcase 失敗：場景中沒有 PPItemShowcaseView");
			}
			else
			{
				Singleton<PPItemShowcaseView>.Instance.Show(showcaseId, fadeInDuration);
			}
		}

		public void HideItemShowcase(float fadeOutDuration)
		{
			if (!(Singleton<PPItemShowcaseView>.Instance == null))
			{
				Singleton<PPItemShowcaseView>.Instance.Hide(fadeOutDuration);
			}
		}

		public void WaitItemShowcaseClose(float fadeOutDuration, PPSimpleEvent onClosed)
		{
			if (Singleton<PPItemShowcaseView>.Instance == null)
			{
				onClosed?.Invoke();
			}
			else
			{
				Singleton<PPItemShowcaseView>.Instance.WaitForClose(fadeOutDuration, onClosed);
			}
		}

		public void CancelItemShowcaseWait()
		{
			if (!(Singleton<PPItemShowcaseView>.Instance == null))
			{
				Singleton<PPItemShowcaseView>.Instance.CancelWaitForClose();
			}
		}

		public void ClearItemShowcase()
		{
			if (!(Singleton<PPItemShowcaseView>.Instance == null))
			{
				Singleton<PPItemShowcaseView>.Instance.Clear();
			}
		}

		public void ShowComicPage(string comicId, float fadeInDuration)
		{
			if (Singleton<PPComicView>.Instance == null)
			{
				PPLog.Error("[PPNodeAction] ShowComicPage 失敗：場景中沒有 PPComicView");
			}
			else
			{
				Singleton<PPComicView>.Instance.Show(comicId, fadeInDuration);
			}
		}

		public float PlayComicPanel(string comicId, string panelId, bool closeOthers = false)
		{
			if (Singleton<PPComicView>.Instance == null)
			{
				PPLog.Error("[PPNodeAction] PlayComicPanel 失敗：場景中沒有 PPComicView");
				return -1f;
			}
			return Singleton<PPComicView>.Instance.PlayPanel(comicId, panelId, closeOthers);
		}

		public void CloseComicPanels(string comicId)
		{
			if (Singleton<PPComicView>.Instance == null)
			{
				PPLog.Error("[PPNodeAction] CloseComicPanels 失敗：場景中沒有 PPComicView");
			}
			else
			{
				Singleton<PPComicView>.Instance.CloseAllPanels(comicId);
			}
		}

		public void HideComicPage(float fadeOutDuration)
		{
			if (!(Singleton<PPComicView>.Instance == null))
			{
				Singleton<PPComicView>.Instance.Hide(fadeOutDuration);
			}
		}

		public void ClearComicPage()
		{
			if (!(Singleton<PPComicView>.Instance == null))
			{
				Singleton<PPComicView>.Instance.Clear();
			}
		}

		public void ShowDualCGView(PPDualCGSlotSetting slotA, PPDualCGSlotSetting slotB, float initialSplitRatio, PPSimpleEvent onComplete = null)
		{
			HideDialogueUI(null);
			DialogueUiType dialogueUIType = Singleton<PPDualCharacterCGView>.Instance.DialogueUIType;
			if (!DialogueUiType.IsNullOrEmpty(dialogueUIType))
			{
				Singleton<PPCoreApplication>.Instance.DialogueService.SetDialogueUIType(dialogueUIType);
			}
			Singleton<PPDualCharacterCGView>.Instance.ShowDualCG(slotA, slotB, initialSplitRatio);
			DelayAction(onComplete);
		}

		public void SetDualCGAnimation(PPDualCGSlot slot, string animation, bool isLoop, List<PPAnimationTrack> additionalAnimations = null, PPSimpleEvent onComplete = null)
		{
			Singleton<PPDualCharacterCGView>.Instance.SetAnimation(slot, animation, isLoop, additionalAnimations);
			DelayAction(onComplete);
		}

		public void AnimateDualCGSplit(float targetRatio, float duration, Ease ease, float? targetFocusA, float? targetFocusB, PPSimpleEvent onComplete = null)
		{
			Singleton<PPDualCharacterCGView>.Instance.AnimateSplit(targetRatio, duration, ease, targetFocusA, targetFocusB, onComplete);
		}

		public void AnimateDualCGTransform(PPDualCGSlot slot, bool scaleEnabled, float targetScale, float scaleDuration, bool moveEnabled, bool moveFromCurrent, Vector2 moveFrom, Vector2 moveTo, float moveDuration, Ease ease, PPSimpleEvent onComplete = null)
		{
			Singleton<PPDualCharacterCGView>.Instance.AnimateSlotTransform(slot, scaleEnabled, targetScale, scaleDuration, moveEnabled, moveFromCurrent, moveFrom, moveTo, moveDuration, ease, onComplete);
		}

		public void SetDualCGSliderVisible(bool visible, float initialValue = 0f, PPSimpleEvent onComplete = null)
		{
			Singleton<PPDualCharacterCGView>.Instance.SetSliderVisible(visible, initialValue);
			DelayAction(onComplete);
		}

		public void AnimateDualCGSlider(float targetValue, float duration, Ease ease, PPSimpleEvent onComplete = null, string startStateName = null, string endStateName = null)
		{
			Singleton<PPDualCharacterCGView>.Instance.AnimateSliderValue(targetValue, duration, ease, onComplete, startStateName, endStateName);
		}

		public void AnimateDualCGVotes(int startL, int endL, int startR, int endR, float duration)
		{
			Singleton<PPDualCharacterCGView>.Instance.AnimateVotes(startL, endL, startR, endR, duration);
		}

		public void HideDualCGView(PPSimpleEvent onComplete = null)
		{
			if (!DialogueUiType.IsNullOrEmpty(Singleton<PPDualCharacterCGView>.Instance.DialogueUIType))
			{
				Singleton<PPCoreApplication>.Instance.DialogueService.SetDialogueUIType(new DialogueUiType("Default"));
				HideDialogueUI(null);
			}
			Singleton<PPDualCharacterCGView>.Instance.Hide(onComplete);
		}

		public void ShowTransition(bool hasCustomDuration, float duration, PPSimpleEvent onPlayComplete = null)
		{
			Singleton<PPTransitionView>.Instance.Show(onPlayComplete, null, hasCustomDuration, duration);
		}

		public void OpenTransition(PPSimpleEvent onComplete = null)
		{
			Singleton<PPTransitionView>.Instance.Open(onComplete);
		}

		public void CloseTransition(PPSimpleEvent onComplete = null)
		{
			Singleton<PPTransitionView>.Instance.Close(onComplete);
		}

		private PPAudioManager GetAudioManager()
		{
			if (HasMainApp)
			{
				return Singleton<PPMainApplication>.Instance.AudioManager;
			}
			if (Singleton<PPGalleryApplication>.Instance != null)
			{
				return Singleton<PPGalleryApplication>.Instance.AudioManager;
			}
			return null;
		}

		public void PlayAudio(string eventPath, bool endWhenClipFinishes, float customEndDuration, PPSimpleEvent onPlayComplete = null)
		{
			PPAudioManager audioManager = GetAudioManager();
			if (audioManager == null)
			{
				DelayAction(onPlayComplete);
				return;
			}
			if (string.IsNullOrEmpty(eventPath))
			{
				PPLog.Warning("[PPNodeAction] 略過播放音效：節點沒有設定 FMOD 音效路徑。已直接推進到下一個節點。");
				DelayAction(onPlayComplete);
				return;
			}
			EventReference eventRef = RuntimeManager.PathToEventReference(eventPath);
			if (eventRef.IsNull)
			{
				PPLog.Warning("[PPNodeAction] 略過播放音效：找不到 FMOD event「" + eventPath + "」。 請確認路徑正確（含 event:/ 前綴）且 bank 已在 FMOD Studio build 過。已直接推進到下一個節點。");
				DelayAction(onPlayComplete);
				return;
			}
			EventInstance eventInstance = audioManager.CreateAudio(eventRef);
			if (!eventInstance.isValid())
			{
				PPLog.Warning("[PPNodeAction] 略過播放音效：無法建立「" + eventPath + "」的 event instance。已直接推進到下一個節點。");
				DelayAction(onPlayComplete);
				return;
			}
			eventInstance.start();
			float num = 0f;
			if (endWhenClipFinishes)
			{
				eventInstance.getDescription(out var description);
				description.getLength(out var length);
				num = (float)length / 1000f;
				if (length <= 0)
				{
					PPLog.Warning("[PPNodeAction]「" + eventPath + "」的 event 長度是 0（instrument 放在 Action Sheet 上、沒有 timeline），「依音檔長度結束」會立刻推進到下一個節點。 請在 FMOD Studio 把 instrument 移到 timeline 上，或改用「自訂結束時間」。");
				}
			}
			else if (customEndDuration > 0f)
			{
				num = customEndDuration;
			}
			eventInstance.release();
			if (num > 0f)
			{
				DG.Tweening.Sequence sequence = DOTween.Sequence();
				sequence.AppendInterval(num);
				sequence.AppendCallback(() =>
				{
					onPlayComplete?.Invoke();
				});
				sequence.Play();
			}
			else
			{
				DelayAction(onPlayComplete);
			}
		}

		public void JumpToTime(bool isSameTimeOfDay, PPTimeOfDay timeOfDay, bool isSameWeekday, PPWeekday weekday, PPSimpleEvent onJumpComplete = null)
		{
			if (!HasMainApp)
			{
				GalleryReplayAudio?.JumpToTime(!isSameTimeOfDay, timeOfDay, !isSameWeekday);
				DelayAction(onJumpComplete);
				return;
			}
			if (!isSameTimeOfDay)
			{
				Singleton<PPMainApplication>.Instance.GameTimeManager.JumpToTimeOfDay(timeOfDay);
			}
			if (!isSameWeekday)
			{
				Singleton<PPMainApplication>.Instance.GameTimeManager.JumpToWeekday(weekday);
			}
			DelayAction(onJumpComplete);
		}

		public void AdvanceTime(PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				GalleryReplayAudio?.AdvanceTime();
				DelayAction(onComplete);
			}
			else
			{
				Singleton<PPMainApplication>.Instance.GameTimeManager.AdvanceTime(ignoreGate: true);
				DelayAction(onComplete);
			}
		}

		public void AdvanceWeekday(PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				GalleryReplayAudio?.AdvanceWeekday();
				DelayAction(onComplete);
			}
			else
			{
				Singleton<PPMainApplication>.Instance.GameTimeManager.AdvanceWeekday(ignoreGate: true);
				DelayAction(onComplete);
			}
		}

		public void FinishElevatorHack(PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onComplete);
				return;
			}
			PPMainApplication app = Singleton<PPMainApplication>.Instance;
			PPGameManager gameManager = app.GameManager;
			PPLocationType pPLocationType = gameManager.ElevatorHackOriginLocation;
			if (pPLocationType == PPLocationType.None)
			{
				pPLocationType = gameManager.GameModel.CurrentLocationType;
				PPLog.Warning($"[Elevator] 電梯駭入收尾：沒有記到起始地點（這棵樹不是從電梯駭入開始的？），改用主角目前地點 {pPLocationType} 算樓層");
			}
			gameManager.ElevatorHackOriginLocation = PPLocationType.None;
			PPLocationType elevatorLandingLocation = pPLocationType.GetElevatorLandingLocation();
			PPLocationModel pPLocationModel = ((elevatorLandingLocation != PPLocationType.None) ? app.InteractableManager.GetLocationModel(elevatorLandingLocation) : null);
			if (pPLocationModel == null)
			{
				PPLog.Error($"[Elevator] 電梯駭入收尾：起始地點 {pPLocationType} 算不出電梯落點（{elevatorLandingLocation}），不傳送、只推進時段");
				AdvanceTimeForElevatorHack(app);
				DelayAction(onComplete);
				return;
			}
			Vector3 localPosition = pPLocationModel.EntranceTransform.localPosition;
			gameManager.TeleportToLocation(elevatorLandingLocation, localPosition, null, () =>
			{
				AdvanceTimeForElevatorHack(app);
				onComplete?.Invoke();
			});
		}

		private static void AdvanceTimeForElevatorHack(PPMainApplication app)
		{
			PPGameTimeManager gameTimeManager = app.GameTimeManager;
			if (gameTimeManager != null)
			{
				if (!gameTimeManager.CanAdvanceTime(out var failedStoryId))
				{
					PPLog.Warning("[Elevator] 電梯駭入收尾：時段推進被閘門擋下（" + failedStoryId + "），這次不推進");
				}
				else
				{
					gameTimeManager.AdvanceTime();
				}
			}
		}

		public void HideSpinePortrait(PPSimpleEvent onHideComplete = null)
		{
			Singleton<PPDialoguePortraitView>.Instance.Hide();
			onHideComplete?.Invoke();
		}

		public void ShowSpinePortrait(PPShowSpineSettingModel showSpineSettingModel, PPSimpleEvent onShowComplete = null)
		{
			Singleton<PPDialoguePortraitView>.Instance.Show(showSpineSettingModel);
			onShowComplete?.Invoke();
		}

		public void ShowBubble(string actorId, DialogueBubbleConfig config, PPSimpleEvent onComplete = null)
		{
			Singleton<DialogueBubbleManager>.Instance.ShowBubble(actorId, config);
			onComplete?.Invoke();
		}

		public void ShowTouchGame(DialogueActorId actorId, PPSimpleEvent onComplete = null)
		{
			PPPage.Instance.ShowTouchGame(actorId);
			DelayAction(onComplete);
		}

		public void GiveItem(string itemId, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onComplete);
				return;
			}
			Singleton<PPMainApplication>.Instance.GameManager.GiveStoryItem(itemId);
			DelayAction(onComplete);
		}

		public void TakeItem(string itemId, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onComplete);
				return;
			}
			Singleton<PPMainApplication>.Instance.GameManager.RemoveItem(itemId);
			DelayAction(onComplete);
		}

		public void GiveGold(int amount, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onComplete);
				return;
			}
			if (amount <= 0)
			{
				PPLog.Warning($"[PPNodeAction] GiveGold 金幣數量要填正數（目前 {amount}），略過");
			}
			else
			{
				ChangeGoldWithToast(amount);
			}
			DelayAction(onComplete);
		}

		public void TakeGold(int amount, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onComplete);
				return;
			}
			if (amount <= 0)
			{
				PPLog.Warning($"[PPNodeAction] TakeGold 金幣數量要填正數（目前 {amount}），略過");
			}
			else
			{
				ChangeGoldWithToast(-amount);
			}
			DelayAction(onComplete);
		}

		private void ChangeGoldWithToast(int signedAmount)
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			int gold = instance.GameManager.GameModel.Gold;
			instance.GameManager.UpdateGold(signedAmount);
			int num = instance.GameManager.GameModel.Gold - gold;
			if (num != 0)
			{
				instance.NotificationManager?.AddGoldToast(num);
			}
		}

		public void InstallObject(string installableId, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onComplete);
				return;
			}
			IPPInstallableView installable = Singleton<PPMainApplication>.Instance.InteractableManager.GetInstallable(installableId);
			if (installable == null)
			{
				PPLog.Error("[PPNodeAction] InstallObject 失敗：找不到已註冊的安裝物 " + installableId);
			}
			else
			{
				installable.InstallByDialogue();
			}
			DelayAction(onComplete);
		}

		public void PlayObjectAnimation(string targetId, string triggerName, PPSimpleEvent onComplete = null)
		{
			if (!PPStoryAnimationTarget.TryPlay(targetId, triggerName))
			{
				PPLog.Warning("[PPNodeAction] PlayObjectAnimation：找不到動畫目標 " + targetId + "，略過 trigger: " + triggerName);
			}
			DelayAction(onComplete);
		}

		public void Dwell(float duration, PPSimpleEvent onComplete = null)
		{
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			sequence.AppendInterval(duration);
			sequence.AppendCallback(() =>
			{
				onComplete?.Invoke();
			});
			sequence.Play();
		}

		public void SetPlayerControllable(bool controllable, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onComplete);
				return;
			}
			Singleton<PPMainApplication>.Instance.InteractableManager.SetPlayerControllable(controllable);
			DelayAction(onComplete);
		}

		public void PlayVideo(VideoClip clip, float fadeDuration, PPSimpleEvent onComplete = null)
		{
			VideoPlayer videoPlayer = Singleton<PPSceneFinder>.Instance.VideoPlayer;
			CanvasGroup videoCanvasGroup = Singleton<PPSceneFinder>.Instance.VideoCanvasGroup;
			if (videoPlayer == null || videoCanvasGroup == null)
			{
				PPLog.Error("PlayVideo 失敗：PPSceneFinder 找不到 VideoPlayer 或 VideoCanvasGroup");
				onComplete?.Invoke();
				return;
			}
			videoPlayer.clip = clip;
			videoPlayer.Play();
			videoCanvasGroup.DOFade(1f, fadeDuration).OnComplete(() =>
			{
				onComplete?.Invoke();
			});
		}

		public void StopVideo(float fadeDuration, PPSimpleEvent onComplete = null)
		{
			VideoPlayer videoPlayer = Singleton<PPSceneFinder>.Instance.VideoPlayer;
			CanvasGroup videoCanvasGroup = Singleton<PPSceneFinder>.Instance.VideoCanvasGroup;
			if (videoPlayer == null || videoCanvasGroup == null)
			{
				PPLog.Error("StopVideo 失敗：PPSceneFinder 找不到 VideoPlayer 或 VideoCanvasGroup");
				onComplete?.Invoke();
				return;
			}
			videoCanvasGroup.DOFade(0f, fadeDuration).OnComplete(() =>
			{
				videoPlayer.Stop();
				onComplete?.Invoke();
			});
		}

		public void SetShameValue(int Value, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				DelayAction(onComplete);
				return;
			}
			Singleton<PPMainApplication>.Instance.KeywordManager.SetShameValue(Value);
			DelayAction(onComplete);
		}

		private void SetMissionRunning(bool isRunning)
		{
			if (IsMissionRunning != isRunning)
			{
				IsMissionRunning = isRunning;
				if (Singleton<PPHUD>.Instance != null)
				{
					Singleton<PPHUD>.Instance.RefreshTimeAdvanceButtons();
					Singleton<PPHUD>.Instance.RefreshFastTravelButton();
				}
			}
		}

		public void StartMission(string targetConditionId, float duration, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp)
			{
				onComplete?.Invoke();
				return;
			}
			PPSaveLoadManager saveLoadManager = Singleton<PPMainApplication>.Instance.SaveLoadManager;
			if (saveLoadManager != null)
			{
				saveLoadManager.Save(0);
				saveLoadManager.CaptureRestorePoint();
				saveLoadManager.SetAutoSaveLocked(isLocked: true);
			}
			CancelMission();
			m_MissionCts = new CancellationTokenSource();
			SetMissionRunning(isRunning: true);
			MissionTimerAsync(targetConditionId, duration, m_MissionCts.Token).Forget();
			Singleton<PPHUD>.Instance.ShowMissionTimer();
			onComplete?.Invoke();
		}

		public void CancelMission()
		{
			if (m_MissionCts != null)
			{
				m_MissionCts.Cancel();
				m_MissionCts.Dispose();
				m_MissionCts = null;
				Singleton<PPHUD>.Instance.HideMissionTimer();
			}
			SetMissionRunning(isRunning: false);
		}

		public void ResetMagnets(string[] magnetIds, PPSimpleEvent onComplete = null)
		{
			if (!HasMainApp || magnetIds == null)
			{
				DelayAction(onComplete);
				return;
			}
			PPMagneticManager magneticManager = Singleton<PPMainApplication>.Instance.MagneticManager;
			foreach (string text in magnetIds)
			{
				if (!string.IsNullOrEmpty(text))
				{
					magneticManager.ResetToHome(text);
				}
			}
			DelayAction(onComplete);
		}

		public void AddAccessControlCard(PPSimpleEvent onComplete = null)
		{
			PPAccessControlView_Setting active = PPAccessControlView_Setting.Active;
			if (active == null)
			{
				PPLog.Warning("[PPNodeAction] AddAccessControlCard: access control setting view is not open, card not added.");
			}
			else
			{
				active.TryAddCardFromStory();
			}
			DelayAction(onComplete);
		}

		public void UnlockGallery(string galleryId, PPSimpleEvent onComplete = null)
		{
			if (string.IsNullOrEmpty(galleryId))
			{
				DelayAction(onComplete);
				return;
			}
			SaveService_Gallery gallerySave = Singleton<PPRootApplication>.Instance.GallerySave;
			bool flag = !gallerySave.IsUnlocked(galleryId);
			gallerySave.UnlockGallery(galleryId);
			if (flag && HasMainApp)
			{
				Singleton<PPMainApplication>.Instance.NotificationManager.AddGalleryUnlockedToast();
			}
			DelayAction(onComplete);
		}

		public void UnlockGalleries(IEnumerable<string> galleryIds)
		{
			if (galleryIds == null)
			{
				return;
			}
			SaveService_Gallery gallerySave = Singleton<PPRootApplication>.Instance.GallerySave;
			List<string> list = new List<string>();
			bool flag = false;
			foreach (string galleryId in galleryIds)
			{
				if (!string.IsNullOrEmpty(galleryId) && !list.Contains(galleryId))
				{
					list.Add(galleryId);
					if (!gallerySave.IsUnlocked(galleryId))
					{
						flag = true;
					}
				}
			}
			if (list.Count != 0)
			{
				gallerySave.UnlockGalleries(list);
				if (flag && HasMainApp)
				{
					Singleton<PPMainApplication>.Instance.NotificationManager.AddGalleryUnlockedToast();
				}
			}
		}

		public void UnlockAchievement(string apiName)
		{
			if (HasMainApp)
			{
				Singleton<PPMainApplication>.Instance.AchievementManager?.UnlockFromStory(apiName);
			}
		}

		public void OpenSingleMonitor(string monitorId, PPSimpleEvent onComplete = null)
		{
			PPPage.Instance.ShowSingleMonitor(monitorId, onComplete);
			DelayAction(onComplete);
		}

		public void CloseSingleMonitor(PPSimpleEvent onComplete = null)
		{
			if (PPPage.Instance.CurrentPage is PPMonitorSingleView pPMonitorSingleView)
			{
				pPMonitorSingleView.ForceClose();
			}
			else if (HasMainApp && Singleton<PPMainApplication>.Instance.IsMonitorActive)
			{
				Singleton<PPMainApplication>.Instance.MonitorManager?.ExitMonitorMode();
			}
			onComplete?.Invoke();
		}

		private async UniTaskVoid MissionTimerAsync(string targetConditionId, float duration, CancellationToken token)
		{
			float remainingTime = duration;
			PPStoryManager storyManager = Singleton<PPMainApplication>.Instance.StoryManager;
			try
			{
				while (remainingTime > 0f)
				{
					if (storyManager.HasCompletedConditionId(targetConditionId))
					{
						Singleton<PPMainApplication>.Instance.SaveLoadManager.SetAutoSaveLocked(isLocked: false);
						Singleton<PPHUD>.Instance.HideMissionTimer();
						return;
					}
					Singleton<PPHUD>.Instance.UpdateMissionTimer(remainingTime);
					await UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
					remainingTime--;
				}
				Singleton<PPHUD>.Instance.UpdateMissionTimer(0f);
				Singleton<PPMainApplication>.Instance.StartDialogue("0_Ann_Secure_Fail_Rewind", () =>
				{
					Singleton<PPMainApplication>.Instance.SaveLoadManager.LoadRestorePoint();
					Singleton<PPHUD>.Instance.HideMissionTimer();
				});
			}
			catch (OperationCanceledException)
			{
				Singleton<PPHUD>.Instance.HideMissionTimer();
			}
			finally
			{
				SetMissionRunning(isRunning: false);
			}
		}
	}
}
