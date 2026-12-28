using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPOnomatopoeiaEntry
	{
		public string Id;

		public float FrameRate = 12f;

		public bool LoopFrames;

		public List<PPOnomatopoeiaVariant> Variants = new List<PPOnomatopoeiaVariant>();

		public bool HasFrames
		{
			get
			{
				if (Variants == null)
				{
					return false;
				}
				foreach (PPOnomatopoeiaVariant variant in Variants)
				{
					if (variant != null && variant.Frames != null && variant.Frames.Count > 0)
					{
						return true;
					}
				}
				return false;
			}
		}
	}
}
