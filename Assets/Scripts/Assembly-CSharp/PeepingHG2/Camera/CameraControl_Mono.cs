using UnityEngine;

namespace PeepingHG2.Camera
{
	public class CameraControl_Mono : MonoBehaviour, ICameraControl
	{
		[SerializeField]
		private GameObject _rootObj;

		public void Activate(bool active)
		{
			if (_rootObj.activeSelf != active)
			{
				_rootObj.SetActive(active);
			}
		}
	}
}
