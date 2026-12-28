using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPHUDView_DialoguePlayback : MonoBehaviour
	{
		[Tooltip("整組的 CanvasGroup，對話中隱藏用")]
		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[Tooltip("開＝快進，關＝Manual。對話外切換會保留到下一段對話。")]
		[SerializeField]
		private LToggle m_FastToggle;

		private bool m_Initialized;

		public void Init()
		{
			if (!m_Initialized)
			{
				m_Initialized = true;
				PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
				instance.OnDialoguePlaybackModeChanged += HandleModeChanged;
				if (m_FastToggle != null)
				{
					m_FastToggle.SetOnSwitchAction(HandleFastSwitched);
				}
				ApplyMode(instance.DialoguePlaybackMode, instant: true);
				SetVisible(Singleton<PPMainApplication>.Instance == null || !Singleton<PPMainApplication>.Instance.IsDialogueRunning);
			}
		}

		public void Dispose()
		{
			if (m_Initialized)
			{
				m_Initialized = false;
				if (Singleton<PPCoreApplication>.Instance != null)
				{
					Singleton<PPCoreApplication>.Instance.OnDialoguePlaybackModeChanged -= HandleModeChanged;
				}
				if (m_FastToggle != null)
				{
					m_FastToggle.ResetOnSwitchAction();
				}
			}
		}

		public void SetVisible(bool visible)
		{
			if (!(m_CanvasGroup == null))
			{
				m_CanvasGroup.SetInteract(visible, visible ? 1f : 0f);
			}
		}

		public void HandleLogClick()
		{
			PPDialogueHistory.Instance?.Show();
		}

		private void HandleFastSwitched(bool isOn)
		{
			Singleton<PPCoreApplication>.Instance?.SetDialoguePlaybackMode(isOn ? DialoguePlaybackMode.Fast : DialoguePlaybackMode.Manual);
		}

		private void HandleModeChanged(DialoguePlaybackMode mode)
		{
			ApplyMode(mode, instant: false);
		}

		private void ApplyMode(DialoguePlaybackMode mode, bool instant)
		{
			if (!(m_FastToggle == null))
			{
				m_FastToggle.Switch(mode == DialoguePlaybackMode.Fast, notifyEvent: false, playAudio: false, instant);
			}
		}

		private void OnDestroy()
		{
			Dispose();
		}
	}
}
