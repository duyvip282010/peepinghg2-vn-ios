using System;
using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace PeepingHG2.View.LaserPointerGame
{
	public class PPPageView_LaserPointerGame : PPPageViewBase
	{
		[Header("3D Setup")]
		[SerializeField]
		private RawImage m_3DSceneDisplay;

		[Header("Game Config")]
		[SerializeField]
		private LocalizeStringEvent m_CommandTextEvent;

		[SerializeField]
		private float m_PreheatDuration = 2f;

		[SerializeField]
		private int[] m_TargetSequence = new int[2] { 0, 3 };

		[Header("Feedback Text")]
		[SerializeField]
		private LocalizedString m_InvalidText;

		[SerializeField]
		private LocalizedString m_SuccessText;

		[SerializeField]
		private EventReference m_CatSound;

		[Header("SFX")]
		[Tooltip("整組序列按對、顯示成功文字的瞬間播放（成功 timeline 開始前）。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_Success;

		private Canvas m_Canvas;

		private bool m_IsTriggering;

		private int m_CurrentHoveredButton = -1;

		private float m_PreheatTimer;

		private int m_CurrentSequenceIndex;

		private int m_PendingButtonIndex = -1;

		private bool m_HasProcessedImpact;

		private PPLaserPointerGameContext m_Context;

		private UnityEngine.Camera m_3DCamera;

		private GameObject m_LaserBeam3D;

		private Transform m_LaserSource;

		private LayerMask m_BlockingLayer;

		private List<PPLaserButton> m_Buttons;

		private PlayableDirector m_LaserDirector;

		private PlayableAsset m_SuccessTimeline;

		private Animator m_CatAnimator;

		private PPLaserCatLookAt m_LookAtComponent;

		private Transform m_LookAtTarget;

		private Vector3 m_LookAtOffset;

		private float m_MinLookAtDistance;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			m_Canvas = GetComponentInParent<Canvas>();
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			if (instance != null && instance.LaserGameContext == null)
			{
				instance.LaserGameContext = ((PPLaserPointerGameContext.Current != null) ? PPLaserPointerGameContext.Current : UnityEngine.Object.FindFirstObjectByType<PPLaserPointerGameContext>(FindObjectsInactive.Include));
				if (instance.LaserGameContext == null)
				{
					PPLog.Error("[PPPageView_LaserPointerGame] 找不到 PPLaserPointerGameContext：3D 場景 Rin_Room_LaserGame 沒有載入？（要從 PPPage.ShowLaserPointerGame 開頁，它會先用 PPLaserSceneLoader 載入；並檢查 Addressables）");
				}
			}
			if (instance != null && instance.LaserGameContext != null)
			{
				m_Context = instance.LaserGameContext;
				PPLaserPointerGameContext context = m_Context;
				m_3DCamera = context.Laser3DCamera;
				m_LaserBeam3D = context.LaserBeam3D;
				m_LaserSource = context.LaserSource;
				m_BlockingLayer = context.LaserBlockingLayer;
				m_LookAtOffset = context.LookAtOffset;
				m_MinLookAtDistance = context.MinLookAtDistance;
				m_Buttons = context.LaserButtons;
				m_LaserDirector = context.LaserPlayableDirector;
				m_SuccessTimeline = context.LaserSuccessTimeline;
				m_CatAnimator = context.LaserCatAnimator;
				m_LookAtComponent = context.LookAtComponent;
				m_LookAtTarget = context.LookAtTarget;
				if (m_LookAtComponent != null)
				{
					m_LookAtComponent.ForceSetPosition(context.DefaultLookAtPos);
					m_LookAtComponent.MinDistance = m_MinLookAtDistance;
					m_LookAtComponent.IsLaserActive = false;
				}
				instance.OnLaserButtonImpact = (Action)Delegate.Combine(instance.OnLaserButtonImpact, new Action(HandleImpactSignal));
				instance.OnLaserUnlock = (Action)Delegate.Combine(instance.OnLaserUnlock, new Action(HandleUnlockSignal));
				RebindSignalReceivers(instance);
				m_Context.SetActive(isActive: true);
			}
			if (m_LaserBeam3D != null)
			{
				m_LaserBeam3D.SetActive(value: false);
			}
			if (m_Buttons != null)
			{
				foreach (PPLaserButton button in m_Buttons)
				{
					if (button != null)
					{
						button.OnHoverEnter = HandleButtonHoverEnter;
						button.OnHoverExit = HandleButtonHoverExit;
					}
				}
			}
			ResetToIdle();
		}

		private void RebindSignalReceivers(PPSceneFinder sceneFinder)
		{
			HashSet<SignalReceiver> hashSet = new HashSet<SignalReceiver>(m_Context.GetComponentsInChildren<SignalReceiver>(includeInactive: true));
			if (m_LaserDirector != null && m_Buttons != null)
			{
				foreach (PPLaserButton button in m_Buttons)
				{
					if (!(button == null))
					{
						CollectReceiversFromTimeline(button.JumpTimeline, hashSet);
					}
				}
				CollectReceiversFromTimeline(m_SuccessTimeline, hashSet);
			}
			foreach (SignalReceiver item in hashSet)
			{
				int num = item.Count();
				for (int i = 0; i < num; i++)
				{
					UnityEvent reactionAtIndex = item.GetReactionAtIndex(i);
					if (reactionAtIndex == null)
					{
						continue;
					}
					int persistentEventCount = reactionAtIndex.GetPersistentEventCount();
					for (int j = 0; j < persistentEventCount; j++)
					{
						if (!(reactionAtIndex.GetPersistentTarget(j) != null))
						{
							string persistentMethodName = reactionAtIndex.GetPersistentMethodName(j);
							if (persistentMethodName == "TriggerLaserButtonImpact")
							{
								reactionAtIndex.RemoveListener(sceneFinder.TriggerLaserButtonImpact);
								reactionAtIndex.AddListener(sceneFinder.TriggerLaserButtonImpact);
							}
							else if (persistentMethodName == "TriggerLaserUnlock")
							{
								reactionAtIndex.RemoveListener(sceneFinder.TriggerLaserUnlock);
								reactionAtIndex.AddListener(sceneFinder.TriggerLaserUnlock);
							}
						}
					}
				}
			}
		}

		private void CollectReceiversFromTimeline(PlayableAsset timeline, HashSet<SignalReceiver> receivers)
		{
			if (timeline == null)
			{
				return;
			}
			foreach (PlayableBinding output in timeline.outputs)
			{
				if (output.sourceObject == null)
				{
					continue;
				}
				UnityEngine.Object genericBinding = m_LaserDirector.GetGenericBinding(output.sourceObject);
				GameObject gameObject = genericBinding as GameObject;
				if (gameObject == null && genericBinding is Component component)
				{
					gameObject = component.gameObject;
				}
				if (!(gameObject == null))
				{
					SignalReceiver[] components = gameObject.GetComponents<SignalReceiver>();
					foreach (SignalReceiver item in components)
					{
						receivers.Add(item);
					}
				}
			}
		}

		protected override void OnAfterClosed()
		{
			base.OnAfterClosed();
			if (m_Context != null)
			{
				m_Context.SetActive(isActive: false);
			}
			PPLaserSceneLoader.Unload();
		}

		protected override void OnDestroy()
		{
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			if (instance != null)
			{
				instance.OnLaserButtonImpact = (Action)Delegate.Remove(instance.OnLaserButtonImpact, new Action(HandleImpactSignal));
				instance.OnLaserUnlock = (Action)Delegate.Remove(instance.OnLaserUnlock, new Action(HandleUnlockSignal));
			}
			if (m_Context != null)
			{
				m_Context.SetActive(isActive: false);
			}
			PPLaserSceneLoader.Unload();
			base.OnDestroy();
		}

		private void ResetToIdle()
		{
			m_IsTriggering = false;
			m_PendingButtonIndex = -1;
			m_HasProcessedImpact = false;
			m_PreheatTimer = 0f;
			if (m_CommandTextEvent != null)
			{
				m_CommandTextEvent.StringReference = null;
				m_CommandTextEvent.RefreshString();
			}
			m_CatAnimator.SetBool("Preheating", value: false);
			if (m_LookAtComponent != null)
			{
				m_LookAtComponent.Weight = 1f;
			}
		}

		private void Update()
		{
			if (!m_IsTriggering || !m_HasProcessedImpact)
			{
				HandleLaserInput();
			}
			if (!m_IsTriggering)
			{
				HandlePreheatLogic();
			}
		}

		private void HandleLaserInput()
		{
			if (!PPPointerUtil.HasPointer || m_LaserBeam3D == null)
			{
				return;
			}
			bool isPressed = PPPointerUtil.IsPrimaryPressed;
			if (m_LookAtComponent != null)
			{
				m_LookAtComponent.IsLaserActive = isPressed;
			}
			bool value = ((m_LookAtComponent != null) ? m_LookAtComponent.IsTargetValid : isPressed);
			m_CatAnimator.SetBool("Preheating", value);
			if (isPressed)
			{
				if (!m_LaserBeam3D.activeSelf)
				{
					m_LaserBeam3D.SetActive(value: true);
				}
				UpdateLaserTransformation(m_IsTriggering);
			}
			else if (m_LaserBeam3D.activeSelf)
			{
				m_LaserBeam3D.SetActive(value: false);
				HandleButtonHoverExit();
			}
		}

		private void HandlePreheatLogic()
		{
			if ((m_LookAtComponent == null || m_LookAtComponent.IsTargetValid) && m_LaserBeam3D != null && m_LaserBeam3D.activeSelf && m_CurrentHoveredButton != -1)
			{
				m_PreheatTimer += Time.deltaTime;
				if (m_PreheatTimer >= m_PreheatDuration)
				{
					TriggerButton(m_CurrentHoveredButton).Forget();
				}
			}
			else
			{
				m_PreheatTimer = 0f;
			}
		}

		private void HandleButtonHoverEnter(int index)
		{
			m_CurrentHoveredButton = index;
		}

		private void HandleButtonHoverExit()
		{
			m_CurrentHoveredButton = -1;
			m_PreheatTimer = 0f;
		}

		private async UniTask PlayTimeline(PlayableAsset asset)
		{
			if (!(m_LaserDirector == null) && !(asset == null))
			{
				m_LaserDirector.playableAsset = asset;
				m_LaserDirector.Play();
				await UniTask.WaitUntil(() => m_LaserDirector.state != PlayState.Playing, PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy());
			}
		}

		private void HandleImpactSignal()
		{
			if (m_IsTriggering && !m_HasProcessedImpact)
			{
				m_HasProcessedImpact = true;
				if (m_LaserBeam3D != null)
				{
					m_LaserBeam3D.SetActive(value: false);
				}
				ProcessButtonLogic(m_PendingButtonIndex).Forget();
				m_CatAnimator.SetBool("Preheating", value: false);
			}
		}

		private void HandleUnlockSignal()
		{
			if (m_IsTriggering)
			{
				UnlockInteraction();
			}
		}

		private void UnlockInteraction()
		{
			m_IsTriggering = false;
			m_PendingButtonIndex = -1;
			m_HasProcessedImpact = false;
			if (m_LookAtComponent != null)
			{
				m_LookAtComponent.Weight = 1f;
			}
			HandleLaserInput();
		}

		private async UniTaskVoid TriggerButton(int buttonIndex)
		{
			if (m_IsTriggering)
			{
				return;
			}
			m_IsTriggering = true;
			m_PendingButtonIndex = buttonIndex;
			m_HasProcessedImpact = false;
			if (m_LookAtComponent != null)
			{
				m_LookAtComponent.Weight = 0f;
			}
			m_CatAnimator.SetBool("Preheating", value: false);
			PPLaserButton pPLaserButton = m_Buttons?.Find((PPLaserButton b) => b.ButtonIndex == buttonIndex);
			if (pPLaserButton != null && pPLaserButton.JumpTimeline != null)
			{
				await PlayTimeline(pPLaserButton.JumpTimeline);
				if (m_IsTriggering)
				{
					UnlockInteraction();
					ResetToIdle();
				}
			}
			else
			{
				m_CatAnimator.SetTrigger($"Button_{buttonIndex}");
				await UniTask.Delay(500);
				await ProcessButtonLogic(buttonIndex);
				await UniTask.Delay(1000);
				UnlockInteraction();
				ResetToIdle();
			}
		}

		private async UniTask ProcessButtonLogic(int buttonIndex)
		{
			PPLaserButton pPLaserButton = m_Buttons?.Find((PPLaserButton b) => b != null && b.ButtonIndex == buttonIndex);
			if (pPLaserButton != null)
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(pPLaserButton.PressSfx);
			}
			bool flag = false;
			if (m_TargetSequence != null && m_CurrentSequenceIndex < m_TargetSequence.Length)
			{
				if (buttonIndex == m_TargetSequence[m_CurrentSequenceIndex])
				{
					m_CurrentSequenceIndex++;
					flag = true;
				}
				else if (buttonIndex == m_TargetSequence[0])
				{
					m_CurrentSequenceIndex = 1;
					flag = true;
				}
				else
				{
					m_CurrentSequenceIndex = 0;
				}
			}
			if (m_CommandTextEvent == null)
			{
				return;
			}
			if (flag)
			{
				if (m_CurrentSequenceIndex >= m_TargetSequence.Length)
				{
					m_CommandTextEvent.StringReference = m_SuccessText;
					m_CommandTextEvent.RefreshString();
					Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(m_SfxRef_Success);
					if (m_SuccessTimeline != null)
					{
						await PlayTimeline(m_SuccessTimeline);
					}
					else
					{
						m_CatAnimator.SetTrigger("CheckSuccess");
						await UniTask.Delay(4000);
					}
					Singleton<PPMainApplication>.Instance.StartDialogue("1_pet_button_success");
					OnCancel();
				}
				else
				{
					ShowButtonLabel(buttonIndex);
				}
			}
			else
			{
				ShowButtonLabel(buttonIndex);
			}
		}

		private void ShowButtonLabel(int buttonIndex)
		{
			PPLaserButton pPLaserButton = m_Buttons?.Find((PPLaserButton b) => b.ButtonIndex == buttonIndex);
			if (pPLaserButton != null)
			{
				m_CommandTextEvent.StringReference = pPLaserButton.ButtonLabel;
				m_CommandTextEvent.RefreshString();
			}
		}

		private void UpdateLaserTransformation(bool skipButtonDetection = false)
		{
			if (m_3DCamera == null || m_3DSceneDisplay == null || m_LaserBeam3D == null || m_LaserSource == null)
			{
				return;
			}
			RectTransform rectTransform = m_3DSceneDisplay.rectTransform;
			Vector2 screenPoint = PPPointerUtil.GetPointerScreenPosition();
			UnityEngine.Camera cam = ((m_Canvas != null && m_Canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : m_Canvas.worldCamera);
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, cam, out var localPoint))
			{
				return;
			}
			float x = (localPoint.x - rectTransform.rect.x) / rectTransform.rect.width;
			float y = (localPoint.y - rectTransform.rect.y) / rectTransform.rect.height;
			if (!Physics.Raycast(m_3DCamera.ViewportPointToRay(new Vector3(x, y, 0f)), out var hitInfo, 1000f, m_BlockingLayer))
			{
				return;
			}
			Vector3 point = hitInfo.point;
			Vector3 position = m_LaserSource.position;
			Vector3 normalized = (point - position).normalized;
			float num = Vector3.Distance(position, point);
			if (!Physics.Raycast(new Ray(position, normalized), out var hitInfo2, num + 0.1f, m_BlockingLayer))
			{
				return;
			}
			Vector3 point2 = hitInfo2.point;
			m_LaserBeam3D.transform.position = point2;
			m_LaserBeam3D.transform.LookAt(position);
			bool isOccluded = false;
			if (m_CatAnimator != null)
			{
				isOccluded = hitInfo2.collider.transform.IsChildOf(m_CatAnimator.transform);
			}
			if (m_LookAtComponent != null)
			{
				m_LookAtComponent.IsOccluded = isOccluded;
			}
			float z = Vector3.Distance(position, point2);
			m_LaserBeam3D.transform.localScale = new Vector3(m_LaserBeam3D.transform.localScale.x, m_LaserBeam3D.transform.localScale.y, z);
			if (m_LookAtTarget != null && (!m_IsTriggering || !m_HasProcessedImpact))
			{
				m_LookAtTarget.position = point + m_LookAtOffset;
			}
			if (skipButtonDetection)
			{
				return;
			}
			PPLaserButton componentInParent = hitInfo2.collider.GetComponentInParent<PPLaserButton>();
			if (componentInParent != null)
			{
				if (m_CurrentHoveredButton != componentInParent.ButtonIndex)
				{
					HandleButtonHoverEnter(componentInParent.ButtonIndex);
				}
			}
			else if (m_CurrentHoveredButton != -1)
			{
				HandleButtonHoverExit();
			}
		}
	}
}
