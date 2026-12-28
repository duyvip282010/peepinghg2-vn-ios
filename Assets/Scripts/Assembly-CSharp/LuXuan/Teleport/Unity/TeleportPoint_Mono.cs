using UnityEngine;

namespace LuXuan.Teleport.Unity
{
	public class TeleportPoint_Mono : MonoBehaviour, ITeleportPoint
	{
		[SerializeField]
		private Vector3 _facingDirection;

		[field: SerializeField]
		public string Id { get; private set; }

		public TeleportDetails Details => new TeleportDetails(transform.position, _facingDirection);
	}
}
