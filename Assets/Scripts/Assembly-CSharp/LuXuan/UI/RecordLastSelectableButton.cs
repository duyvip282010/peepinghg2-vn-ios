namespace LuXuan.UI
{
	public class RecordLastSelectableButton : LButton
	{
		private IRecordLastSelectable IRecordLastSelectable { get; set; }

		public void SetRecordLastSelectable(IRecordLastSelectable recordLastSelectable)
		{
			IRecordLastSelectable = recordLastSelectable;
		}

		public override void Press(bool notifyEvent, bool playAudio = true)
		{
			base.Press(notifyEvent, playAudio);
			IRecordLastSelectable.RecordLastSelectedGameObject(gameObject);
		}
	}
}
