using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMenuView_ShopCurrencyBar : MonoBehaviour
	{
		[SerializeField]
		private PPMenuView_ShopCurrencyItem[] m_CurrencyItems;

		private IPPShopSource m_Source;

		public void Init(IPPShopSource source)
		{
			m_Source = source;
			UpdateView();
		}

		public void UpdateView()
		{
			if (m_Source == null)
			{
				return;
			}
			List<PPShopCurrencyData> currencyList = m_Source.GetCurrencyList();
			for (int i = 0; i < m_CurrencyItems.Length; i++)
			{
				bool flag = i < currencyList.Count;
				m_CurrencyItems[i].gameObject.SetActive(flag);
				if (flag)
				{
					m_CurrencyItems[i].UpdateView(currencyList[i]);
				}
			}
		}
	}
}
