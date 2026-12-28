using System;
using UnityEngine.Localization.Tables;

namespace LuXuan.Localization
{
	[Serializable]
	public readonly struct LocalizationKey : IEquatable<LocalizationKey>
	{
		public readonly TableReference Table;

		public readonly TableEntryReference TableEntry;

		public LocalizationKey(string tableKey, string tableEntryKey)
		{
			Table = tableKey;
			TableEntry = tableEntryKey;
		}

		public LocalizationKey(Guid tableGuid, long tableEntryKeyId)
		{
			Table = tableGuid;
			TableEntry = tableEntryKeyId;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj is LocalizationKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public bool Equals(LocalizationKey other)
		{
			if (Table.Equals(other.Table))
			{
				return TableEntry.Equals(other.TableEntry);
			}
			return false;
		}

		public override string ToString()
		{
			return $"{Table}.{TableEntry}";
		}
	}
}
