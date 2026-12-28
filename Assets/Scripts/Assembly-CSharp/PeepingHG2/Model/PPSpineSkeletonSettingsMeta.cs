using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "spine_skeleton_settings", menuName = "PeepingHG2/Spine Skeleton Settings")]
	public class PPSpineSkeletonSettingsMeta : ScriptableObject
	{
		public List<PPSpineSkeletonSetting> SkeletonSettings;
	}
}
