using UnityEngine;

public class createRenderTexture : MonoBehaviour
{
	public Camera templateCamera;

	public LayerMask excludeLayer;

	private Camera newCamera;

	public RenderTexture thisRenderTexture;

	private void Start()
	{
		if (!templateCamera)
		{
			templateCamera = Camera.main;
		}
		newCamera = Object.Instantiate(templateCamera);
		newCamera.transform.parent = templateCamera.transform.parent;
		newCamera.transform.localPosition = templateCamera.transform.localPosition;
		newCamera.transform.localRotation = templateCamera.transform.localRotation;
		newCamera.transform.localScale = templateCamera.transform.localScale;
		newCamera.cullingMask = ~(int)excludeLayer;
		newCamera.targetTexture = thisRenderTexture;
	}

	private void Update()
	{
	}
}
