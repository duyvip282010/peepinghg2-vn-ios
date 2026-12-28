using System;
using FMODUnity;
using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	[Serializable]
	public struct PPTouchGameHornySfxEntry
	{
		[Tooltip("套用此音效所需的淫亂度（開局時的值 >= 此值）。例：杏的 shy/horny 分界是 20 → 填 0 與 20 兩筆。")]
		public int RequiredHornyValue;

		public EventReference Sfx;

		public static EventReference Pick(PPTouchGameHornySfxEntry[] tiers, int hornyValue)
		{
			EventReference result = default;
			int num = int.MinValue;
			if (tiers == null)
			{
				return result;
			}
			for (int i = 0; i < tiers.Length; i++)
			{
				PPTouchGameHornySfxEntry pPTouchGameHornySfxEntry = tiers[i];
				if (hornyValue >= pPTouchGameHornySfxEntry.RequiredHornyValue && pPTouchGameHornySfxEntry.RequiredHornyValue >= num)
				{
					num = pPTouchGameHornySfxEntry.RequiredHornyValue;
					result = pPTouchGameHornySfxEntry.Sfx;
				}
			}
			return result;
		}
	}
}
