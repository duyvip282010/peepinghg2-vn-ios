using UnityEngine;

namespace PeepingHG2.CG
{
	[CreateAssetMenu(fileName = "CGSettings", menuName = "PeepingHG2/CGSettings")]
	public class CGSettings_ScriptableObject : ScriptableObject, ICGSettings
	{
		[SerializeField]
		private string _id;

		[SerializeField]
		private string _cGControllerPath;

		[SerializeField]
		private string[] _audioBanks;

		public string Id => _id;

		public string GetCGControllerPath()
		{
			return _cGControllerPath;
		}

		public string[] GetAudioBanks()
		{
			return (string[])_audioBanks.Clone();
		}
	}
}
