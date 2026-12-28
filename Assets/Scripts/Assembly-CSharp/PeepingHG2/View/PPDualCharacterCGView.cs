using System.Collections.Generic;
using Common.Utilities;
using DG.Tweening;
using LuXuan.DialogueSystem;
using LuXuan.DialogueSystem.SinglePortrait;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPDualCharacterCGView : Singleton<PPDualCharacterCGView>
	{
		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[SerializeField]
		private RectTransform m_SlotContainerA;

		[SerializeField]
		private RectTransform m_SlotContainerB;

		[SerializeField]
		private Slider m_Slider;

		[Tooltip("（可選填）Slider 上的演出 Animator，AnimateSliderValue 指定狀態名時用 Play 直接切換。")]
		[SerializeField]
		private Animator m_SliderAnimator;

		[Tooltip("（可選填）左右即時票數文字，AnimateVotes 會線性更新")]
		[SerializeField]
		private TMP_Text m_VoteTextL;

		[SerializeField]
		private TMP_Text m_VoteTextR;

		[Tooltip("票數數字變動時的放大倍率（相對原尺寸）")]
		[SerializeField]
		private float m_VotePopScale = 1.35f;

		[Tooltip("放大所需秒數")]
		[SerializeField]
		private float m_VotePopUpSeconds = 0.08f;

		[Tooltip("縮回原尺寸所需秒數")]
		[SerializeField]
		private float m_VotePopDownSeconds = 0.25f;

		[Header("CG Dialogue UI")]
		[Tooltip("雙 CG 展示期間使用的精簡版對話 UI，會在 Init 時註冊到對話系統。UIType 要跟單 CG 的（CG）不同，不然會互相蓋掉。")]
		[SerializeField]
		private DialogueCanvasUI_SinglePortrait m_DialogueCanvasUI;

		[Tooltip("（可選填）精簡對話框上的 LOG 鈕，場景裡沒有 LOG 視窗（PPDialogueHistory）時隱藏。")]
		[SerializeField]
		private LButton m_HistoryButton;

		[Header("Gallery Replay")]
		[Tooltip("（可選填）Gallery 回放專用的離開鈕，只在 Gallery 場景顯示；按下後中斷回放並回到畫廊選單。")]
		[SerializeField]
		private LButton m_ReplayExitButton;

		private Dictionary<string, PPCharacterCGSettingModel> m_SettingsDic;

		private PPSpinePlayer m_PlayerA;

		private PPSpinePlayer m_PlayerB;

		private AsyncOperationHandle<GameObject> m_PrefabHandleA;

		private AsyncOperationHandle<GameObject> m_PrefabHandleB;

		private RectTransform m_CGRectA;

		private RectTransform m_CGRectB;

		private float m_FocusNormalizedX_A = 0.5f;

		private float m_FocusNormalizedX_B = 0.5f;

		private float m_SplitRatio = 0.5f;

		private Tween m_SplitTween;

		private Tween m_SliderTween;

		private Tween m_VoteTween;

		private float m_VoteL;

		private float m_VoteR;

		private int m_ShownVoteL = int.MinValue;

		private int m_ShownVoteR = int.MinValue;

		private Vector3? m_VoteBaseScaleL;

		private Vector3? m_VoteBaseScaleR;

		private Tween m_VotePopTweenL;

		private Tween m_VotePopTweenR;

		private const float k_VoteCatchUpSeconds = 1f;

		private Tween m_TransformTweenA;

		private Tween m_TransformTweenB;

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

		public void Init(PPCharacterCGSettingsMeta meta)
		{
			m_SettingsDic = new Dictionary<string, PPCharacterCGSettingModel>();
			foreach (PPCharacterCGSetting characterCGSetting in meta.CharacterCGSettings)
			{
				foreach (PPCGSetting cGSetting in characterCGSetting.CGSettings)
				{
					m_SettingsDic[cGSetting.CGId] = PPCharacterCGSettingModel.Create(characterCGSetting.Actor, cGSetting);
				}
			}
			if (m_DialogueCanvasUI != null && Singleton<PPCoreApplication>.Instance != null && Singleton<PPCoreApplication>.Instance.DialogueService != null)
			{
				Singleton<PPCoreApplication>.Instance.DialogueService.RegisterDialogueSubUI(m_DialogueCanvasUI);
			}
			if (m_HistoryButton != null)
			{
				m_HistoryButton.gameObject.SetActive(PPDialogueHistory.Instance != null);
			}
			SetupReplayExitButton();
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

		private void HandleReplayExitClicked()
		{
			if (!(Singleton<PPGalleryApplication>.Instance == null))
			{
				Singleton<PPGalleryApplication>.Instance.StopReplayDialogue();
			}
		}

		public void ShowDualCG(PPDualCGSlotSetting slotA, PPDualCGSlotSetting slotB, float initialSplitRatio)
		{
			m_CanvasGroup.SetInteract(active: true, 1f);
			IsShowing = true;
			SetupSlot(slotA, ref m_PlayerA, ref m_PrefabHandleA, ref m_CGRectA, ref m_FocusNormalizedX_A, m_SlotContainerA, initialSplitRatio);
			SetupSlot(slotB, ref m_PlayerB, ref m_PrefabHandleB, ref m_CGRectB, ref m_FocusNormalizedX_B, m_SlotContainerB, 1f - initialSplitRatio);
			m_SplitRatio = initialSplitRatio;
			ApplySplitRatio(initialSplitRatio);
		}

		public void SetAnimation(PPDualCGSlot slot, string animation, bool isLoop, List<PPAnimationTrack> additionalAnimations = null)
		{
			if (slot == PPDualCGSlot.A || slot == PPDualCGSlot.Both)
			{
				m_PlayerA?.PlayMainAnimation(animation, isLoop, -1f, keepLoopIfSame: true);
				ApplyAdditionalAnimations(m_PlayerA, additionalAnimations);
			}
			if (slot == PPDualCGSlot.B || slot == PPDualCGSlot.Both)
			{
				m_PlayerB?.PlayMainAnimation(animation, isLoop, -1f, keepLoopIfSame: true);
				ApplyAdditionalAnimations(m_PlayerB, additionalAnimations);
			}
		}

		public void AnimateSplit(float targetRatio, float duration, Ease ease, float? targetFocusA = null, float? targetFocusB = null, PPSimpleEvent onComplete = null)
		{
			m_SplitTween?.Kill();
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			sequence.Join(DOTween.To(() => m_SplitRatio, (float x) =>
			{
				ApplySplitRatio(x);
			}, targetRatio, duration).SetEase(ease));
			if (targetFocusA.HasValue && m_CGRectA != null)
			{
				float endValue = m_CGRectA.sizeDelta.x * (0.5f - targetFocusA.Value);
				sequence.Join(m_CGRectA.DOAnchorPosX(endValue, duration).SetEase(ease));
			}
			if (targetFocusB.HasValue && m_CGRectB != null)
			{
				float endValue2 = m_CGRectB.sizeDelta.x * (0.5f - targetFocusB.Value);
				sequence.Join(m_CGRectB.DOAnchorPosX(endValue2, duration).SetEase(ease));
			}
			sequence.OnComplete(() =>
			{
				if (targetFocusA.HasValue)
				{
					m_FocusNormalizedX_A = targetFocusA.Value;
				}
				if (targetFocusB.HasValue)
				{
					m_FocusNormalizedX_B = targetFocusB.Value;
				}
				onComplete?.Invoke();
			});
			m_SplitTween = sequence;
			sequence.Play();
		}

		public void AnimateSlotTransform(PPDualCGSlot slot, bool scaleEnabled, float targetScale, float scaleDuration, bool moveEnabled, bool moveFromCurrent, Vector2 moveFrom, Vector2 moveTo, float moveDuration, Ease ease, PPSimpleEvent onComplete = null)
		{
			DG.Tweening.Sequence sequence = null;
			if (slot == PPDualCGSlot.A || slot == PPDualCGSlot.Both)
			{
				sequence = BuildTransformSequence(m_CGRectA, ref m_TransformTweenA, scaleEnabled, targetScale, scaleDuration, moveEnabled, moveFromCurrent, moveFrom, moveTo, moveDuration, ease) ?? sequence;
			}
			if (slot == PPDualCGSlot.B || slot == PPDualCGSlot.Both)
			{
				sequence = BuildTransformSequence(m_CGRectB, ref m_TransformTweenB, scaleEnabled, targetScale, scaleDuration, moveEnabled, moveFromCurrent, moveFrom, moveTo, moveDuration, ease) ?? sequence;
			}
			if (sequence != null)
			{
				sequence.OnComplete(() =>
				{
					onComplete?.Invoke();
				});
			}
			else
			{
				onComplete?.Invoke();
			}
		}

		public void SetSliderVisible(bool visible, float initialValue = 0f)
		{
			if (!(m_Slider == null))
			{
				if (visible)
				{
					m_Slider.value = initialValue;
				}
				m_Slider.gameObject.SetActive(visible);
			}
		}

		public void AnimateSliderValue(float targetValue, float duration, Ease ease, PPSimpleEvent onComplete = null, string startStateName = null, string endStateName = null)
		{
			if (m_Slider == null)
			{
				onComplete?.Invoke();
				return;
			}
			m_SliderTween?.Kill();
			PlaySliderState(startStateName);
			m_SliderTween = DOTween.To(() => m_Slider.value, (float x) =>
			{
				m_Slider.value = x;
			}, targetValue, duration).SetEase(ease).OnComplete(() =>
			{
				PlaySliderState(endStateName);
				onComplete?.Invoke();
			});
		}

		private void PlaySliderState(string stateName)
		{
			if (string.IsNullOrEmpty(stateName))
			{
				return;
			}
			if (m_SliderAnimator == null || !m_SliderAnimator.isActiveAndEnabled)
			{
				Debug.LogWarning("[DualCG] Slider Animator 未設定或未啟用，略過狀態 " + stateName, this);
				return;
			}
			int num = Animator.StringToHash(stateName);
			if (!m_SliderAnimator.HasState(0, num))
			{
				Debug.LogWarning("[DualCG] Slider Animator 找不到狀態 " + stateName, this);
			}
			else
			{
				m_SliderAnimator.Play(num, 0, 0f);
			}
		}

		public void AnimateVotes(int startL, int endL, int startR, int endR, float duration)
		{
			bool flag = m_VoteTween != null && m_VoteTween.IsActive() && !m_VoteTween.IsComplete();
			m_VoteTween?.Kill();
			m_VoteTween = null;
			if (duration <= 0f)
			{
				SetVotes(endL, endR);
				return;
			}
			float num = (flag ? Mathf.Min(1f, duration * 0.5f) : 0f);
			if (!flag)
			{
				SetVotes(startL, startR);
			}
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			if (num > 0f)
			{
				float fromL = m_VoteL;
				float fromR = m_VoteR;
				sequence.Append(DOVirtual.Float(0f, 1f, num, (float t) =>
				{
					SetVotes(Mathf.Lerp(fromL, startL, t), Mathf.Lerp(fromR, startR, t));
				}).SetEase(Ease.Linear));
			}
			sequence.Append(DOVirtual.Float(0f, 1f, duration - num, (float t) =>
			{
				SetVotes(Mathf.Lerp(startL, endL, t), Mathf.Lerp(startR, endR, t));
			}).SetEase(Ease.Linear));
			m_VoteTween = sequence;
		}

		private void SetVotes(float l, float r)
		{
			m_VoteL = l;
			m_VoteR = r;
			UpdateVoteText(m_VoteTextL, Mathf.RoundToInt(l), ref m_ShownVoteL, ref m_VoteBaseScaleL, ref m_VotePopTweenL);
			UpdateVoteText(m_VoteTextR, Mathf.RoundToInt(r), ref m_ShownVoteR, ref m_VoteBaseScaleR, ref m_VotePopTweenR);
		}

		private void UpdateVoteText(TMP_Text text, int value, ref int shown, ref Vector3? baseScale, ref Tween popTween)
		{
			if (!(text == null) && value != shown)
			{
				shown = value;
				text.SetText(value.ToString());
				Transform t = text.transform;
				Vector3 valueOrDefault = baseScale.GetValueOrDefault();
				if (!baseScale.HasValue)
				{
					valueOrDefault = t.localScale;
					baseScale = valueOrDefault;
				}
				Tween obj = popTween;
				if (obj != null)
				{
					obj.Kill();
				}
				Vector3 from = t.localScale;
				Vector3 normal = baseScale.Value;
				Vector3 peak = normal * m_VotePopScale;
				popTween = DOTween.Sequence().Append(DOVirtual.Float(0f, 1f, m_VotePopUpSeconds, (float k) =>
				{
					t.localScale = Vector3.LerpUnclamped(from, peak, k);
				}).SetEase(Ease.OutQuad)).Append(DOVirtual.Float(0f, 1f, m_VotePopDownSeconds, (float k) =>
				{
					t.localScale = Vector3.LerpUnclamped(peak, normal, k);
				}).SetEase(Ease.OutBack))
					.SetTarget(t);
			}
		}

		private void ResetVotePop()
		{
			m_VotePopTweenL?.Kill();
			m_VotePopTweenR?.Kill();
			if (m_VoteTextL != null && m_VoteBaseScaleL.HasValue)
			{
				m_VoteTextL.transform.localScale = m_VoteBaseScaleL.Value;
			}
			if (m_VoteTextR != null && m_VoteBaseScaleR.HasValue)
			{
				m_VoteTextR.transform.localScale = m_VoteBaseScaleR.Value;
			}
		}

		public void Hide(PPSimpleEvent onComplete = null)
		{
			m_SplitTween?.Kill();
			m_SliderTween?.Kill();
			m_VoteTween?.Kill();
			ResetVotePop();
			m_TransformTweenA?.Kill();
			m_TransformTweenB?.Kill();
			m_CanvasGroup.SetInteract(active: false, 0f);
			IsShowing = false;
			FadeOutSfx(m_PlayerA);
			FadeOutSfx(m_PlayerB);
			DestroyPlayer(ref m_PlayerA, ref m_PrefabHandleA, ref m_CGRectA);
			DestroyPlayer(ref m_PlayerB, ref m_PrefabHandleB, ref m_CGRectB);
			onComplete?.Invoke();
		}

		protected override void OnDestroy()
		{
			PPSpinePrefabLoader.Release(ref m_PrefabHandleA);
			PPSpinePrefabLoader.Release(ref m_PrefabHandleB);
			base.OnDestroy();
		}

		private void SetupSlot(PPDualCGSlotSetting setting, ref PPSpinePlayer player, ref AsyncOperationHandle<GameObject> prefabHandle, ref RectTransform cgRect, ref float focusX, RectTransform slotContainer, float screenShare)
		{
			if (!m_SettingsDic.TryGetValue(setting.CGId, out var value))
			{
				PPLog.Warning("[PPDualCharacterCGView] CGId 找不到：" + setting.CGId);
				return;
			}
			if (player != null && player.gameObject.activeInHierarchy && slotContainer.GetComponentInChildren<PPSpinePlayer>() == player)
			{
				ApplyScreenShareVolume(player, screenShare);
				player.PlayMainAnimation(setting.Animation, setting.IsLoop, -1f, keepLoopIfSame: true);
				ApplyAdditionalAnimations(player, setting.AdditionalAnimations);
				focusX = setting.FocusNormalizedX;
				ApplyFocus(cgRect, focusX);
				return;
			}
			DestroyPlayer(ref player, ref prefabHandle, ref cgRect);
			if (PPSpinePrefabLoader.TryLoad(value.PrefabReference, value.CGId, out prefabHandle))
			{
				GameObject gameObject = Object.Instantiate(prefabHandle.Result, slotContainer);
				player = gameObject.GetComponent<PPSpinePlayer>();
				cgRect = gameObject.GetComponent<RectTransform>();
				focusX = setting.FocusNormalizedX;
				cgRect.anchorMin = new Vector2(0.5f, 0.5f);
				cgRect.anchorMax = new Vector2(0.5f, 0.5f);
				ApplyFocus(cgRect, focusX);
				ApplyScreenShareVolume(player, screenShare);
				player.PlayMainAnimation(setting.Animation, setting.IsLoop);
				ApplyAdditionalAnimations(player, setting.AdditionalAnimations);
			}
		}

		private static void ApplyScreenShareVolume(PPSpinePlayer player, float screenShare)
		{
			if (player != null && player.TryGetComponent<PPSpineSfxBinder>(out var component))
			{
				component.SetScreenShareVolume(screenShare);
			}
		}

		private static void FadeOutSfx(PPSpinePlayer player)
		{
			if (!(player == null))
			{
				player.UpdateAnimationSpeed(0f);
				if (player.TryGetComponent<PPSpineSfxBinder>(out var component))
				{
					component.FadeOutAllSfx();
				}
			}
		}

		private void ApplyAdditionalAnimations(PPSpinePlayer player, List<PPAnimationTrack> tracks)
		{
			PPSpineTrackApplier.Apply(player, tracks);
		}

		private DG.Tweening.Sequence BuildTransformSequence(RectTransform cgRect, ref Tween slotTween, bool scaleEnabled, float targetScale, float scaleDuration, bool moveEnabled, bool moveFromCurrent, Vector2 moveFrom, Vector2 moveTo, float moveDuration, Ease ease)
		{
			if (cgRect == null || (!scaleEnabled && !moveEnabled))
			{
				return null;
			}
			Tween obj = slotTween;
			if (obj != null)
			{
				obj.Kill();
			}
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			if (scaleEnabled)
			{
				sequence.Join(cgRect.DOScale(targetScale, scaleDuration).SetEase(ease));
			}
			if (moveEnabled)
			{
				if (!moveFromCurrent)
				{
					cgRect.anchoredPosition = moveFrom;
				}
				sequence.Join(cgRect.DOAnchorPos(moveTo, moveDuration).SetEase(ease));
			}
			slotTween = sequence;
			sequence.Play();
			return sequence;
		}

		private void ApplyFocus(RectTransform cgRect, float focusX)
		{
			if (!(cgRect == null))
			{
				Vector2 anchoredPosition = cgRect.anchoredPosition;
				anchoredPosition.x = cgRect.sizeDelta.x * (0.5f - focusX);
				cgRect.anchoredPosition = anchoredPosition;
			}
		}

		private void ApplySplitRatio(float ratio)
		{
			m_SplitRatio = ratio;
			m_SlotContainerA.anchorMin = new Vector2(0f, 0f);
			m_SlotContainerA.anchorMax = new Vector2(ratio, 1f);
			m_SlotContainerA.offsetMin = Vector2.zero;
			m_SlotContainerA.offsetMax = Vector2.zero;
			m_SlotContainerB.anchorMin = new Vector2(ratio, 0f);
			m_SlotContainerB.anchorMax = new Vector2(1f, 1f);
			m_SlotContainerB.offsetMin = Vector2.zero;
			m_SlotContainerB.offsetMax = Vector2.zero;
			ApplyScreenShareVolume(m_PlayerA, ratio);
			ApplyScreenShareVolume(m_PlayerB, 1f - ratio);
		}

		private void DestroyPlayer(ref PPSpinePlayer player, ref AsyncOperationHandle<GameObject> prefabHandle, ref RectTransform cgRect)
		{
			if (player != null)
			{
				Object.Destroy(player.gameObject);
			}
			player = null;
			cgRect = null;
			PPSpinePrefabLoader.Release(ref prefabHandle);
		}
	}
}
