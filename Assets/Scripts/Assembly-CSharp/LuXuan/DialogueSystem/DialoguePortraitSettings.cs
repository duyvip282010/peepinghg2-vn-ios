using System;

namespace LuXuan.DialogueSystem
{
	[Serializable]
	public struct DialoguePortraitSettings : IEquatable<DialoguePortraitSettings>
	{
		public DialoguePortraitId PortraitId;

		public DialoguePortraitType PortraitType;

		public string PortraitAssetPath;

		public DialoguePortraitSettings(DialoguePortraitId portraitId, DialoguePortraitType portraitType, string portraitAssetPath)
		{
			PortraitId = portraitId;
			PortraitType = portraitType;
			PortraitAssetPath = portraitAssetPath;
		}

		public override readonly int GetHashCode()
		{
			return PortraitType.GetHashCode() ^ PortraitId.GetHashCode() ^ PortraitAssetPath.GetHashCode();
		}

		public override readonly bool Equals(object obj)
		{
			if (obj is DialoguePortraitSettings other)
			{
				return Equals(other);
			}
			return false;
		}

		public readonly bool Equals(DialoguePortraitSettings other)
		{
			if (PortraitType == other.PortraitType && PortraitId == other.PortraitId)
			{
				return PortraitAssetPath == other.PortraitAssetPath;
			}
			return false;
		}

		public override readonly string ToString()
		{
			return $"Id: {PortraitId}, Type: {PortraitType}, Asset Path: {PortraitAssetPath}";
		}
	}
}
