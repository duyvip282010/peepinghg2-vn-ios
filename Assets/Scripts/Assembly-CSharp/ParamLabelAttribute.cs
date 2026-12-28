using UnityEngine;

public class ParamLabelAttribute : PropertyAttribute
{
	public string Label { get; private set; }

	public ParamLabelAttribute(string label)
	{
		Label = label;
	}
}
