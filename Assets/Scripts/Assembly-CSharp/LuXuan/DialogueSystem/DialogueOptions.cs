using System.Collections.Generic;

namespace LuXuan.DialogueSystem
{
	public class DialogueOptions
	{
		private readonly Dictionary<int, DialogueString> _options;

		private float _availableTime;

		public float AvailableTime => _availableTime;

		public int Count => _options.Count;

		public DialogueOptions()
		{
			_options = new Dictionary<int, DialogueString>();
			_availableTime = 0f;
		}

		public DialogueOptions(Dictionary<int, DialogueString> options, float availableTime)
		{
			_options = options;
			_availableTime = availableTime;
		}

		public void AddOption(DialogueString option)
		{
			_options.Add(_options.Count, option);
		}

		public void RemoveOption(DialogueString option)
		{
			_options.Remove(_options.Count);
		}

		public DialogueString GetOptionString(int index)
		{
			return _options[index];
		}

		public void SetAvailableTime(float availableTime)
		{
			_availableTime = availableTime;
		}
	}
}
