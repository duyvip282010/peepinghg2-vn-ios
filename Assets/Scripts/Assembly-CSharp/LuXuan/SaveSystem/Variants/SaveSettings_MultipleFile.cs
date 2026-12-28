using LuXuan.SaveSystem.Unity;
using UnityEngine;

namespace LuXuan.SaveSystem.Variants
{
	[CreateAssetMenu(fileName = "SaveSettings_MultipleFile", menuName = "LuXuan/Save/Settings/MultipleFile")]
	public class SaveSettings_MultipleFile : SaveSettings_ScriptableObject
	{
		[SerializeField]
		private byte _maxSaveFiles = 10;

		public byte MaxSaveFiles => _maxSaveFiles;
	}
}
