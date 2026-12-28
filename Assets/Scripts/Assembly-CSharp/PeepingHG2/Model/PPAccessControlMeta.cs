using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "access_control_meta", menuName = "PeepingHG2/存取控制設定")]
	public class PPAccessControlMeta : ScriptableObject
	{
		public List<PPLocationAccessControlMeta> LocationAccessControls;
	}
}
