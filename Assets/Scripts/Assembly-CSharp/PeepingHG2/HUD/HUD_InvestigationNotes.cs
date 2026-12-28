using System;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.HUD
{
	public class HUD_InvestigationNotes : LuXuan.UI.HUD
	{
		[SerializeField]
		private RectTransform _mainRectTrans;

		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _button;

		[SerializeField]
		private GameObject _gotNewOneTip;

		public Vector2 CenterPosition => _mainRectTrans.TransformPoint(_mainRectTrans.rect.center);

		public void SetButton(Action onClick)
		{
			_button.SetOnClickAction(onClick);
		}

		public void ShowGotNewOneTip(bool show)
		{
			if (_gotNewOneTip.activeSelf != show)
			{
				_gotNewOneTip.SetActive(show);
			}
		}
	}
}
