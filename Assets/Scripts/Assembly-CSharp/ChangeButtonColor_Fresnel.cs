using UnityEngine;

public class ChangeButtonColor_Fresnel : MonoBehaviour
{
	[Header("顏色設定")]
	public Color baseColor = Color.red;

	public Color fresnelColor = Color.white;

	private static MaterialPropertyBlock _propBlock;

	private void Awake()
	{
		ApplyColors();
	}

	private void OnValidate()
	{
		ApplyColors();
	}

	private void ApplyColors()
	{
		Renderer component = GetComponent<Renderer>();
		if (!(component == null))
		{
			if (_propBlock == null)
			{
				_propBlock = new MaterialPropertyBlock();
			}
			component.GetPropertyBlock(_propBlock);
			_propBlock.SetColor("_BaseColor", baseColor);
			_propBlock.SetColor("_FresnelColor", fresnelColor);
			component.SetPropertyBlock(_propBlock);
		}
	}
}
