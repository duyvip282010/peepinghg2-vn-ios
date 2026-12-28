using UnityEngine;
using UnityEngine.UI;

namespace DAUI1
{
	[RequireComponent(typeof(Image))]
	public class BlurAnimControl : MonoBehaviour
	{
		[Range(0f, 1f)]
		public float BlurScale;

		[Range(0f, 2f)]
		public float Lightness;

		[Range(-10f, 10f)]
		public float Saturation = 1f;

		private Material material;

		private void Start()
		{
			material = GetComponent<Image>().material;
		}

		private void FixedUpdate()
		{
			material.SetInt("_BlurScale", (int)((double)BlurScale * 100.0));
			material.SetFloat("_Lightness", Lightness);
			material.SetFloat("_Saturation", Saturation);
		}
	}
}
