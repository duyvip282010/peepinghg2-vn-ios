using System;
using System.Collections.Generic;

namespace LuXuan.Character
{
	public interface ICharacterRepository
	{
		T Get<T>() where T : ICharacter;

		IEnumerable<ICharacter> GetAll();

		void Add(ICharacter character);

		void Delete<T>() where T : ICharacter;

		void Update<T>(Action<ICharacter> updateAction) where T : ICharacter;
	}
}
