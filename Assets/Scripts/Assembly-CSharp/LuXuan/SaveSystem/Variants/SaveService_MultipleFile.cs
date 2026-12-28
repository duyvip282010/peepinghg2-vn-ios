using System;
using Cysharp.Threading.Tasks;

namespace LuXuan.SaveSystem.Variants
{
	public abstract class SaveService_MultipleFile<TRecordData> : IDisposable where TRecordData : SavedRecordData, new()
	{
		private readonly SaveSettings_MultipleFile _settings;

		private readonly ISavedDataStorer _storer;

		private readonly ISavedDataSerializer _serializer;

		private readonly ISaveUseCase _saveUseCase;

		private readonly ILoadUseCase _loadUseCase;

		private readonly ISavedDataManagementUseCase _dataManagementUseCase;

		private readonly ISaverManagementUseCase _saverManagementUseCase;

		private TRecordData _recordData = new TRecordData();

		public abstract string SaveType { get; }

		public byte MaxSaveFiles => _settings.MaxSaveFiles;

		public bool IsSaving => _storer.IsStoring;

		public bool IsLoading => _storer.IsRetrieving;

		public event Action<byte, TRecordData> OnPrepareSave;

		public event Action<byte, SaveResult, TRecordData> OnSaveFinished;

		public event Action<byte> OnPrepareLoad;

		public event Action<byte, LoadResult, TRecordData> OnLoadFinished;

		public SaveService_MultipleFile(ISaveSettingProvider settingProvider)
		{
			_settings = settingProvider.Get<SaveSettings_MultipleFile>(SaveType);
			_storer = _settings.Storer;
			_serializer = _settings.Serializer;
			_saveUseCase = new SaveUseCase(_settings.Storer, _settings.Serializer, _settings.Encryptor);
			_loadUseCase = new LoadUseCase(_settings.Storer, _settings.Serializer, _settings.Encryptor);
			_dataManagementUseCase = new SavedDataManagementUseCase(_settings.Storer);
			_saverManagementUseCase = new SaverManagementUseCase(_settings.Serializer);
		}

		public virtual void Dispose()
		{
			_storer.Dispose();
		}

		public void RegisterSaver(ISaver saver)
		{
			_saverManagementUseCase.RegisterSaver(saver);
		}

		public void UnregisterSaver(ISaver saver)
		{
			_saverManagementUseCase.UnregisterSaver(saver);
		}

		public bool HasData(byte slotNumber)
		{
			return _dataManagementUseCase.HasData(GetFileName(slotNumber));
		}

		public bool HaveAnyData()
		{
			for (byte b = 0; b < _settings.MaxSaveFiles; b++)
			{
				if (HasData(b))
				{
					return true;
				}
			}
			return false;
		}

		public TRecordData GetRecordData()
		{
			return _recordData;
		}

		public T GetSavedData<T>(string saverKey) where T : ISavedData
		{
			string data = _recordData.GetData(saverKey);
			if (data != null)
			{
				return _serializer.Deserialize<T>(data);
			}
			return default;
		}

		public void Delete(byte slotNumber, bool clearCurrentRecordData)
		{
			_dataManagementUseCase.DeleteData(GetFileName(slotNumber));
			if (clearCurrentRecordData)
			{
				ClearRecordData();
			}
		}

		public void ClearRecordData()
		{
			_recordData.Clear();
		}

		public string GetFileName(byte slotNumber)
		{
			string text = _settings.Extension;
			if (!string.IsNullOrEmpty(text))
			{
				text = "." + text;
			}
			return $"{_settings.FileName}_{slotNumber}{text}";
		}

		public SaveResult Save(byte slotNumber)
		{
			PrepareSavedData(_recordData);
			OnPrepareSave?.Invoke(slotNumber, _recordData);
			SaveResult saveResult = _saveUseCase.Save(GetFileName(slotNumber), _settings.Encrypt, _settings.EncryptionPassword, _recordData);
			OnSaveFinished?.Invoke(slotNumber, saveResult, _recordData);
			return saveResult;
		}

		public async UniTask<SaveResult> SaveAsync(byte slotNumber)
		{
			PrepareSavedData(_recordData);
			OnPrepareSave?.Invoke(slotNumber, _recordData);
			SaveResult saveResult = await _saveUseCase.SaveAsync(GetFileName(slotNumber), _settings.Encrypt, _settings.EncryptionPassword, _recordData);
			OnSaveFinished?.Invoke(slotNumber, saveResult, _recordData);
			return saveResult;
		}

		protected virtual void PrepareSavedData(TRecordData recordData)
		{
			recordData.Version = _settings.Version;
		}

		public void RecordSaverData(ISaver saver)
		{
			_saverManagementUseCase.RecordSaverData(saver, _recordData);
		}

		public void RecordAllSaverData()
		{
			_saverManagementUseCase.RecordAllSaverData(_recordData);
		}

		public (LoadResult, TRecordData) Load(byte slotNumber, bool applySaverData = false)
		{
			OnPrepareLoad?.Invoke(slotNumber);
			var (loadResult, loadedData) = LoadRecordData(slotNumber);
			ApplyLoadedData(loadedData, applySaverData);
			OnLoadFinished?.Invoke(slotNumber, loadResult, _recordData);
			return (loadResult, _recordData);
		}

		public async UniTask<(LoadResult, TRecordData)> LoadAsync(byte slotNumber, bool applySaverData = false)
		{
			OnPrepareLoad?.Invoke(slotNumber);
			var (loadResult, loadedData) = await LoadRecordDataAsync(slotNumber);
			ApplyLoadedData(loadedData, applySaverData);
			OnLoadFinished?.Invoke(slotNumber, loadResult, _recordData);
			return (loadResult, _recordData);
		}

		public (LoadResult, TRecordData) LoadRecordData(byte slotNumber)
		{
			var (result, data) = _loadUseCase.Load<TRecordData>(GetFileName(slotNumber), _settings.Encrypt, _settings.EncryptionPassword);
			return ValidateLoadedRecordData(slotNumber, result, data);
		}

		public async UniTask<(LoadResult, TRecordData)> LoadRecordDataAsync(byte slotNumber)
		{
			var (result, data) = await _loadUseCase.LoadAsync<TRecordData>(GetFileName(slotNumber), _settings.Encrypt, _settings.EncryptionPassword);
			return ValidateLoadedRecordData(slotNumber, result, data);
		}

		protected virtual (LoadResult, TRecordData) ValidateLoadedRecordData(byte slotNumber, LoadResult result, TRecordData data)
		{
			return (result, data);
		}

		protected virtual void ApplyLoadedData(TRecordData loadedData, bool applySaverData)
		{
			if (loadedData != null)
			{
				_recordData = loadedData;
			}
			else
			{
				_recordData = new TRecordData();
			}
			if (applySaverData)
			{
				ApplyAllSaverData();
			}
		}

		public void ApplySaverData(ISaver saver)
		{
			_saverManagementUseCase.ApplySaverData(saver, _recordData);
		}

		public void ApplyAllSaverData()
		{
			_saverManagementUseCase.ApplyAllSaverData(_recordData);
		}

		protected void InvokeOnPrepareLoad(byte slot)
		{
			OnPrepareLoad?.Invoke(slot);
		}

		public void InvokeOnLoadFinished(byte slot, LoadResult loadResult, TRecordData recordData)
		{
			OnLoadFinished?.Invoke(slot, loadResult, recordData);
		}
	}
}
