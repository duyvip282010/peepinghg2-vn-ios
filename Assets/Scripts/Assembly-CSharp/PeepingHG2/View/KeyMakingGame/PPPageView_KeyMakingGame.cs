using System.Collections.Generic;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PeepingHG2.View.KeyMakingGame
{
	public class PPPageView_KeyMakingGame : PPPageViewBase, IPPKeyToolViewDelegate, IPPKeyToolHomeDelegate, IPPKeyCuttingZoneDelegate
	{
		[Header("Tools")]
		[SerializeField]
		private KeyToolView[] m_Tools;

		[SerializeField]
		private KeyToolHome[] m_ToolHomes;

		[Tooltip("工具浮動時所掛載的容器：需鋪滿遊戲區、錨點 0,0~1,1、樞紐 0.5,0.5，並排在鑰匙之上")]
		[SerializeField]
		private RectTransform m_ToolLayer;

		[Header("Key Management")]
		[SerializeField]
		private MaterialKeyView m_KeyPrefab;

		[SerializeField]
		private Transform m_KeyContainer;

		[SerializeField]
		private float m_AnimationDuration = 0.5f;

		[SerializeField]
		private float m_PickupGraceWindow = 0.2f;

		[Header("Checking")]
		[SerializeField]
		private Animator m_ReferenceKeyAnim;

		[SerializeField]
		private float m_CheckDuration = 1.5f;

		[SerializeField]
		private KeyMakingLevelData m_LevelData;

		[Header("Visual Feedback")]
		[SerializeField]
		private GameObject[] m_FXVariants;

		[SerializeField]
		private Transform m_FXContainer;

		[SerializeField]
		private float m_FXDuration = 1f;

		[Header("SFX_Path")]
		[SerializeField]
		private EventReference sfxRef_Cut;

		[SerializeField]
		private EventReference sfxRef_Swap;

		[SerializeField]
		private EventReference sfxRef_Pickup;

		[Tooltip("開始比對鑰匙（按住右鍵、CheckEnter 動畫觸發）時播放")]
		[SerializeField]
		private EventReference sfxRef_Check;

		private KeyToolView m_CurrentTool;

		private MaterialKeyView m_CurrentKey;

		private bool m_IsSnapping;

		private RectTransform m_SnapZoneRect;

		private float m_SnapZoneOffset;

		private Canvas m_Canvas;

		private bool m_IsInputLocked;

		private CancellationTokenSource m_CheckCTS;

		private bool m_IsChecking;

		private float m_PickupTime;

		private Dictionary<int, Queue<GameObject>> m_FXPools = new Dictionary<int, Queue<GameObject>>();

		private UnityEngine.Camera UiCam
		{
			get
			{
				if (!(m_Canvas != null) || m_Canvas.renderMode != RenderMode.ScreenSpaceOverlay)
				{
					return m_Canvas.worldCamera;
				}
				return null;
			}
		}

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			m_Canvas = GetComponentInParent<Canvas>();
			KeyToolView[] tools = m_Tools;
			for (int i = 0; i < tools.Length; i++)
			{
				tools[i].Init(this);
			}
			KeyToolHome[] toolHomes = m_ToolHomes;
			for (int i = 0; i < toolHomes.Length; i++)
			{
				toolHomes[i].Init(this);
			}
			ResetMaterialKey().Forget();
		}

		public void HandleOnResetClick()
		{
			Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Swap);
			ResetMaterialKey().Forget();
		}

		public async UniTaskVoid ResetMaterialKey()
		{
			if (m_IsInputLocked)
			{
				return;
			}
			m_IsInputLocked = true;
			if (m_IsChecking)
			{
				StopChecking();
			}
			DropTool();
			if (m_CurrentKey != null)
			{
				if (m_CurrentKey.Animator != null)
				{
					m_CurrentKey.Animator.enabled = true;
				}
				m_CurrentKey.PlayDiscard();
				Object.Destroy(m_CurrentKey.gameObject, m_AnimationDuration + 0.1f);
				m_CurrentKey = null;
			}
			MaterialKeyView newKey = Object.Instantiate(m_KeyPrefab, m_KeyContainer);
			newKey.transform.localPosition = Vector3.zero;
			if (newKey.Animator != null)
			{
				newKey.Animator.enabled = true;
			}
			newKey.PlayEnter();
			await UniTask.Delay((int)(m_AnimationDuration * 1000f));
			if (newKey == null)
			{
				m_IsInputLocked = false;
				return;
			}
			if (newKey.Animator != null)
			{
				newKey.Animator.enabled = false;
			}
			m_CurrentKey = newKey;
			KeyCuttingZone[] zones = m_CurrentKey.Zones;
			for (int i = 0; i < zones.Length; i++)
			{
				int sectionIndex = i / 3;
				int depthIndex = i % 3;
				zones[i].Init(sectionIndex, depthIndex, this);
			}
			m_IsInputLocked = false;
		}

		private void Update()
		{
			if (!m_IsInputLocked)
			{
				HandleInput();
			}
		}

		private void LateUpdate()
		{
			if (!m_IsInputLocked && !(m_CurrentTool == null))
			{
				UpdateToolPosition();
			}
		}

		private void HandleInput()
		{
			if (Mouse.current != null)
			{
				if ((Mouse.current.rightButton.wasPressedThisFrame || PeepingHG2.CheatVN.IOSBootstrap.KeyMakingCheckPressed))
				{
					StartChecking();
				}
				else if ((Mouse.current.rightButton.wasReleasedThisFrame || PeepingHG2.CheatVN.IOSBootstrap.KeyMakingCheckReleased))
				{
					StopChecking();
				}
			}
		}

		private void StartChecking()
		{
			if (!m_IsChecking && !(m_CurrentKey == null))
			{
				m_IsChecking = true;
				m_CheckCTS?.Cancel();
				m_CheckCTS = new CancellationTokenSource();
				CheckRoutine(m_CheckCTS.Token).Forget();
			}
		}

		private void StopChecking()
		{
			if (m_IsChecking)
			{
				m_IsChecking = false;
				m_CheckCTS?.Cancel();
				m_CheckCTS = null;
				if (m_ReferenceKeyAnim != null)
				{
					m_ReferenceKeyAnim.SetTrigger("CheckExit");
				}
			}
		}

		private async UniTaskVoid CheckRoutine(CancellationToken token)
		{
			if (m_ReferenceKeyAnim != null)
			{
				m_ReferenceKeyAnim.SetTrigger("CheckEnter");
			}
			Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Check);
			if (!(await UniTask.Delay((int)(m_CheckDuration * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, token).SuppressCancellationThrow()))
			{
				PerformCheck().Forget();
			}
		}

		private async UniTaskVoid PerformCheck()
		{
			if (m_CurrentKey == null)
			{
				return;
			}
			if (m_LevelData == null || m_LevelData.TargetData == null || m_LevelData.TargetData.Length != 5)
			{
				PPLog.Warning("Level Data is missing or Target data is not properly configured (must be 5 sections).");
				return;
			}
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < 5; i++)
			{
				KeySectionView obj = m_CurrentKey.Sections[i];
				KeyTargetData keyTargetData = m_LevelData.TargetData[i];
				KeyMakingToolType appliedTool = obj.AppliedTool;
				int appliedDepth = obj.AppliedDepth;
				if (keyTargetData.Tool == KeyMakingToolType.Null)
				{
					if (appliedTool != KeyMakingToolType.Null)
					{
						flag = true;
					}
				}
				else if (appliedTool == KeyMakingToolType.Null)
				{
					flag2 = true;
				}
				else if (appliedDepth < keyTargetData.Depth)
				{
					flag2 = true;
				}
				else if (appliedDepth > keyTargetData.Depth)
				{
					flag = true;
				}
				else if (appliedTool != keyTargetData.Tool)
				{
					flag = true;
				}
			}
			if (flag)
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(m_LevelData.FailDialogueId);
				return;
			}
			if (flag2)
			{
				if (!string.IsNullOrEmpty(m_LevelData.WorkableDialogueId))
				{
					Singleton<PPMainApplication>.Instance.StartDialogue(m_LevelData.WorkableDialogueId);
				}
				return;
			}
			if (m_ReferenceKeyAnim != null)
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(m_LevelData.SuccessDialogueId);
				if (!string.IsNullOrEmpty(m_LevelData.RewardItemId))
				{
					Singleton<PPMainApplication>.Instance.GameManager.AddItem(m_LevelData.RewardItemId);
				}
				m_ReferenceKeyAnim.SetTrigger("CheckSuccess");
				await UniTask.Delay(1500);
			}
			OnCancel();
		}

		private void UpdateToolPosition()
		{
			if (m_ToolLayer == null)
			{
				return;
			}
			Vector2 localPoint;
			if (m_IsSnapping && m_SnapZoneRect != null)
			{
				Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(UiCam, m_SnapZoneRect.position);
				if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_ToolLayer, screenPoint, UiCam, out localPoint))
				{
					return;
				}
				localPoint += new Vector2(0f, m_SnapZoneOffset);
			}
			else if (Mouse.current == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(m_ToolLayer, (Mouse.current != null ? Mouse.current.position.ReadValue() : PeepingHG2.CheatVN.IOSBootstrap.PointerPosition), UiCam, out localPoint))
			{
				return;
			}
			m_CurrentTool.RectTrans.anchoredPosition = localPoint;
		}

		private void DropTool()
		{
			if (!(m_CurrentTool == null))
			{
				m_CurrentTool.SetFloating(IsFloating: false);
				m_CurrentTool = null;
				m_IsSnapping = false;
				m_SnapZoneRect = null;
			}
		}

		void IPPKeyToolViewDelegate.OnToolClicked(KeyToolView tool)
		{
			if (!m_IsInputLocked && !m_IsChecking && !(m_CurrentTool == tool))
			{
				if (m_CurrentTool != null)
				{
					m_CurrentTool.SetFloating(IsFloating: false);
				}
				m_CurrentTool = tool;
				m_CurrentTool.SetFloating(IsFloating: true, m_ToolLayer);
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Pickup);
				m_PickupTime = Time.time;
				tool.SetHighlight(isHighlight: false);
			}
		}

		void IPPKeyToolViewDelegate.OnToolHoverEnter(KeyToolView tool)
		{
			if (!m_IsInputLocked && !m_IsChecking)
			{
				tool.SetHighlight(isHighlight: true);
			}
		}

		void IPPKeyToolViewDelegate.OnToolHoverExit(KeyToolView tool)
		{
			tool.SetHighlight(isHighlight: false);
		}

		void IPPKeyCuttingZoneDelegate.OnZoneHoverEnter(int section, int depth, RectTransform zoneRect, float snapYOffset)
		{
			if (!m_IsInputLocked && !m_IsChecking && !(m_CurrentTool == null))
			{
				m_IsSnapping = true;
				m_SnapZoneRect = zoneRect;
				m_SnapZoneOffset = snapYOffset;
			}
		}

		void IPPKeyCuttingZoneDelegate.OnZoneHoverExit()
		{
			m_IsSnapping = false;
		}

		void IPPKeyCuttingZoneDelegate.OnZoneClick(int section, int depth)
		{
			if (!m_IsInputLocked && !m_IsChecking && !(m_CurrentTool == null) && !(m_CurrentKey == null) && m_CurrentKey.Sections[section].ApplyCut(m_CurrentTool.ToolType, depth))
			{
				if (m_CurrentTool.Animator != null)
				{
					m_CurrentTool.Animator.SetTrigger("Cut");
				}
				m_CurrentKey.transform.DOShakePosition(0.2f, 5f, 20);
				PlayCutFX(m_CurrentTool.Tooltip.position);
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Cut);
			}
		}

		void IPPKeyToolHomeDelegate.OnHomeHoverEnter(KeyToolHome home)
		{
			if (!m_IsInputLocked && !m_IsChecking && !(m_CurrentTool == null) && m_CurrentTool.ToolType == home.ToolType)
			{
				home.SetHighlight(isHighlight: true);
			}
		}

		void IPPKeyToolHomeDelegate.OnHomeHoverExit(KeyToolHome home)
		{
			home.SetHighlight(isHighlight: false);
		}

		void IPPKeyToolHomeDelegate.OnHomeClick(KeyToolHome home)
		{
			if (!m_IsInputLocked && !m_IsChecking && !(m_CurrentTool == null) && !(Time.time < m_PickupTime + m_PickupGraceWindow) && m_CurrentTool.ToolType == home.ToolType)
			{
				DropTool();
				home.SetHighlight(isHighlight: false);
			}
		}

		private void PlayCutFX(Vector3 pos)
		{
			if (m_FXVariants != null && m_FXVariants.Length != 0)
			{
				int num = Random.Range(0, m_FXVariants.Length);
				if (!m_FXPools.ContainsKey(num))
				{
					m_FXPools[num] = new Queue<GameObject>();
				}
				GameObject gameObject = null;
				Queue<GameObject> queue = m_FXPools[num];
				if (queue.Count > 0)
				{
					gameObject = queue.Dequeue();
				}
				else
				{
					GameObject original = m_FXVariants[num];
					Transform parent = ((m_FXContainer != null) ? m_FXContainer : m_Canvas.transform);
					gameObject = Object.Instantiate(original, parent);
				}
				gameObject.transform.position = pos;
				gameObject.SetActive(value: true);
				RecycleFX(gameObject, num).Forget();
			}
		}

		private async UniTaskVoid RecycleFX(GameObject instance, int index)
		{
			await UniTask.Delay((int)(m_FXDuration * 1000f));
			if (instance != null)
			{
				instance.SetActive(value: false);
				if (m_FXPools.TryGetValue(index, out var value))
				{
					value.Enqueue(instance);
				}
			}
		}
	}
}
