using System;
using UnityEngine;
using VContainer;

namespace PeepingHG2.CG
{
	public class CGOneMoreTimeTimelineMediator : MonoBehaviour, ICGOneMoreTimeTimelineMediator
	{
		private CGOneMoreTime _cgOneMoreTime;

		public bool IsWaitingOneMoreTime => _cgOneMoreTime.IsWaitingOneMoreTime;

		public event Action OnWaitingOneMoreTime
		{
			add
			{
				_cgOneMoreTime.OnWaitingOneMoreTime += value;
			}
			remove
			{
				_cgOneMoreTime.OnWaitingOneMoreTime -= value;
			}
		}

		public event Action OnOneMoreTime
		{
			add
			{
				_cgOneMoreTime.OnOneMoreTime += value;
			}
			remove
			{
				_cgOneMoreTime.OnOneMoreTime -= value;
			}
		}

		[Inject]
		public void SetCGOneMoreTime(CGOneMoreTime cgOneMoreTime)
		{
			_cgOneMoreTime = cgOneMoreTime;
		}

		public void StartWaitingOneMoreTime()
		{
			_cgOneMoreTime.StartWaitingOneMoreTime();
		}

		public void OneMoreTime()
		{
			_cgOneMoreTime.OneMoreTime();
		}
	}
}
