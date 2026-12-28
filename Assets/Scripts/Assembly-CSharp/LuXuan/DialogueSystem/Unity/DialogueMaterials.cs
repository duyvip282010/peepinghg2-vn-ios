using System;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	[CreateAssetMenu(fileName = "DialogueMaterials", menuName = "LuXuan/Dialogue/DialogueMaterials")]
	public class DialogueMaterials : ScriptableObject
	{
		[Serializable]
		public struct Settings
		{
			public string OverridedMaterialName;

			public Material Material;
		}

		[SerializeField]
		private Settings[] _materials;

		public int Count => _materials.Length;

		public Material GetMaterial(string overridedMaterialName)
		{
			for (int i = 0; i < _materials.Length; i++)
			{
				if (_materials[i].OverridedMaterialName == overridedMaterialName)
				{
					return _materials[i].Material;
				}
			}
			throw new Exception("[DialogueMaterials.GetMaterial] 找不到名為 " + overridedMaterialName + " 的材質。");
		}
	}
}
