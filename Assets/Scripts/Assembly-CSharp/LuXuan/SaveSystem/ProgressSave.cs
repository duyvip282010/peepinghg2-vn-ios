using System.Collections.Generic;

namespace LuXuan.SaveSystem
{
	public class ProgressSave : IProgressSave
	{
		private readonly Dictionary<string, ProgressData> _datas = new Dictionary<string, ProgressData>();

		public void AddProgress(string ID, ProgressData data)
		{
			if (!(data == null) && !_datas.ContainsKey(ID))
			{
				_datas.Add(ID, data);
			}
		}

		public void RemoveProgress(string ID)
		{
			if (_datas.ContainsKey(ID))
			{
				_datas.Remove(ID);
			}
		}

		public void SetProgress(string ID, ProgressData data)
		{
			if (!(data == null) && _datas.ContainsKey(ID))
			{
				_datas[ID] = data;
			}
		}

		public ProgressData GetProgress(string ID)
		{
			ProgressData result = null;
			if (_datas.ContainsKey(ID))
			{
				result = _datas[ID];
			}
			return result;
		}

		public Dictionary<string, ProgressData> GetProgresses()
		{
			return new Dictionary<string, ProgressData>(_datas);
		}

		public bool ContainProgress(string ID)
		{
			return _datas.ContainsKey(ID);
		}

		public void ClearProgress()
		{
			_datas.Clear();
		}
	}
}
