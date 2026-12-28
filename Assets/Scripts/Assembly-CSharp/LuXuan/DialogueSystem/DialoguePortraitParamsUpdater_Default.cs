using System.Collections.Generic;

namespace LuXuan.DialogueSystem
{
	public class DialoguePortraitParamsUpdater_Default : IDialoguePortraitParamsUpdater
	{
		private readonly Dictionary<DialogueActorId, DialoguePortraitParams> _lastParams = new Dictionary<DialogueActorId, DialoguePortraitParams>();

		public DialoguePortraitParams UpdateParams(DialogueActorId actorId, DialoguePortraitParams newParams)
		{
			if (_lastParams.TryGetValue(actorId, out var value))
			{
				if (newParams.PortraitId == null)
				{
					newParams.PortraitId = value.PortraitId;
				}
				if (newParams.DisplayType == null)
				{
					newParams.DisplayType = value.DisplayType;
				}
				if (newParams.SkinId == null)
				{
					newParams.SkinId = value.SkinId;
				}
				if (newParams.EmotionIds.Length == 0)
				{
					newParams.EmotionIds = value.EmotionIds;
				}
			}
			_lastParams[actorId] = newParams;
			return newParams;
		}

		public void ResetAllParams()
		{
			_lastParams.Clear();
		}

		public void ResetAllEmotionIds()
		{
			foreach (KeyValuePair<DialogueActorId, DialoguePortraitParams> lastParam in _lastParams)
			{
				lastParam.Value.EmotionIds = new DialoguePortraitEmotionId[0];
			}
		}
	}
}
