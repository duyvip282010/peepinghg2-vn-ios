using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class XPRewardSystem : RewardSystem
	{
		public override int DetermineReward(int points, Quest quest, EntityType entityType)
		{
			int i = ((entityType != null) ? ((int)((float)points * entityType.GetRewardMultiplier(RewardMultiplier.XP))) : points);
			BodyTextQuestContent bodyTextQuestContent = ScriptableObject.CreateInstance<BodyTextQuestContent>();
			bodyTextQuestContent.bodyText = new StringField(i + " XP");
			quest.offerContentList.Add(bodyTextQuestContent);
			MessageQuestAction messageQuestAction = ScriptableObject.CreateInstance<MessageQuestAction>();
			messageQuestAction.senderID = new StringField("{QUESTGIVERID}");
			messageQuestAction.targetID = new StringField("{QUESTERID}");
			messageQuestAction.message = new StringField("Add XP");
			messageQuestAction.parameter = new StringField(i.ToString());
			messageQuestAction.value = new MessageValue(i);
			quest.GetStateInfo(QuestState.Successful).actionList.Add(messageQuestAction);
			return points;
		}
	}
}
