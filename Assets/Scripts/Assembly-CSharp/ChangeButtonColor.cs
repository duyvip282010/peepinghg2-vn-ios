using UnityEngine;

public class ChangeButtonColor : MonoBehaviour
{
	[Header("顏色設定")]
	public Color baseColor = Color.red;

	public Color SpecColor = Color.white;

	private static MaterialPropertyBlock _propBlock;

	private void OnValidate()
	{
		if (_propBlock == null)
		{
			_propBlock = new MaterialPropertyBlock();
		}
		Renderer component = GetComponent<Renderer>();
		component.GetPropertyBlock(_propBlock);
		_propBlock.SetColor("_BaseColor", baseColor);
		_propBlock.SetColor("_SpecColor", SpecColor);
		component.SetPropertyBlock(_propBlock);
	}
}
