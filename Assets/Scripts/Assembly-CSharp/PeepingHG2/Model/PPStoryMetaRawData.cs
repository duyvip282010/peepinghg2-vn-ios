namespace PeepingHG2.Model
{
	public class PPStoryMetaRawData
	{
		public int id;

		public int chapter;

		public int part;

		public string event_id;

		public string next_event_id;

		public string next_condition_ids;

		public string condition_ids;

		public string skip_condition_ids;

		public string item_id;

		public string skip_item_id;

		public string need_event_ids;

		public string need_key_ids;

		public string location_id;

		public string weekday;

		public string time_of_day;

		public bool is_monitor;

		public string trigger_id;

		public int trigger_times;

		public string story_id;

		public string arrive_location_id;

		public string monitor_ids;

		public string build_scope;

		public override string ToString()
		{
			return $"Id: {id}, Chapter: {chapter}, Part: {part}, EventId: {event_id}, NextEventId: {next_event_id}, NeedEventIds: {need_event_ids}, NeedKeyIds: {need_key_ids}, SkipConditionIds: {skip_condition_ids}, TriggerId: {trigger_id}, TriggerTimes: {trigger_times}, StoryId: {story_id}";
		}
	}
}
