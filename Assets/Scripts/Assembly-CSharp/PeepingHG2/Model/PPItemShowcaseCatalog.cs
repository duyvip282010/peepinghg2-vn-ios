using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "item_showcase_catalog", menuName = "PeepingHG2/Item Showcase Catalog")]
	public class PPItemShowcaseCatalog : ScriptableObject
	{
		[Serializable]
		public class Entry
		{
			[Tooltip("節點用的展示 ID，不可重複")]
			public string Id;

			[Tooltip("給企劃看的說明，節點的下拉選單會一起顯示")]
			public string Note;

			[Tooltip("展示 prefab，根物件要掛 PPItemShowcase（可從 item-showcase-template.prefab 複製）")]
			public AssetReferenceGameObject Prefab;
		}

		[SerializeField]
		private List<Entry> m_Entries = new List<Entry>();

		public IReadOnlyList<Entry> Entries => m_Entries;

		public bool TryGet(string id, out Entry entry)
		{
			entry = null;
			if (string.IsNullOrEmpty(id))
			{
				return false;
			}
			foreach (Entry entry2 in m_Entries)
			{
				if (entry2 != null && entry2.Id == id)
				{
					entry = entry2;
					return true;
				}
			}
			return false;
		}
	}
}
