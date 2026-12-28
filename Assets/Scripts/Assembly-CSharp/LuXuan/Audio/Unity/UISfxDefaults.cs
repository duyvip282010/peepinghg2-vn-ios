using FMODUnity;
using UnityEngine;

namespace LuXuan.Audio.Unity
{
	[CreateAssetMenu(fileName = "UISfxDefaults", menuName = "PeepingHG2/UI 共用音效預設")]
	public class UISfxDefaults : ScriptableObject
	{
		public const string ResourcePath = "UISfxDefaults";

		[Header("Selectable")]
		[Tooltip("被選到時（鍵盤／手把移動到這個項目）。")]
		public EventReference OnSelect;

		[Tooltip("移動選擇項目時。")]
		public EventReference OnMove;

		[Tooltip("游標進入時（hover）。")]
		public EventReference OnPointerEnter;

		[Tooltip("按下游標時。")]
		public EventReference OnPointerDown;

		[Header("Button")]
		[Tooltip("按鈕被按下時。")]
		public EventReference OnPress;

		[Header("Toggle")]
		[Tooltip("切換器啟用時。")]
		public EventReference OnSwitch;

		[Tooltip("切換器停用時。")]
		public EventReference OffSwitch;

		[Header("Canvas")]
		[Tooltip("開啟頁面時。")]
		public EventReference Open;

		[Tooltip("關閉頁面時。")]
		public EventReference Close;

		private static UISfxDefaults _instance;

		private static bool _hasTriedLoad;

		public static UISfxDefaults Instance
		{
			get
			{
				if (_hasTriedLoad)
				{
					return _instance;
				}
				_instance = Resources.Load<UISfxDefaults>("UISfxDefaults");
				_hasTriedLoad = true;
				return _instance;
			}
		}

		public bool TryGetSfx(string key, out EventReference eventRef)
		{
			switch (key)
			{
			case "OnSelect":
				eventRef = OnSelect;
				break;
			case "OnMove":
				eventRef = OnMove;
				break;
			case "OnPointerEnter":
				eventRef = OnPointerEnter;
				break;
			case "OnPointerDown":
				eventRef = OnPointerDown;
				break;
			case "OnPress":
				eventRef = OnPress;
				break;
			case "OnSwitch":
				eventRef = OnSwitch;
				break;
			case "OffSwitch":
				eventRef = OffSwitch;
				break;
			case "Open":
				eventRef = Open;
				break;
			case "Close":
				eventRef = Close;
				break;
			default:
				eventRef = default;
				return false;
			}
			return !eventRef.IsNull;
		}
	}
}
