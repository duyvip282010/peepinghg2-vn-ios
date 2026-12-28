using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PeepingHG2.GameConfiguration
{
	[RequireComponent(typeof(TMP_Dropdown))]
	public class Dropdown_Resolution : MonoBehaviour
	{
		private TMP_Dropdown _Dropdown;

		public TMP_Dropdown Dropdown
		{
			get
			{
				if (_Dropdown == null)
				{
					_Dropdown = GetComponent<TMP_Dropdown>();
				}
				return _Dropdown;
			}
		}

		private Resolution[] Resolutions { get; set; } = new Resolution[10]
		{
			new Resolution
			{
				width = 960,
				height = 540
			},
			new Resolution
			{
				width = 1024,
				height = 576
			},
			new Resolution
			{
				width = 1280,
				height = 720
			},
			new Resolution
			{
				width = 1360,
				height = 768
			},
			new Resolution
			{
				width = 1366,
				height = 768
			},
			new Resolution
			{
				width = 1600,
				height = 900
			},
			new Resolution
			{
				width = 1920,
				height = 1080
			},
			new Resolution
			{
				width = 2048,
				height = 1152
			},
			new Resolution
			{
				width = 2560,
				height = 1440
			},
			new Resolution
			{
				width = 3840,
				height = 2160
			}
		};

		public Resolution MaxResolution => Screen.resolutions[Screen.resolutions.Length - 1];

		private List<Resolution> SupportedResolutions { get; set; } = new List<Resolution>();

		protected void OnEnable()
		{
			Dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
		}

		protected void OnDisable()
		{
			Dropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
		}

		public void Initialize()
		{
			Dropdown.ClearOptions();
			SupportedResolutions.Clear();
			int valueWithoutNotify = 0;
			for (int i = 0; i < Resolutions.Length; i++)
			{
				Resolution item = Resolutions[i];
				if (item.width <= MaxResolution.width && item.height <= MaxResolution.height)
				{
					SupportedResolutions.Add(item);
					Dropdown.options.Add(new TMP_Dropdown.OptionData($"{item.width} x {item.height}"));
					if (item.width == Screen.width && item.height == Screen.height)
					{
						valueWithoutNotify = SupportedResolutions.Count - 1;
					}
				}
			}
			Dropdown.SetValueWithoutNotify(valueWithoutNotify);
			Dropdown.RefreshShownValue();
		}

		public void OnDropdownValueChanged(int index)
		{
			Resolution resolution = SupportedResolutions[index];
			Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
		}
	}
}
