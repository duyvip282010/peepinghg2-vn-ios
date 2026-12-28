using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPManualPageMeta
	{
		public string ContentKey;

		public string SpriteId;

		public PPManualPageMeta(PPManualRawData raw)
		{
			ContentKey = raw.key_content;
			SpriteId = raw.id_sprite;
		}
	}
}
