using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	public class PPUnderwearModel
	{
		public const string ActorId_Iori = "IoriSato";

		public const string ActorId_Rin = "RinNakano";

		public const string ActorId_Himari = "HimariKimura";

		private const int LegacySequentialPoolSize = 9;

		private const string RinStockingsRewardId = "item_RinSocks10";

		private readonly string[] m_IoriUnderwearIds = new string[10] { "item_IoriUnderwear1", "item_IoriUnderwear2", "item_IoriUnderwear3", "item_IoriUnderwear4", "item_IoriUnderwear5", "item_IoriUnderwear6", "item_IoriUnderwear7", "item_IoriUnderwear8", "item_IoriUnderwear9", "item_IoriUnderwear10" };

		private readonly string[] m_RinUnderwearIds = new string[10] { "item_RinSocks1", "item_RinSocks2", "item_RinSocks3", "item_RinSocks4", "item_RinSocks5", "item_RinSocks6", "item_RinSocks7", "item_RinSocks8", "item_RinSocks9", "item_RinSocks10" };

		private readonly string[] m_HimariUnderwearIds = new string[10] { "item_HimariUnderwear1", "item_HimariUnderwear2", "item_HimariUnderwear3", "item_HimariUnderwear4", "item_HimariUnderwear5", "item_HimariUnderwear6", "item_HimariUnderwear7", "item_HimariUnderwear8", "item_HimariUnderwear9", "item_HimariUnderwear10" };

		private static readonly string[] s_EmptyIds = new string[0];

		private readonly HashSet<string> m_CollectedIds = new HashSet<string>();

		private readonly Dictionary<string, string> m_PendingIds = new Dictionary<string, string>();

		private readonly HashSet<string> m_TakenTodayActorIds = new HashSet<string>();

		public int IoriGetCount { get; private set; }

		public int RinGetCount { get; private set; }

		public int HimariGetCount { get; private set; }

		public IReadOnlyCollection<string> PendingIds => m_PendingIds.Values;

		public IReadOnlyCollection<string> CollectedIds => m_CollectedIds;

		public event Action<string> OnUnderwearCollected;

		public event Action OnCollectionReloaded;

		public event Action OnPendingChanged;

		public static PPUnderwearModel Create()
		{
			return new PPUnderwearModel();
		}

		private PPUnderwearModel()
		{
			IoriGetCount = 0;
			RinGetCount = 0;
			HimariGetCount = 0;
		}

		internal string GetNextUnderwearId(string actorId)
		{
			string[] underwearIds = GetUnderwearIds(actorId);
			if (underwearIds.Length == 0)
			{
				return null;
			}
			if (!m_PendingIds.TryGetValue(actorId, out var value))
			{
				return SelectUnderwearId(underwearIds);
			}
			return value;
		}

		internal void RecordLaundryPickup(string actorId, string itemId)
		{
			m_PendingIds.Remove(actorId);
			m_TakenTodayActorIds.Add(actorId);
			switch (actorId)
			{
			case "IoriSato":
				IoriGetCount++;
				break;
			case "RinNakano":
				RinGetCount++;
				break;
			case "HimariKimura":
				HimariGetCount++;
				break;
			}
			if (m_CollectedIds.Add(itemId))
			{
				OnUnderwearCollected?.Invoke(itemId);
			}
			OnPendingChanged?.Invoke();
		}

		public string PeekNextUnderwearId(string actorId)
		{
			if (string.IsNullOrEmpty(actorId) || m_TakenTodayActorIds.Contains(actorId))
			{
				return null;
			}
			if (m_PendingIds.TryGetValue(actorId, out var value))
			{
				return value;
			}
			string[] underwearIds = GetUnderwearIds(actorId);
			if (underwearIds.Length == 0)
			{
				return null;
			}
			string text = SelectUnderwearId(underwearIds);
			m_PendingIds[actorId] = text;
			OnPendingChanged?.Invoke();
			return text;
		}

		public void ResetDailyPending()
		{
			m_TakenTodayActorIds.Clear();
			m_PendingIds.Clear();
			OnPendingChanged?.Invoke();
		}

		private string SelectUnderwearId(string[] ids, string pendingId = null)
		{
			if (pendingId != null && !HasCollected(pendingId))
			{
				return pendingId;
			}
			string[] array = Array.FindAll(ids, (string id) => !HasCollected(id));
			if (array.Length != 0)
			{
				return array[UnityEngine.Random.Range(0, array.Length)];
			}
			return pendingId ?? ids[UnityEngine.Random.Range(0, ids.Length)];
		}

		private string FindActorIdByUnderwearId(string itemId)
		{
			if (Array.IndexOf(m_IoriUnderwearIds, itemId) >= 0)
			{
				return "IoriSato";
			}
			if (Array.IndexOf(m_RinUnderwearIds, itemId) >= 0)
			{
				return "RinNakano";
			}
			if (Array.IndexOf(m_HimariUnderwearIds, itemId) >= 0)
			{
				return "HimariKimura";
			}
			return null;
		}

		private void ReloadPending(IReadOnlyList<string> pendingIds)
		{
			m_TakenTodayActorIds.Clear();
			m_PendingIds.Clear();
			if (pendingIds == null)
			{
				return;
			}
			foreach (string pendingId in pendingIds)
			{
				string text = FindActorIdByUnderwearId(pendingId);
				if (text != null)
				{
					m_PendingIds[text] = SelectUnderwearId(GetUnderwearIds(text), pendingId);
				}
			}
		}

		public IReadOnlyList<string> GetAllUnderwearIds(string actorId)
		{
			return GetUnderwearIds(actorId);
		}

		public bool HasCollected(string itemId)
		{
			if (!string.IsNullOrEmpty(itemId))
			{
				return m_CollectedIds.Contains(itemId);
			}
			return false;
		}

		internal void RecordStoryReward(string itemId)
		{
			string text = FindActorIdByUnderwearId(itemId);
			if (text != null && m_CollectedIds.Add(itemId))
			{
				bool flag = false;
				if (m_PendingIds.TryGetValue(text, out var value) && value == itemId)
				{
					string text2 = SelectUnderwearId(GetUnderwearIds(text), value);
					flag = text2 != value;
					m_PendingIds[text] = text2;
				}
				OnUnderwearCollected?.Invoke(itemId);
				if (flag)
				{
					OnPendingChanged?.Invoke();
				}
			}
		}

		private string[] GetUnderwearIds(string actorId)
		{
			return actorId switch
			{
				"IoriSato" => m_IoriUnderwearIds, 
				"RinNakano" => m_RinUnderwearIds, 
				"HimariKimura" => m_HimariUnderwearIds, 
				_ => s_EmptyIds, 
			};
		}

		public void Reload(int ioriGetCount, int rinGetCount, int himariGetCount, IReadOnlyList<string> collectedIds, IReadOnlyList<string> pendingIds, bool hasReceivedRinStoryReward = false)
		{
			IoriGetCount = ioriGetCount;
			RinGetCount = rinGetCount;
			HimariGetCount = himariGetCount;
			m_CollectedIds.Clear();
			if (collectedIds == null || collectedIds.Count == 0)
			{
				RestoreLegacyCollected(m_IoriUnderwearIds, ioriGetCount);
				RestoreLegacyCollected(m_RinUnderwearIds, rinGetCount);
				RestoreLegacyCollected(m_HimariUnderwearIds, himariGetCount);
			}
			else
			{
				foreach (string collectedId in collectedIds)
				{
					if (!string.IsNullOrEmpty(collectedId))
					{
						m_CollectedIds.Add(collectedId);
					}
				}
			}
			if (hasReceivedRinStoryReward)
			{
				m_CollectedIds.Add("item_RinSocks10");
			}
			ReloadPending(pendingIds);
			OnPendingChanged?.Invoke();
			OnCollectionReloaded?.Invoke();
		}

		private void RestoreLegacyCollected(string[] ids, int getCount)
		{
			if (getCount > 0)
			{
				int num = Math.Min(getCount, 9);
				for (int i = 0; i < num && i < ids.Length; i++)
				{
					m_CollectedIds.Add(ids[i]);
				}
			}
		}
	}
}
