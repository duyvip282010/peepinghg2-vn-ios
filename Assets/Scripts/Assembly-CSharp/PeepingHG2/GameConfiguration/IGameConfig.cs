using System;

namespace PeepingHG2.GameConfiguration
{
	public interface IGameConfig : IDisposable
	{
		GameLocaleConfig Locale { get; }

		AudioConfig Audio { get; }
	}
}
