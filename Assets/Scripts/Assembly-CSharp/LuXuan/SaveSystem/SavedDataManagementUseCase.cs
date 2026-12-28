namespace LuXuan.SaveSystem
{
	public class SavedDataManagementUseCase : ISavedDataManagementUseCase
	{
		private readonly ISavedDataStorer _storer;

		public SavedDataManagementUseCase(ISavedDataStorer storer)
		{
			_storer = storer;
		}

		public bool HasData(string fileName)
		{
			return _storer.HasData(fileName);
		}

		public void DeleteData(string fileName)
		{
			_storer.DeleteData(fileName);
		}
	}
}
