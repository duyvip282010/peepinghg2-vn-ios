using System;
using LuXuan.Math;
using LuXuan.SaveSystem;
using UnityEngine;

namespace LuXuan.Character
{
	public class CharacterStamina : ICharacterSaveData<CharacterStamina.SavedData>
	{
		public delegate void StaminaChangedEventHalder(float staminaChanged);

		[Serializable]
		public class SavedData : ISavedData
		{
			public float? minimumStamina;

			public float? maximumStamina;

			public float? currentStamina;

			public SavedData()
			{
				minimumStamina = 0f;
				maximumStamina = 100f;
				currentStamina = 100f;
			}

			public SavedData(CharacterStamina stamina)
			{
				minimumStamina = stamina.MinimumStamina;
				maximumStamina = stamina.MaximumStamina;
				currentStamina = stamina.CurrentStamina;
			}

			public bool IsEmpty()
			{
				if (!minimumStamina.HasValue && !maximumStamina.HasValue)
				{
					return !currentStamina.HasValue;
				}
				return false;
			}
		}

		[Tooltip("耐力最小值。")]
		[SerializeField]
		private float _MinimumStamina;

		[Tooltip("耐力最大值。")]
		[SerializeField]
		private float _MaximumStamina = 100f;

		private float _CurrentStamina;

		public virtual float MinimumStamina
		{
			get
			{
				return _MinimumStamina;
			}
			set
			{
				_CurrentStamina = MathHelper.Remap(_CurrentStamina, _MinimumStamina, _MaximumStamina, value, _MaximumStamina);
				_MinimumStamina = Mathf.Min(value, MaximumStamina);
				OnMinimumStaminaChanged?.Invoke(_MinimumStamina);
			}
		}

		public virtual float MaximumStamina
		{
			get
			{
				return _MaximumStamina;
			}
			set
			{
				_CurrentStamina = MathHelper.Remap(_CurrentStamina, _MinimumStamina, _MaximumStamina, _MinimumStamina, value);
				_MaximumStamina = Mathf.Max(value, MinimumStamina);
				OnMaximumStaminaChanged?.Invoke(_MaximumStamina);
			}
		}

		public virtual float CurrentStamina
		{
			get
			{
				return _CurrentStamina;
			}
			set
			{
				_CurrentStamina = Mathf.Clamp(value, MinimumStamina, MaximumStamina);
				OnStaminaChanged?.Invoke(_CurrentStamina);
			}
		}

		public event StaminaChangedEventHalder OnStaminaChanged;

		public event StaminaChangedEventHalder OnMinimumStaminaChanged;

		public event StaminaChangedEventHalder OnMaximumStaminaChanged;

		public virtual void AddStamina(float value)
		{
			CurrentStamina += value;
		}

		public virtual void ReduceStamina(float value)
		{
			CurrentStamina -= value;
		}

		public SavedData GetSaveData()
		{
			return new SavedData(this);
		}

		public void ApplySaveData(SavedData data)
		{
			if (ISavedData.IsNullOrEmpty(data))
			{
				data = new SavedData();
			}
			MinimumStamina = data.minimumStamina.GetValueOrDefault();
			MaximumStamina = data.maximumStamina ?? 100f;
			CurrentStamina = data.currentStamina ?? 100f;
		}
	}
}
