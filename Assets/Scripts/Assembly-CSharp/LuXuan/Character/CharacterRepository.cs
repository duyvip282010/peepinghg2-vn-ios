using System;
using System.Collections.Generic;
using R3;

namespace LuXuan.Character
{
	public sealed class CharacterRepository : ICharacterRepository, IDisposable
	{
		private readonly Dictionary<CharacterID, ICharacter> _characters = new Dictionary<CharacterID, ICharacter>();

		private readonly CompositeDisposable _compositeDisposable = new CompositeDisposable();

		public T Get<T>() where T : ICharacter
		{
			foreach (ICharacter value in _characters.Values)
			{
				if (value is T)
				{
					return (T)value;
				}
			}
			return default;
		}

		public IEnumerable<ICharacter> GetAll()
		{
			return new List<ICharacter>(_characters.Values);
		}

		public void Add(ICharacter character)
		{
			_characters[character.ID] = character;
			if (character is IDisposable item)
			{
				_compositeDisposable.Add(item);
			}
		}

		public void Delete<T>() where T : ICharacter
		{
			foreach (ICharacter value in _characters.Values)
			{
				if (value is T)
				{
					_characters.Remove(value.ID);
					if (value is IDisposable disposable)
					{
						_compositeDisposable.Remove(disposable);
						disposable.Dispose();
					}
				}
			}
		}

		public void Update<T>(Action<ICharacter> updateAction) where T : ICharacter
		{
			foreach (ICharacter value in _characters.Values)
			{
				if (value is T val)
				{
					updateAction(val);
				}
			}
		}

		public void Dispose()
		{
			_compositeDisposable.Dispose();
		}
	}
}
