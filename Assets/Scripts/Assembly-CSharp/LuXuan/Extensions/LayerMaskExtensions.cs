using UnityEngine;

namespace LuXuan.Extensions
{
	public static class LayerMaskExtensions
	{
		public static bool CotainLayerMask(this LayerMask layerMask, LayerMask objLayer)
		{
			return (int)layerMask == ((int)layerMask | (1 << (int)objLayer));
		}
	}
}
