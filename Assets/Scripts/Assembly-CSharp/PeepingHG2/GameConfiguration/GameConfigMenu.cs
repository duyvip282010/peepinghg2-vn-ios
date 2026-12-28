using LuXuan.UI;
using PeepingHG2.SaveSystem;
using UnityEngine;

namespace PeepingHG2.GameConfiguration
{
	public class GameConfigMenu : CanvasOpenClose
	{
		[Tooltip("離開的按鈕。")]
		[SerializeField]
		private LButton _cancelButton;

		[Header("Game")]
		[Tooltip("切換語言的下拉式選單。")]
		[SerializeField]
		private Dropdown_Language _languageDropdown;

		[Tooltip("切換配音語言的下拉式選單。")]
		[SerializeField]
		private Dropdown_VoiceLanguage _voiceLanguageDropdown;

		[Header("Video")]
		[Tooltip("切換全螢幕的切換器。")]
		[SerializeField]
		private FullScreenToggle _fullScreenToggle;

		[Tooltip("切換解析度的下拉式選單。")]
		[SerializeField]
		private Dropdown_Resolution _resolutionDropdown;

		[Header("Audio")]
		[Tooltip("切換靜音的切換器。")]
		[SerializeField]
		private MuteToggle _muteToggle;

		[Tooltip("調整主音量的滑桿。")]
		[SerializeField]
		private Slider_MasterVolume _masterVolumeSlider;

		[Tooltip("調整音樂音量的滑桿。")]
		[SerializeField]
		private Slider_MusicVolume _musicVolumeSlider;

		[Tooltip("調整音效音量的滑桿。")]
		[SerializeField]
		private Slider_SfxVolume _sfxVolumeSlider;

		[Tooltip("調整配音音量的滑桿。")]
		[SerializeField]
		private Slider_VoiceVolume _voiceVolumeSlider;

		private IGameConfig _gameConfig;

		private SaveService_Config _configSave;

		public override GameObject FirstFocusWhenInteractable
		{
			get
			{
				if (!(_cancelButton != null))
				{
					return null;
				}
				return _cancelButton.gameObject;
			}
		}

		public void Initialize(IGameConfig gameConfig, SaveService_Config configSave, IUILayerManager uILayerManager)
		{
			if (!IsInitialized)
			{
				_gameConfig = gameConfig;
				_configSave = configSave;
				base.Initialize(uILayerManager);
				_languageDropdown.Initialize();
				_voiceLanguageDropdown.Initialize(_gameConfig);
				_fullScreenToggle.Initialize();
				_resolutionDropdown.Initialize();
				_muteToggle.Initialize(_gameConfig);
				_masterVolumeSlider.Initialize(_gameConfig);
				_musicVolumeSlider.Initialize(_gameConfig);
				_sfxVolumeSlider.Initialize(_gameConfig);
				_voiceVolumeSlider.Initialize(_gameConfig);
			}
		}

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			_cancelButton.SetOnClickAction(OnCancel);
		}

		protected override void OnBeforeClosed()
		{
			base.OnBeforeClosed();
			_configSave?.Save();
		}

		protected override void OnAfterClosed()
		{
			base.OnAfterClosed();
			_cancelButton.ResetOnClickAction();
		}

		public override void OnCancel()
		{
			Close(instant: false);
		}
	}
}
