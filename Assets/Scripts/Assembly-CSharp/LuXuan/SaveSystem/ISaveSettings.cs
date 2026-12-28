namespace LuXuan.SaveSystem
{
	public interface ISaveSettings
	{
		string SaveType { get; }

		string FileName { get; }

		string Extension { get; }

		int Version { get; }

		bool Encrypt { get; }

		string EncryptionPassword { get; }

		ISavedDataStorer Storer { get; }

		ISavedDataSerializer Serializer { get; }

		ISavedDataEncryptor Encryptor { get; }
	}
}
