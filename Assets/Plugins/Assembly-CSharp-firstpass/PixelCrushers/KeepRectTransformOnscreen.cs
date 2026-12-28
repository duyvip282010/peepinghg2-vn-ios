using UnityEngine;

namespace PixelCrushers
{
	[AddComponentMenu("")]
	public class KeepRectTransformOnscreen : MonoBehaviour
	{
		private Vector3 originalLocalPosition;

		private void Awake()
		{
			originalLocalPosition = transform.localPosition;
		}

		private void LateUpdate()
		{
			Camera main = Camera.main;
			if (!(main == null))
			{
				transform.localPosition = originalLocalPosition;
				Vector3 position = main.WorldToViewportPoint(transform.position);
				position.x = Mathf.Clamp01(position.x);
				position.y = Mathf.Clamp01(position.y);
				transform.position = main.ViewportToWorldPoint(position);
			}
		}
	}
}
