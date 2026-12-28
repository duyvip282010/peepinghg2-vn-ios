namespace LuXuan.Character
{
	public interface ICharacterViewProvider
	{
		T Get<T>() where T : CharacterView_Mono;
	}
}
