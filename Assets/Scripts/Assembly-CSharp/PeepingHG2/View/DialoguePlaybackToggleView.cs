using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class DialoguePlaybackToggleView : MonoBehaviour
	{
		[Header("Playback Toggles")]
		[Tooltip("開＝Auto。與快進互斥，但兩顆都可以關（回 Manual）。")]
		[SerializeField]
		private LToggle m_AutoToggle;

		[Tooltip("開＝快進。與 Auto 互斥，但兩顆都可以關（回 Manual）。")]
		[SerializeField]
		private LToggle m_FastToggle;

		[Header("Hide Toggle")]
		[Tooltip("MainPanel 上的 CanvasGroup，隱藏時只切 alpha；blocksRaycasts 保留，點擊照舊進 AdvanceDialogueButton（DialogueCanvasUI 會把它轉成復原 UI）。")]
		[SerializeField]
		private CanvasGroup m_MainPanelGroup;

		[Tooltip("DialoguePanel 上的 CanvasGroup，隱藏時關 blocksRaycasts，讓看不見的 toggle／關鍵字／LOG 不會吃到點擊。")]
		[SerializeField]
		private CanvasGroup m_DialoguePanelGroup;

		[Tooltip("開＝隱藏中。放在 MainPanel 外面，隱藏中仍看得到、可點來復原。")]
		[SerializeField]
		private LToggle m_HideToggle;

		private bool m_Initialized;

		public bool IsHidden
		{
			get
			{
				if (Singleton<PPCoreApplication>.Instance != null)
				{
					return Singleton<PPCoreApplication>.Instance.IsDialogueUIHidden;
				}
				return false;
			}
		}

		public void Initialize()
		{
			if (!m_Initialized)
			{
				m_Initialized = true;
				PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
				instance.OnDialoguePlaybackModeChanged += OnModeChanged;
				instance.OnDialogueUIHiddenChanged += OnHiddenChanged;
				if (m_AutoToggle != null)
				{
					m_AutoToggle.SetOnSwitchAction(HandleAutoSwitched);
				}
				if (m_FastToggle != null)
				{
					m_FastToggle.SetOnSwitchAction(HandleFastSwitched);
				}
				if (m_HideToggle != null)
				{
					m_HideToggle.SetOnSwitchAction(HandleHideSwitched);
				}
				instance.SetDialogueUIHidden(hidden: false);
				ApplyMode(instance.DialoguePlaybackMode, instant: true);
				ApplyHidden(hidden: false, instant: true);
			}
		}

		public void Dispose()
		{
			if (m_Initialized)
			{
				m_Initialized = false;
				PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
				if (instance != null)
				{
					instance.SetDialogueUIHidden(hidden: false);
					instance.OnDialoguePlaybackModeChanged -= OnModeChanged;
					instance.OnDialogueUIHiddenChanged -= OnHiddenChanged;
				}
				if (m_AutoToggle != null)
				{
					m_AutoToggle.ResetOnSwitchAction();
				}
				if (m_FastToggle != null)
				{
					m_FastToggle.ResetOnSwitchAction();
				}
				if (m_HideToggle != null)
				{
					m_HideToggle.ResetOnSwitchAction();
				}
			}
		}

		private void HandleAutoSwitched(bool isOn)
		{
			Singleton<PPCoreApplication>.Instance?.SetDialoguePlaybackMode(isOn ? DialoguePlaybackMode.Auto : DialoguePlaybackMode.Manual);
		}

		private void HandleFastSwitched(bool isOn)
		{
			Singleton<PPCoreApplication>.Instance?.SetDialoguePlaybackMode(isOn ? DialoguePlaybackMode.Fast : DialoguePlaybackMode.Manual);
		}

		private void HandleHideSwitched(bool isOn)
		{
			SetHidden(isOn);
		}

		public void HandleLogClick()
		{
			Singleton<PPCoreApplication>.Instance?.SetDialoguePlaybackMode(DialoguePlaybackMode.Manual);
			PPDialogueHistory.Instance?.Show();
		}

		public void SetHidden(bool hidden)
		{
			Singleton<PPCoreApplication>.Instance?.SetDialogueUIHidden(hidden);
		}

		private void OnModeChanged(DialoguePlaybackMode mode)
		{
			ApplyMode(mode, instant: false);
		}

		private void OnHiddenChanged(bool hidden)
		{
			ApplyHidden(hidden, instant: false);
		}

		private void ApplyMode(DialoguePlaybackMode mode, bool instant)
		{
			SwitchSilently(m_AutoToggle, mode == DialoguePlaybackMode.Auto, instant);
			SwitchSilently(m_FastToggle, mode == DialoguePlaybackMode.Fast, instant);
		}

		private void ApplyHidden(bool hidden, bool instant)
		{
			if (m_MainPanelGroup != null)
			{
				m_MainPanelGroup.alpha = (hidden ? 0f : 1f);
			}
			if (m_DialoguePanelGroup != null)
			{
				m_DialoguePanelGroup.blocksRaycasts = !hidden;
			}
			SwitchSilently(m_HideToggle, hidden, instant);
		}

		private static void SwitchSilently(LToggle toggle, bool isOn, bool instant)
		{
			if (!(toggle == null))
			{
				toggle.Switch(isOn, notifyEvent: false, playAudio: false, instant);
			}
		}
	}
}
