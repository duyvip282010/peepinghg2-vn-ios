using Cysharp.Threading.Tasks;

namespace LuXuan.SaveSystem
{
	public class LoadUseCase : ILoadUseCase
	{
		private readonly ISavedDataStorer _storer;

		private readonly ISavedDataSerializer _serializer;

		private readonly ISavedDataEncryptor _encryptor;

		public LoadUseCase(ISavedDataStorer storer, ISavedDataSerializer serializer, ISavedDataEncryptor encryptor)
		{
			_storer = storer;
			_serializer = serializer;
			_encryptor = encryptor;
		}

		public (LoadResult, T) Load<T>(string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData
		{
			return _storer.RetrieveData<T>(_serializer, _encryptor, fileName, encrypt, encryptionPassword);
		}

		public UniTask<(LoadResult, T)> LoadAsync<T>(string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData
		{
			return _storer.RetrieveDataAsync<T>(_serializer, _encryptor, fileName, encrypt, encryptionPassword);
		}
	}
}
