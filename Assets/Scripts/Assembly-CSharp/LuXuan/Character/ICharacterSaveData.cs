namespace LuXuan.Character
{
	public interface ICharacterSaveData<T> where T : class
	{
		T GetSaveData();

		void ApplySaveData(T data);
	}
}
