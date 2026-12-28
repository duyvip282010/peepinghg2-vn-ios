using UnityEngine;

[ExecuteAlways]
public class TargetCam : MonoBehaviour
{
	public GameObject target;

	private void Update()
	{
		transform.LookAt(target.transform);
	}
}
