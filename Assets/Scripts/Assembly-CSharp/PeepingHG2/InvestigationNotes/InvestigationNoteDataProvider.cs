using System;
using System.Collections.Generic;
using LuXuan.AssetManagement;
using PeepingHG2.Keyword;

namespace PeepingHG2.InvestigationNotes
{
	public class InvestigationNoteDataProvider : IInvestigationNoteDataProvider, IDisposable
	{
		private readonly IAssetService _assetService;

		private readonly IList<IInvestigationNoteData> _investigationNoteDatas;

		private readonly List<IInvestigationNoteData> _investigationNoteDataClones = new List<IInvestigationNoteData>();

		private const string InvestigationNoteDataLabel = "InvestigationNoteDatas";

		public int Count => _investigationNoteDataClones.Count;

		public InvestigationNoteDataProvider(IAssetService assetService, IKeywordRepository keywordRepository)
		{
			_assetService = assetService;
			_investigationNoteDatas = LoadInvestigationNoteDatas(assetService, keywordRepository);
		}

		private IList<IInvestigationNoteData> LoadInvestigationNoteDatas(IAssetService assetService, IKeywordRepository keywordRepository)
		{
			string[] assetKeys = new string[1] { "InvestigationNoteDatas" };
			return assetService.LoadAssetsSync(assetKeys, (InvestigationNoteData loadedData) =>
			{
				InvestigationNoteData investigationNoteData = loadedData.DeepCopy() as InvestigationNoteData;
				if (!_investigationNoteDataClones.Contains(investigationNoteData))
				{
					investigationNoteData.SetKeywordRepository(keywordRepository);
					_investigationNoteDataClones.Add(investigationNoteData);
				}
			}) as IList<IInvestigationNoteData>;
		}

		public void Dispose()
		{
			_assetService.ReleaseAsset(_investigationNoteDatas);
		}

		public IInvestigationNoteData Get(InvestigationNoteCharacterEnum character)
		{
			return _investigationNoteDataClones.Find((IInvestigationNoteData data) => data.Character == character);
		}

		public IEnumerable<IInvestigationNoteData> GetAll()
		{
			return _investigationNoteDataClones;
		}

		public bool HaveAnyNewKeyword()
		{
			foreach (IInvestigationNoteData investigationNoteDataClone in _investigationNoteDataClones)
			{
				if (investigationNoteDataClone.HaveAnyNewKeyword())
				{
					return true;
				}
			}
			return false;
		}
	}
}
