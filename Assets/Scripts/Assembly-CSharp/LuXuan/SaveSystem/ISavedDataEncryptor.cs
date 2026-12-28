namespace LuXuan.SaveSystem
{
	public interface ISavedDataEncryptor
	{
		string Encrypt(string plainString, string password);

		bool TryDecrypt(string cipherString, string password, out string plainString);
	}
}
