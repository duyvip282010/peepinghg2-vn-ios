using System.Collections.Generic;

namespace PeepingHG2.Keyword
{
	public interface IKeywordCollectableProvider
	{
		IEnumerable<IKeywordCollectable> GetAll();

		IEnumerable<T> GetAll<T>() where T : IKeywordCollectable;
	}
}
