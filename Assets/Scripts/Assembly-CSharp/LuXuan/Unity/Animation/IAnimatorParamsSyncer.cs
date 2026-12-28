using System;

namespace LuXuan.Unity.Animation
{
	public interface IAnimatorParamsSyncer
	{
		event Action<string, bool> OnBoolChanged;

		event Action<string, float> OnFloatChanged;

		event Action<string, int> OnIntChanged;

		void SyncParams();
	}
}
