using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPAccessControlModel
	{
		public List<PPLocationAccessControlModel> LocationAccessControls { get; private set; }

		public static PPAccessControlModel Create(PPAccessControlMeta meta)
		{
			return new PPAccessControlModel(meta);
		}

		private PPAccessControlModel(PPAccessControlMeta meta)
		{
			LocationAccessControls = new List<PPLocationAccessControlModel>();
			foreach (PPLocationAccessControlMeta locationAccessControl in meta.LocationAccessControls)
			{
				LocationAccessControls.Add(PPLocationAccessControlModel.Create(locationAccessControl));
			}
		}
	}
}
