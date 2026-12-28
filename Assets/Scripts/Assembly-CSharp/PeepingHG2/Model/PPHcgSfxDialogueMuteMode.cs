using UnityEngine;

namespace PeepingHG2.Model
{
	public enum PPHcgSfxDialogueMuteMode
	{
		[InspectorName("不壓低")]
		Off = 0,
		[InspectorName("對話框開著就壓低")]
		WhileDialogueUIShown = 1,
		[InspectorName("播放配音時才壓低")]
		WhileVoicePlaying = 2
	}
}
