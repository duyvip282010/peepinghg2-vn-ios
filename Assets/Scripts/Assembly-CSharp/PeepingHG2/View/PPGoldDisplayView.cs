using System;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPGoldDisplayView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _goldText;

		private void OnEnable()
		{
			if (_goldText == null)
			{
				PPLog.Error("[PPGoldDisplayView] Gold Text (TextMeshProUGUI) is not assigned. Please assign it in the Inspector.", this);
			}
			else if (Singleton<PPMainApplication>.Instance != null && Singleton<PPMainApplication>.Instance.GameManager != null)
			{
				Initialize();
			}
		}

		private void OnDisable()
		{
			if (Singleton<PPMainApplication>.Instance != null && Singleton<PPMainApplication>.Instance.GameManager != null)
			{
				PPGameModel gameModel = Singleton<PPMainApplication>.Instance.GameManager.GameModel;
				gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Remove(gameModel.OnGoldChanged, new PPSimpleEvent(UpdateGoldDisplay));
			}
		}

		private void Initialize()
		{
			if (Singleton<PPMainApplication>.Instance == null || Singleton<PPMainApplication>.Instance.GameManager == null)
			{
				PPLog.Error("[PPGoldDisplayView] Initialization failed because GameManager is still not available.", this);
				return;
			}
			UpdateGoldDisplay();
			PPGameModel gameModel = Singleton<PPMainApplication>.Instance.GameManager.GameModel;
			gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Combine(gameModel.OnGoldChanged, new PPSimpleEvent(UpdateGoldDisplay));
		}

		private void UpdateGoldDisplay()
		{
			if (_goldText == null)
			{
				PPLog.Error("[PPGoldDisplayView] _goldText is null in UpdateGoldDisplay. Cannot update text.", this);
				return;
			}
			int currentGold = Singleton<PPMainApplication>.Instance.GameManager.CurrentGold;
			_goldText.text = currentGold.ToString();
		}
	}
}
