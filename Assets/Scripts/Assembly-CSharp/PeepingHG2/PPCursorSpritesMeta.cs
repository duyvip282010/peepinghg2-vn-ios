using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2
{
	[CreateAssetMenu(fileName = "cursor_sprite", menuName = "PeepingHG2/Cursor Sprite 設定")]
	public class PPCursorSpritesMeta : ScriptableObject
	{
		public List<PPCursorSprite> Sprites;
	}
}
