using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.DOTween
{
	public class TweenAnimation : MonoBehaviour
	{
		[Tooltip("所有 Tween 設置。")]
		[SerializeReference]
		[SubclassSelector]
		private List<TweenerSettingBase> _settings = new List<TweenerSettingBase>();

		public TweenAnimation Play()
		{
			if (_settings.Count == 0)
			{
				return this;
			}
			for (int i = 0; i < _settings.Count; i++)
			{
				_settings[i].Play();
			}
			return this;
		}

		public void PlayVoid()
		{
			Play();
		}

		public TweenAnimation Stop()
		{
			if (_settings.Count == 0)
			{
				return this;
			}
			for (int i = 0; i < _settings.Count; i++)
			{
				_settings[i].Stop();
			}
			return this;
		}

		public void StopVoid()
		{
			Stop();
		}

		public TweenAnimation OnCompleted(TweenCallback completedCallback)
		{
			if (completedCallback != null)
			{
				GetLongestDurationTweenSetting()?.OnCompleted(completedCallback);
			}
			return this;
		}

		public float GetLongestDuration()
		{
			if (_settings.Count == 0)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < _settings.Count; i++)
			{
				if (_settings[i].Duration > num)
				{
					num = _settings[i].Duration;
				}
			}
			return num;
		}

		public TweenerSettingBase GetLongestDurationTweenSetting()
		{
			TweenerSettingBase result = null;
			if (_settings.Count > 0)
			{
				float num = 0f;
				int index = 0;
				for (int i = 0; i < _settings.Count; i++)
				{
					if (_settings[i].Duration > num)
					{
						num = _settings[i].Duration;
						index = i;
					}
				}
				result = _settings[index];
			}
			return result;
		}
	}
}
