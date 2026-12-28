using System;
using System.Diagnostics;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LuXuan.SaveSystem.Unity
{
	[Serializable]
	[AddTypeMenu("Player Prefs", 0)]
	public class SavedDataStorer_PlayerPrefs : ISavedDataStorer, IDisposable
	{
		[SerializeField]
		private string _playerPrefsKeyBase = "Save";

		private readonly Stopwatch _storingStopwatch = new Stopwatch();

		private readonly Stopwatch _retrievingStopwatch = new Stopwatch();

		[SerializeField]
		private bool _showLog;

		public string PlayerPrefsKeyBase
		{
			get
			{
				return _playerPrefsKeyBase;
			}
			set
			{
				_playerPrefsKeyBase = value;
			}
		}

		public bool IsStoring { get; private set; }

		public bool IsRetrieving { get; private set; }

		public bool ShowLog
		{
			get
			{
				return _showLog;
			}
			set
			{
				_showLog = value;
			}
		}

		public SavedDataStorer_PlayerPrefs()
		{
		}

		public SavedDataStorer_PlayerPrefs(string playerPrefsKeyBase, bool showLog)
		{
			_playerPrefsKeyBase = playerPrefsKeyBase;
			_showLog = showLog;
		}

		public void Dispose()
		{
		}

		public bool HasData(string fileName)
		{
			return PlayerPrefs.HasKey(GetFullFileName(fileName));
		}

		public void DeleteData(string fileName)
		{
			PlayerPrefs.DeleteKey(GetFullFileName(fileName));
			PlayerPrefs.Save();
		}

		private string GetFullFileName(string fileName)
		{
			return PlayerPrefsKeyBase + fileName;
		}

		public SaveResult StoreData(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword, SavedRecordData data)
		{
			if (!IsStoring)
			{
				IsStoring = true;
				if (ShowLog)
				{
					_storingStopwatch.Restart();
				}
			}
			string text = serializer.Serialize(data);
			string fullFileName = GetFullFileName(fileName);
			try
			{
				PlayerPrefs.SetString(fullFileName, encrypt ? encryptor.Encrypt(text, encryptionPassword) : text);
				PlayerPrefs.Save();
				IsStoring = false;
				if (ShowLog)
				{
					_storingStopwatch.Stop();
				}
				return SaveResult.Success;
			}
			catch (Exception ex)
			{
				PPLog.Error("[SavedDataStorer_PlayerPrefs] 儲存於 PlayerPrefs 時發生問題。Key：" + fullFileName + "，訊息：" + ex.Message);
				return SaveResult.Error;
			}
		}

		public UniTask<SaveResult> StoreDataAsync(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword, SavedRecordData data)
		{
			throw new NotSupportedException("[SavedDataStorer_PlayerPrefs] PlayerPrefs 不支援非同步儲存。");
		}

		public (LoadResult, T) RetrieveData<T>(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData
		{
			if (!IsRetrieving)
			{
				IsRetrieving = true;
				if (ShowLog)
				{
					_retrievingStopwatch.Restart();
				}
			}
			string fullFileName = GetFullFileName(fileName);
			string text;
			try
			{
				text = PlayerPrefs.GetString(fullFileName);
				IsRetrieving = false;
				if (ShowLog)
				{
					_retrievingStopwatch.Stop();
				}
			}
			catch (Exception ex)
			{
				PPLog.Error("[SavedDataStorer_PlayerPrefs] 讀取於 PlayerPrefs 時發生問題。Key：" + fullFileName + "，訊息：" + ex.Message);
				return (LoadResult.Error, null);
			}
			if (string.IsNullOrEmpty(text))
			{
				return (LoadResult.NotFound, null);
			}
			if (encrypt)
			{
				text = (encryptor.TryDecrypt(text, encryptionPassword, out var plainString) ? plainString : string.Empty);
			}
			T item = (HasData(fileName) ? serializer.Deserialize<T>(text) : null);
			return (LoadResult.Success, item);
		}

		public UniTask<(LoadResult, T)> RetrieveDataAsync<T>(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData
		{
			throw new NotSupportedException("[SavedDataStorer_PlayerPrefs] PlayerPrefs 不支援非同步讀檔。");
		}
	}
}
