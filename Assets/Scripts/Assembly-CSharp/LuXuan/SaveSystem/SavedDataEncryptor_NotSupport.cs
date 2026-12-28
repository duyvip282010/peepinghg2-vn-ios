using System;

namespace LuXuan.SaveSystem
{
	[Serializable]
	[AddTypeMenu("Not Support", 0)]
	public class SavedDataEncryptor_NotSupport : ISavedDataEncryptor
	{
		public string Encrypt(string plainText, string password)
		{
			return plainText;
		}

		public bool TryDecrypt(string cipherText, string password, out string plainText)
		{
			plainText = cipherText;
			return true;
		}
	}
}
