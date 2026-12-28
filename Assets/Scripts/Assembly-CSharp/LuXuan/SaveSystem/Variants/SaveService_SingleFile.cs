using System;
using Cysharp.Threading.Tasks;

namespace LuXuan.SaveSystem.Variants
{
	public abstract class SaveService_SingleFile<TRecordData> : IDisposable where TRecordData : SavedRecordData, new()
	{
		private readonly SaveSettings_SingleFile _settings;

		private readonly ISavedDataStorer _storer;

		private readonly ISavedDataSerializer _serializer;

		private readonly ISaveUseCase _saveUseCase;

		private readonly ILoadUseCase _loadUseCase;

		private readonly ISavedDataManagementUseCase _dataManagementUseCase;

		private readonly ISaverManagementUseCase _saverManagementUseCase;

		private TRecordData _recordData = new TRecordData();

		public abstract string SaveType { get; }

		public bool IsSaving => _storer.IsStoring;

		public bool IsLoading => _storer.IsRetrieving;

		public event Action<TRecordData> OnPrepareSave;

		public event Action<SaveResult, TRecordData> OnSaveFinished;

		public event Action OnPrepareLoad;

		public event Action<LoadResult, TRecordData> OnLoadFinished;

		public SaveService_SingleFile(ISaveSettingProvider settingProvider)
		{
			_settings = settingProvider.Get<SaveSettings_SingleFile>(SaveType);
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

		public bool HasData()
		{
			return _dataManagementUseCase.HasData(GetFileName());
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

		public void Delete(bool clearCurrentRecordData)
		{
			_dataManagementUseCase.DeleteData(GetFileName());
			if (clearCurrentRecordData)
			{
				ClearRecordData();
			}
		}

		public void ClearRecordData()
		{
			_recordData.Clear();
		}

		public string GetFileName()
		{
			string text = _settings.Extension;
			if (!string.IsNullOrEmpty(text))
			{
				text = "." + text;
			}
			return _settings.FileName + text;
		}

		public SaveResult Save()
		{
			return SaveInternal(isAsync: false).AsTask().Result;
		}

		public async UniTask<SaveResult> SaveAsync()
		{
			return await SaveInternal(isAsync: true);
		}

		private async UniTask<SaveResult> SaveInternal(bool isAsync)
		{
			PrepareSavedData(_recordData);
			OnPrepareSave?.Invoke(_recordData);
			SaveResult saveResult = (isAsync ? (await _saveUseCase.SaveAsync(GetFileName(), _settings.Encrypt, _settings.EncryptionPassword, _recordData)) : _saveUseCase.Save(GetFileName(), _settings.Encrypt, _settings.EncryptionPassword, _recordData));
			OnSaveFinished?.Invoke(saveResult, _recordData);
			return saveResult;
		}

		protected virtual void PrepareSavedData(TRecordData recordData)
		{
			recordData.Version = _settings.Version;
			RecordAllSaverData();
		}

		public void RecordSaverData(ISaver saver)
		{
			_saverManagementUseCase.RecordSaverData(saver, _recordData);
		}

		public void RecordAllSaverData()
		{
			_saverManagementUseCase.RecordAllSaverData(_recordData);
		}

		public (LoadResult, TRecordData) Load(bool applySaverData = false)
		{
			return LoadInternal(isAsync: false, applySaverData).AsTask().Result;
		}

		public async UniTask<(LoadResult, TRecordData)> LoadAsync(bool applySaverData = false)
		{
			return await LoadInternal(isAsync: true, applySaverData);
		}

		private async UniTask<(LoadResult, TRecordData)> LoadInternal(bool isAsync, bool applySaverData)
		{
			OnPrepareLoad?.Invoke();
			(LoadResult, TRecordData) result = ((!isAsync) ? LoadRecordData() : (await LoadRecordDataAsync()));
			ApplyLoadedData(result.Item2, applySaverData);
			OnLoadFinished?.Invoke(result.Item1, _recordData);
			return result;
		}

		public (LoadResult, TRecordData) LoadRecordData()
		{
			return _loadUseCase.Load<TRecordData>(GetFileName(), _settings.Encrypt, _settings.EncryptionPassword);
		}

		public UniTask<(LoadResult, TRecordData)> LoadRecordDataAsync()
		{
			return _loadUseCase.LoadAsync<TRecordData>(GetFileName(), _settings.Encrypt, _settings.EncryptionPassword);
		}

		protected virtual void ApplyLoadedData(TRecordData loadedData, bool applySaverData)
		{
			_recordData = loadedData ?? new TRecordData();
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
	}
}
