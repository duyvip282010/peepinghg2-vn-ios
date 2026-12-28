using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LuXuan.SaveSystem
{
	[Serializable]
	[AddTypeMenu("IO", 0)]
	public class SavedDataStorer_IO : ISavedDataStorer, IDisposable
	{
		public enum BasePath
		{
			PersistentDataPath = 0,
			DataPath = 1,
			Custom = 2
		}

		[SerializeField]
		private BasePath _storeSaveFilesIn;

		[SerializeField]
		private string _customPath;

		public const string TempFileSuffix = ".tmp";

		public const string BackupFileSuffix = ".bak";

		private int _storingCount;

		private readonly Dictionary<string, CancellationTokenSource> _writeCtsDict = new Dictionary<string, CancellationTokenSource>();

		private readonly Stopwatch _storingStopwatch = new Stopwatch();

		private int _retrievingCount;

		private readonly Stopwatch _retrievingStopwatch = new Stopwatch();

		[SerializeField]
		private bool _showLog;

		public BasePath StoreSaveFilesIn
		{
			get
			{
				return _storeSaveFilesIn;
			}
			set
			{
				_storeSaveFilesIn = value;
			}
		}

		public string CustomPath
		{
			get
			{
				return _customPath;
			}
			set
			{
				_customPath = value;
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

		public SavedDataStorer_IO()
		{
		}

		public SavedDataStorer_IO(BasePath storeSaveFilesIn, string customPath, bool showLog)
		{
			_storeSaveFilesIn = storeSaveFilesIn;
			_customPath = customPath;
			_showLog = showLog;
		}

		public void Dispose()
		{
			foreach (CancellationTokenSource value in _writeCtsDict.Values)
			{
				value.Cancel();
				value.Dispose();
			}
			_writeCtsDict.Clear();
		}

		public bool HasData(string fileName)
		{
			return File.Exists(GetFullFileName(fileName));
		}

		public void DeleteData(string fileName)
		{
			string fullFileName = GetFullFileName(fileName);
			string[] array = new string[3]
			{
				fullFileName,
				fullFileName + ".tmp",
				fullFileName + ".bak"
			};
			foreach (string text in array)
			{
				try
				{
					if (File.Exists(text))
					{
						File.Delete(text);
					}
				}
				catch (Exception ex)
				{
					PPLog.Warning("[SavedDataStorer_Standalone] 無法刪除存檔資料：" + text + "，訊息：" + ex.Message);
				}
			}
		}

		private string GetFullFileName(string fileName)
		{
			return Path.Combine(GetBasePath(), fileName);
		}

		protected virtual string GetBasePath()
		{
			return _storeSaveFilesIn switch
			{
				BasePath.DataPath => Application.dataPath, 
				BasePath.Custom => _customPath, 
				_ => Application.persistentDataPath, 
			};
		}

		public SaveResult StoreData(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword, SavedRecordData data)
		{
			string data2 = PrepareDataForStoring(serializer, encryptor, encrypt, encryptionPassword, data);
			return WriteStringToFile(GetFullFileName(fileName), data2);
		}

		public async UniTask<SaveResult> StoreDataAsync(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword, SavedRecordData data)
		{
			string data2 = PrepareDataForStoring(serializer, encryptor, encrypt, encryptionPassword, data);
			return await WriteStringToFileAsync(GetFullFileName(fileName), data2);
		}

		private string PrepareDataForStoring(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, bool encrypt, string encryptionPassword, SavedRecordData data)
		{
			string text = serializer.Serialize(data);
			if (!encrypt)
			{
				return text;
			}
			return encryptor.Encrypt(text, encryptionPassword);
		}

		public SaveResult WriteStringToFile(string filename, string data)
		{
			return WriteStringToFileInternal(isAsync: false, filename, data).AsTask().Result;
		}

		public async UniTask<SaveResult> WriteStringToFileAsync(string filename, string data)
		{
			return await WriteStringToFileInternal(isAsync: true, filename, data);
		}

		private async UniTask<SaveResult> WriteStringToFileInternal(bool isAsync, string filename, string data)
		{
			CancellationTokenSource cts;
			if (_writeCtsDict.ContainsKey(filename))
			{
				cts = _writeCtsDict[filename];
				cts.Cancel();
				cts.Dispose();
				_writeCtsDict.Remove(filename);
			}
			cts = new CancellationTokenSource();
			_writeCtsDict[filename] = cts;
			_storingCount++;
			if (!IsStoring)
			{
				IsStoring = true;
				if (ShowLog)
				{
					_storingStopwatch.Restart();
				}
			}
			Stopwatch stopwatch = null;
			if (ShowLog)
			{
				stopwatch = Stopwatch.StartNew();
			}
			SaveResult result;
			try
			{
				string directoryName = Path.GetDirectoryName(filename);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				string tmpFilename = filename + ".tmp";
				using (FileStream fileStream = new FileStream(tmpFilename, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					using StreamWriter streamWriter = new StreamWriter(fileStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					if (isAsync)
					{
						await streamWriter.WriteLineAsync(data.AsMemory(), cts.Token);
					}
					else
					{
						streamWriter.WriteLine(data);
					}
					streamWriter.Flush();
					fileStream.Flush(flushToDisk: true);
				}
				ReplaceFile(tmpFilename, filename);
				result = SaveResult.Success;
				if (ShowLog)
				{
					stopwatch.Stop();
				}
			}
			catch (Exception ex)
			{
				PPLog.Error("[SavedDataStorer_Standalone] 儲存檔案時發生問題。檔案：" + filename + "，訊息：" + ex.Message);
				result = SaveResult.Error;
			}
			finally
			{
				cts.Dispose();
				if (_writeCtsDict.TryGetValue(filename, out var value) && value == cts)
				{
					_writeCtsDict.Remove(filename);
				}
				_storingCount--;
				if (_storingCount == 0)
				{
					IsStoring = false;
					if (ShowLog)
					{
						_storingStopwatch.Stop();
					}
				}
			}
			return result;
		}

		private static void ReplaceFile(string tmpFilename, string filename)
		{
			string text = filename + ".bak";
			if (!File.Exists(filename))
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				File.Move(tmpFilename, filename);
				return;
			}
			try
			{
				File.Replace(tmpFilename, filename, text, ignoreMetadataErrors: true);
			}
			catch (Exception ex) when (ex is IOException || ex is PlatformNotSupportedException)
			{
				PPLog.Warning("[SavedDataStorer_Standalone] File.Replace 失敗，改用複製備份再覆蓋。檔案：" + filename + "，訊息：" + ex.Message);
				File.Copy(filename, text, overwrite: true);
				File.Copy(tmpFilename, filename, overwrite: true);
				File.Delete(tmpFilename);
			}
		}

		public (LoadResult, T) RetrieveData<T>(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData
		{
			string fullFileName = GetFullFileName(fileName);
			if (!File.Exists(fullFileName))
			{
				return (LoadResult.NotFound, null);
			}
			LoadResult item = LoadResult.Error;
			string[] readCandidates = GetReadCandidates(fullFileName);
			foreach (string text in readCandidates)
			{
				var (loadResult, rawData) = ReadStringFromFile(text);
				if (loadResult != LoadResult.NotFound)
				{
					if (TryDeserialize<T>(serializer, encryptor, encrypt, encryptionPassword, text, rawData, out var data))
					{
						LogRecovered(fullFileName, text);
						return (LoadResult.Success, data);
					}
					item = LoadResult.Error;
				}
			}
			return (item, null);
		}

		public async UniTask<(LoadResult, T)> RetrieveDataAsync<T>(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, string fileName, bool encrypt, string encryptionPassword) where T : SavedRecordData
		{
			string fullFileName = GetFullFileName(fileName);
			if (!File.Exists(fullFileName))
			{
				return (LoadResult.NotFound, null);
			}
			LoadResult failedResult = LoadResult.Error;
			string[] readCandidates = GetReadCandidates(fullFileName);
			foreach (string candidate in readCandidates)
			{
				var (loadResult, rawData) = await ReadStringFromFileAsync(candidate);
				if (loadResult != LoadResult.NotFound)
				{
					if (TryDeserialize<T>(serializer, encryptor, encrypt, encryptionPassword, candidate, rawData, out var data))
					{
						LogRecovered(fullFileName, candidate);
						return (LoadResult.Success, data);
					}
					failedResult = LoadResult.Error;
				}
			}
			return (failedResult, null);
		}

		private static string[] GetReadCandidates(string fullFileName)
		{
			return new string[3]
			{
				fullFileName,
				fullFileName + ".tmp",
				fullFileName + ".bak"
			};
		}

		private static bool TryDeserialize<T>(ISavedDataSerializer serializer, ISavedDataEncryptor encryptor, bool encrypt, string encryptionPassword, string path, string rawData, out T data) where T : SavedRecordData
		{
			data = null;
			if (string.IsNullOrEmpty(rawData))
			{
				return false;
			}
			try
			{
				if (encrypt && !encryptor.TryDecrypt(rawData, encryptionPassword, out rawData))
				{
					return false;
				}
				data = serializer.Deserialize<T>(rawData);
			}
			catch (Exception ex)
			{
				PPLog.Warning("[SavedDataStorer_Standalone] 存檔內容無法解析，視為損毀。檔案：" + path + "，訊息：" + ex.Message);
				data = null;
				return false;
			}
			if (data == null)
			{
				PPLog.Warning("[SavedDataStorer_Standalone] 存檔內容是空的，視為損毀。檔案：" + path);
				return false;
			}
			return true;
		}

		private static void LogRecovered(string fullFileName, string usedPath)
		{
			if (usedPath != fullFileName)
			{
				PPLog.Warning("[SavedDataStorer_Standalone] 正式存檔讀不出來，改用 " + Path.GetFileName(usedPath) + " 救回。檔案：" + fullFileName);
			}
		}

		public (LoadResult, string) ReadStringFromFile(string filename)
		{
			return ReadStringFromFileInternal(isAsync: false, filename).AsTask().Result;
		}

		public async UniTask<(LoadResult, string)> ReadStringFromFileAsync(string filename)
		{
			return await ReadStringFromFileInternal(isAsync: true, filename);
		}

		public async UniTask<(LoadResult, string)> ReadStringFromFileInternal(bool isAsync, string filename)
		{
			if (!File.Exists(filename))
			{
				return (LoadResult.NotFound, string.Empty);
			}
			_retrievingCount++;
			if (!IsRetrieving)
			{
				IsRetrieving = true;
				if (ShowLog)
				{
					_retrievingStopwatch.Restart();
				}
			}
			Stopwatch stopwatch = null;
			if (ShowLog)
			{
				stopwatch = Stopwatch.StartNew();
			}
			string item = string.Empty;
			try
			{
				using (StreamReader streamReader = new StreamReader(filename))
				{
					item = ((!isAsync) ? streamReader.ReadToEnd() : (await streamReader.ReadToEndAsync()));
				}
				if (ShowLog)
				{
					stopwatch.Stop();
				}
			}
			catch (Exception ex)
			{
				PPLog.Warning("[SavedDataStorer_Standalone] 讀取檔案時發生問題。檔案：" + filename + "，訊息：" + ex.Message);
				return (LoadResult.Error, string.Empty);
			}
			finally
			{
				_retrievingCount--;
				if (_retrievingCount == 0)
				{
					IsRetrieving = false;
					if (ShowLog)
					{
						_retrievingStopwatch.Stop();
					}
				}
			}
			return (LoadResult.Success, item);
		}
	}
}
