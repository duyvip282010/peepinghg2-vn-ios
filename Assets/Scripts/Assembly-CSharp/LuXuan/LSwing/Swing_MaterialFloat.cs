using System;
using System.Collections.Generic;
using LuXuan.Swing;
using UnityEngine;

namespace LuXuan.LSwing
{
	public class Swing_MaterialFloat : Swing
	{
		[Serializable]
		public struct MaterialPropertySwingParams
		{
			public string PropertyName;

			public SwingParams SParams;

			public MaterialPropertySwingParams(string propertyName, SwingParams sParams)
			{
				PropertyName = propertyName;
				SParams = sParams;
			}
		}

		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private List<MaterialPropertySwingParams> _swingMaterialProperties = new List<MaterialPropertySwingParams>();

		private MaterialPropertyBlock _mpb;

		private void Start()
		{
			_mpb = new MaterialPropertyBlock();
		}

		private void OnWillRenderObject()
		{
			_renderer.GetPropertyBlock(_mpb);
			for (int i = 0; i < _swingMaterialProperties.Count; i++)
			{
				_mpb.SetFloat(_swingMaterialProperties[i].PropertyName, SwingValue(_swingMaterialProperties[i].SParams));
			}
			_renderer.SetPropertyBlock(_mpb);
		}
	}
}
