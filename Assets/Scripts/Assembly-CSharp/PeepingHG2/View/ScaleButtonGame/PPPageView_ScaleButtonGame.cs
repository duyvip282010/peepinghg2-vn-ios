using System.Collections.Generic;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FMOD;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View.ScaleButtonGame
{
	public class PPPageView_ScaleButtonGame : PPPageViewBase, IPPScaleButtonDelegate
	{
		[Header("Buttons")]
		[SerializeField]
		private PPScaleButton[] m_Buttons;

		[Header("Oscilloscope")]
		[SerializeField]
		private OscilloscopeGraphic m_Oscilloscope;

		[Tooltip("4 個音階（1~4）對應的 Y 偏移值（示波器本地座標空間）")]
		[SerializeField]
		private float[] m_NoteYValues = new float[4] { -50f, -17f, 17f, 50f };

		[Header("Audio")]
		[Tooltip("4 個音階（1~4）對應的 FMOD Event。按下就以 OneShot 完整播完，放開不會停；留空那顆不出聲")]
		[SerializeField]
		private EventReference[] m_NoteAudios;

		[Tooltip("答對後播一次的 FMOD Event。OneShot 射後不理，關頁後會繼續播完；留空不播。不可用有 loop region 的 event")]
		[SerializeField]
		private EventReference m_SfxRef_Success;

		[Tooltip("最後一顆按鈕的音效播完後，停頓幾秒才播答對音效（負數＝提早，跟按鈕音尾巴重疊）")]
		[SerializeField]
		private float m_SuccessSfxGap = 0.5f;

		[Header("Hints")]
		[SerializeField]
		private CanvasGroup m_Hint1;

		[SerializeField]
		private float m_Hint1Delay = 30f;

		[SerializeField]
		private float m_Hint1FadeDuration = 0.5f;

		[SerializeField]
		private CanvasGroup m_Hint2;

		[SerializeField]
		private float m_Hint2Delay = 60f;

		[SerializeField]
		private float m_Hint2FadeDuration = 0.5f;

		[Header("Level")]
		[SerializeField]
		private ScaleButtonGameData m_LevelData;

		private readonly List<int> m_InputSequence = new List<int>();

		private bool m_IsInputLocked;

		private float m_LastNoteEndTime;

		private CancellationTokenSource m_HintCTS;

		private PPSimpleEvent m_OnComplete;

		public void UpdateView(PPSimpleEvent onComplete)
		{
			m_OnComplete = onComplete;
		}

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			PPScaleButton[] buttons = m_Buttons;
			for (int i = 0; i < buttons.Length; i++)
			{
				buttons[i].Init(this);
			}
			if (m_Hint1 != null)
			{
				m_Hint1.alpha = 0f;
			}
			if (m_Hint2 != null)
			{
				m_Hint2.alpha = 0f;
			}
			m_HintCTS = new CancellationTokenSource();
			HintRoutine(m_HintCTS.Token).Forget();
		}

		private async UniTaskVoid HintRoutine(CancellationToken token)
		{
			if (!(await UniTask.Delay((int)(m_Hint1Delay * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, token).SuppressCancellationThrow()))
			{
				if (m_Hint1 != null)
				{
					m_Hint1.DOFade(1f, m_Hint1FadeDuration);
				}
				float num = m_Hint2Delay - m_Hint1Delay;
				if ((!(num > 0f) || !(await UniTask.Delay((int)(num * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, token).SuppressCancellationThrow())) && m_Hint2 != null)
				{
					m_Hint2.DOFade(1f, m_Hint2FadeDuration);
				}
			}
		}

		private void StopHintTimer()
		{
			m_HintCTS?.Cancel();
			m_HintCTS?.Dispose();
			m_HintCTS = null;
		}

		void IPPScaleButtonDelegate.OnButtonPressed(PPScaleButton button)
		{
			if (!m_IsInputLocked)
			{
				int num = button.ButtonIndex - 1;
				if (m_NoteAudios != null && num >= 0 && num < m_NoteAudios.Length)
				{
					Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(m_NoteAudios[num]);
					m_LastNoteEndTime = Time.unscaledTime + GetEventLength(m_NoteAudios[num]);
				}
				if (m_Oscilloscope != null && m_NoteYValues != null && num < m_NoteYValues.Length)
				{
					m_Oscilloscope.SetValue(m_NoteYValues[num]);
				}
				button.SetHighlight(on: true);
			}
		}

		void IPPScaleButtonDelegate.OnButtonReleased(PPScaleButton button)
		{
			if (!m_IsInputLocked)
			{
				if (m_Oscilloscope != null)
				{
					m_Oscilloscope.SetValue(0f);
				}
				button.SetHighlight(on: false);
				RegisterInput(button.ButtonIndex);
			}
		}

		void IPPScaleButtonDelegate.OnButtonHoverEnter(PPScaleButton button)
		{
		}

		void IPPScaleButtonDelegate.OnButtonHoverExit(PPScaleButton button)
		{
		}

		private void RegisterInput(int noteIndex)
		{
			if (m_LevelData == null || m_LevelData.TargetSequence == null || m_LevelData.TargetSequence.Length == 0)
			{
				return;
			}
			m_InputSequence.Add(noteIndex);
			int count = m_InputSequence.Count;
			for (int i = 0; i < count; i++)
			{
				if (m_InputSequence[i] != m_LevelData.TargetSequence[i])
				{
					m_InputSequence.Clear();
					return;
				}
			}
			if (count >= m_LevelData.TargetSequence.Length)
			{
				OnSuccess().Forget();
			}
		}

		private void DisableAllButtons()
		{
			PPScaleButton[] buttons = m_Buttons;
			foreach (PPScaleButton pPScaleButton in buttons)
			{
				if (pPScaleButton != null)
				{
					pPScaleButton.SetInteractable(interactable: false);
				}
			}
		}

		private async UniTaskVoid OnSuccess()
		{
			m_IsInputLocked = true;
			DisableAllButtons();
			StopHintTimer();
			if (m_Oscilloscope != null)
			{
				m_Oscilloscope.SetValue(0f);
			}
			PlaySuccessSfxDelayed(m_SfxRef_Success, m_LastNoteEndTime - Time.unscaledTime + m_SuccessSfxGap).Forget();
			if (!string.IsNullOrEmpty(m_LevelData.SuccessDialogueId))
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(m_LevelData.SuccessDialogueId);
			}
			if (!string.IsNullOrEmpty(m_LevelData.RewardItemId))
			{
				Singleton<PPMainApplication>.Instance.GameManager.AddItem(m_LevelData.RewardItemId);
			}
			await UniTask.Delay(1500);
			m_OnComplete?.Invoke();
			OnCancel();
		}

		private static async UniTaskVoid PlaySuccessSfxDelayed(EventReference sfx, float delay)
		{
			PPAudioManager audioManager = Singleton<PPMainApplication>.Instance.AudioManager;
			if (audioManager != null && !sfx.IsNull)
			{
				if (delay > 0f)
				{
					await UniTask.Delay((int)(delay * 1000f), ignoreTimeScale: true);
				}
				if (!(Singleton<PPMainApplication>.Instance == null) && Singleton<PPMainApplication>.Instance.AudioManager == audioManager)
				{
					audioManager.PlayOneShot(sfx);
				}
			}
		}

		private static float GetEventLength(EventReference eventRef)
		{
			if (eventRef.IsNull)
			{
				return 0f;
			}
			if (RuntimeManager.StudioSystem.getEventByID(eventRef.Guid, out var _event) != RESULT.OK)
			{
				return 0f;
			}
			if (_event.getLength(out var length) != RESULT.OK)
			{
				return 0f;
			}
			return (float)length / 1000f;
		}

		protected override void OnDestroy()
		{
			StopHintTimer();
			base.OnDestroy();
		}
	}
}
