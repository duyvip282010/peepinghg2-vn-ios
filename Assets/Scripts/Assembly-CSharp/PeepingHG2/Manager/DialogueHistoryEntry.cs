using LuXuan.DialogueSystem;
using LuXuan.Localization;

namespace PeepingHG2.Manager
{
	public readonly struct DialogueHistoryEntry
	{
		public readonly DialogueActorId ActorId;

		public readonly LocalizationKey LocaleId;

		public DialogueHistoryEntry(DialogueActorId actorId, LocalizationKey localeId)
		{
			ActorId = actorId;
			LocaleId = localeId;
		}
	}
}
