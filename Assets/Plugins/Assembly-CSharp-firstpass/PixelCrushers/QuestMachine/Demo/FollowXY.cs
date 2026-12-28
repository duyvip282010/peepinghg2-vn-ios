using UnityEngine;

namespace PixelCrushers.QuestMachine.Demo
{
	public class FollowXY : MonoBehaviour
	{
		public Transform followTarget;

		private void Update()
		{
			transform.position = new Vector3(followTarget.position.x, followTarget.position.y, transform.position.z);
		}
	}
}
