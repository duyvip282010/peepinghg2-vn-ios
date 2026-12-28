using System;
using Cysharp.Threading.Tasks;

namespace LuXuan.SaveSystem
{
	public interface ISavedDataStorer : IDisposable
	{
		bool IsStoring { get; }

		bool IsRetrieving { get; }

		bool HasData(string fileName);

		SaveResult StoreData(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword, SavedRecordData data);

		UniTask<SaveResult> StoreDataAsync(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword, SavedRecordData data);

		(LoadResult, T) RetrieveData<T>(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData;

		UniTask<(LoadResult, T)> RetrieveDataAsync<T>(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData;

		void DeleteData(string fileName);
	}
}
