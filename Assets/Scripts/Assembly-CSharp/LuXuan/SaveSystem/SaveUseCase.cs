using Cysharp.Threading.Tasks;

namespace LuXuan.SaveSystem
{
	public class SaveUseCase : ISaveUseCase
	{
		private readonly ISavedDataStorer _storer;

		private readonly ISavedDataSerializer _serializer;

		private readonly ISavedDataEncryptor _encryptor;

		public SaveUseCase(ISavedDataStorer storer, ISavedDataSerializer serializer, ISavedDataEncryptor encryptor)
		{
			_storer = storer;
			_serializer = serializer;
			_encryptor = encryptor;
		}

		public SaveResult Save(string fileName, bool encrypt, string encryptionPassword, SavedRecordData data)
		{
			return _storer.StoreData(_serializer, _encryptor, fileName, encrypt, encryptionPassword, data);
		}

		public UniTask<SaveResult> SaveAsync(string fileName, bool encrypt, string encryptionPassword, SavedRecordData data)
		{
			return _storer.StoreDataAsync(_serializer, _encryptor, fileName, encrypt, encryptionPassword, data);
		}
	}
}
