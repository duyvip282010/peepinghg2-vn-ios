using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LuXuan.Logo
{
	public abstract class LogoPlayer : MonoBehaviour
	{
		public abstract UniTask PlayAsync(CancellationToken skipToken);
	}
}
