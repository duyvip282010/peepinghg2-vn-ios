using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteAlways]
public class TimelineDOFController : MonoBehaviour
{
	public Volume volume;

	[Header("Depth Of Field")]
	public float start = 0.5f;

	public float end = 2f;

	[Range(0f, 1.5f)]
	public float maxRadius = 1f;

	private DepthOfField dof;

	private void OnEnable()
	{
		GetDOF();
	}

	private void Update()
	{
		if (dof == null)
		{
			GetDOF();
		}
		if (!(dof == null))
		{
			dof.gaussianStart.value = start;
			dof.gaussianEnd.value = end;
			dof.gaussianMaxRadius.value = maxRadius;
		}
	}

	private void GetDOF()
	{
		if (!(volume == null) && !(volume.profile == null))
		{
			volume.profile.TryGet<DepthOfField>(out dof);
		}
	}
}
