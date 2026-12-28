using TMPro;
using UnityEngine;

namespace LuXuan.UI
{
	public static class TMP_TextExtensions
	{
		public static Vector2 GetLinkTextCharacterCenterRectPosition(this TMP_Text TMP_Text, Transform TMP_Trans, int linkIndex, int characterIndex)
		{
			Vector2 zero = Vector2.zero;
			TMP_TextInfo textInfo = TMP_Text.textInfo;
			if (textInfo == null)
			{
				return zero;
			}
			if (textInfo.linkCount <= 0)
			{
				return zero;
			}
			TMP_LinkInfo tMP_LinkInfo = textInfo.linkInfo[linkIndex];
			if (tMP_LinkInfo.linkTextfirstCharacterIndex + characterIndex > tMP_LinkInfo.linkTextfirstCharacterIndex + tMP_LinkInfo.linkTextLength)
			{
				PPLog.Error("[TMP_Text_Extension] 指定的 characterIndex 超出 Link 中的單字量。", TMP_Trans.gameObject);
				return zero;
			}
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[tMP_LinkInfo.linkTextfirstCharacterIndex + characterIndex];
			float a = float.NegativeInfinity;
			float a2 = float.PositiveInfinity;
			a = Mathf.Max(a, tMP_CharacterInfo.ascender);
			a2 = Mathf.Min(a2, tMP_CharacterInfo.descender);
			Vector3 vector = TMP_Trans.TransformPoint(new Vector3(new Vector3(tMP_CharacterInfo.bottomLeft.x, tMP_CharacterInfo.descender, 0f).x, a2, 0f));
			Vector3 vector2 = TMP_Trans.TransformPoint(new Vector3(tMP_CharacterInfo.topRight.x, a, 0f));
			float num = vector2.x - vector.x;
			float num2 = vector2.y - vector.y;
			zero = vector;
			zero.x += num / 2f;
			zero.y += num2 / 2f;
			return zero;
		}
	}
}
