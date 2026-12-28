using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "social_media_photo_library", menuName = "PeepingHG2/社群媒體/社群照片庫")]
	public class SocialMediaPhotoDataMeta : ScriptableObject
	{
		[SerializeField]
		private List<SocialMediaPhotoMeta> _entries;

		public List<SocialMediaPhotoMeta> Entries => _entries;
	}
}
