using System;
using LuXuan.Localization;
using LuXuan.Sequence;
using LuXuan.UI;
using PeepingHG2.HUD;
using PeepingHG2.InvestigationNotes;
using PeepingHG2.Keyword;
using VContainer.Unity;

namespace PeepingHG2.CG
{
	public class CgHUDPresenter : IStartable, IDisposable
	{
		private readonly ICGService _cgService;

		private readonly ICGController _cgController;

		private readonly IHUDController _hudController;

		private readonly IUILayerManager _uiLayerManager;

		private readonly ILocalizationService _localizationService;

		private readonly CGFreeControl _cgFreeControl;

		private readonly CGOneMoreTime _cgOneMoreTime;

		private readonly IKeywordRepository _keywordRepository;

		private readonly IKeywordCollectableRepository _keywordCollectableRepository;

		private readonly IKeywordCollectEffectPlayer _keywordCollectEffectPlayer;

		private readonly IInvestigationNotes _investigationNotes;

		private readonly IInvestigationNoteDataProvider _investigationNotesDataProvider;

		private readonly CgHUD_Main _mainHUD;

		private readonly CgHUD_HideHUD _hideHUD;

		private readonly HUD_InvestigationNotes _investigationNotesHUD;

		public CgHUDPresenter(ICGService cgService, ICGController cgController, IHUDController hudController, IUILayerManager uiLayerManager, ILocalizationService localizationService, CGFreeControl cgFreeControl, CGOneMoreTime cgOneMoreTime, IKeywordRepository keywordRepository, IKeywordCollectableRepository keywordCollectableRepository, IKeywordCollectEffectPlayer keywordCollectEffectPlayer, IInvestigationNotes investigationNotes, IInvestigationNoteDataProvider investigationNoteDataProvider)
		{
			_cgService = cgService;
			_cgController = cgController;
			_hudController = hudController;
			_uiLayerManager = uiLayerManager;
			_localizationService = localizationService;
			_cgFreeControl = cgFreeControl;
			_cgFreeControl.OnFreeControlStart += OnFreeControlStart;
			_cgFreeControl.OnFreeControlStop += OnFreeControlStop;
			_cgOneMoreTime = cgOneMoreTime;
			_cgOneMoreTime.OnWaitingOneMoreTime += OnWaitingOneMoreTime;
			_cgOneMoreTime.OnOneMoreTime += OnOneMoreTime;
			_keywordRepository = keywordRepository;
			_keywordCollectableRepository = keywordCollectableRepository;
			_keywordCollectEffectPlayer = keywordCollectEffectPlayer;
			_keywordRepository.OnKeywordAdded += OnKeywordAdded;
			_keywordCollectableRepository.OnKeywordCollected += OnKeywordCollected;
			_investigationNotes = investigationNotes;
			_investigationNotesDataProvider = investigationNoteDataProvider;
			_investigationNotes.OnNoNewKeywords += OnInvestigationNotesNoNewKeywords;
			_mainHUD = _hudController.GetHUD<CgHUD_Main>();
			_mainHUD.SetAction_StopFreeControl(_cgFreeControl.StopFreeControl);
			_mainHUD.SetAction_OneMoreTime(_cgOneMoreTime.OneMoreTime);
			_mainHUD.SetAction_LeaveCG(_cgService.StopCG);
			_hideHUD = _hudController.GetHUD<CgHUD_HideHUD>();
			_hideHUD.SetHUDController(_hudController);
			_investigationNotesHUD = _hudController.GetHUD<HUD_InvestigationNotes>();
			_investigationNotesHUD.SetButton(_investigationNotes.Open);
		}

		public void Start()
		{
			_hudController.Initialize(_uiLayerManager);
			_investigationNotesHUD.ShowGotNewOneTip(_investigationNotesDataProvider.HaveAnyNewKeyword());
		}

		public void Dispose()
		{
			_cgFreeControl.OnFreeControlStart -= OnFreeControlStart;
			_cgFreeControl.OnFreeControlStop -= OnFreeControlStop;
			_cgOneMoreTime.OnWaitingOneMoreTime -= OnWaitingOneMoreTime;
			_cgOneMoreTime.OnOneMoreTime -= OnOneMoreTime;
			_keywordRepository.OnKeywordAdded -= OnKeywordAdded;
			_keywordCollectableRepository.OnKeywordCollected -= OnKeywordCollected;
			_investigationNotes.OnNoNewKeywords -= OnInvestigationNotesNoNewKeywords;
			_mainHUD.ResetAction_StopFreeControl();
			_mainHUD.ResetAction_OneMoreTime();
			_mainHUD.ResetAction_LeaveCG();
		}

		private void OnFreeControlStart()
		{
			_hudController.ShowAll();
			_mainHUD.OnFreeControlStart();
		}

		private void OnFreeControlStop()
		{
			_hudController.HideAll();
			_mainHUD.OnFreeControlStop();
		}

		private void OnWaitingOneMoreTime()
		{
			_hudController.ShowAll();
			_mainHUD.OnWaitingOneMoreTime();
		}

		private void OnOneMoreTime()
		{
			_hudController.HideAll();
			_mainHUD.OnOneMoreTime();
			ICGController cgController = _cgController;
			CGMode currentCGMode = _cgService.CurrentCGMode;
			ILSequence[] addedSequence_OneMoreTime = _mainHUD.GetAddedSequence_OneMoreTime();
			cgController.AddSequences(currentCGMode, addedSequence_OneMoreTime);
		}

		private void OnKeywordAdded(string keyword, PeepingHG2.Keyword.Keyword data)
		{
			_investigationNotesHUD.ShowGotNewOneTip(show: true);
		}

		private void OnKeywordCollected(string keyword, KeywordCollectedEffectDto effectDto)
		{
			if (!_keywordRepository.ContainsKeyword(keyword))
			{
				_keywordRepository.AddKeyword(keyword);
				effectDto.LocalizedTextProperty.TextSetting = _localizationService.GetLocalizedTextSetting(effectDto.TextSettingKey);
				effectDto.TargetPostion = _investigationNotesHUD.CenterPosition;
				_keywordCollectEffectPlayer.Play(effectDto);
				if (!_hudController.IsShowing(_investigationNotesHUD.Id))
				{
					_hudController.Show(false, _investigationNotesHUD.Id);
				}
			}
		}

		private void OnInvestigationNotesNoNewKeywords()
		{
			_investigationNotesHUD.ShowGotNewOneTip(show: false);
		}
	}
}
