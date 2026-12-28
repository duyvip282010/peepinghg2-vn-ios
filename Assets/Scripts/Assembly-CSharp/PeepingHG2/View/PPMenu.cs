using System.Collections.Generic;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMenu : SingletonViewRootBase
	{
		private IUILayerManager m_UILayerManager;

		[Space]
		[SerializeField]
		[ParamLabel("調查紀錄")]
		private GameObject m_InvestigationMenuViewPrefab;

		[SerializeField]
		[ParamLabel("調查紀錄（身分合併演出）")]
		private GameObject m_InvestigationFusionMenuViewPrefab;

		[SerializeField]
		[ParamLabel("商店")]
		private GameObject m_ShopMenuViewPrefab;

		[SerializeField]
		[ParamLabel("按鈕商店")]
		private GameObject m_ButtonShopMenuViewPrefab;

		[SerializeField]
		[ParamLabel("技能樹（性愛技能）")]
		private GameObject m_SkillTreeMenuViewPrefab;

		[SerializeField]
		[ParamLabel("暫時背包")]
		private GameObject m_TempBagMenuViewPrefab;

		[SerializeField]
		[ParamLabel("社畜手冊大全")]
		private GameObject m_ManualViewPrefab;

		[SerializeField]
		[ParamLabel("中野凜洗澡互動頁面")]
		private GameObject m_RinShowerInteractionPrefab;

		[SerializeField]
		[ParamLabel("阻擋頁面")]
		private GameObject m_BlockViewPrefab;

		public static PPMenu Instance { get; private set; }

		protected override void Awake()
		{
			base.Awake();
			Instance = this;
		}

		public void Init(IUILayerManager uILayerManager)
		{
			m_UILayerManager = uILayerManager;
		}

		private T CreateMenuView<T>(GameObject prefab, bool destroyExisting = true) where T : PPPageViewBase
		{
			T val = CreateView<T>(prefab, destroyExisting);
			val.Init(m_UILayerManager, this);
			return val;
		}

		public void ShowMenu(PPPageViewBase pageView, bool closeCurrPage = true)
		{
			base.Show(canClickOutside: false);
			pageView.OpenPage();
			m_UILayerManager.Refresh();
		}

		public void ShowInvestigationMenu(PPStringEvent onKeywordSelected = null, PPSimpleEvent onCancel = null, GameObject prefabOverride = null)
		{
			PPMenuView_Investigation pPMenuView_Investigation = CreateMenuView<PPMenuView_Investigation>((prefabOverride != null) ? prefabOverride : m_InvestigationMenuViewPrefab);
			List<PPCharacterKeywordModel> acquiredCharacterKeywords = Singleton<PPMainApplication>.Instance.KeywordManager.GetAcquiredCharacterKeywords();
			pPMenuView_Investigation.UpdateView(acquiredCharacterKeywords, onKeywordSelected, onCancel);
			ShowMenu(pPMenuView_Investigation);
		}

		public void ShowInvestigationFusionMenu(string mergedCharacterId, PPSimpleEvent onComplete = null)
		{
			PPCharacterMergeRule ruleByMergedId = PPCharacterMergeRules.GetRuleByMergedId(mergedCharacterId);
			if (ruleByMergedId == null)
			{
				PPLog.Error("[InvestigationFusion] 找不到 " + mergedCharacterId + " 的合併規則，請先在 PPCharacterMergeRules 中設定");
				onComplete?.Invoke();
				return;
			}
			if (Singleton<PPMainApplication>.Instance.KeywordManager.IsMergeCompleted(ruleByMergedId))
			{
				PPLog.Warning("[InvestigationFusion] " + mergedCharacterId + " 已經合併過，略過演出");
				onComplete?.Invoke();
				return;
			}
			PPMenuView_Investigation pPMenuView_Investigation = CreateMenuView<PPMenuView_Investigation>(m_InvestigationFusionMenuViewPrefab);
			pPMenuView_Investigation.UpdateView(Singleton<PPMainApplication>.Instance.KeywordManager.GetAcquiredCharacterKeywords(), null, onComplete);
			ShowMenu(pPMenuView_Investigation);
			PPMenuView_InvestigationFusionDirector componentInChildren = pPMenuView_Investigation.GetComponentInChildren<PPMenuView_InvestigationFusionDirector>(includeInactive: true);
			if (componentInChildren == null)
			{
				PPLog.Error("[InvestigationFusion] 演出 prefab 上找不到 PPMenuView_InvestigationFusionDirector，跳過演出直接合併資料");
				Singleton<PPMainApplication>.Instance.KeywordManager.CommitCharacterMerge(ruleByMergedId);
				pPMenuView_Investigation.OnCancel();
			}
			else
			{
				componentInChildren.Play(ruleByMergedId);
			}
		}

		public void ShowShopMenu()
		{
			PPMenuView_Shop pPMenuView_Shop = CreateMenuView<PPMenuView_Shop>(m_ShopMenuViewPrefab);
			pPMenuView_Shop.UpdateView(new PPGoldShopSource(Singleton<PPMainApplication>.Instance.GameManager.GetShopItemList()));
			ShowMenu(pPMenuView_Shop);
		}

		public void ShowBagMenu()
		{
			List<PPBagItemModel> bagItemList = Singleton<PPMainApplication>.Instance.GameManager.GetBagItemList();
			PPMenuView_TempBag pPMenuView_TempBag = CreateMenuView<PPMenuView_TempBag>(m_TempBagMenuViewPrefab);
			pPMenuView_TempBag.UpdateView(bagItemList, PPExtension.GetUILocalizedText("Bag_No_Item"));
			ShowMenu(pPMenuView_TempBag);
		}

		public void ShowHintBagMenu()
		{
			List<PPBagItemModel> bagItemList = Singleton<PPMainApplication>.Instance.GameManager.GetBagItemList();
			bagItemList = bagItemList.FindAll((PPBagItemModel item) => item.Item.IsHint);
			PPMenuView_TempBag view = CreateMenuView<PPMenuView_TempBag>(m_TempBagMenuViewPrefab);
			view.UpdateView(bagItemList, PPExtension.GetUILocalizedText("Bag_No_Underwear"), (string itemId) =>
			{
				SniffUnderwear(itemId);
				view.OnCancel();
			});
			ShowMenu(view);
		}

		public void SniffUnderwear(string itemId)
		{
			string underwearWangDesc = Singleton<PPMainApplication>.Instance.StoryManager.GetUnderwearWangDesc(itemId);
			if (!string.IsNullOrEmpty(underwearWangDesc) && Singleton<PPMainApplication>.Instance.StoryManager.IsHintReplacedByItemId(itemId))
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(underwearWangDesc, () =>
				{
					Singleton<PPMainApplication>.Instance.GameManager.RemoveItem(itemId);
				});
			}
			else if (!string.IsNullOrEmpty(underwearWangDesc))
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(underwearWangDesc, () =>
				{
					ShowUnderwearHint(itemId);
				});
			}
			else
			{
				ShowUnderwearHint(itemId);
			}
		}

		public string SniffRandomUnderwear(string actorId)
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			IReadOnlyList<string> allUnderwearIds = instance.GameManager.UnderwearModel.GetAllUnderwearIds(actorId);
			if (allUnderwearIds == null || allUnderwearIds.Count == 0)
			{
				PPLog.Warning("[PPMenu] SniffRandomUnderwear：" + actorId + " 沒有內衣清單");
				return null;
			}
			string text = allUnderwearIds[Random.Range(0, allUnderwearIds.Count)];
			if (!instance.GameManager.AddItem(text))
			{
				return null;
			}
			SniffUnderwear(text);
			return text;
		}

		private void ShowUnderwearHint(string itemId)
		{
			PPStoryManager storyManager = Singleton<PPMainApplication>.Instance.StoryManager;
			if (!string.IsNullOrEmpty(storyManager.GetActorIdByItemId(itemId)))
			{
				string hintStoryIdByItemId = storyManager.GetHintStoryIdByItemId(itemId);
				storyManager.RevealHintByItemId(itemId);
				Singleton<PPMainApplication>.Instance.GameManager.RemoveItem(itemId);
				if (!string.IsNullOrEmpty(hintStoryIdByItemId))
				{
					Singleton<PPMainApplication>.Instance.StartDialogue(hintStoryIdByItemId);
				}
			}
		}

		public void ShowSkillTreeMenu()
		{
			if (m_SkillTreeMenuViewPrefab == null)
			{
				PPLog.Error("[PPMenu] 還沒指定技能樹頁面 prefab（m_SkillTreeMenuViewPrefab），請在場景的 PPMenu 上拉 skill-tree-menu-view");
				return;
			}
			PPMenuView_SkillTree pageView = CreateMenuView<PPMenuView_SkillTree>(m_SkillTreeMenuViewPrefab);
			ShowMenu(pageView);
		}

		public void ShowButtonShopMenu()
		{
			PPGameManager gameManager = Singleton<PPMainApplication>.Instance.GameManager;
			PPMenuView_Shop pPMenuView_Shop = CreateMenuView<PPMenuView_Shop>(m_ButtonShopMenuViewPrefab);
			pPMenuView_Shop.UpdateView(new PPButtonShopSource(gameManager.GetButtonShopList(), gameManager.ButtonShopCurrencyItemIds));
			ShowMenu(pPMenuView_Shop);
		}

		public void ShowManual(string Id = null, bool isForce = false, PPSimpleEvent OnComplete = null, int pageIndex = 0)
		{
			PPManualManager manualManager = Singleton<PPMainApplication>.Instance.ManualManager;
			if (Id != null)
			{
				if (!manualManager.HasEntry(Id))
				{
					PPLog.Warning("[PPMenu] ShowManual: 手冊設定裡沒有條目 " + Id + "，請確認 Google Sheet 的 id 欄與 PPConst.ManualId_* 一致");
					OnComplete?.Invoke();
					return;
				}
				if (!isForce)
				{
					if (manualManager.HasCheckedTutorial(Id))
					{
						OnComplete?.Invoke();
						return;
					}
				}
				else
				{
					manualManager.Unlock(Id);
				}
			}
			PPMenuView_Manual pPMenuView_Manual = CreateMenuView<PPMenuView_Manual>(m_ManualViewPrefab);
			pPMenuView_Manual.UpdateView(Id, pageIndex, OnComplete);
			ShowMenu(pPMenuView_Manual);
		}

		public void TryShowTutorial(string Id)
		{
			ShowManual(Id);
		}

		public void ShowRinShowerMenu(PPSimpleEvent onComplete = null)
		{
			PPMenuView_RinShower pPMenuView_RinShower = CreateMenuView<PPMenuView_RinShower>(m_RinShowerInteractionPrefab);
			pPMenuView_RinShower.UpdateView();
			ShowMenu(pPMenuView_RinShower);
			onComplete?.Invoke();
		}

		public void ShowBlock(PPSimpleEvent onClicked = null)
		{
			PPPageView_Block pPPageView_Block = CreateMenuView<PPPageView_Block>(m_BlockViewPrefab);
			pPPageView_Block.SetClickCallback(onClicked);
			ShowMenu(pPPageView_Block);
		}
	}
}
