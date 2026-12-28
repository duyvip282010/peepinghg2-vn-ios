using System;
using System.Collections.Generic;
using LuXuan.Localization;
using LuXuan.UI;
using VContainer.Unity;

namespace PeepingHG2.InvestigationNotes
{
	public class InvestigationNotePresenter : IStartable, IDisposable
	{
		private readonly IInvestigationNotes _notes;

		private readonly IInvestigationNoteDataProvider _dataProvider;

		private readonly IUILayerManager _uILayerManager;

		private readonly ILocalizationService _localizationService;

		public InvestigationNotePresenter(IInvestigationNotes notes, IInvestigationNoteDataProvider dataProvider, IUILayerManager uILayerManager, ILocalizationService localizationService)
		{
			_notes = notes;
			_dataProvider = dataProvider;
			_uILayerManager = uILayerManager;
			_localizationService = localizationService;
			_notes.SetLocalizationService(_localizationService);
			_notes.BeforeOpened += OnBeforeNoteOpened;
		}

		public void Start()
		{
			_notes.Initialize(_uILayerManager);
			_notes.PortraitUI.InstantiatePortraitToggles(_dataProvider.Count);
		}

		public void Dispose()
		{
			_notes.BeforeOpened -= OnBeforeNoteOpened;
		}

		private void OnBeforeNoteOpened()
		{
			List<IInvestigationNoteData> list = _dataProvider.GetAll() as List<IInvestigationNoteData>;
			list.Sort((IInvestigationNoteData a, IInvestigationNoteData b) => a.Order.CompareTo(b.Order));
			SetNotePortraits(list);
		}

		private void SetNotePortraits(List<IInvestigationNoteData> datas)
		{
			InvestigationNotePortraitUI portraitUI = _notes.PortraitUI;
			for (int i = 0; i < datas.Count; i++)
			{
				IInvestigationNoteData investigationNoteData = datas[i];
				if (investigationNoteData.HaveAnyKeyword())
				{
					portraitUI.ActivatePortraitToggle(i, activate: true);
					portraitUI.SetPortraitToggle(i, investigationNoteData);
				}
				else
				{
					portraitUI.ActivatePortraitToggle(i, activate: false);
				}
			}
			portraitUI.RebuildLayout();
		}
	}
}
