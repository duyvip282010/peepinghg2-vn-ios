using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "PPPetCameraVideoData", menuName = "PeepingHG2/寵物攝影機/影片資料")]
	public class PPPetCameraVideoDataMeta : ScriptableObject
	{
		[SerializeField]
		private List<PPPetCameraVideoMeta> _videos = new List<PPPetCameraVideoMeta>();

		public IReadOnlyList<PPPetCameraVideoMeta> Videos => _videos;
	}
}
