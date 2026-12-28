using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace PeepingHG2.View
{
	public class PPCheatCodeListener : MonoBehaviour
	{
		private enum CodeKey
		{
			Up = 0,
			Down = 1,
			Left = 2,
			Right = 3
		}

		[SerializeField]
		[Tooltip("修改器面板 prefab（cheat-panel.prefab），第一次輸入成功才實例化")]
		private PPCheatView m_CheatViewPrefab;

		[SerializeField]
		[Tooltip("進度標籤資料（progress_snapshots.asset）")]
		private PPProgressSnapshotCollection m_Snapshots;

		[SerializeField]
		[Tooltip("從按下第一個「↑」起算的輸入時限（秒，不受 timeScale 影響）。逾時或按錯就離開監聽，再按「↑」重來")]
		private float m_TimeLimit = 4f;

		[SerializeField]
		[Tooltip("LQA 測試工具面板 prefab（lqa-tool-panel.prefab），第一次按 F10 才實例化。總開關 PPGameDesignConfig.EnableLQATestTool")]
		private PPLQAToolView m_LQAToolViewPrefab;

		private static readonly CodeKey[] Sequence = new CodeKey[8]
		{
			CodeKey.Up,
			CodeKey.Up,
			CodeKey.Down,
			CodeKey.Down,
			CodeKey.Left,
			CodeKey.Left,
			CodeKey.Right,
			CodeKey.Right
		};

		private PPCheatView m_View;

		private PPLQAToolView m_LQAToolView;

		private bool m_IsListening;

		private int m_Progress;

		private float m_StartedAt;

		private float m_AppliedTimeScale = -1f;

		private void Update()
		{
			UpdateSpeedCheat();
			UpdateLQAToolHotkey();
			if (!IsCheatEnabled())
			{
				m_IsListening = false;
				return;
			}
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return;
			}
			if (m_IsListening && Time.unscaledTime - m_StartedAt > m_TimeLimit)
			{
				m_IsListening = false;
			}
			if (IsTypingInInputField() || !TryReadPressedKey(current, out var key))
			{
				return;
			}
			if (!m_IsListening)
			{
				if (key == Sequence[0])
				{
					StartListening();
				}
			}
			else if (key == Sequence[m_Progress])
			{
				m_Progress++;
				if (m_Progress >= Sequence.Length)
				{
					m_IsListening = false;
					Toggle();
				}
			}
			else
			{
				m_IsListening = false;
				if (key == Sequence[0])
				{
					StartListening();
				}
			}
		}

		private void StartListening()
		{
			m_IsListening = true;
			m_Progress = 1;
			m_StartedAt = Time.unscaledTime;
		}

		private void UpdateSpeedCheat()
		{
			float num = 1f;
			PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
			if (IsCheatEnabled() && instance != null)
			{
				PPMainApplication instance2 = Singleton<PPMainApplication>.Instance;
				num = instance.GetSpeedCheatTimeScale(instance2 != null && instance2.IsDialogueRunning);
			}
			if ((!(m_AppliedTimeScale < 0f) || !Mathf.Approximately(num, 1f)) && !Mathf.Approximately(num, m_AppliedTimeScale))
			{
				Time.timeScale = num;
				m_AppliedTimeScale = num;
			}
		}

		private void OnDisable()
		{
			if (m_AppliedTimeScale > 0f && !Mathf.Approximately(m_AppliedTimeScale, 1f))
			{
				Time.timeScale = 1f;
			}
			m_AppliedTimeScale = -1f;
		}

		private static bool IsCheatEnabled()
		{
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			PPGameDesignConfig pPGameDesignConfig = ((instance != null) ? instance.DesignConfig : null);
			if (pPGameDesignConfig != null)
			{
				return pPGameDesignConfig.EnableInGameCheat;
			}
			return false;
		}

		private void UpdateLQAToolHotkey()
		{
			if (!IsLQAToolEnabled())
			{
				if (m_LQAToolView != null && m_LQAToolView.IsShowing)
				{
					m_LQAToolView.Hide();
				}
				return;
			}
			Keyboard current = Keyboard.current;
			if (current == null || !current.f10Key.wasPressedThisFrame)
			{
				return;
			}
			if (m_LQAToolView == null)
			{
				if (m_LQAToolViewPrefab == null)
				{
					PPLog.Error("[Cheat] PPCheatCodeListener 沒有指定 LQA 測試工具 prefab，請在 scene-finder.prefab 的 CheatTool 上拉 lqa-tool-panel.prefab");
					return;
				}
				m_LQAToolView = Object.Instantiate(m_LQAToolViewPrefab);
				m_LQAToolView.name = m_LQAToolViewPrefab.name;
				m_LQAToolView.Init();
			}
			m_LQAToolView.Toggle();
		}

		private static bool IsLQAToolEnabled()
		{
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			PPGameDesignConfig pPGameDesignConfig = ((instance != null) ? instance.DesignConfig : null);
			if (pPGameDesignConfig != null)
			{
				return pPGameDesignConfig.EnableLQATestTool;
			}
			return false;
		}

		private static bool IsTypingInInputField()
		{
			EventSystem current = EventSystem.current;
			GameObject gameObject = ((current != null) ? current.currentSelectedGameObject : null);
			if (gameObject == null)
			{
				return false;
			}
			TMP_InputField component = gameObject.GetComponent<TMP_InputField>();
			if (component != null)
			{
				return component.isFocused;
			}
			return false;
		}

		private static bool TryReadPressedKey(Keyboard keyboard, out CodeKey key)
		{
			if (keyboard.upArrowKey.wasPressedThisFrame)
			{
				key = CodeKey.Up;
				return true;
			}
			if (keyboard.downArrowKey.wasPressedThisFrame)
			{
				key = CodeKey.Down;
				return true;
			}
			if (keyboard.leftArrowKey.wasPressedThisFrame)
			{
				key = CodeKey.Left;
				return true;
			}
			if (keyboard.rightArrowKey.wasPressedThisFrame)
			{
				key = CodeKey.Right;
				return true;
			}
			key = CodeKey.Up;
			return false;
		}

		private void Toggle()
		{
			if (m_View == null)
			{
				if (m_CheatViewPrefab == null)
				{
					PPLog.Error("[Cheat] PPCheatCodeListener 沒有指定修改器面板 prefab，請在 scene-finder.prefab 的 CheatTool 上拉 cheat-panel.prefab");
					return;
				}
				m_View = Object.Instantiate(m_CheatViewPrefab);
				m_View.name = m_CheatViewPrefab.name;
				m_View.Init(m_Snapshots);
				m_View.OnOpenHCGTrackTool += OpenHCGTrackTool;
			}
			m_View.Toggle();
		}

		private void OpenHCGTrackTool()
		{
			if (!TryGetComponent<PPCheatHCGTrackTool>(out var component))
			{
				component = gameObject.AddComponent<PPCheatHCGTrackTool>();
			}
			component.Open();
		}
	}
}
