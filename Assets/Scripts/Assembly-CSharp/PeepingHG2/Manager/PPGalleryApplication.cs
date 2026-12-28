using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMODUnity;
using LuXuan.DialogueSystem;
using LuXuan.DialogueSystem.SinglePortrait;
using LuXuan.SceneManagement;
using PeepingHG2.DialogueSystem.NodeCanvas;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PeepingHG2.Manager
{
	public class PPGalleryApplication : Singleton<PPGalleryApplication>
	{
		[SerializeField]
		private PPCharacterCGSettingsMeta m_CharacterCGSettingsMeta;

		[SerializeField]
		private PPGalleryStoriesMeta m_GalleryStoriesMeta;

		[SerializeField]
		private PPCharacterDatabase m_CharacterDatabase;

		[SerializeField]
		private PPSpineSkeletonSettingsMeta m_SpineSkeletonSettingsMeta;

		[SerializeField]
		private PPGameDesignConfig m_DesignConfig;

		[SerializeField]
		private EventReference m_DefaultMusic;

		private const float REPLAY_MUSIC_FADE_DURATION = 0.3f;

		private ISceneBuilder m_SceneBuilder;

		private ISceneService m_SceneService;

		private Dictionary<DialogueActorId, PPSpineSkeletonSettingsModel> m_SpineSettingsDic;

		private readonly List<AsyncOperationHandle<GameObject>> m_PortraitPreloadHandles = new List<AsyncOperationHandle<GameObject>>();

		private string m_CurrentReplayStoryId;

		private bool m_IsLeaving;

		private bool m_IsSpriteMusicPlaying;

		private InputAction m_PauseAction;

		private InputAction m_CloseAction;

		private int m_LastEscapeFrame = -1;

		public PPGalleryStoriesMeta GalleryStoriesMeta => m_GalleryStoriesMeta;

		public PPCharacterDatabase CharacterDatabase => m_CharacterDatabase;

		public PPGameDesignConfig DesignConfig => m_DesignConfig;

		public PPAudioManager AudioManager { get; private set; }

		public PPGalleryReplayAudio ReplayAudio { get; private set; }

		public PPDialogueHistoryManager DialogueHistoryManager { get; private set; }

		public bool IsReplaying
		{
			get
			{
				if (Singleton<PPCoreApplication>.Instance != null)
				{
					return Singleton<PPCoreApplication>.Instance.DialogueService.IsDialogueRunning();
				}
				return false;
			}
		}

		public PPSpineSkeletonSettingsModel GetSpineSettings(DialogueActorId actor)
		{
			if (actor == null || m_SpineSettingsDic == null)
			{
				return null;
			}
			if (!m_SpineSettingsDic.TryGetValue(actor, out var value))
			{
				return null;
			}
			return value;
		}

		public string GetActorName(DialogueActorId actorId)
		{
			if (actorId != "Protagonist" && m_CharacterDatabase != null && m_CharacterDatabase.Characters != null)
			{
				foreach (PPCharacterData character in m_CharacterDatabase.Characters)
				{
					if (!(character == null) && !(character.CharacterKey != actorId))
					{
						if (character.CharacterName == null || character.CharacterName.IsEmpty)
						{
							break;
						}
						return character.CharacterName.GetLocalizedString();
					}
				}
			}
			return PPExtension.GetUILocalizedText("CharacterFallbackName_Protagonist");
		}

		public void Initialize(ISceneBuilder sceneBuilder, ISceneService sceneService)
		{
			m_SceneBuilder = sceneBuilder;
			m_SceneService = sceneService;
			m_SpineSettingsDic = new Dictionary<DialogueActorId, PPSpineSkeletonSettingsModel>();
			if (m_SpineSkeletonSettingsMeta != null)
			{
				foreach (PPSpineSkeletonSetting skeletonSetting in m_SpineSkeletonSettingsMeta.SkeletonSettings)
				{
					if (string.IsNullOrEmpty(skeletonSetting.Variant))
					{
						m_SpineSettingsDic[skeletonSetting.Actor] = PPSpineSkeletonSettingsModel.Create(skeletonSetting);
					}
				}
			}
			PreloadPortraits();
			AudioManager = PPAudioManager.Create();
			AudioManager.Reload();
			ReplayAudio = PPGalleryReplayAudio.Create(AudioManager, m_GalleryStoriesMeta.BgmSettings, m_GalleryStoriesMeta.AmbienceSettings, m_DefaultMusic);
			DialogueHistoryManager = PPDialogueHistoryManager.Create();
			if (PPDialogueHistory.Instance != null)
			{
				PPDialogueHistory.Instance.Init(Singleton<PPRootApplication>.Instance.UILayerManager);
			}
			Singleton<PPCharacterCGView>.Instance.Init(m_CharacterCGSettingsMeta, loadOnDemand: true);
			Singleton<PPDualCharacterCGView>.Instance?.Init(m_CharacterCGSettingsMeta);
			if (Singleton<PPSecondaryCGView>.Instance != null)
			{
				Singleton<PPSecondaryCGView>.Instance.Init(m_CharacterCGSettingsMeta);
			}
			Singleton<PPCoreApplication>.Instance.Init();
			Singleton<PPCoreApplication>.Instance.DialogueService.OnDialogueEnd += HandleDialogueEnd;
			Singleton<PPCoreApplication>.Instance.DialogueService.OnDialogueStop += HandleDialogueStop;
			SaveService_Gallery gallerySave = Singleton<PPRootApplication>.Instance.GallerySave;
			if (gallerySave == null)
			{
				PPLog.Error("[PPGalleryApplication] GallerySave 為 null，請確認 SaveSettings_Gallery 資產已正確設定（SingleFile 類型、SaveType = Gallery、Addressable label = SaveSettings）");
			}
			Singleton<PPGalleryView>.Instance.Init(m_GalleryStoriesMeta, gallerySave);
			PlayDefaultMusic();
			SubscribeEscapeInput();
		}

		private void SubscribeEscapeInput()
		{
			InputActionAsset actions = InputSystem.actions;
			m_PauseAction = actions.FindActionMap("Gameplay")?.FindAction("Pause");
			m_CloseAction = actions.FindActionMap("Menu")?.FindAction("Close");
			if (m_PauseAction != null)
			{
				m_PauseAction.performed += HandleEscapeInput;
			}
			if (m_CloseAction != null)
			{
				m_CloseAction.performed += HandleEscapeInput;
			}
		}

		private void UnsubscribeEscapeInput()
		{
			if (m_PauseAction != null)
			{
				m_PauseAction.performed -= HandleEscapeInput;
			}
			if (m_CloseAction != null)
			{
				m_CloseAction.performed -= HandleEscapeInput;
			}
			m_PauseAction = null;
			m_CloseAction = null;
		}

		private void HandleEscapeInput(InputAction.CallbackContext context)
		{
			if (m_LastEscapeFrame != Time.frameCount)
			{
				m_LastEscapeFrame = Time.frameCount;
				HandleEscape();
			}
		}

		public void HandleEscape()
		{
			if (!m_IsLeaving && (!(PPDialogueHistory.Instance != null) || !PPDialogueHistory.Instance.IsOpenOrClosedThisFrame))
			{
				if (IsReplaying)
				{
					StopReplayDialogue();
				}
				else if (!(Singleton<PPGalleryView>.Instance != null) || !Singleton<PPGalleryView>.Instance.TryGoBack())
				{
					GoToMainMenu();
				}
			}
		}

		public void StartReplayDialogue(PPGalleryEntry entry)
		{
			m_CurrentReplayStoryId = entry.StoryId;
			DialogueHistoryManager.Clear();
			ActionBasedDTNode.ExecuteInterceptor = new PPGalleryReplayFilter(entry.Id, (HashSet<string> inferredConditions) =>
			{
				ReplayAudio.Begin(entry, inferredConditions);
			});
			Singleton<PPCoreApplication>.Instance.DialogueService.StartDialogue(entry.StoryId);
		}

		public void StopReplayDialogue()
		{
			if (IsReplaying)
			{
				DialogueService_SinglePortrait dialogueService = Singleton<PPCoreApplication>.Instance.DialogueService;
				dialogueService.StopDialogue(m_CurrentReplayStoryId, instantHideUI: true);
				dialogueService.SetDialogueUIType(new DialogueUiType("Default"));
				if (Singleton<PPSecondaryCGView>.Instance != null)
				{
					Singleton<PPSecondaryCGView>.Instance.Hide();
				}
				Singleton<PPCharacterCGView>.Instance.Clear();
				Singleton<PPDualCharacterCGView>.Instance?.Hide();
				Singleton<PPTransitionView>.Instance.Hide();
				m_CurrentReplayStoryId = null;
			}
		}

		private void HandleDialogueEnd(string dialogueId)
		{
			m_CurrentReplayStoryId = null;
			ClearReplayFilter();
			AudioManager.StopVoice();
			ReplayAudio.End();
			PlayDefaultMusic(0.3f);
		}

		private void HandleDialogueStop(string dialogueId)
		{
			HandleDialogueEnd(dialogueId);
		}

		private static void ClearReplayFilter()
		{
			if (ActionBasedDTNode.ExecuteInterceptor is PPGalleryReplayFilter)
			{
				ActionBasedDTNode.ExecuteInterceptor = null;
			}
		}

		private void PlayDefaultMusic(float fadeOutPreviousDuration = 0.5f)
		{
			AudioManager.PlayMusic(m_DefaultMusic, fadeOutPreviousDuration);
		}

		public void SetSpriteMusic(PPGalleryEntry entry)
		{
			if (!m_IsLeaving && AudioManager != null)
			{
				if (entry != null && !entry.ReplayMusic.IsNull)
				{
					AudioManager.PlayMusic(entry.ReplayMusic, 0.3f);
					m_IsSpriteMusicPlaying = true;
				}
				else if (m_IsSpriteMusicPlaying)
				{
					m_IsSpriteMusicPlaying = false;
					PlayDefaultMusic(0.3f);
				}
			}
		}

		public void GoToMainMenu()
		{
			if (!m_IsLeaving)
			{
				m_IsLeaving = true;
				UnsubscribeDialogueEvents();
				UnsubscribeEscapeInput();
				AudioManager.StopVoice();
				ReplayAudio.End();
				AudioManager.StopMusic(0f);
				m_SceneBuilder.LoadAndBuildAsync(m_SceneService.GetSingleSceneName(SceneType.MainMenu)).Forget();
			}
		}

		private void UnsubscribeDialogueEvents()
		{
			if (!(Singleton<PPCoreApplication>.Instance == null))
			{
				Singleton<PPCoreApplication>.Instance.DialogueService.OnDialogueEnd -= HandleDialogueEnd;
				Singleton<PPCoreApplication>.Instance.DialogueService.OnDialogueStop -= HandleDialogueStop;
			}
		}

		private void PreloadPortraits()
		{
			foreach (PPSpineSkeletonSettingsModel value in m_SpineSettingsDic.Values)
			{
				if (PPSpinePrefabLoader.HasValidReference(value.PrefabReference))
				{
					m_PortraitPreloadHandles.Add(PPSpinePrefabLoader.LoadAsync(value.PrefabReference));
				}
			}
		}

		private void ReleasePortraitPreloads()
		{
			for (int i = 0; i < m_PortraitPreloadHandles.Count; i++)
			{
				AsyncOperationHandle<GameObject> handle = m_PortraitPreloadHandles[i];
				PPSpinePrefabLoader.Release(ref handle);
			}
			m_PortraitPreloadHandles.Clear();
		}

		protected override void OnDestroy()
		{
			UnsubscribeDialogueEvents();
			UnsubscribeEscapeInput();
			ReleasePortraitPreloads();
			ClearReplayFilter();
			base.OnDestroy();
		}
	}
}
