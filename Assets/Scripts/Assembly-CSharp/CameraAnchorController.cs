using UnityEngine;

[ExecuteAlways]
public class CameraAnchorController : MonoBehaviour
{
	[Header("跟隨目標")]
	public Transform target;

	[Header("跟隨控制")]
	[Tooltip("是否控制位置跟隨")]
	public bool controlPosition = true;

	[Tooltip("是否控制 Y 軸旋轉跟隨")]
	public bool controlRotation = true;

	[Header("跟隨時的偏移量")]
	public Vector3 offsetFromTarget = new Vector3(0f, 1.5f, -3f);

	[Header("\ud83d\ude80 僅作用於 Y 軸的旋轉平滑度 (越小越絲滑，0為硬同步)")]
	public float yRotationSmoothSpeed = 5f;

	[SerializeField]
	private bool _isFollowing = true;

	private float currentSmoothedYAngle;

	public bool isFollowing
	{
		get
		{
			return _isFollowing;
		}
		set
		{
			_isFollowing = value;
		}
	}

	private void OnEnable()
	{
		if (target != null)
		{
			currentSmoothedYAngle = (controlRotation ? target.eulerAngles.y : transform.eulerAngles.y);
		}
	}

	private void LateUpdate()
	{
		if (!_isFollowing || !(target != null))
		{
			return;
		}
		float y = transform.eulerAngles.y;
		if (controlRotation)
		{
			y = target.eulerAngles.y;
			if (Application.isPlaying && yRotationSmoothSpeed > 0f)
			{
				currentSmoothedYAngle = Mathf.LerpAngle(currentSmoothedYAngle, y, yRotationSmoothSpeed * Time.deltaTime);
			}
			else
			{
				currentSmoothedYAngle = y;
			}
			Quaternion rotation = Quaternion.Euler(0f, currentSmoothedYAngle, 0f);
			transform.rotation = rotation;
		}
		else
		{
			currentSmoothedYAngle = transform.eulerAngles.y;
		}
		if (controlPosition)
		{
			Vector3 vector = Quaternion.Euler(0f, currentSmoothedYAngle, 0f) * offsetFromTarget;
			transform.position = target.position + vector;
		}
	}

	public void StopFollowing()
	{
		isFollowing = false;
		Debug.Log("[Anchor] 攝影機錨點已斷開。");
	}
}
