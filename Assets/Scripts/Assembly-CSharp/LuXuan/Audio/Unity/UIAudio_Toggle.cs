using System.Collections.Generic;
using FMODUnity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LuXuan.Audio.Unity
{
	[RequireComponent(typeof(Toggle))]
	public class UIAudio_Toggle : UIAudio, IPointerEnterHandler, IEventSystemHandler, IPointerDownHandler, ISubmitHandler, ISelectHandler, IMoveHandler
	{
		[Tooltip("（選填）當切換器啟用時，要播放的音訊。")]
		public LAudioPool OnSwitch;

		[Tooltip("（選填）當切換器停用時，要播放的音訊。")]
		public LAudioPool OffSwitch;

		[Header("FMOD")]
		[Tooltip("（選填）當切換器啟用時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		public EventReference SfxRef_OnSwitch;

		[Tooltip("（選填）當切換器停用時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		public EventReference SfxRef_OffSwitch;

		[Tooltip("使用者按下後多久內的數值變化才算是玩家造成的（秒，unscaled）。\n用來排除 ToggleGroup 連動、程式設定 isOn 等非玩家操作造成的誤觸發。")]
		[SerializeField]
		private float _userInputGrace = 0.15f;

		private Toggle _toggle;

		private float _lastUserInputTime = -999f;

		private bool _pendingIsOn;

		private int _pendingFrame = -1;

		private bool IsAudible
		{
			get
			{
				if (Application.isPlaying && isActiveAndEnabled && _toggle != null && _toggle.IsActive())
				{
					return _toggle.IsInteractable();
				}
				return false;
			}
		}

		public override void Awake()
		{
			base.Awake();
			_toggle = GetComponent<Toggle>();
			if (_toggle != null)
			{
				_toggle.onValueChanged.AddListener(HandleValueChanged);
			}
		}

		public override void OnDestroy()
		{
			if (_toggle != null)
			{
				_toggle.onValueChanged.RemoveListener(HandleValueChanged);
			}
			base.OnDestroy();
		}

		protected override Dictionary<string, IAudio> CreateAudios()
		{
			Dictionary<string, IAudio> dictionary = base.CreateAudios();
			dictionary.Add("OnSwitch", OnSwitch);
			dictionary.Add("OffSwitch", OffSwitch);
			return dictionary;
		}

		protected override Dictionary<string, EventReference> CreateFmodSfxs()
		{
			Dictionary<string, EventReference> dictionary = base.CreateFmodSfxs();
			dictionary.Add("OnSwitch", SfxRef_OnSwitch);
			dictionary.Add("OffSwitch", SfxRef_OffSwitch);
			return dictionary;
		}

		public new void OnPointerEnter(PointerEventData eventData)
		{
			if (IsAudible)
			{
				Play("OnPointerEnter");
			}
		}

		public new void OnPointerDown(PointerEventData eventData)
		{
			if (IsAudible)
			{
				MarkUserInput();
				Play("OnPointerDown");
			}
		}

		public void OnSubmit(BaseEventData eventData)
		{
			if (IsAudible)
			{
				MarkUserInput();
				if (_pendingFrame == Time.frameCount)
				{
					_pendingFrame = -1;
					PlaySwitchAudio(_pendingIsOn);
				}
			}
		}

		public new void OnSelect(BaseEventData eventData)
		{
			if (IsAudible)
			{
				Play("OnSelect");
			}
		}

		public new void OnMove(AxisEventData eventData)
		{
			if (IsAudible)
			{
				Play("OnMove");
			}
		}

		private void HandleValueChanged(bool isOn)
		{
			if (IsAudible)
			{
				if (Time.unscaledTime - _lastUserInputTime <= _userInputGrace)
				{
					PlaySwitchAudio(isOn);
					return;
				}
				_pendingIsOn = isOn;
				_pendingFrame = Time.frameCount;
			}
		}

		private void PlaySwitchAudio(bool isOn)
		{
			Play(isOn ? "OnSwitch" : "OffSwitch");
		}

		private void MarkUserInput()
		{
			_lastUserInputTime = Time.unscaledTime;
		}
	}
}
