using System;
using Common.Utilities;
using LuXuan.DialogueSystem;
using LuXuan.DialogueSystem.SinglePortrait;
using PeepingHG2.DialogueSystem;
using PeepingHG2.GameConfiguration;
using PeepingHG2.HUD;
using PeepingHG2.Pause;
using UnityEngine;
using VContainer;

namespace PeepingHG2.Manager
{
	public class PPCoreApplication : Singleton<PPCoreApplication>
	{
		private IObjectResolver m_ObjectResolver;

		[Inject]
		private IDialogueTextFormatter m_DialogueTextFormatter;

		[Inject]
		private DialogueService_SinglePortrait m_DialogueService;

		[Inject]
		private IDialogueActorSettingProvider m_DialogueActorSettingProvider;

		[Inject]
		private MainHUDPresenter m_MainHUDPresenter;

		[Inject]
		private GameConfigMenu m_GameConfigMenu;

		[Inject]
		private IPauseMenu m_PauseMenu;

		public const float SpeedCheatMin = 1f;

		public const float SpeedCheatMax = 12f;

		public DialoguePlaybackMode DialoguePlaybackMode { get; private set; }

		public bool IsPauseMenuOpen
		{
			get
			{
				if (m_PauseMenu == null)
				{
					return false;
				}
				if (m_PauseMenu is UnityEngine.Object obj && obj == null)
				{
					return false;
				}
				if (!m_PauseMenu.IsOpened)
				{
					return m_PauseMenu.IsOpening;
				}
				return true;
			}
		}

		public bool IsGameSpeedCheatEnabled { get; private set; }

		public float GameSpeedCheatScale { get; private set; } = 1f;

		public bool IsStorySpeedCheatEnabled { get; private set; }

		public float StorySpeedCheatScale { get; private set; } = 1f;

		public bool IsDialogueUIHidden { get; private set; }

		public IDialogueTextFormatter DialogueTextFormatter => m_DialogueTextFormatter;

		public DialogueService_SinglePortrait DialogueService => m_DialogueService;

		public DialogueActorSettingProvider_Keyword DialogueActorSettingProvider => m_DialogueActorSettingProvider as DialogueActorSettingProvider_Keyword;

		public MainHUDPresenter MainHUDPresenter => m_MainHUDPresenter;

		public GameConfigMenu GameConfigMenu => m_GameConfigMenu;

		public event Action<DialoguePlaybackMode> OnDialoguePlaybackModeChanged;

		public event Action<bool> OnDialogueUIHiddenChanged;

		public void SetDialoguePlaybackMode(DialoguePlaybackMode mode)
		{
			if (DialoguePlaybackMode != mode)
			{
				DialoguePlaybackMode = mode;
				OnDialoguePlaybackModeChanged?.Invoke(mode);
			}
		}

		public void SetGameSpeedCheat(bool enabled, float scale)
		{
			IsGameSpeedCheatEnabled = enabled;
			GameSpeedCheatScale = ClampSpeedCheat(scale);
		}

		public void SetStorySpeedCheat(bool enabled, float scale)
		{
			IsStorySpeedCheatEnabled = enabled;
			StorySpeedCheatScale = ClampSpeedCheat(scale);
		}

		public float GetSpeedCheatTimeScale(bool isDialogueRunning)
		{
			if (isDialogueRunning && IsStorySpeedCheatEnabled)
			{
				return StorySpeedCheatScale;
			}
			if (IsGameSpeedCheatEnabled)
			{
				return GameSpeedCheatScale;
			}
			return 1f;
		}

		private static float ClampSpeedCheat(float scale)
		{
			return Mathf.Clamp(Mathf.Round(scale), 1f, 12f);
		}

		public void SetDialogueUIHidden(bool hidden)
		{
			if (IsDialogueUIHidden != hidden)
			{
				IsDialogueUIHidden = hidden;
				OnDialogueUIHiddenChanged?.Invoke(hidden);
			}
		}

		public void Initialize(IObjectResolver objectResolver)
		{
			m_ObjectResolver = objectResolver;
			m_ObjectResolver.Inject(this);
		}

		public void Init()
		{
			string uILocalizedText = PPExtension.GetUILocalizedText("CharacterFallbackName_Protagonist");
			m_DialogueTextFormatter.AddArgumentsToDic("ProtagonistName", uILocalizedText);
		}
	}
}
