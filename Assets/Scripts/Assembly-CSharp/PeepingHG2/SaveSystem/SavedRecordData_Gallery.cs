using System.Collections.Generic;
using LuXuan.SaveSystem;

namespace PeepingHG2.SaveSystem
{
	public class SavedRecordData_Gallery : SavedRecordData
	{
		public List<string> UnlockedGalleryIds { get; set; } = new List<string>();

		public List<string> ViewedGalleryIds { get; set; } = new List<string>();
	}
}
