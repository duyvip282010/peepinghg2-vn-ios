using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.Sequence;

namespace PeepingHG2.CG
{
	public interface ICGController : IDisposable
	{
		bool IsPlaying { get; }

		event Action<CGMode> OnStart;

		event Action<CGMode> OnFinish;

		event Action OnStop;

		event Action OnPause;

		event Action OnResume;

		void BuildLiftimeScope();

		void AddSequences(CGMode cgMode, params ILSequence[] sequences);

		void RemoveSequences(CGMode cgMode, ILSequence sequence);

		UniTask PlayAsync(CGMode cgMode, CancellationToken cancellationToken = default(CancellationToken));

		void Stop(CGMode cgMode);

		void Pause(CGMode cgMode);

		void Resume(CGMode cgMode);
	}
}
