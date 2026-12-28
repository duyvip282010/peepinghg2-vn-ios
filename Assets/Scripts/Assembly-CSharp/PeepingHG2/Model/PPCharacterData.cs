using System.Collections.Generic;
using LuXuan.DialogueSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "CharacterData", menuName = "PeepingHG2/Character Data")]
	public class PPCharacterData : ScriptableObject
	{
		[Tooltip("The unique key to identify this character.")]
		public DialogueActorId CharacterKey;

		[Tooltip("The localized string for the character's display name.")]
		public LocalizedString CharacterName;

		[ParamLabel("聊天室頭像")]
		[SpritePreview(64f)]
		public Sprite CharacterPortrait_Messenger;

		[ParamLabel("聊天室顯示名稱")]
		[Tooltip("一對一聊天室清單與 NPC 個人檔案顯示的名稱。\n空白＝沿用原本規則（聊天室清單用真名、個人檔案依關鍵字切換）；調查頁頭像名稱不受影響。")]
		public LocalizedString DisplayName_Messenger;

		[ParamLabel("聊天室動態消息")]
		[SpritePreview(64f)]
		public LocalizedString Status_Messenger;

		[Header("調查檔案頭像")]
		public List<PPCharacterInvestigationPortrait> CharacterPortrait_Investigations;

		[ParamLabel("社群頁面頭像")]
		[SpritePreview(64f)]
		public Sprite CharacterPortrait_X;
	}
}
