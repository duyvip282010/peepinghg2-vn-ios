using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMenuView_Shop : PPPageViewBase, IPPMenuView_ShopItemDelegate
	{
		[Header("UI")]
		[SerializeField]
		private PPMenuView_ShopCurrencyBar m_CurrencyBar;

		[SerializeField]
		private RectTransform m_ItemContainer;

		[SerializeField]
		private GameObject m_ItemPrefab;

		[SerializeField]
		private PPMenuView_ShopItemSelected m_ItemSelectedView;

		[Tooltip("（選填）沒有任何商品時顯示的物件")]
		[SerializeField]
		private GameObject m_EmptyObj;

		private List<PPMenuView_ShopItem> m_ItemViews;

		private IPPShopSource m_Source;

		private string m_SelectedItemId;

		public void UpdateView(IPPShopSource source)
		{
			m_Source = source;
			m_ItemViews = new List<PPMenuView_ShopItem>();
			List<PPItemModel> itemList = source.GetItemList();
			foreach (PPItemModel item in itemList)
			{
				PPMenuView_ShopItem component = Object.Instantiate(m_ItemPrefab, m_ItemContainer).GetComponent<PPMenuView_ShopItem>();
				component.UpdateView(item, source, this);
				m_ItemViews.Add(component);
			}
			bool flag = m_ItemViews.Count > 0;
			m_ItemSelectedView.gameObject.SetActive(flag);
			if (m_EmptyObj != null)
			{
				m_EmptyObj.SetActive(!flag);
			}
			if (flag)
			{
				m_ItemSelectedView.Init(source);
				OnShopItemClicked(itemList[0]);
				m_FirstFocusWhenInteractable = m_ItemViews[0].gameObject;
			}
			if (m_CurrencyBar != null)
			{
				m_CurrencyBar.Init(source);
			}
			m_Source.OnChanged += HandleSourceChanged;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (m_Source != null)
			{
				m_Source.OnChanged -= HandleSourceChanged;
				m_Source.Dispose();
			}
		}

		private void HandleSourceChanged()
		{
			if (m_CurrencyBar != null)
			{
				m_CurrencyBar.UpdateView();
			}
			foreach (PPMenuView_ShopItem itemView in m_ItemViews)
			{
				itemView.Refresh();
			}
			m_ItemSelectedView.Refresh();
		}

		public void OnShopItemClicked(PPItemModel item)
		{
			m_SelectedItemId = item.ItemId;
			m_ItemSelectedView.UpdateView(item);
			foreach (PPMenuView_ShopItem itemView in m_ItemViews)
			{
				itemView.UpdateSelected(item);
			}
		}

		public void HandleBuyItemClick()
		{
			if (m_Source.Buy(m_SelectedItemId))
			{
				string storyIdAfterBuy = m_Source.GetStoryIdAfterBuy(m_SelectedItemId);
				if (!string.IsNullOrEmpty(storyIdAfterBuy))
				{
					OnCancel();
					Singleton<PPMainApplication>.Instance.StartDialogue(storyIdAfterBuy);
				}
			}
		}

		public void HandleCloseClick()
		{
			OnCancel();
		}
	}
}
