using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMenuView_TempBag : PPPageViewBase, IPPMenuView_TempBagItemDelegate, IPPMenuView_TempBagItemSelectedDelegate
	{
		[SerializeField]
		private RectTransform m_ItemContainer;

		[SerializeField]
		private PPMenuView_TempBagItem m_ItemPrefab;

		[SerializeField]
		private PPMenuView_TempBagItemSelected m_ItemSelectedView;

		[SerializeField]
		private TextMeshProUGUI m_EmptyInfoText;

		private List<PPMenuView_TempBagItem> m_ItemViews;

		private PPStringEvent m_OnItemUsed;

		public void UpdateView(List<PPBagItemModel> itemList, string emptyInfoText, PPStringEvent onItemUsed = null)
		{
			m_OnItemUsed = onItemUsed;
			m_ItemSelectedView.Init(this);
			m_ItemViews = new List<PPMenuView_TempBagItem>();
			foreach (PPBagItemModel item in itemList)
			{
				PPMenuView_TempBagItem pPMenuView_TempBagItem = Object.Instantiate(m_ItemPrefab, m_ItemContainer);
				pPMenuView_TempBagItem.UpdateView(item, this);
				m_ItemViews.Add(pPMenuView_TempBagItem);
			}
			if (itemList.Count == 0)
			{
				m_EmptyInfoText.text = emptyInfoText;
			}
			else
			{
				m_EmptyInfoText.text = "";
			}
			bool flag = itemList.Count > 0;
			m_ItemSelectedView.gameObject.SetActive(flag);
			if (flag)
			{
				OnBagItemClicked(itemList[0]);
				m_FirstFocusWhenInteractable = m_ItemViews[0].gameObject;
			}
		}

		public void OnBagItemClicked(PPBagItemModel item)
		{
			m_ItemSelectedView.gameObject.SetActive(value: true);
			m_ItemSelectedView.UpdateView(item.Item);
			foreach (PPMenuView_TempBagItem itemView in m_ItemViews)
			{
				itemView.UpdateSelected(item);
			}
		}

		public void TryUseKeyCuttingTool()
		{
			if (!Singleton<PPMainApplication>.Instance.GameManager.HasItemInBag("item_IoriKey"))
			{
				Singleton<PPMainApplication>.Instance.StartDialogue("KeyCuttingTool-Nokey");
				return;
			}
			Singleton<PPMainApplication>.Instance.StartDialogue("KeyCuttingTool-Start", () =>
			{
				OnCancel();
				PPPage.Instance.ShowKeyMakingGame();
			});
		}

		private void OpenMiniMapPage()
		{
			OnCancel();
			PPPage.Instance.ShowMiniMap();
		}

		public void HandleCloseClick()
		{
			OnCancel();
		}

		public bool IsButtonActive(string itemId)
		{
			if (itemId == "item_keyCuttingTool")
			{
				return !Singleton<PPMainApplication>.Instance.GameManager.HasItemInBag("item_IoriKey_duplicated");
			}
			if (itemId == "item_boost_remote")
			{
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				PPSaveLoadManager saveLoadManager = instance.SaveLoadManager;
				if (saveLoadManager == null || saveLoadManager.CanSaveNow)
				{
					return !instance.IsMonitorActive;
				}
				return false;
			}
			return m_OnItemUsed != null;
		}

		public void OnUseItem(string itemId)
		{
			if (!(itemId == "item_keyCuttingTool"))
			{
				if (itemId == "item_boost_remote")
				{
					OpenMiniMapPage();
				}
			}
			else
			{
				TryUseKeyCuttingTool();
			}
			m_OnItemUsed?.Invoke(itemId);
		}
	}
}
