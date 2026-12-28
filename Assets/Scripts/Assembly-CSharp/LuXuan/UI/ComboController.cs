using System.Collections;
using UnityEngine;

namespace LuXuan.UI
{
	public class ComboController : MonoBehaviour
	{
		public delegate void ComboValueChangedHandler(float comboValue);

		private float _CurrentComboValue;

		[Tooltip("是否要在初始化的時候，開啟倒數時間內沒增加 Combo 時會中斷的功能。")]
		public bool startComboBreakCountdownOnInitilize;

		[Tooltip("當多久沒增加 Combo 時會中斷 Combo。")]
		public float comboBreakCountdown = 5f;

		protected float comboBreakCounter;

		protected IEnumerator iBreakCombo;

		public virtual float CurrentComboValue
		{
			get
			{
				return _CurrentComboValue;
			}
			protected set
			{
				_CurrentComboValue = Mathf.Max(0f, value);
				OnComboValueChanged?.Invoke(_CurrentComboValue);
			}
		}

		public bool IsCountdowningComboBreak { get; protected set; }

		public bool IsBreakingCombo => iBreakCombo != null;

		public event ComboValueChangedHandler OnComboValueChanged;

		public virtual void Initialize()
		{
			if (startComboBreakCountdownOnInitilize)
			{
				StartComboBreakCountdown();
			}
		}

		public virtual void OnUpdate()
		{
			if (enabled)
			{
				UpdateComboBreakCountdown();
			}
		}

		public virtual void AddCombo(float value, bool resetComboBreakCounter = true)
		{
			if (!IsBreakingCombo)
			{
				CurrentComboValue += value;
				if (resetComboBreakCounter)
				{
					ResetComboBreakCounter();
				}
			}
		}

		public virtual void ReduceCombo(float value, bool resetComboBreakCounter = false)
		{
			if (!IsBreakingCombo)
			{
				CurrentComboValue -= value;
				if (resetComboBreakCounter)
				{
					ResetComboBreakCounter();
				}
			}
		}

		public virtual void ClearCombo()
		{
			CurrentComboValue = 0f;
		}

		public void BreakCombo()
		{
			if (iBreakCombo == null)
			{
				iBreakCombo = IBreakCombo();
				StartCoroutine(iBreakCombo);
			}
		}

		private IEnumerator IBreakCombo()
		{
			ResetComboBreakCounter();
			yield return IBreakComboProcess();
			ClearCombo();
			iBreakCombo = null;
		}

		protected virtual IEnumerator IBreakComboProcess()
		{
			yield break;
		}

		public virtual void ResetComboBreakCounter()
		{
			comboBreakCounter = 0f;
		}

		public virtual void StartComboBreakCountdown()
		{
			IsCountdowningComboBreak = true;
			ResetComboBreakCounter();
		}

		public virtual void StopComboBreakCountdown()
		{
			IsCountdowningComboBreak = false;
			ResetComboBreakCounter();
		}

		public virtual void UpdateComboBreakCountdown()
		{
			if (IsCountdowningComboBreak && !IsBreakingCombo && !(CurrentComboValue <= 0f) && comboBreakCounter < comboBreakCountdown)
			{
				comboBreakCounter += Time.deltaTime;
				if (comboBreakCounter >= comboBreakCountdown)
				{
					BreakCombo();
				}
			}
		}
	}
}
