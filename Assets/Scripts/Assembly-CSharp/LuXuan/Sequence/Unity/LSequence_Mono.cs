using System;
using UnityEngine;

namespace LuXuan.Sequence.Unity
{
	public abstract class LSequence_Mono : MonoBehaviour, ILSequence, IDisposable
	{
		[SerializeField]
		private string _id;

		public string Id => _id;

		public bool IsPlaying { get; private set; }

		public virtual void Dispose()
		{
		}

		public void StartPlaying()
		{
			if (!IsPlaying)
			{
				IsPlaying = true;
				OnStartPlaying();
			}
		}

		protected abstract void OnStartPlaying();

		public virtual void OnPlaying()
		{
			OnEnd();
		}

		protected virtual void OnEnd()
		{
			IsPlaying = false;
		}

		public void Stop()
		{
			if (IsPlaying)
			{
				IsPlaying = false;
				OnStop();
			}
		}

		protected virtual void OnStop()
		{
		}

		public virtual void OnPause()
		{
		}

		public virtual void OnResume()
		{
		}
	}
}
