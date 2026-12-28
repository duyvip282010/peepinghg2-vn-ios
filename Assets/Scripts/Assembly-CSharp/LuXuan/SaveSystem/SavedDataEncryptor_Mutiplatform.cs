using System;
using UnityEngine;

namespace LuXuan.SaveSystem
{
	[Serializable]
	[AddTypeMenu(null, 0)]
	public class SavedDataEncryptor_Mutiplatform : ISavedDataEncryptor
	{
		[SerializeReference]
		[SubclassSelector]
		private ISavedDataEncryptor _standalone;

		[SerializeReference]
		[SubclassSelector]
		private ISavedDataEncryptor _ios;

		[SerializeReference]
		[SubclassSelector]
		private ISavedDataEncryptor _android;

		[SerializeReference]
		[SubclassSelector]
		private ISavedDataEncryptor _webGL;

		public ISavedDataEncryptor Standalone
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

		public ISavedDataEncryptor IOS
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

		public ISavedDataEncryptor Android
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

		public ISavedDataEncryptor WebGL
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

		public ISavedDataEncryptor Current => _standalone;

		public string Encrypt(string plainString, string password)
		{
			return Current.Encrypt(plainString, password);
		}

		public bool TryDecrypt(string cipherString, string password, out string plainString)
		{
			return Current.TryDecrypt(cipherString, password, out plainString);
		}
	}
}
