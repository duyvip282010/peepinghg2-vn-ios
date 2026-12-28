using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "PetCameraKeywordTrack", menuName = "PeepingHG2/寵物攝影機/關鍵字軌跡")]
	public class PPPetCameraKeywordTrack : ScriptableObject
	{
		[Tooltip("點擊後蒐集的關鍵字。")]
		[SerializeField]
		private PPKeywordId _keyword = new PPKeywordId();

		[Tooltip("疊在影片上、貼合四邊形的關鍵字文字（例如車牌號碼 90-77），用影片關鍵字流光上色。留空＝不顯示文字，只有點擊範圍。")]
		[SerializeField]
		private string _overlayText = string.Empty;

		[Tooltip("關鍵格清單，依格號排序（標註工具會自動排序）。")]
		[SerializeField]
		private List<PPPetCameraQuadKey> _keys = new List<PPPetCameraQuadKey>();

		public string KeywordId
		{
			get
			{
				if (!(_keyword != null))
				{
					return string.Empty;
				}
				return _keyword.Id;
			}
		}

		public string OverlayText => _overlayText;

		public IReadOnlyList<PPPetCameraQuadKey> Keys => _keys;

		public bool TryEvaluate(long frame, out PPPetCameraQuadKey quad)
		{
			quad = default;
			if (frame < 0 || _keys == null || _keys.Count == 0)
			{
				return false;
			}
			int num = FindKeyIndexAtOrBefore(frame);
			if (num < 0)
			{
				return false;
			}
			PPPetCameraQuadKey pPPetCameraQuadKey = _keys[num];
			if (!pPPetCameraQuadKey.Visible)
			{
				return false;
			}
			if (num + 1 < _keys.Count)
			{
				PPPetCameraQuadKey b = _keys[num + 1];
				if (b.Visible && b.Frame > pPPetCameraQuadKey.Frame)
				{
					float t = (float)(frame - pPPetCameraQuadKey.Frame) / (float)(b.Frame - pPPetCameraQuadKey.Frame);
					quad = PPPetCameraQuadKey.Lerp(pPPetCameraQuadKey, b, t);
					return true;
				}
			}
			quad = pPPetCameraQuadKey;
			return true;
		}

		public int FindKeyIndexAtOrBefore(long frame)
		{
			if (_keys == null)
			{
				return -1;
			}
			int num = 0;
			int num2 = _keys.Count - 1;
			int result = -1;
			while (num <= num2)
			{
				int num3 = (num + num2) / 2;
				if (_keys[num3].Frame <= frame)
				{
					result = num3;
					num = num3 + 1;
				}
				else
				{
					num2 = num3 - 1;
				}
			}
			return result;
		}
	}
}
