namespace LuXuan.DialogueSystem
{
	public class DialogueActor
	{
		public DialogueActorId Id { get; set; }

		public DialogueString Name { get; set; }

		public DialogueActor(DialogueActorId id, DialogueString name)
		{
			Id = id;
			Name = name;
		}

		public override string ToString()
		{
			return $"Id: {Id}, Name: {Name}";
		}
	}
}
