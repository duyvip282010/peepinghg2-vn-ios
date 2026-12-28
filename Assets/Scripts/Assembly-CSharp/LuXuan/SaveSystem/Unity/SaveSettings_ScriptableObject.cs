using UnityEngine;

namespace LuXuan.SaveSystem.Unity
{
	public class SaveSettings_ScriptableObject : ScriptableObject, ISaveSettings
	{
		[SerializeField]
		private string _saveType;

		[SerializeField]
		private string _fileName = "data";

		[SerializeField]
		private string _extension = ".sav";

		[SerializeField]
		private int _version = 1;

		[SerializeField]
		private bool _encrypt;

		[SerializeField]
		private string _encryptionPassword;

		[SerializeField]
		private SavedDataStorer_Mutiplatform _storer;

		[SerializeField]
		private SavedDataSerializer_Mutiplatform _serializer;

		[SerializeField]
		private SavedDataEncryptor_Mutiplatform _encryptor;

		public string SaveType => _saveType;

		public string FileName => _fileName;

		public string Extension => _extension;

		public int Version => _version;

		public bool Encrypt => _encrypt;

		public string EncryptionPassword => _encryptionPassword;

		public ISavedDataStorer Storer => _storer;

		public ISavedDataSerializer Serializer => _serializer;

		public ISavedDataEncryptor Encryptor => _encryptor;
	}
}
