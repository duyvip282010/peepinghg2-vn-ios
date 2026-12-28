using LuXuan.SaveSystem;
using UnityEngine;

namespace PeepingHG2.SaveSystem
{
	public class ProgressSaveTimelineMediator_Mono : MonoBehaviour, IProgressSaveTimelineMediator
	{
		private IProgressSave _progressSave;

		public void SetProgressSave(IProgressSave progressSave)
		{
			_progressSave = progressSave;
		}

		public void AddProgress(string ID, ProgressData data)
		{
			_progressSave.AddProgress(ID, data);
		}

		public void RemoveProgress(string ID)
		{
			_progressSave.RemoveProgress(ID);
		}

		public void SetProgress(string ID, ProgressData data)
		{
			_progressSave.SetProgress(ID, data);
		}

		public ProgressData GetProgress(string ID)
		{
			return _progressSave.GetProgress(ID);
		}

		public bool ContainProgress(string ID)
		{
			return _progressSave.ContainProgress(ID);
		}

		public void ClearProgress()
		{
			_progressSave.ClearProgress();
		}
	}
}
