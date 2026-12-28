using System;
using Cysharp.Threading.Tasks;

namespace LuXuan.Logo
{
	public interface ILogo
	{
		void PlayLogo(Action onComplete);

		UniTask PlayLogoAsync();
	}
}
