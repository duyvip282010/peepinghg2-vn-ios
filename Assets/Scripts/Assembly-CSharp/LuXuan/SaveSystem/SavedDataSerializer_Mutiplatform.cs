using System;
using UnityEngine;

namespace LuXuan.SaveSystem
{
	[Serializable]
	[AddTypeMenu(null, 0)]
	public class SavedDataSerializer_Mutiplatform : ISavedDataSerializer
	{
		[SerializeReference]
		[SubclassSelector]
		private ISavedDataSerializer _standalone;

		[SerializeReference]
		[SubclassSelector]
		private ISavedDataSerializer _ios;

		[SerializeReference]
		[SubclassSelector]
		private ISavedDataSerializer _android;

		[SerializeReference]
		[SubclassSelector]
		private ISavedDataSerializer _webGL;

		public ISavedDataSerializer Standalone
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

		public ISavedDataSerializer IOS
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

		public ISavedDataSerializer Android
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

		public ISavedDataSerializer WebGL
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

		public ISavedDataSerializer Current => _standalone;

		public string Serialize(object data)
		{
			return Current.Serialize(data);
		}

		public T Deserialize<T>(string s)
		{
			return Current.Deserialize<T>(s);
		}
	}
}
