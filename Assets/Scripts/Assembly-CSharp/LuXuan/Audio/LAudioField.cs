using System;

namespace LuXuan.Audio
{
	[Serializable]
	public class LAudioField
	{
		public float Length => 0f;

		public LAudioField()
		{
		}

		public LAudioField(string path)
		{
		}

		public static bool IsNull(LAudioField audioField)
		{
			return true;
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}
}
