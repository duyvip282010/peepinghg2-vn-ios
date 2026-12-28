using System;
using LuXuan.SaveSystem;
using UnityEngine;

namespace LuXuan.Character
{
	public class CharacterWallet : ICharacterSaveData<CharacterWallet.SavedData>
	{
		public delegate void MoneyChangedEventHanlder(float moneyChanged);

		public delegate void AffordableEventHanlder(float amount);

		[Serializable]
		public class SavedData : ISavedData
		{
			public float? ownMoney;

			public SavedData()
			{
				ownMoney = 0f;
			}

			public SavedData(CharacterWallet wallet)
			{
				ownMoney = wallet.OwnMoney;
			}

			public bool IsEmpty()
			{
				return !ownMoney.HasValue;
			}
		}

		private float _OwnMoney;

		public virtual float OwnMoney
		{
			get
			{
				return _OwnMoney;
			}
			set
			{
				_OwnMoney = Mathf.Max(0f, value);
			}
		}

		public event MoneyChangedEventHanlder OnMakeMoney;

		public event MoneyChangedEventHanlder OnSpendMoney;

		public event AffordableEventHanlder OnNotAffordable;

		public virtual void MakeMoney(float amount)
		{
			OwnMoney += amount;
			OnMakeMoney?.Invoke(OwnMoney);
		}

		public virtual bool SpendMoney(float amount, bool checkAffordable)
		{
			if (checkAffordable && !IsAffordable(amount))
			{
				OnNotAffordable?.Invoke(amount);
				return false;
			}
			OwnMoney -= amount;
			OnSpendMoney?.Invoke(OwnMoney);
			return true;
		}

		public virtual bool IsAffordable(float amount)
		{
			return OwnMoney >= amount;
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
			OwnMoney = data.ownMoney.GetValueOrDefault();
		}
	}
}
