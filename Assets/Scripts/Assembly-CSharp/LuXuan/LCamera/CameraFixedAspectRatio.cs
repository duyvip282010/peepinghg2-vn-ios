using System.Collections.Generic;
using R3;
using R3.Triggers;
using UnityEngine;

namespace LuXuan.LCamera
{
	public class CameraFixedAspectRatio : MonoBehaviour
	{
		[Tooltip("要被固定比例的攝影機。。")]
		[SerializeField]
		private List<Camera> _cams;

		[Tooltip("期望要固定的寬高比例。")]
		[SerializeField]
		private float _aspectRatio = 1.7777778f;

		public float AspectRatio
		{
			get
			{
				return _aspectRatio;
			}
			set
			{
				_aspectRatio = value;
				UpdateCamera();
			}
		}

		private void Start()
		{
			this.LateUpdateAsObservable().Subscribe((Unit _) =>
			{
				OnLateUpdate();
			});
		}

		private void OnLateUpdate()
		{
			UpdateCamera();
		}

		public void UpdateCamera()
		{
			for (int i = 0; i < _cams.Count; i++)
			{
				_cams[i].rect = CalculateCameraRect(AspectRatio, Screen.width, Screen.height);
			}
		}

		public Rect CalculateCameraRect(float camAspect, int screenWidth, int screenHeight)
		{
			float num = (float)screenWidth / (float)screenHeight / camAspect;
			Rect result = new Rect(0f, 0f, 1f, 1f);
			if (num < 1f)
			{
				result.x = 0f;
				result.y = (1f - num) / 2f;
				result.width = 1f;
				result.height = num;
			}
			else
			{
				float num2 = 1f / num;
				result.x = (1f - num2) / 2f;
				result.y = 0f;
				result.width = num2;
				result.height = 1f;
			}
			return result;
		}
	}
}
