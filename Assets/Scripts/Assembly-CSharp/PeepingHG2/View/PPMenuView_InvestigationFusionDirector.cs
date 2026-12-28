using System.Collections;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_InvestigationFusionDirector : MonoBehaviour
	{
		[Header("UI Settings")]
		[SerializeField]
		private PPMenuView_Investigation m_View;

		[SerializeField]
		private Animator m_Animator;

		[SerializeField]
		private string m_FusionStateName = "Fusion";

		[SerializeField]
		private ScrollRect m_PortraitScrollRect;

		[Space]
		[SerializeField]
		private RectTransform m_CardARoot;

		[SerializeField]
		private RectTransform m_CardBRoot;

		[SerializeField]
		private RectTransform m_CardMergedRoot;

		[SerializeField]
		private PPMenuView_InvestigationPortraitItem m_CardA;

		[SerializeField]
		private PPMenuView_InvestigationPortraitItem m_CardB;

		[SerializeField]
		private PPMenuView_InvestigationPortraitItem m_CardMerged;

		[Header("Gather (由 Fusion 動畫 key 這個欄位)")]
		[Tooltip("聚集進度：0 = 卡片在清單上的原位，1 = 舞台位置。聚集的時機與緩動由動畫曲線控制")]
		[SerializeField]
		[Range(0f, 1f)]
		private float m_GatherProgress;

		[Header("Timing Settings")]
		[Tooltip("開場自動捲動頭像列的時間")]
		[SerializeField]
		private float m_ScrollDuration = 0.25f;

		[Tooltip("自動捲動的目標位置貼齊間隔（與 PPScrollSnapper 的設定一致），0 = 不貼齊")]
		[SerializeField]
		private float m_ScrollSnapInterval = 56f;

		[Tooltip("演出結束後合併卡飛回清單位置的時間")]
		[SerializeField]
		private float m_ReturnDuration = 0.35f;

		[Tooltip("合併卡歸位後停留多久才關閉頁面")]
		[SerializeField]
		private float m_EndHoldDuration = 1.2f;

		[Tooltip("保險：Fusion 動畫開始播放後超過這個時間仍沒收到 AnimEvent_Finish 就強制結束演出")]
		[SerializeField]
		private float m_TimeoutSeconds = 15f;

		private PPCharacterMergeRule m_Rule;

		private Vector2 m_CardAStagePos;

		private Vector2 m_CardBStagePos;

		private Vector2 m_CardAStartPos;

		private Vector2 m_CardBStartPos;

		private bool m_Playing;

		private bool m_GatherActive;

		private bool m_Committed;

		private bool m_AnimFinished;

		private void Awake()
		{
			m_CardAStagePos = m_CardARoot.anchoredPosition;
			m_CardBStagePos = m_CardBRoot.anchoredPosition;
		}

		private void LateUpdate()
		{
			if (m_GatherActive)
			{
				m_CardARoot.anchoredPosition = Vector2.LerpUnclamped(m_CardAStartPos, m_CardAStagePos, m_GatherProgress);
				m_CardBRoot.anchoredPosition = Vector2.LerpUnclamped(m_CardBStartPos, m_CardBStagePos, m_GatherProgress);
			}
		}

		public void Play(PPCharacterMergeRule rule)
		{
			if (!m_Playing)
			{
				m_Rule = rule;
				m_Playing = true;
				m_View.SelectPortrait(rule.SourceCharacterIdA);
				m_View.LockInteractable = true;
				m_View.SetInteractable(interactable: false);
				StartCoroutine(FusionSequence());
			}
		}

		private IEnumerator FusionSequence()
		{
			yield return null;
			Canvas.ForceUpdateCanvases();
			PPMenuView_InvestigationPortraitItem itemA = FindPortraitItem(m_Rule.SourceCharacterIdA);
			PPMenuView_InvestigationPortraitItem itemB = FindPortraitItem(m_Rule.SourceCharacterIdB);
			if (itemA == null || itemB == null)
			{
				PPLog.Error("[InvestigationFusion] 找不到 " + m_Rule.SourceCharacterIdA + " 或 " + m_Rule.SourceCharacterIdB + " 的頭像卡片，跳過演出直接合併資料");
				Commit();
				yield return EndSequence();
				yield break;
			}
			yield return ScrollPortraitListToShowCards(itemA, itemB);
			Canvas.ForceUpdateCanvases();
			SetupCard(m_CardARoot, m_CardA, itemA);
			SetupCard(m_CardBRoot, m_CardB, itemB);
			ClampRootIntoViewport(m_CardARoot);
			ClampRootIntoViewport(m_CardBRoot);
			SetupMergedCard();
			SetItemHidden(itemA, hidden: true);
			SetItemHidden(itemB, hidden: true);
			m_CardAStartPos = m_CardARoot.anchoredPosition;
			m_CardBStartPos = m_CardBRoot.anchoredPosition;
			m_GatherProgress = 0f;
			m_GatherActive = true;
			if (ValidateFusionClip())
			{
				m_AnimFinished = false;
				m_Animator.Play(m_FusionStateName, 0, 0f);
				float timeoutAt = Time.time + m_TimeoutSeconds;
				while (!m_AnimFinished && Time.time < timeoutAt)
				{
					yield return null;
				}
				if (!m_AnimFinished)
				{
					PPLog.Warning("[InvestigationFusion] 等不到 AnimEvent_Finish，強制結束演出（請確認動畫事件沒有被移除）");
				}
			}
			Commit();
			yield return EndSequence();
		}

		public void AnimEvent_Commit()
		{
			Commit();
		}

		public void AnimEvent_Finish()
		{
			m_AnimFinished = true;
		}

		private void Commit()
		{
			if (!m_Committed)
			{
				m_Committed = true;
				Singleton<PPMainApplication>.Instance.KeywordManager.CommitCharacterMerge(m_Rule);
			}
		}

		private IEnumerator EndSequence()
		{
			if (m_Animator != null)
			{
				m_Animator.enabled = false;
			}
			m_GatherActive = false;
			m_View.Rebuild(Singleton<PPMainApplication>.Instance.KeywordManager.GetAcquiredCharacterKeywords());
			m_View.SelectPortrait(m_Rule.MergedCharacterId);
			Canvas.ForceUpdateCanvases();
			PPMenuView_InvestigationPortraitItem realMergedItem = FindPortraitItem(m_Rule.MergedCharacterId);
			if (realMergedItem != null && m_CardMerged.gameObject.activeSelf)
			{
				m_CardMergedRoot.position = m_CardMerged.transform.position;
				((RectTransform)m_CardMerged.transform).anchoredPosition = Vector2.zero;
				m_CardMerged.transform.localScale = Vector3.one;
				SetItemHidden(realMergedItem, hidden: true);
				yield return ReturnMergedCard(realMergedItem);
				SetItemHidden(realMergedItem, hidden: false);
			}
			m_CardA.gameObject.SetActive(value: false);
			m_CardB.gameObject.SetActive(value: false);
			m_CardMerged.gameObject.SetActive(value: false);
			yield return new WaitForSeconds(m_EndHoldDuration);
			m_View.LockInteractable = false;
			m_View.OnCancel();
		}

		private IEnumerator ScrollPortraitListToShowCards(PPMenuView_InvestigationPortraitItem itemA, PPMenuView_InvestigationPortraitItem itemB)
		{
			if (m_PortraitScrollRect == null)
			{
				PPLog.Warning("[InvestigationFusion] 沒有頭像列 ScrollRect 參考，略過自動捲動");
				yield break;
			}
			RectTransform content = m_PortraitScrollRect.content;
			RectTransform rectTransform = ((m_PortraitScrollRect.viewport != null) ? m_PortraitScrollRect.viewport : ((RectTransform)m_PortraitScrollRect.transform));
			float num = content.rect.width - rectTransform.rect.width;
			if (num <= 0.01f)
			{
				yield break;
			}
			float num2 = (content.InverseTransformPoint(itemA.transform.position).x + content.InverseTransformPoint(itemB.transform.position).x) * 0.5f - content.rect.xMin;
			float targetX = Mathf.Clamp(rectTransform.rect.width * 0.5f - num2, 0f - num, 0f);
			if (m_ScrollSnapInterval > 0f)
			{
				targetX = Mathf.Clamp(Mathf.Round(targetX / m_ScrollSnapInterval) * m_ScrollSnapInterval, 0f - num, 0f);
			}
			float startX = content.anchoredPosition.x;
			if (!(Mathf.Abs(targetX - startX) < 0.5f))
			{
				for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.01f, m_ScrollDuration))
				{
					float x = Mathf.Lerp(startX, targetX, Mathf.SmoothStep(0f, 1f, t));
					content.anchoredPosition = new Vector2(x, content.anchoredPosition.y);
					yield return null;
				}
				content.anchoredPosition = new Vector2(targetX, content.anchoredPosition.y);
			}
		}

		private void ClampRootIntoViewport(RectTransform root)
		{
			if (!(m_PortraitScrollRect == null))
			{
				RectTransform rectTransform = ((m_PortraitScrollRect.viewport != null) ? m_PortraitScrollRect.viewport : ((RectTransform)m_PortraitScrollRect.transform));
				Vector3[] array = new Vector3[4];
				rectTransform.GetWorldCorners(array);
				float num = 28f * root.lossyScale.x;
				Vector3 position = root.position;
				position.x = Mathf.Clamp(position.x, array[0].x + num, array[2].x - num);
				root.position = position;
			}
		}

		private void SetupCard(RectTransform root, PPMenuView_InvestigationPortraitItem card, PPMenuView_InvestigationPortraitItem source)
		{
			root.position = source.transform.position;
			RectTransform rectTransform = (RectTransform)card.transform;
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.localScale = Vector3.one;
			card.UpdateView(source.CharacterId, null);
			card.UpdateSelected(m_View.SelectedCharacterId);
			card.UpdateBadgeIcon((m_View.CharacterKeywords?.FirstOrDefault((PPCharacterKeywordModel x) => x.CharacterId == source.CharacterId))?.HasNewKeywords() ?? false);
			card.gameObject.SetActive(value: true);
		}

		private void SetupMergedCard()
		{
			RectTransform rectTransform = (RectTransform)m_CardMerged.transform;
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.localScale = Vector3.one;
			m_CardMerged.UpdateView(m_Rule.MergedCharacterId, null);
			m_CardMerged.UpdateSelected(null);
			m_CardMerged.UpdateBadgeIcon(isNew: false);
			m_CardMerged.gameObject.SetActive(value: false);
		}

		private void SetItemHidden(PPMenuView_InvestigationPortraitItem item, bool hidden)
		{
			if (!item.TryGetComponent<CanvasGroup>(out var component))
			{
				component = item.gameObject.AddComponent<CanvasGroup>();
			}
			component.alpha = (hidden ? 0f : 1f);
		}

		private IEnumerator ReturnMergedCard(PPMenuView_InvestigationPortraitItem target)
		{
			Vector3 start = m_CardMergedRoot.position;
			for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.01f, m_ReturnDuration))
			{
				m_CardMergedRoot.position = Vector3.Lerp(start, target.transform.position, Mathf.SmoothStep(0f, 1f, t));
				yield return null;
			}
			m_CardMergedRoot.position = target.transform.position;
		}

		private bool ValidateFusionClip()
		{
			if (m_Animator == null || m_Animator.runtimeAnimatorController == null)
			{
				PPLog.Error("[InvestigationFusion] fx-layer 沒有設定 AnimatorController，跳過 Fusion 動畫直接收尾");
				return false;
			}
			bool flag = false;
			bool flag2 = false;
			AnimationClip[] animationClips = m_Animator.runtimeAnimatorController.animationClips;
			for (int i = 0; i < animationClips.Length; i++)
			{
				AnimationEvent[] events = animationClips[i].events;
				foreach (AnimationEvent obj in events)
				{
					if (obj.functionName == "AnimEvent_Commit")
					{
						flag = true;
					}
					if (obj.functionName == "AnimEvent_Finish")
					{
						flag2 = true;
					}
				}
			}
			if (!flag)
			{
				PPLog.Warning("[InvestigationFusion] Fusion 動畫缺少 AnimEvent_Commit 事件，資料會改在演出結束時才提交");
			}
			if (!flag2)
			{
				PPLog.Warning("[InvestigationFusion] Fusion 動畫缺少 AnimEvent_Finish 事件，會等到 Timeout 才結束演出");
			}
			return true;
		}

		private PPMenuView_InvestigationPortraitItem FindPortraitItem(string characterId)
		{
			return m_View.PortraitItems?.FirstOrDefault((PPMenuView_InvestigationPortraitItem x) => x.CharacterId == characterId);
		}
	}
}
