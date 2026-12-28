using System;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.Messenger
{
	public class PPOptionBubbleView : MonoBehaviour
	{
		[SerializeField]
		private LButton _optionButton;

		[SerializeField]
		private TextMeshProUGUI _optionText;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		public void Init(PPMsgUnit optionData, Action<PPMsgUnit> onClick)
		{
			if (_canvasGroup != null)
			{
				_canvasGroup.alpha = 0f;
			}
			_optionText.text = Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.FormatLocalizedString(optionData.Content);
			_optionButton.OnClick += () =>
			{
				onClick?.Invoke(optionData);
			};
		}

		public async UniTask FadeIn(float duration)
		{
			if (!(_canvasGroup == null))
			{
				await _canvasGroup.DOFade(1f, duration).ToUniTask();
			}
		}

		public float GetPreferredHeight()
		{
			return LayoutUtility.GetPreferredHeight(GetComponent<RectTransform>());
		}
	}
}
