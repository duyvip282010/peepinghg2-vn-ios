using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPCGOutfitState
	{
		public string Outfit { get; private set; } = string.Empty;

		public string Variant { get; private set; } = string.Empty;

		public void Clear()
		{
			Outfit = string.Empty;
			Variant = string.Empty;
		}

		public void ApplyRequest(PPCharacterCGSettingModel model, PPSpinePlayer player, string outfit, string variant, bool isNewPlayer, PPCGOutfitState inheritFrom = null)
		{
			PPCGOutfitSetting pPCGOutfitSetting = model?.OutfitSetting;
			if (pPCGOutfitSetting == null || !pPCGOutfitSetting.HasOutfits || player == null)
			{
				Clear();
				return;
			}
			string text = Outfit;
			string text2 = Variant;
			int num;
			string text3;
			if (isNewPlayer)
			{
				if (inheritFrom != null)
				{
					num = ((pPCGOutfitSetting.FindCombo(inheritFrom.Outfit, inheritFrom.Variant) != null) ? 1 : 0);
					if (num != 0)
					{
						text3 = inheritFrom.Outfit;
						goto IL_006a;
					}
				}
				else
				{
					num = 0;
				}
				text3 = pPCGOutfitSetting.DefaultOutfit;
				goto IL_006a;
			}
			goto IL_007d;
			IL_006a:
			text = text3;
			text2 = ((num != 0) ? inheritFrom.Variant : pPCGOutfitSetting.DefaultVariant);
			goto IL_007d;
			IL_007d:
			if (!string.IsNullOrEmpty(outfit))
			{
				text = outfit;
			}
			if (!string.IsNullOrEmpty(variant))
			{
				text2 = variant;
			}
			if ((isNewPlayer || !(text == Outfit) || !(text2 == Variant)) && !TryApply(pPCGOutfitSetting, player, text, text2) && isNewPlayer)
			{
				TryApply(pPCGOutfitSetting, player, pPCGOutfitSetting.DefaultOutfit, pPCGOutfitSetting.DefaultVariant);
			}
		}

		public bool TryApply(PPCGOutfitSetting setting, PPSpinePlayer player, string outfit, string variant)
		{
			PPCGOutfitCombo pPCGOutfitCombo = setting?.FindCombo(outfit, variant);
			if (pPCGOutfitCombo == null || player == null)
			{
				PPLog.Warning("[Outfit] 外觀表沒有「" + outfit + "／" + variant + "」這個組合（或沒填 Skin），不換");
				return false;
			}
			player.ApplySkins(pPCGOutfitCombo.Skins);
			Outfit = pPCGOutfitCombo.Outfit ?? string.Empty;
			Variant = pPCGOutfitCombo.Variant ?? string.Empty;
			return true;
		}

		public bool CycleOutfit(PPCGOutfitSetting setting, PPSpinePlayer player)
		{
			if (setting == null || !setting.HasOutfits)
			{
				return false;
			}
			int count = setting.Outfits.Count;
			int num = Mathf.Max(0, setting.Outfits.IndexOf(Outfit));
			for (int i = 1; i <= count; i++)
			{
				string outfit = setting.Outfits[(num + i) % count];
				if (setting.FindCombo(outfit, Variant) != null)
				{
					return TryApply(setting, player, outfit, Variant);
				}
			}
			for (int j = 1; j <= count; j++)
			{
				string text = setting.Outfits[(num + j) % count];
				if (!(text == Outfit))
				{
					string text2 = FirstVariantOf(setting, text);
					if (text2 != null)
					{
						return TryApply(setting, player, text, text2);
					}
				}
			}
			return false;
		}

		public bool CycleVariant(PPCGOutfitSetting setting, PPSpinePlayer player)
		{
			if (setting == null || !setting.HasVariants)
			{
				return false;
			}
			int count = setting.Variants.Count;
			int num = Mathf.Max(0, setting.IndexOfVariant(Variant));
			for (int i = 1; i < count; i++)
			{
				string variant = setting.Variants[(num + i) % count]?.Name ?? string.Empty;
				if (setting.FindCombo(Outfit, variant) != null)
				{
					return TryApply(setting, player, Outfit, variant);
				}
			}
			return false;
		}

		public static int CountVariantsOf(PPCGOutfitSetting setting, string outfit)
		{
			if (setting == null || !setting.HasVariants)
			{
				return 0;
			}
			int num = 0;
			foreach (PPCGOutfitVariant variant in setting.Variants)
			{
				if (setting.FindCombo(outfit, variant?.Name) != null)
				{
					num++;
				}
			}
			return num;
		}

		private static string FirstVariantOf(PPCGOutfitSetting setting, string outfit)
		{
			if (!setting.HasVariants)
			{
				if (setting.FindCombo(outfit, string.Empty) == null)
				{
					return null;
				}
				return string.Empty;
			}
			foreach (PPCGOutfitVariant variant in setting.Variants)
			{
				if (setting.FindCombo(outfit, variant?.Name) != null)
				{
					return variant.Name ?? string.Empty;
				}
			}
			return null;
		}
	}
}
