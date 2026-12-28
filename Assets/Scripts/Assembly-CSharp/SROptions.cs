using System;
using System.ComponentModel;
using LuXuan.Character;
using LuXuan.SaveSystem;
using LuXuan.SceneManagement;
using LuXuan.UI;
using PeepingHG2.Keyword;
using PeepingHG2.SaveSystem;
using PixelCrushers.QuestMachine;
using SRDebugger;
using SRDebugger.Internal;
using SRF.Service;
using UnityEngine.Scripting;
using VContainer;

[UnityEngine.Scripting.Preserve]
public class SROptions : INotifyPropertyChanged
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
	public sealed class DisplayNameAttribute : System.ComponentModel.DisplayNameAttribute
	{
		public DisplayNameAttribute(string displayName)
			: base(displayName)
		{
		}
	}

	[AttributeUsage(AttributeTargets.Property)]
	public sealed class IncrementAttribute : SRDebugger.IncrementAttribute
	{
		public IncrementAttribute(double increment)
			: base(increment)
		{
		}
	}

	[AttributeUsage(AttributeTargets.Property)]
	public sealed class NumberRangeAttribute : SRDebugger.NumberRangeAttribute
	{
		public NumberRangeAttribute(double min, double max)
			: base(min, max)
		{
		}
	}

	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
	public sealed class SortAttribute : SRDebugger.SortAttribute
	{
		public SortAttribute(int priority)
			: base(priority)
		{
		}
	}

	private IObjectResolver _container;

	private SaveService_Config _configSave;

	private SaveService_Game _gameSave;

	private byte _saveSlotNum;

	private ISceneService _sceneService;

	private ISceneBuilder _sceneBuilder;

	private IProgressSave _progressSave;

	private string _progressID = "";

	private float _progressValue;

	private IKeywordRepository _keywordRepository;

	private string _keywordID = "";

	private CharacterWallet _CharacterWallet_Player;

	private float _MoneyAmount;

	private CharacterInformation _CharacterInformation_Player;

	private string _HornyValueCharacterName = "";

	private int _HornyValueAmount;

	private IHUDController _hudController;

	private string _hudId;

	private bool _hudInstantTransition;

	private string _QuestID = "";

	private string _QuesterID = "";

	private QuestState _QuestState;

	private static SROptions _current;

	private SaveService_Config ConfigSave
	{
		get
		{
			if (_configSave == null)
			{
				_configSave = _container.Resolve<SaveService_Config>();
			}
			return _configSave;
		}
	}

	private SaveService_Game GameSave
	{
		get
		{
			if (_gameSave == null)
			{
				_gameSave = _container.Resolve<SaveService_Game>();
			}
			return _gameSave;
		}
	}

	[NumberRange(0.0, 99.0)]
	[Category("Save")]
	public byte SaveSlotNum
	{
		get
		{
			return _saveSlotNum;
		}
		set
		{
			_saveSlotNum = value;
		}
	}

	private ISceneService SceneService
	{
		get
		{
			if (_sceneService == null)
			{
				_sceneService = _container.Resolve<ISceneService>();
			}
			return _sceneService;
		}
	}

	private ISceneBuilder SceneBuilder
	{
		get
		{
			if (_sceneBuilder == null)
			{
				_sceneBuilder = _container.Resolve<ISceneBuilder>();
			}
			return _sceneBuilder;
		}
	}

	private IProgressSave ProgressSave
	{
		get
		{
			if (_progressSave == null)
			{
				_progressSave = _container.Resolve<IProgressSave>();
			}
			return _progressSave;
		}
	}

	[Category("Progress")]
	public string ProgressID
	{
		get
		{
			return _progressID;
		}
		set
		{
			_progressID = value;
		}
	}

	[Category("Progress")]
	public float ProgressValue
	{
		get
		{
			return _progressValue;
		}
		set
		{
			_progressValue = value;
		}
	}

	private IKeywordRepository KeywordRepository
	{
		get
		{
			if (_keywordRepository == null)
			{
				_keywordRepository = _container.Resolve<IKeywordRepository>();
			}
			return _keywordRepository;
		}
	}

	[Category("Keyword")]
	public string KeywordID
	{
		get
		{
			return _keywordID;
		}
		set
		{
			_keywordID = value;
		}
	}

	private ICharacter Player { get; set; }

	private CharacterWallet CharacterWallet_Player
	{
		get
		{
			_ = _CharacterWallet_Player;
			return _CharacterWallet_Player;
		}
	}

	[Category("Money")]
	public float MoneyAmount
	{
		get
		{
			return _MoneyAmount;
		}
		set
		{
			_MoneyAmount = value;
		}
	}

	private CharacterInformation CharacterInformation_Player
	{
		get
		{
			_ = _CharacterInformation_Player;
			return _CharacterInformation_Player;
		}
	}

	[Category("Horny Value")]
	public string HornyValueCharacterName
	{
		get
		{
			return _HornyValueCharacterName;
		}
		set
		{
			_HornyValueCharacterName = value;
		}
	}

	[Category("Horny Value")]
	public int HornyValueAmount
	{
		get
		{
			return _HornyValueAmount;
		}
		set
		{
			_HornyValueAmount = value;
		}
	}

	private IHUDController HUDController
	{
		get
		{
			if (_hudController == null)
			{
				_hudController = _container.Resolve<IHUDController>();
			}
			return _hudController;
		}
	}

	[Category("HUD")]
	public string HUDId
	{
		get
		{
			return _hudId;
		}
		set
		{
			_hudId = value;
		}
	}

	[Category("HUD")]
	public bool HUDInstantTransition
	{
		get
		{
			return _hudInstantTransition;
		}
		set
		{
			_hudInstantTransition = value;
		}
	}

	[Category("Quest")]
	public string QuestID
	{
		get
		{
			return _QuestID;
		}
		set
		{
			_QuestID = value;
		}
	}

	[Category("Quest")]
	public string QuesterID
	{
		get
		{
			return _QuesterID;
		}
		set
		{
			_QuesterID = value;
		}
	}

	[Category("Quest")]
	public QuestState QuestState
	{
		get
		{
			return _QuestState;
		}
		set
		{
			_QuestState = value;
		}
	}

	public static SROptions Current => _current;

	public event SROptionsPropertyChanged PropertyChanged;

	private event PropertyChangedEventHandler InterfacePropertyChangedEventHandler;

	event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
	{
		add
		{
			InterfacePropertyChangedEventHandler += value;
		}
		remove
		{
			InterfacePropertyChangedEventHandler -= value;
		}
	}

	public void SetContainer(IObjectResolver container)
	{
		_container = container;
	}

	[Category("Save")]
	public void Save_Game()
	{
		GameSave.Save(SaveSlotNum);
	}

	[Category("Save")]
	public void Load_Game()
	{
		GameSave.Load(SaveSlotNum);
	}

	[Category("Save")]
	public void LoadAndReloadScene_Game()
	{
		SceneBuilder.LoadAndBuildAsync(SceneService.GetLoadedScene(SceneType.Gameplay));
		GameSave.Load(SaveSlotNum);
		if (SRDebug.Instance.IsDebugPanelVisible)
		{
			SRDebug.Instance.HideDebugPanel();
		}
	}

	[Category("Save")]
	public void Save_Config()
	{
		ConfigSave.Save();
	}

	[Category("Save")]
	public void Load_Config()
	{
		ConfigSave.Load();
	}

	[Category("Save")]
	public void Save_Gallery()
	{
	}

	[Category("Save")]
	public void Load_Gallery()
	{
	}

	[Category("Progress")]
	public void AddProgress()
	{
		ProgressSave.AddProgress(ProgressID, new ProgressData(ProgressValue));
	}

	[Category("Progress")]
	public void RemoveProgress()
	{
		ProgressSave.RemoveProgress(ProgressID);
	}

	[Category("Progress")]
	public void SetProgress()
	{
		ProgressSave.SetProgress(ProgressID, new ProgressData(ProgressValue));
	}

	[Category("Progress")]
	public void ClearProgress()
	{
		ProgressSave.ClearProgress();
	}

	[Category("Keyword")]
	public void AddKeyword()
	{
		KeywordRepository.AddKeyword(KeywordID);
	}

	[Category("Keyword")]
	public void RemoveKeyword()
	{
		KeywordRepository.RemoveKeyword(KeywordID);
	}

	[Category("Keyword")]
	public void ClearKeywords()
	{
		KeywordRepository.ClearKeywords();
	}

	[Category("Money")]
	public void Player_MakeMoney()
	{
		CharacterWallet_Player.MakeMoney(MoneyAmount);
	}

	[Category("Money")]
	public void Player_SpendMoney()
	{
		CharacterWallet_Player.SpendMoney(MoneyAmount, checkAffordable: false);
	}

	[Category("Horny Value")]
	public void AddHornyValue()
	{
		CharacterInformation_Player.AddCharacterHornyValue(HornyValueCharacterName, HornyValueAmount);
	}

	[Category("Horny Value")]
	public void ReduceHornyValue()
	{
		CharacterInformation_Player.ReduceCharacterHornyValue(HornyValueCharacterName, HornyValueAmount);
	}

	[Category("Horny Value")]
	public void SetHornyValue()
	{
		CharacterInformation_Player.SetCharacterHornyValue(HornyValueCharacterName, HornyValueAmount);
	}

	[Category("HUD")]
	public void HUD_ShowAll()
	{
		HUDController.ShowAll(HUDInstantTransition);
	}

	[Category("HUD")]
	public void HUD_HideAll()
	{
		HUDController.HideAll(HUDInstantTransition);
	}

	[Category("HUD")]
	public void HUD_ShowTargetId()
	{
		HUDController.Show(HUDInstantTransition, HUDId);
	}

	[Category("HUD")]
	public void HUD_HideTargetId()
	{
		HUDController.Hide(HUDInstantTransition, HUDId);
	}

	[Category("Quest")]
	public void Quest_GiveQuestToQuester()
	{
		QuestMachine.GiveQuestToQuester(QuestID, QuesterID);
	}

	[Category("Quest")]
	public void Quest_DeleteQuestFromQuester()
	{
		QuestJournal questJournal = QuestMachine.GetQuestJournal(QuesterID);
		questJournal.DeleteQuest(questJournal.FindQuest(QuestID));
	}

	[Category("Quest")]
	public void Quest_SetQuestStateToQuester()
	{
		QuestMachine.SetQuestState(QuestID, QuestState, QuesterID);
	}

	public static void OnStartup()
	{
		_current = new SROptions();
		SRServiceManager.GetService<InternalOptionsRegistry>().AddOptionContainer(Current);
	}

	public void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, propertyName);
		}
		if (InterfacePropertyChangedEventHandler != null)
		{
			InterfacePropertyChangedEventHandler(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
