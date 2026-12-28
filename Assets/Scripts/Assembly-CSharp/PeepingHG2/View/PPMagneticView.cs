using System.Collections.Generic;
using Common.Utilities;
using FMODUnity;
using LuXuan.Localization;
using LuXuan.UI;
using PeepingHG2.HUD;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View
{
	public class PPMagneticView : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
	{
		[SerializeField]
		private string m_ID;

		[Tooltip("舊版的單一關鍵字欄位。已改用 m_KeywordIds，執行期會把這裡的值併進去，新的設定請填 m_KeywordIds。")]
		[SerializeField]
		private string m_KeywordId;

		[Tooltip("拖動這顆磁鐵時要一次收集的關鍵字。特效之間的時間差由 KeywordCollectEffectPlayer 統一處理。")]
		[SerializeField]
		private PPKeywordId[] m_KeywordIds;

		[SerializeField]
		private string m_DialogueId;

		[SerializeField]
		private RectTransform m_RectTransform;

		[Tooltip("勾起來這顆磁鐵就完全不能拖動（只擋移動，關鍵字收集與對話照常）。")]
		[SerializeField]
		private bool m_Locked;

		[Tooltip("劇情表的 trigger_id。按下磁鐵時查表：有選到列就播那列並視為「被擋住、不能移動」；沒選到列（阻擋列全被 skip_condition 跳過）才能移動。留空＝不查表。")]
		[SerializeField]
		private PPTriggerId m_TriggerId;

		[Tooltip("填了就只在這個 condition 完成時顯示磁鐵（走 HasCompletedConditionId，支援 Key_／item_ 等前綴）。留空＝永遠顯示。")]
		[SerializeField]
		private string m_VisibleConditionId;

		[Header("Reference")]
		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[SerializeField]
		private Animator anim;

		[Tooltip("滑鼠 hover／按下時要播的轉場效果，沒掛就不播。Normal/Highlighted/Pressed 三種狀態會用到。")]
		[SerializeField]
		private UITransition m_HoverTransition;

		[Header("SFX_Path")]
		[SerializeField]
		private EventReference sfxRef_Lift;

		[SerializeField]
		private EventReference sfxRef_Attach;

		private PPPageView_FridgeCalendar m_ParentPage;

		[SerializeField]
		private Canvas m_Canvas;

		private Vector2 m_LogicalAnchoredPosition;

		private KeywordCollectorClickableDelegate _keywordDelegate;

		private const string _collectEffectTextSettingKey = "Generic_Normal";

		private const float _collectEffectFontSize = 30f;

		private bool _isHovering;

		private bool _isPointerDown;

		private bool _isBlockedByStory;

		private List<string> _effectiveKeywordIds;

		private PPMagneticManager m_Manager => Singleton<PPMainApplication>.Instance.MagneticManager;

		private PPAudioManager m_AudioManager => Singleton<PPMainApplication>.Instance.AudioManager;

		public string ID => m_ID;

		public RectTransform RectTransform => m_RectTransform;

		public bool IsLocked => m_Locked;

		private List<string> EffectiveKeywordIds
		{
			get
			{
				if (_effectiveKeywordIds == null)
				{
					_effectiveKeywordIds = new List<string>();
					if (!string.IsNullOrEmpty(m_KeywordId))
					{
						_effectiveKeywordIds.Add(m_KeywordId);
					}
					if (m_KeywordIds != null)
					{
						PPKeywordId[] keywordIds = m_KeywordIds;
						foreach (PPKeywordId pPKeywordId in keywordIds)
						{
							if (!PPKeywordId.IsNullOrEmpty(pPKeywordId) && !_effectiveKeywordIds.Contains(pPKeywordId.Id))
							{
								_effectiveKeywordIds.Add(pPKeywordId.Id);
							}
						}
					}
				}
				return _effectiveKeywordIds;
			}
		}

		public void Init(string id, PPPageView_FridgeCalendar parentPage)
		{
			m_ID = id;
			m_ParentPage = parentPage;
			m_Canvas = GetComponentInParent<Canvas>();
			_keywordDelegate = Singleton<PPCoreApplication>.Instance.MainHUDPresenter;
			UpdateView();
			CheckUncollectedKeyword();
		}

		public void UpdateView()
		{
			PPMagneticModel magnetic = m_Manager.GetMagnetic(m_ID);
			if (magnetic != null)
			{
				m_RectTransform.anchoredPosition = magnetic.Position;
			}
			if (!string.IsNullOrEmpty(m_VisibleConditionId))
			{
				gameObject.SetActive(Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(m_VisibleConditionId));
			}
			PPPartySettingsMeta pPPartySettingsMeta = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.PartySettingsMeta : null);
			if (pPPartySettingsMeta != null && pPPartySettingsMeta.IsPartyMagnet(m_ID))
			{
				gameObject.SetActive(pPPartySettingsMeta.IsUnlocked(Singleton<PPMainApplication>.Instance.StoryManager));
			}
		}

		private void CheckUncollectedKeyword()
		{
			_ = EffectiveKeywordIds.Count;
		}

		public bool HasUncollectedKeyword()
		{
			PPKeywordManager keywordManager = Singleton<PPMainApplication>.Instance.KeywordManager;
			foreach (string effectiveKeywordId in EffectiveKeywordIds)
			{
				if (!keywordManager.HasCompletedKeyId(effectiveKeywordId))
				{
					return true;
				}
			}
			return false;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			_isPointerDown = true;
			DoHoverTransition(UITranstionState.Pressed, instant: false);
			_isBlockedByStory = TryTriggerBlockingStory();
			if (!_isBlockedByStory)
			{
				if (IsMovable())
				{
					anim.SetTrigger("Drag");
					m_AudioManager.PlayOneShot(sfxRef_Lift);
					m_RectTransform.SetAsLastSibling();
					m_LogicalAnchoredPosition = m_RectTransform.anchoredPosition;
					TryCollectKeyword();
				}
				TryTriggerDialogue();
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (m_Locked && !_isBlockedByStory)
			{
				TryCollectKeyword();
				if (!IsHoverTransitionEnabled())
				{
					ResetHoverTransition(instant: false);
				}
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			_isPointerDown = false;
			DoHoverTransition(_isHovering ? UITranstionState.Highlighted : UITranstionState.Normal, instant: false);
			if (IsMovable())
			{
				anim.SetTrigger("Drop");
				m_AudioManager.PlayOneShot(sfxRef_Attach);
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			_isHovering = true;
			if (!_isPointerDown)
			{
				DoHoverTransition(UITranstionState.Highlighted, instant: false);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			_isHovering = false;
			if (!_isPointerDown)
			{
				DoHoverTransition(UITranstionState.Normal, instant: false);
			}
		}

		private void OnDisable()
		{
			_isHovering = false;
			_isPointerDown = false;
			ResetHoverTransition(instant: true);
		}

		private bool IsHoverTransitionEnabled()
		{
			if (m_HoverTransition == null)
			{
				return false;
			}
			if (m_Locked && EffectiveKeywordIds.Count > 0)
			{
				return HasUncollectedKeyword();
			}
			return true;
		}

		private void DoHoverTransition(UITranstionState state, bool instant)
		{
			if (IsHoverTransitionEnabled())
			{
				m_HoverTransition.DoTransition(null, state, instant);
			}
		}

		private void ResetHoverTransition(bool instant)
		{
			if (!(m_HoverTransition == null))
			{
				m_HoverTransition.DoTransition(null, UITranstionState.Normal, instant);
			}
		}

		private void TryTriggerDialogue()
		{
			if (!string.IsNullOrEmpty(m_DialogueId))
			{
				PPMagneticModel magnetic = m_Manager.GetMagnetic(m_ID);
				if (magnetic != null && !magnetic.HasTriggeredDialogue)
				{
					Singleton<PPMainApplication>.Instance.StartDialogue(m_DialogueId);
					m_Manager.SetDialogueTriggered(m_ID);
				}
			}
		}

		private void TryCollectKeyword()
		{
			if (EffectiveKeywordIds.Count == 0 || _keywordDelegate == null)
			{
				return;
			}
			PPKeywordManager keywordManager = Singleton<PPMainApplication>.Instance.KeywordManager;
			foreach (string effectiveKeywordId in EffectiveKeywordIds)
			{
				if (!keywordManager.HasCompletedKeyId(effectiveKeywordId))
				{
					string collectEffectText = KeywordCollectUtil.GetCollectEffectText(effectiveKeywordId, effectiveKeywordId);
					KeywordCollectedEffectDto effectDto = new KeywordCollectedEffectDto
					{
						LocalizedTextProperty = new LocalizedTextProperty(collectEffectText, null),
						TextSettingKey = "Generic_Normal",
						FontSize = 30f,
						StartPositon = transform.position
					};
					_keywordDelegate.OnKeywordCollectorClickableCollect(effectiveKeywordId, effectDto);
				}
			}
			CheckUncollectedKeyword();
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (IsMovable())
			{
				m_CanvasGroup.blocksRaycasts = false;
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (!(m_Canvas == null) && !(m_ParentPage == null) && IsMovable())
			{
				m_LogicalAnchoredPosition += eventData.delta / m_Canvas.scaleFactor;
				m_RectTransform.anchoredPosition = m_LogicalAnchoredPosition;
				PPCalendarGridView snapGrid = m_ParentPage.GetSnapGrid(m_ID, eventData.position);
				if (snapGrid != null)
				{
					m_RectTransform.position = snapGrid.RectTransform.position;
				}
				if (m_ParentPage.Confiner != null)
				{
					Vector3 position = m_RectTransform.position;
					Vector3 position2 = m_ParentPage.ClampToConfiner(position);
					m_RectTransform.position = position2;
				}
				if (snapGrid == null)
				{
					m_LogicalAnchoredPosition = m_RectTransform.anchoredPosition;
				}
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (!IsMovable())
			{
				return;
			}
			m_CanvasGroup.blocksRaycasts = true;
			if (m_ParentPage == null)
			{
				return;
			}
			Vector2 screenPoint = m_RectTransform.position;
			var (weekDay, timeOfDay, flag) = m_ParentPage.GetGridData(screenPoint);
			if (flag && m_ParentPage.TryHandlePartyMagnetDrop(m_ID, weekDay, timeOfDay, m_RectTransform.anchoredPosition))
			{
				return;
			}
			if (flag)
			{
				m_ParentPage.ResetOtherPartyMagnetsOnSlot(m_ID, weekDay, timeOfDay);
				m_Manager.UpdateMagnetic(m_ID, weekDay, timeOfDay, m_RectTransform.anchoredPosition, isOutOfTimeslot: false, m_Manager.GetMagnetic(m_ID)?.HasTriggeredDialogue ?? false);
				string snapDialogue = m_ParentPage.GetSnapDialogue(m_ID, weekDay, timeOfDay);
				if (!string.IsNullOrEmpty(snapDialogue))
				{
					Singleton<PPMainApplication>.Instance.StartDialogue(snapDialogue);
				}
			}
			else
			{
				PPMagneticModel magnetic = m_Manager.GetMagnetic(m_ID);
				PPWeekday weekDay2 = magnetic?.WeekDay ?? PPWeekday.Monday;
				PPTimeOfDay timeOfDay2 = magnetic?.TimeOfDay ?? PPTimeOfDay.Morning;
				bool hasTriggeredDialogue = magnetic?.HasTriggeredDialogue ?? false;
				m_Manager.UpdateMagnetic(m_ID, weekDay2, timeOfDay2, m_RectTransform.anchoredPosition, isOutOfTimeslot: true, hasTriggeredDialogue);
			}
			m_ParentPage.UpdateSnapConditions(m_ID);
		}

		private bool IsMovable()
		{
			if (m_Locked)
			{
				return false;
			}
			return !_isBlockedByStory;
		}

		private bool TryTriggerBlockingStory()
		{
			if (PPTriggerId.IsNullOrEmpty(m_TriggerId))
			{
				return false;
			}
			PPStoryModel pPStoryModel = Singleton<PPMainApplication>.Instance.StoryManager.TryGetStoryModelByTriggerId(m_TriggerId, verbose: false);
			if (pPStoryModel == null)
			{
				return false;
			}
			Singleton<PPMainApplication>.Instance.TriggerStoryByModel(pPStoryModel);
			return true;
		}
	}
}
