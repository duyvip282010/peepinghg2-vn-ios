using LuXuan.DOTween;
using LuXuan.Localization;
using LuXuan.Math;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.UI
{
	public class ProgressBar : MonoBehaviour
	{
		public enum States
		{
			Idle = 0,
			Decreasing = 1,
			Increasing = 2
		}

		public enum TimeScales
		{
			Time = 0,
			UnscaledTime = 1
		}

		public enum BarFillModes
		{
			SpeedBased = 0,
			FixedDuration = 1
		}

		public delegate void BarMovementEventHandler();

		public delegate void ChangedEffectEventHandler();

		[Tooltip("是否要在初始化時設置初始值。")]
		public bool SetValueOnStart;

		[Tooltip("（需勾選 SetValueOnStart）在 Start 時要設置的初始值。")]
		[Range(0f, 1f)]
		public float StartValue;

		[Tooltip("Timescale 種類。")]
		public TimeScales TimeScale;

		[Tooltip("填滿值的方式。")]
		public BarFillModes FillMode;

		private float _newFill;

		private float _t1;

		private float _t2;

		[Header("Main Bar")]
		[Tooltip("主要的吧條 Image。")]
		[SerializeField]
		private Image _mainBarImage;

		[Tooltip("是否當主要的吧條變更值的時候要有 Lerp 過渡。")]
		public bool MainBarShouldLerp = true;

		[Tooltip("（fillMode 為 SpeedBased 時）主要的吧條 Lerp 減少時的速度。")]
		public float MainBarLerpSpeed_Decreasing = 5f;

		[Tooltip("（fillMode 為 SpeedBased 時）主要的吧條 Lerp 增加時的速度。")]
		public float MainBarLerpSpeed_Increasing = 5f;

		[Tooltip("（fillMode 為 FixedDuration 時）主要的吧條 Lerp 減少時的時長。")]
		public float MainBarLerpDuration_Decreasing = 0.2f;

		[Tooltip("（fillMode 為 FixedDuration 時）主要的吧條 Lerp 增加時的時長。")]
		public float MainBarLerpDuration_Increasing = 0.2f;

		[Tooltip("主要的吧條 Lerp 減少時的曲線。")]
		public AnimationCurve MainBarLerpCurve_Decreasing = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[Tooltip("主要的吧條 Lerp 增加時的曲線。")]
		public AnimationCurve MainBarLerpCurve_Increasing = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		private float _mainBarValue_Current;

		private float _mainBarValue_Target;

		private float _mainBarValue_Last;

		private float _mainBarDelay;

		[Header("Delayed Bar")]
		[Tooltip("（選填）延遲的吧條 Image，用於提示吧條正在減少或增加，通常會在主吧條圖層後。")]
		[SerializeField]
		private Image _delayedBarImage;

		[Tooltip("是否延遲的吧條在值減少或增加時要有 Lerp 過渡。")]
		public bool DelayedBarShouldLerp = true;

		[Tooltip("延遲的吧條 Lerp 時的曲線。")]
		public AnimationCurve DelayedBarCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[Tooltip("是否延遲的吧條要在值減少時運作。")]
		public bool DelayedBarDecreasing = true;

		[Tooltip("延遲的吧條在值減少時的顏色。")]
		public Color DelayedBarDecreasingColor = Color.red;

		[Tooltip("延遲的吧條在值減少時要延遲多久再變更。")]
		public float DelayedBarDecreasingDelay = 0.25f;

		[Tooltip("（fillMode 為 SpeedBased 時）延遲的吧條減少時 Lerp 時的速度。")]
		public float DelayedBarDecreasingSpeed = 5f;

		[Tooltip("（fillMode 為 FixedDuration 時）延遲的吧條減少時 Lerp 時的時長。")]
		public float DelayedBarDecreasingDuration = 0.2f;

		[Tooltip("是否延遲的吧條要在值增加時運作。")]
		public bool DelayedBarIncreasing;

		[Tooltip("延遲的吧條在值增加時的顏色。")]
		public Color DelayedBarIncreasingColor = Color.green;

		[Tooltip("延遲的吧條在值增加時要延遲多久再變更。")]
		public float DelayedBarIncreasingDelay = 0.25f;

		[Tooltip("（fillMode 為 SpeedBased 時）延遲的吧條增加時 Lerp 時的速度。")]
		public float DelayedBarIncreasingSpeed = 5f;

		[Tooltip("（fillMode 為 FixedDuration 時）延遲的吧條增加時 Lerp 時的時長。")]
		public float DelayedBarIncreasingDuration = 0.2f;

		private float _delayedBarValue_Current;

		private float _delayedBarValue_Last;

		private float _lastTime;

		private bool _isUpdating;

		public BarMovementEventHandler OnBarDecreasingStart;

		public BarMovementEventHandler OnBarDecreasingStop;

		public BarMovementEventHandler OnBarIncreasingStart;

		public BarMovementEventHandler OnBarIncreasingStop;

		private float _hideDelay;

		private float _hideDelayCounter;

		[Header("Percentage Text")]
		[Tooltip("（選填）百分比文字的 Text。")]
		[SerializeField]
		private TMP_Text _percentageText;

		[Tooltip("百分比文字的前綴詞。")]
		[SerializeField]
		private LocalizedTextField _percentageTextPrefix;

		[Tooltip("百分比文字的後綴詞。")]
		[SerializeField]
		private LocalizedTextField _percentageTextSuffix;

		[Tooltip("值顯示為百分比文字要乘冪多少。")]
		public float PercentageTextValueMultiplier = 1f;

		[Tooltip("百分比文字的字串格式。")]
		public string PercentageTextFormat = "{000}";

		private ReadOnlyLocalizedTextReactiveProperty _reactivePercentageTextPrefix;

		private ReadOnlyLocalizedTextReactiveProperty _reactivePercentageTextSuffix;

		[Header("Changed Effect")]
		[Tooltip("在進度條增加時播放特效。")]
		public bool ChangedEffectOnIncrease;

		[Tooltip("在進度條減少時播放特效。")]
		public bool ChangedEffectOnDecrease;

		[Tooltip("在進度條變更時要播放的 Tween 效果。")]
		[SerializeField]
		private TweenAnimation[] _changedTween = new TweenAnimation[0];

		public ChangedEffectEventHandler OnPlayingChangedEffect;

		public float CurrentFill => _mainBarImage.fillAmount;

		public bool IsFull => CurrentFill >= 1f;

		public States CurrentState { get; protected set; }

		protected float CurrentTime
		{
			get
			{
				if (TimeScale != TimeScales.Time)
				{
					return Time.unscaledTime;
				}
				return Time.time;
			}
		}

		protected float DeltaTime
		{
			get
			{
				if (TimeScale != TimeScales.Time)
				{
					return Time.unscaledDeltaTime;
				}
				return Time.deltaTime;
			}
		}

		protected int CurrentBarChangedDirection
		{
			get
			{
				if (_mainBarValue_Target > _mainBarValue_Last)
				{
					return 1;
				}
				if (_mainBarValue_Target < _mainBarValue_Last)
				{
					return -1;
				}
				return 0;
			}
		}

		public bool IsUpdating
		{
			get
			{
				return _isUpdating;
			}
			set
			{
				_isUpdating = value;
				if (!value)
				{
					CurrentState = States.Idle;
				}
			}
		}

		public bool IsPrepareHiding { get; protected set; }

		public virtual string PercentageTextContent
		{
			get
			{
				string arg = "";
				string arg2 = "";
				if (!_percentageTextPrefix.IsEmpty)
				{
					arg = _percentageTextPrefix.GetLocalizedString();
				}
				if (!_percentageTextSuffix.IsEmpty)
				{
					arg2 = _percentageTextSuffix.GetLocalizedString();
				}
				return $"{arg}{(_mainBarValue_Target * PercentageTextValueMultiplier).ToString(PercentageTextFormat)}{arg2}";
			}
		}

		public bool IsPlayingEffect { get; protected set; }

		public void SetLocalization(ILocalizationService localizationService)
		{
			SetPercentageTextChangedAction(localizationService);
		}

		protected virtual void Start()
		{
			if (SetValueOnStart)
			{
				SetBar01(StartValue);
			}
		}

		protected virtual void OnDestroy()
		{
			ResetPercentageTextChangedAction();
		}

		public virtual void OnUpdate()
		{
			if (enabled)
			{
				OnUpdate_Bar();
				OnUpdate_Hide();
			}
		}

		public virtual void UpdateBar(float targetValue, float minValue, float maxValue)
		{
			UpdateBar01(MathHelper.Remap(targetValue, minValue, maxValue, 0f, 1f));
		}

		public virtual void UpdateBar01(float targetValue)
		{
			targetValue = Mathf.Clamp01(targetValue);
			if (CurrentState != States.Idle)
			{
				if (CurrentState == States.Decreasing && targetValue >= _mainBarValue_Target)
				{
					SetBar01(_mainBarValue_Target);
				}
				if (CurrentState == States.Increasing && targetValue <= _mainBarValue_Target)
				{
					SetBar01(_mainBarValue_Target);
				}
			}
			_mainBarValue_Last = _mainBarValue_Current;
			_delayedBarValue_Last = _delayedBarValue_Current;
			_lastTime = CurrentTime;
			_mainBarValue_Target = targetValue;
			if (gameObject.activeInHierarchy)
			{
				IsUpdating = true;
			}
			else
			{
				SetBar01(targetValue);
			}
			if (_mainBarValue_Target != _mainBarValue_Last && !IsPlayingEffect)
			{
				PlayChangedEffect();
			}
			SetPercentageText(PercentageTextContent);
			if (CurrentBarChangedDirection == -1)
			{
				OnBarDecreasingStart?.Invoke();
			}
			else if (CurrentBarChangedDirection == 1)
			{
				OnBarIncreasingStart?.Invoke();
			}
		}

		public virtual void SetBar(float targetValue, float minValue, float maxValue)
		{
			SetBar01(MathHelper.Remap(targetValue, minValue, maxValue, 0f, 1f));
		}

		public virtual void SetBar01(float targetValue)
		{
			targetValue = Mathf.Clamp01(targetValue);
			_mainBarValue_Current = targetValue;
			_mainBarValue_Target = targetValue;
			_mainBarValue_Last = _mainBarValue_Current;
			SetBarImageFillAmount(_mainBarImage, _mainBarValue_Current);
			_delayedBarValue_Current = targetValue;
			_delayedBarValue_Last = _delayedBarValue_Current;
			SetBarImageFillAmount(_delayedBarImage, _delayedBarValue_Current);
			SetPercentageText(PercentageTextContent);
			IsUpdating = false;
		}

		protected virtual void OnUpdate_Bar()
		{
			if (!IsUpdating)
			{
				return;
			}
			if (_newFill != 0f)
			{
				_newFill = 0f;
			}
			if (_t1 != 0f)
			{
				_t1 = 0f;
			}
			if (_t2 != 0f)
			{
				_t2 = 0f;
			}
			if (CurrentBarChangedDirection == -1)
			{
				if (CurrentState != States.Decreasing)
				{
					CurrentState = States.Decreasing;
				}
				_newFill = ComputeNewFill(MainBarShouldLerp, MainBarLerpSpeed_Decreasing, MainBarLerpDuration_Decreasing, MainBarLerpCurve_Decreasing, 0f, _mainBarValue_Last, out _t1);
				SetBarImageFillAmount(_mainBarImage, _newFill);
				_mainBarValue_Current = _newFill;
				if (DelayedBarDecreasing && _delayedBarImage != null)
				{
					if (CurrentTime - _lastTime > DelayedBarDecreasingDelay)
					{
						_newFill = ComputeNewFill(DelayedBarShouldLerp, DelayedBarDecreasingSpeed, DelayedBarDecreasingDuration, DelayedBarCurve, DelayedBarDecreasingDelay, _delayedBarValue_Last, out _t2);
						SetBarImageFillAmount(_delayedBarImage, _newFill, DelayedBarDecreasingColor);
						_delayedBarValue_Current = _newFill;
					}
					else
					{
						SetBarImageFillAmount(_delayedBarImage, _delayedBarValue_Last, DelayedBarDecreasingColor);
					}
				}
				else
				{
					if (_delayedBarValue_Current != _mainBarValue_Target)
					{
						SetBarImageFillAmount(_delayedBarImage, _mainBarValue_Target);
						_delayedBarValue_Current = _mainBarValue_Target;
					}
					_t2 = 1f;
				}
			}
			else if (CurrentBarChangedDirection == 1)
			{
				if (CurrentState != States.Increasing)
				{
					CurrentState = States.Increasing;
				}
				_mainBarDelay = 0f;
				if (DelayedBarIncreasing && _delayedBarImage != null)
				{
					_newFill = ComputeNewFill(DelayedBarShouldLerp, DelayedBarIncreasingSpeed, DelayedBarIncreasingDuration, DelayedBarCurve, 0f, _delayedBarValue_Last, out _t2);
					SetBarImageFillAmount(_delayedBarImage, _newFill, DelayedBarIncreasingColor);
					_delayedBarValue_Current = _newFill;
					_mainBarDelay = DelayedBarIncreasingDelay;
				}
				else
				{
					if (_delayedBarValue_Current != _mainBarValue_Target)
					{
						SetBarImageFillAmount(_delayedBarImage, _mainBarValue_Target);
						_delayedBarValue_Current = _mainBarValue_Target;
					}
					_t2 = 1f;
				}
				if (CurrentTime - _lastTime > _mainBarDelay)
				{
					_newFill = ComputeNewFill(MainBarShouldLerp, MainBarLerpSpeed_Increasing, MainBarLerpDuration_Increasing, MainBarLerpCurve_Increasing, _mainBarDelay, _mainBarValue_Last, out _t1);
					SetBarImageFillAmount(_mainBarImage, _newFill);
					_mainBarValue_Current = _newFill;
				}
			}
			if (_t1 >= 1f && _t2 >= 1f)
			{
				IsUpdating = false;
				if (CurrentBarChangedDirection == -1)
				{
					OnBarDecreasingStop?.Invoke();
				}
				else if (CurrentBarChangedDirection == 1)
				{
					OnBarIncreasingStop?.Invoke();
				}
			}
		}

		protected virtual float ComputeNewFill(bool lerpBar, float barSpeed, float barDuration, AnimationCurve barCurve, float delay, float lastValue, out float t)
		{
			float value3;
			if (lerpBar)
			{
				float value = CurrentTime - _lastTime - delay;
				float b = ((FillMode != BarFillModes.FixedDuration) ? (Mathf.Abs(_mainBarValue_Target - lastValue) / ((barSpeed > 0f) ? barSpeed : 1f)) : barDuration);
				float value2 = MathHelper.Remap(value, 0f, b, 0f, 1f);
				value2 = (t = Mathf.Clamp01(value2));
				if (t < 1f)
				{
					value2 = barCurve.Evaluate(value2);
					value3 = Mathf.LerpUnclamped(lastValue, _mainBarValue_Target, value2);
				}
				else
				{
					value3 = _mainBarValue_Target;
				}
			}
			else
			{
				t = 1f;
				value3 = _mainBarValue_Target;
			}
			return Mathf.Clamp01(value3);
		}

		protected virtual void SetBarImageFillAmount(Image image, float amount, Color color = default(Color))
		{
			if (!(image == null))
			{
				image.fillAmount = amount;
				if (color != default(Color))
				{
					image.color = color;
				}
			}
		}

		public virtual void ShowBar()
		{
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
		}

		public virtual void HideBar(float delay)
		{
			if (gameObject.activeSelf)
			{
				_hideDelay = delay;
				if (_hideDelay <= 0f)
				{
					gameObject.SetActive(value: false);
					return;
				}
				IsPrepareHiding = true;
				_hideDelayCounter = 0f;
			}
		}

		protected virtual void OnUpdate_Hide()
		{
			if (IsPrepareHiding)
			{
				_hideDelayCounter += DeltaTime;
				if (_hideDelayCounter > _hideDelay)
				{
					IsPrepareHiding = false;
					gameObject.SetActive(value: false);
				}
			}
		}

		protected virtual void SetPercentageTextChangedAction(ILocalizationService localizationService)
		{
			_reactivePercentageTextPrefix = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _percentageTextPrefix);
			_reactivePercentageTextSuffix = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _percentageTextSuffix);
		}

		protected virtual void ResetPercentageTextChangedAction()
		{
			_reactivePercentageTextPrefix?.Dispose();
			_reactivePercentageTextSuffix?.Dispose();
		}

		protected virtual void SetPercentageText(string text)
		{
			if (_percentageText != null)
			{
				_percentageText.text = text;
			}
		}

		protected virtual void OnLocalizedPercentageTextChanged(string value)
		{
			SetPercentageText(PercentageTextContent);
		}

		public virtual void PlayChangedEffect()
		{
			if (!gameObject.activeInHierarchy || ((!ChangedEffectOnIncrease || CurrentBarChangedDirection <= 0) && (!ChangedEffectOnDecrease || CurrentBarChangedDirection >= 0)) || _changedTween.Length == 0)
			{
				return;
			}
			IsPlayingEffect = true;
			OnPlayingChangedEffect?.Invoke();
			float num = 0f;
			int num2 = 0;
			for (int i = 0; i < _changedTween.Length; i++)
			{
				if (_changedTween[i].GetLongestDuration() > num)
				{
					num = _changedTween[i].GetLongestDuration();
					num2 = i;
				}
			}
			for (int j = 0; j < _changedTween.Length; j++)
			{
				if (j == num2)
				{
					_changedTween[j].Play().OnCompleted(OnChangedEffectCompleted);
				}
				else
				{
					_changedTween[j].Play();
				}
			}
		}

		public virtual void StopChanngeEffect()
		{
			if (_changedTween.Length != 0)
			{
				IsPlayingEffect = false;
				for (int i = 0; i < _changedTween.Length; i++)
				{
					_changedTween[i].Stop();
				}
			}
		}

		protected virtual void OnChangedEffectCompleted()
		{
			IsPlayingEffect = false;
		}
	}
}
