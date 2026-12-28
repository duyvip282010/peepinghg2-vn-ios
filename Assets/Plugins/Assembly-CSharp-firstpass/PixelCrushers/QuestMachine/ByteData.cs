using System;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class ByteData
	{
		public byte[] bytes;

		public ByteData()
		{
		}

		public ByteData(byte[] bytes)
		{
			this.bytes = bytes;
		}
	}
}
