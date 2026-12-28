using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCGOutfitSetting
	{
		public List<string> Outfits = new List<string>();

		public List<PPCGOutfitVariant> Variants = new List<PPCGOutfitVariant>();

		public List<PPCGOutfitCombo> Combos = new List<PPCGOutfitCombo>();

		public bool HasOutfits
		{
			get
			{
				if (Outfits != null)
				{
					return Outfits.Count > 0;
				}
				return false;
			}
		}

		public bool HasVariants
		{
			get
			{
				if (Variants != null)
				{
					return Variants.Count > 0;
				}
				return false;
			}
		}

		public string DefaultOutfit
		{
			get
			{
				if (!HasOutfits)
				{
					return string.Empty;
				}
				return Outfits[0];
			}
		}

		public string DefaultVariant
		{
			get
			{
				if (!HasVariants)
				{
					return string.Empty;
				}
				return Variants[0].Name ?? string.Empty;
			}
		}

		public PPCGOutfitCombo FindCombo(string outfit, string variant)
		{
			if (Combos == null)
			{
				return null;
			}
			if (outfit == null)
			{
				outfit = string.Empty;
			}
			variant = (HasVariants ? (variant ?? string.Empty) : string.Empty);
			foreach (PPCGOutfitCombo combo in Combos)
			{
				if (combo != null && combo.Skins != null && combo.Skins.Count != 0 && (combo.Outfit ?? string.Empty) == outfit && (combo.Variant ?? string.Empty) == variant)
				{
					return combo;
				}
			}
			return null;
		}

		public int IndexOfVariant(string variant)
		{
			if (!HasVariants)
			{
				return -1;
			}
			for (int i = 0; i < Variants.Count; i++)
			{
				if ((Variants[i]?.Name ?? string.Empty) == (variant ?? string.Empty))
				{
					return i;
				}
			}
			return -1;
		}
	}
}
