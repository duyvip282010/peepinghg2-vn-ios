using System;
using LuXuan.SaveSystem;
using LuXuan.SaveSystem.Unity;

namespace LuXuan.Character
{
	public class CharacterSaver : SaverMono<CharacterSaver.CharacterData>
	{
		[Serializable]
		public class CharacterData : ISavedData
		{
			public CharacterStamina.SavedData staminaData;

			public CharacterWallet.SavedData walletData;

			public CharacterInformation.SavedData informationData;

			public void RecordSaveData(ICharacter character)
			{
			}

			public void ApplySaveData(ICharacter character)
			{
			}

			public void ApplyOverrideData(CharacterData overrideData)
			{
				if (overrideData != null)
				{
					if (overrideData.staminaData != null)
					{
						staminaData = overrideData.staminaData;
					}
					if (overrideData.walletData != null)
					{
						walletData = overrideData.walletData;
					}
					if (overrideData.informationData != null)
					{
						informationData = overrideData.informationData;
					}
				}
			}

			public bool IsEmpty()
			{
				if (ISavedData.IsNullOrEmpty(staminaData) && ISavedData.IsNullOrEmpty(walletData))
				{
					return ISavedData.IsNullOrEmpty(informationData);
				}
				return false;
			}
		}

		private ICharacter _Character;

		private CharacterData _characterData;

		private CharacterData _overrideData;

		private ICharacter Character
		{
			get
			{
				if (_Character == null)
				{
					_Character = GetComponent<ICharacter>();
				}
				return _Character;
			}
		}

		public override CharacterData RecordData()
		{
			ValidatedData();
			_characterData.RecordSaveData(Character);
			return _characterData;
		}

		public override void ApplyData(CharacterData data)
		{
			_characterData = data;
			ValidatedData();
			if (_overrideData != null)
			{
				_characterData.ApplyOverrideData(_overrideData);
				_overrideData = null;
			}
			_characterData.ApplySaveData(Character);
		}

		public void ValidatedData()
		{
			if (_characterData == null)
			{
				_characterData = new CharacterData();
			}
		}
	}
}
