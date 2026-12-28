using UnityEngine;
using UnityEngine.UI;

public class DemoSliderControl_0 : MonoBehaviour
{
	public Text BlurScaleText;

	public Slider BlurScale;

	public Text LightnessText;

	public Slider Lightness;

	public Text SaturationText;

	public Slider Saturation;

	public Text TintColorText;

	public Slider TintColor;

	public Image Slider;

	public Image Handle;

	public Gradient TintGradient;

	public Material BlurMaterial;

	private void FixedUpdate()
	{
		Color color = TintGradient.Evaluate(TintColor.value);
		Slider.color = color;
		Handle.color = color;
		BlurMaterial.SetFloat("_BlurScale", BlurScale.value);
		BlurMaterial.SetFloat("_Saturation", Saturation.value);
		BlurMaterial.SetFloat("_Lightness", Lightness.value);
		BlurMaterial.SetColor("_Tint", color);
	}
}
