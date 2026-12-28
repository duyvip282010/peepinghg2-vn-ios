using System;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.DOTween
{
	[Serializable]
	public abstract class TweenerSettingBase
	{
		[Serializable]
		public class EaseSetting
		{
			[Tooltip("是否要套用 Ease。")]
			public bool ApplyEase = true;

			[Tooltip("曲線種類，如果設為 Unset 則會使用 Curve。")]
			public Ease Type;

			[Tooltip("振幅，如果 ease 為 Unset 則會無效。")]
			public float Amplitude;

			[Tooltip("運動時的曲線模板，如果 ease 為 Unset 則會無效。")]
			[Range(-1f, 1f)]
			public float Period;

			[Tooltip("使用 Unity 的 Animation 曲線工具，需要將 ease 設為 Unset 才會使用。")]
			public AnimationCurve Curve;

			public EaseSetting()
			{
				ApplyEase = true;
				Type = DG.Tweening.Ease.Unset;
				Amplitude = 1.70158f;
				Period = 0f;
				Curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
			}

			public EaseSetting(bool applyEase, Ease type, float amplitude, float period, AnimationCurve curve)
			{
				ApplyEase = applyEase;
				Type = type;
				Amplitude = amplitude;
				Period = period;
				Curve = curve;
			}
		}

		[Tooltip("如果播放的時候上一個還在播放，則先殺掉上一個再播放，避免衝突。")]
		[SerializeField]
		private bool _killLastPlaying = true;

		[Tooltip("在殺掉的時候，是否要先等它完成播放後再殺。")]
		[SerializeField]
		private bool _killAfterCompleted;

		[Tooltip("播放的時長。")]
		[SerializeField]
		private float _duration = 1f;

		[Tooltip("運動曲線的設定。")]
		[SerializeField]
		private EaseSetting _ease;

		private Tweener _tweener;

		public bool KillLastPlaying
		{
			get
			{
				return _killLastPlaying;
			}
			set
			{
				_killLastPlaying = value;
			}
		}

		public bool KillAfterCompleted
		{
			get
			{
				return _killAfterCompleted;
			}
			set
			{
				_killAfterCompleted = value;
			}
		}

		public float Duration
		{
			get
			{
				return _duration;
			}
			set
			{
				_duration = value;
			}
		}

		public EaseSetting Ease
		{
			get
			{
				return _ease;
			}
			set
			{
				_ease = value;
			}
		}

		public TweenerSettingBase Play()
		{
			if (_killLastPlaying)
			{
				Stop();
			}
			_tweener = OnPlay(_tweener, _duration);
			if (_ease.ApplyEase)
			{
				if (_ease.Type != DG.Tweening.Ease.Unset)
				{
					_tweener.SetEase(_ease.Type, _ease.Amplitude, _ease.Period);
				}
				else
				{
					_tweener.SetEase(_ease.Curve);
				}
			}
			return this;
		}

		protected abstract Tweener OnPlay(Tweener tweener, float duration);

		public TweenerSettingBase Stop()
		{
			if (_tweener.IsActive())
			{
				_tweener.Kill(_killAfterCompleted);
				_tweener = OnStop(_tweener);
			}
			return this;
		}

		protected virtual Tweener OnStop(Tweener tweener)
		{
			return tweener;
		}

		public TweenerSettingBase OnCompleted(TweenCallback completedCallback)
		{
			if (_tweener.IsActive() && completedCallback != null)
			{
				_tweener.OnComplete(completedCallback);
			}
			return this;
		}
	}
}
