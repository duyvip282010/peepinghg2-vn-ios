namespace LuXuan.SaveSystem
{
	public interface ISavedDataManagementUseCase
	{
		bool HasData(string fileName);

		void DeleteData(string fileName);
	}
}
