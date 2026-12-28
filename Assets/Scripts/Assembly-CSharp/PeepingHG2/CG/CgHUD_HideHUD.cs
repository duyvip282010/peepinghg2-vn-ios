using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.CG
{
	public class CgHUD_HideHUD : LuXuan.UI.HUD
	{
		private IHUDController _hudController;

		[SerializeField]
		private LToggle _toggle;

		[Tooltip("要隱藏的 HUD，輸入該 HUD 的 ID。")]
		[SerializeField]
		private string[] _hideHUDIds = new string[0];

		public void SetHUDController(IHUDController hudController)
		{
			_hudController = hudController;
			_toggle.SetOnSwitchAction(OnToggleSwitch);
		}

		private void OnToggleSwitch(bool isOn)
		{
			if (isOn)
			{
				_hudController.Show(instant: false, _hideHUDIds);
			}
			else
			{
				_hudController.Hide(instant: false, _hideHUDIds);
			}
		}
	}
}
