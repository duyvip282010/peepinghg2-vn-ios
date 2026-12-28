using System;
using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPUnderwearWallView : MonoBehaviour
	{
		[Serializable]
		public class Slot
		{
			[Tooltip("這一格是哪一件內衣。下拉只列出 items_meta 裡 isHint 的物品")]
			public PPHintItemId ItemId = new PPHintItemId();

			[Tooltip("解鎖後要顯示的物件。未解鎖時會被 SetActive(false)")]
			public GameObject Target;
		}

		[Header("每一格對應的內衣 id 與牆上物件")]
		[SerializeField]
		private List<Slot> m_Slots = new List<Slot>();

		private bool m_HasSubscribed;

		private void OnEnable()
		{
			TrySubscribe();
		}

		private void OnDisable()
		{
			Unsubscribe();
		}

		private void Update()
		{
			if (!m_HasSubscribed)
			{
				TrySubscribe();
			}
		}

		private void TrySubscribe()
		{
			PPUnderwearModel underwearModel = GetUnderwearModel();
			if (underwearModel != null)
			{
				underwearModel.OnUnderwearCollected -= HandleUnderwearCollected;
				underwearModel.OnUnderwearCollected += HandleUnderwearCollected;
				underwearModel.OnCollectionReloaded -= Refresh;
				underwearModel.OnCollectionReloaded += Refresh;
				PPGameModel gameModel = Singleton<PPMainApplication>.Instance.GameManager.GameModel;
				gameModel.OnLocationChanged -= Refresh;
				gameModel.OnLocationChanged += Refresh;
				m_HasSubscribed = true;
				Refresh();
			}
		}

		private void Unsubscribe()
		{
			m_HasSubscribed = false;
			PPUnderwearModel underwearModel = GetUnderwearModel();
			if (underwearModel != null)
			{
				underwearModel.OnUnderwearCollected -= HandleUnderwearCollected;
				underwearModel.OnCollectionReloaded -= Refresh;
				Singleton<PPMainApplication>.Instance.GameManager.GameModel.OnLocationChanged -= Refresh;
			}
		}

		private void HandleUnderwearCollected(string itemId)
		{
			Refresh();
		}

		public void Refresh()
		{
			PPUnderwearModel underwearModel = GetUnderwearModel();
			if (underwearModel == null)
			{
				return;
			}
			foreach (Slot slot in m_Slots)
			{
				if (slot != null && !(slot.Target == null))
				{
					bool flag = !PPHintItemId.IsNullOrEmpty(slot.ItemId) && underwearModel.HasCollected(slot.ItemId.Id);
					if (slot.Target.activeSelf != flag)
					{
						slot.Target.SetActive(flag);
					}
				}
			}
		}

		private static PPUnderwearModel GetUnderwearModel()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null || instance.GameManager == null)
			{
				return null;
			}
			return instance.GameManager.UnderwearModel;
		}
	}
}
