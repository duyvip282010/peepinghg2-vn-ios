using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Character
{
	public class CharacterViewProvider_Mono : MonoBehaviour, ICharacterViewProvider
	{
		[SerializeField]
		private List<CharacterView_Mono> _characterViews;

		public T Get<T>() where T : CharacterView_Mono
		{
			foreach (CharacterView_Mono characterView in _characterViews)
			{
				if (characterView is T result)
				{
					return result;
				}
			}
			return null;
		}
	}
}
