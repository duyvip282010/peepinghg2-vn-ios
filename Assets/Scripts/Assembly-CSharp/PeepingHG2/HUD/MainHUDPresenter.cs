using System;
using LuXuan.Localization;
using LuXuan.Pause;
using LuXuan.UI;
using PeepingHG2.InvestigationNotes;
using PeepingHG2.Keyword;
using VContainer.Unity;

namespace PeepingHG2.HUD
{
	public class MainHUDPresenter : IStartable, IDisposable, KeywordCollectorClickableDelegate
	{
		private readonly IHUDController _hudController;

		private readonly IUILayerManager _uiLayerManager;

		private readonly ILocalizationService _localizationService;

		private readonly IPauseService _pauseService;

		private readonly MainHUDPauseListener _pauseListener;

		private readonly IKeywordRepository _keywordRepository;

		private readonly IKeywordCollectableRepository _keywordCollectableRepository;

		private readonly IKeywordCollectEffectPlayer _keywordCollectEffectPlayer;

		private readonly IInvestigationNotes _investigationNotes;

		private readonly IInvestigationNoteDataProvider _investigationNotesDataProvider;

		private readonly HUD_InvestigationNotes _investigationNotesHUD;

		public MainHUDPresenter(IHUDController hudController, IUILayerManager uiLayerManager, ILocalizationService localizationService, IPauseService pauseService, IKeywordRepository keywordRepository, IKeywordCollectableRepository keywordCollectableRepository, IKeywordCollectEffectPlayer keywordCollectEffectPlayer, IInvestigationNotes investigationNotes, IInvestigationNoteDataProvider investigationNoteDataProvider)
		{
			_hudController = hudController;
			_uiLayerManager = uiLayerManager;
			_localizationService = localizationService;
			_pauseService = pauseService;
			_pauseListener = new MainHUDPauseListener();
			_pauseService.RegisterListener(_pauseListener);
			_keywordRepository = keywordRepository;
			_keywordCollectableRepository = keywordCollectableRepository;
			_keywordCollectEffectPlayer = keywordCollectEffectPlayer;
			_investigationNotes = investigationNotes;
			_investigationNotesDataProvider = investigationNoteDataProvider;
			_keywordRepository.OnKeywordAdded += OnKeywordAdded;
			_keywordCollectableRepository.OnKeywordCollected += OnKeywordCollected;
			_investigationNotesHUD = _hudController.GetHUD<HUD_InvestigationNotes>();
			_investigationNotesHUD.SetButton(_investigationNotes.Open);
			_investigationNotes.OnNoNewKeywords += OnInvestigationNotesNoNewKeywords;
		}

		public void Start()
		{
			_hudController.Initialize(_uiLayerManager);
			_hudController.ShowAll(instant: true);
			_investigationNotesHUD.ShowGotNewOneTip(_investigationNotesDataProvider.HaveAnyNewKeyword());
		}

		public void Dispose()
		{
			_keywordRepository.OnKeywordAdded -= OnKeywordAdded;
			_keywordCollectableRepository.OnKeywordCollected -= OnKeywordCollected;
			_pauseService.UnregisterListener(_pauseListener);
			_investigationNotes.OnNoNewKeywords -= OnInvestigationNotesNoNewKeywords;
		}

		private void OnKeywordAdded(string keyword, PeepingHG2.Keyword.Keyword data)
		{
			_investigationNotesHUD.ShowGotNewOneTip(show: true);
		}

		private void OnKeywordCollected(string keyword, KeywordCollectedEffectDto effectDto)
		{
			if (!_pauseListener.IsCGPaused && !_keywordRepository.ContainsKeyword(keyword))
			{
				_keywordRepository.AddKeyword(keyword);
				PlayCollectEffectOnly(effectDto);
			}
		}

		public void PlayCollectEffectOnly(KeywordCollectedEffectDto effectDto)
		{
			effectDto.LocalizedTextProperty.TextSetting = _localizationService.GetLocalizedTextSetting(effectDto.TextSettingKey);
			effectDto.TargetPostion = _investigationNotesHUD.CenterPosition;
			_keywordCollectEffectPlayer.Play(effectDto);
			if (!_hudController.IsShowing(_investigationNotesHUD.Id))
			{
				_hudController.Show(false, _investigationNotesHUD.Id);
			}
		}

		void KeywordCollectorClickableDelegate.OnKeywordCollectorClickableCollect(string keyword, KeywordCollectedEffectDto effectDto)
		{
			OnKeywordCollected(keyword, effectDto);
		}

		private void OnInvestigationNotesNoNewKeywords()
		{
			_investigationNotesHUD.ShowGotNewOneTip(show: false);
		}
	}
}
