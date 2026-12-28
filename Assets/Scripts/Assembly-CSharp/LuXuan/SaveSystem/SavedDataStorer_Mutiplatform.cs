using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LuXuan.SaveSystem
{
	[Serializable]
	[AddTypeMenu(null, 0)]
	public class SavedDataStorer_Mutiplatform : ISavedDataStorer, IDisposable
	{
		[SerializeReference]
		[SubclassSelector]
		private ISavedDataStorer _standalone;

		[SerializeReference]
		[SubclassSelector]
		private ISavedDataStorer _ios;

		[SerializeReference]
		[SubclassSelector]
		private ISavedDataStorer _android;

		[SerializeReference]
		[SubclassSelector]
		private ISavedDataStorer _webGL;

		public ISavedDataStorer Standalone
		{
			get
			{
				return _standalone;
			}
			set
			{
				_standalone = value;
			}
		}

		public ISavedDataStorer IOS
		{
			get
			{
				return _ios;
			}
			set
			{
				_ios = value;
			}
		}

		public ISavedDataStorer Android
		{
			get
			{
				return _android;
			}
			set
			{
				_android = value;
			}
		}

		public ISavedDataStorer WebGL
		{
			get
			{
				return _webGL;
			}
			set
			{
				_webGL = value;
			}
		}

		public ISavedDataStorer Current => _standalone;

		public bool IsStoring => Current.IsStoring;

		public bool IsRetrieving => Current.IsRetrieving;

		public void Dispose()
		{
			Current.Dispose();
		}

		public bool HasData(string fileName)
		{
			return Current.HasData(fileName);
		}

		public SaveResult StoreData(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword, SavedRecordData data)
		{
			return Current.StoreData(serializer, encryptor, fileName, encrypt, encryptionPassword, data);
		}

		public async UniTask<SaveResult> StoreDataAsync(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword, SavedRecordData data)
		{
			return await Current.StoreDataAsync(serializer, encryptor, fileName, encrypt, encryptionPassword, data);
		}

		public (LoadResult, T) RetrieveData<T>(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData
		{
			return Current.RetrieveData<T>(serializer, encryptor, fileName, encrypt, encryptionPassword);
		}

		public async UniTask<(LoadResult, T)> RetrieveDataAsync<T>(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData
		{
			return await Current.RetrieveDataAsync<T>(serializer, encryptor, fileName, encrypt, encryptionPassword);
		}

		public void DeleteData(string fileName)
		{
			Current.DeleteData(fileName);
		}
	}
}
