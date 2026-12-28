using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace LuXuan.UI
{
	public sealed class MaskInverter : UIBehaviour, IMaterialModifier
	{
		private static readonly int _stencilComp = Shader.PropertyToID("_StencilComp");

		public Material GetModifiedMaterial(Material baseMaterial)
		{
			Material material = new Material(baseMaterial);
			material.SetFloat(_stencilComp, Convert.ToSingle(CompareFunction.NotEqual));
			return material;
		}
	}
}
