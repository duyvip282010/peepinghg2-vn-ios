using System;
using System.Collections.Generic;
using LuXuan.SaveSystem;
using UnityEngine;

namespace LuXuan.Character
{
	public class CharacterInformation : ICharacterSaveData<CharacterInformation.SavedData>
	{
		public delegate void NameChangedHandler(string name);

		public delegate void HornyValueChangedHandler(string characterName, int value);

		[Serializable]
		public class SavedData : ISavedData
		{
			public string name;

			public int? hentaiClubLevel;

			public Dictionary<string, int> hornyValueOfCharacters;

			public SavedData()
			{
				name = "角色名稱";
				hentaiClubLevel = 1;
				hornyValueOfCharacters = new Dictionary<string, int>();
			}

			public SavedData(CharacterInformation information)
			{
				name = information.Name;
				hentaiClubLevel = information.HentaiClubLevel;
				hornyValueOfCharacters = information.hornyValueOfCharacters;
			}

			public bool IsEmpty()
			{
				if (string.IsNullOrEmpty(name) && !hentaiClubLevel.HasValue)
				{
					return hornyValueOfCharacters == null;
				}
				return false;
			}
		}

		[Tooltip("角色名稱。會實際顯示在遊戲中，而非僅供程式判斷使用")]
		[SerializeField]
		private string _Name = "角色名稱";

		private int _HentaiClubLevel = 1;

		private Dictionary<string, int> hornyValueOfCharacters = new Dictionary<string, int>();

		public virtual string Name
		{
			get
			{
				return _Name;
			}
			set
			{
				_Name = value;
				OnNameChanged?.Invoke(_Name);
			}
		}

		public virtual int HentaiClubLevel
		{
			get
			{
				return _HentaiClubLevel;
			}
			set
			{
				_HentaiClubLevel = value;
			}
		}

		public int MinimumHornyValueOfCharacters { get; set; }

		public int MaximumHornyValueOfCharacters { get; set; } = 100;

		public event NameChangedHandler OnNameChanged;

		public event HornyValueChangedHandler OnHornyValueChanged;

		public void AddCharacterHornyValue(string characterName, int value)
		{
			CheckIfContainHornyValueOfCharacters(characterName);
			hornyValueOfCharacters[characterName] = System.Math.Min(hornyValueOfCharacters[characterName] + value, MaximumHornyValueOfCharacters);
			OnHornyValueChanged?.Invoke(characterName, hornyValueOfCharacters[characterName]);
		}

		public void ReduceCharacterHornyValue(string characterName, int value)
		{
			CheckIfContainHornyValueOfCharacters(characterName);
			hornyValueOfCharacters[characterName] = System.Math.Max(hornyValueOfCharacters[characterName] - value, MinimumHornyValueOfCharacters);
			OnHornyValueChanged?.Invoke(characterName, hornyValueOfCharacters[characterName]);
		}

		public void SetCharacterHornyValue(string characterName, int value)
		{
			CheckIfContainHornyValueOfCharacters(characterName);
			hornyValueOfCharacters[characterName] = System.Math.Clamp(value, MinimumHornyValueOfCharacters, MaximumHornyValueOfCharacters);
			OnHornyValueChanged?.Invoke(characterName, hornyValueOfCharacters[characterName]);
		}

		public int GetCharacterHornyValue(string characterName)
		{
			CheckIfContainHornyValueOfCharacters(characterName);
			return hornyValueOfCharacters[characterName];
		}

		private void CheckIfContainHornyValueOfCharacters(string characterName)
		{
			if (!hornyValueOfCharacters.ContainsKey(characterName))
			{
				hornyValueOfCharacters.Add(characterName, 0);
			}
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
			Name = data.name;
			HentaiClubLevel = data.hentaiClubLevel ?? 1;
			hornyValueOfCharacters = data.hornyValueOfCharacters;
		}
	}
}
