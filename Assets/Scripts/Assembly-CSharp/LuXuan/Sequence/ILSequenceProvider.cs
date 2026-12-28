using System;
using System.Collections.Generic;

namespace LuXuan.Sequence
{
	public interface ILSequenceProvider : IDisposable
	{
		IEnumerable<ILSequence> GetAll();
	}
}
