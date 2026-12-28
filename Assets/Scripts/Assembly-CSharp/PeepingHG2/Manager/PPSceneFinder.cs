using System;
using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Character;
using PeepingHG2.Messenger;
using PeepingHG2.Model;
using PeepingHG2.Timeline;
using PeepingHG2.View;
using PeepingHG2.View.LaserPointerGame;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Video;

namespace PeepingHG2.Manager
{
	public class PPSceneFinder : Singleton<PPSceneFinder>
	{
		[Header("可以透過這個元件找到場景中的元件\n同時也在這裡先拉好需要的 Asset 資料")]
		[Header("Meta 資料")]
		[ParamLabel("版本設定（Demo/正式）")]
		public PPBuildConfig BuildConfig;

		[ParamLabel("設計設定（開關/參數）")]
		public PPGameDesignConfig DesignConfig;

		[ParamLabel("主設定檔")]
		public PPGameModelSettingsMeta GameModelSettingsMeta;

		[ParamLabel("主要劇情")]
		public PPStoriesMeta MainStoriesMeta;

		[ParamLabel("最開始的事件")]
		public string InitEventId = "0_001";

		[ParamLabel("伊織劇情")]
		public PPStoriesMeta IoriStoriesMeta;

		[ParamLabel("凜劇情")]
		public PPStoriesMeta RinStoriesMeta;

		[ParamLabel("陽葵劇情")]
		public PPStoriesMeta HimariStoriesMeta;

		[ParamLabel("時間管理器條件")]
		public PPTimeManagerTokensMeta TimeManagerTokens;

		[ParamLabel("人物基本設定")]
		public PPDefaultCharacterSettingsMeta DefaultCharacterSettingsMeta;

		[ParamLabel("事件人物基本設定")]
		public PPEventCharacterSettingsMeta EventCharacterSettingsMeta;

		[ParamLabel("聊天室設定")]
		public PPMessengerSettingsMeta MessengerSettingsMeta;

		[ParamLabel("業績任務設定")]
		public PPTaskSettingsMeta TaskSettingsMeta;

		[ParamLabel("角色資料庫")]
		public PPCharacterDatabase CharacterDatabase;

		[ParamLabel("頭像資料庫")]
		public PPPortraitDatabase PortraitDatabase;

		[ParamLabel("關鍵字設定")]
		public PPKeywordsMeta KeywordsMeta;

		[ParamLabel("物品設定")]
		public PPItemsMeta ItemsMeta;

		[ParamLabel("按鈕商店設定")]
		public PPButtonShopMeta ButtonShopMeta;

		[ParamLabel("網頁資料庫")]
		public PPWebpageDataMeta WebpageSettingsData;

		[ParamLabel("寵物攝影機影片資料")]
		public PPPetCameraVideoDataMeta PetCameraVideoData;

		[ParamLabel("社群設定")]
		public PPXSettingsMeta XSettingsMeta;

		[ParamLabel("社群照片庫")]
		public SocialMediaPhotoDataMeta SocialMediaPhotoLibrary;

		[ParamLabel("說明手冊設定")]
		public PPManualSettingsMeta ManualSettingsMeta;

		[ParamLabel("技能樹設定")]
		public PPSkillTreeMeta SkillTreeMeta;

		[ParamLabel("七大怪談設定")]
		public PPClozeNoteMeta ClozeNoteMeta;

		[ParamLabel("成就設定（畫廊 id，自動產生）")]
		public PPAchievementMeta AchievementMeta;

		[ParamLabel("角色立繪設定")]
		public PPSpineSkeletonSettingsMeta SpineSkeletonSettingsMeta;

		[ParamLabel("角色 CG 設定")]
		public PPCharacterCGSettingsMeta CharacterCGSettingsMeta;

		[ParamLabel("工作狀態對應事件設定")]
		public PPWorkStateMapEventMeta WorkStateMapEventMeta;

		[ParamLabel("提示設定")]
		public PPHintSettingsMeta HintSettingsMeta;

		[ParamLabel("存取控制設定")]
		public PPAccessControlMeta AccessControlMeta;

		[ParamLabel("Party 設定")]
		public PPPartySettingsMeta PartySettingsMeta;

		[ParamLabel("BGM 設定")]
		public PPBgmSettingsMeta BgmSettingsMeta;

		[ParamLabel("環境音設定")]
		public PPAmbienceSettingsMeta AmbienceSettingsMeta;

		[ParamLabel("監視器紅點內容索引")]
		public PPMonitorContentIndex MonitorContentIndex;

		[Space]
		[Header("玩家")]
		public CharacterView_Protagonist PlayerView;

		[Header("場景中的可以讓玩家互動的角色/物品們")]
		public List<PPInteractableObjView> InteractableCharacters;

		[Space]
		[Header("UI")]
		public PPPage Page;

		public PPTempActionView TempActionView;

		public PPHUD HUDView;

		public PPMenu Menu;

		public PPDialogueHistory DialogueHistory;

		public PPDialoguePortraitView DialoguePortraitView;

		public DialogueBubbleManager TextBubbleManager;

		public PPCharacterCGView CharacterCGView;

		public PPDualCharacterCGView DualCharacterCGView;

		public PPTransitionView TransitionView;

		[Space]
		[Header("場景們")]
		[ParamLabel("場景位置")]
		public List<PPInteractableLocation> Locations;

		[ParamLabel("可安裝物件")]
		public List<PPInstallableView> Installables;

		[ParamLabel("時段反應的物品們")]
		public List<PPTimeReactiveLocation> TimeReactiveLocations;

		[Space]
		[Header("Timeline")]
		public PPTimelineDirector PPTimelineDirector;

		[ParamLabel("開場動畫（載入殼）")]
		public PPOpeningCinematicLoader OpeningCinematicLoader;

		[Space]
		[Header("鏡頭控制")]
		[ParamLabel("劇情專用虛擬鏡頭")]
		public CinemachineCamera DialogueVirtualCamera;

		[Space]
		[Header("監控系統")]
		public List<PPMonitoredAreaView> MonitoredAreas;

		public List<PPMonitorView> MonitorViews;

		public Animator Tunnnel_FogOfWar_AC;

		public Animator HimariRoom_FogOfWar_AC;

		[Space]
		[Header("影片播放")]
		public VideoPlayer VideoPlayer;

		public CanvasGroup VideoCanvasGroup;

		[Space]
		[Header("Modules")]
		public PPLaserPointerGameContext LaserGameContext;

		[Header("Laser Pointer Game Signals")]
		public Action OnLaserButtonImpact;

		public Action OnLaserUnlock;

		public void TriggerLaserButtonImpact()
		{
			OnLaserButtonImpact?.Invoke();
		}

		public void TriggerLaserUnlock()
		{
			OnLaserUnlock?.Invoke();
		}
	}
}
