using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCGOutfitCombo
	{
		public string Outfit;

		public string Variant;

		public List<string> Skins = new List<string>();
	}
}
