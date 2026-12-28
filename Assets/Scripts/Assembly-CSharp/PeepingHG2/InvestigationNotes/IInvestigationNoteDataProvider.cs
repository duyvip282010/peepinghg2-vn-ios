using System;
using System.Collections.Generic;

namespace PeepingHG2.InvestigationNotes
{
	public interface IInvestigationNoteDataProvider : IDisposable
	{
		int Count { get; }

		IInvestigationNoteData Get(InvestigationNoteCharacterEnum character);

		IEnumerable<IInvestigationNoteData> GetAll();

		bool HaveAnyNewKeyword();
	}
}
