using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class MessageRewardSystem : RewardSystem
	{
		[Tooltip("Consume reward points when determining reward.")]
		public bool consumePoints = true;

		[Tooltip("How the number passed with the message scales according to the points.")]
		public AnimationCurve pointsCurve = new AnimationCurve(new Keyframe(1f, 1f), new Keyframe(100f, 100f));

		public StringField thing = new StringField("Coins");

		public StringField target = new StringField("{QUESTERID}");

		public StringField message = new StringField("Get");

		public StringField parameter = new StringField("Coin");

		public override int DetermineReward(int points, Quest quest, EntityType entityType)
		{
			int num = (int)pointsCurve.Evaluate(points);
			if (!StringField.IsNullOrEmpty(thing))
			{
				BodyTextQuestContent bodyTextQuestContent = ScriptableObject.CreateInstance<BodyTextQuestContent>();
				bodyTextQuestContent.bodyText = new StringField(num + " " + thing);
				quest.offerContentList.Add(bodyTextQuestContent);
			}
			MessageQuestAction messageQuestAction = ScriptableObject.CreateInstance<MessageQuestAction>();
			messageQuestAction.senderID = new StringField("{QUESTGIVERID}");
			messageQuestAction.targetID = target;
			messageQuestAction.message = message;
			messageQuestAction.parameter = parameter;
			messageQuestAction.value.valueType = MessageValueType.Int;
			messageQuestAction.value.intValue = num;
			quest.GetStateInfo(QuestState.Successful).actionList.Add(messageQuestAction);
			if (!consumePoints)
			{
				return points;
			}
			return points - num;
		}
	}
}
