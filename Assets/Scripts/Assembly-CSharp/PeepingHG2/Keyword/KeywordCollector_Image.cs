using System;
using LuXuan.Localization;
using LuXuan.UI;
using R3;
using R3.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.Keyword
{
	public class KeywordCollector_Image : Selectable_LuXuan, IPointerClickHandler, IEventSystemHandler, IKeywordCollectable
	{
		[SerializeField]
		private string[] _keywords;

		[SerializeField]
		private LocalizedTextField _collectEffectText;

		[SerializeField]
		private float _collectEffectFontSize = 30f;

		private KeywordCollectableCondition _isCollectable;

		public event Action<string, KeywordCollectedEffectDto> OnKeywordCollected;

		protected override void Start()
		{
			this.UpdateAsObservable().Subscribe((Unit _) =>
			{
				EvaluateInteractable();
			});
		}

		public void SetCollectableCondition(KeywordCollectableCondition condition)
		{
			_isCollectable = condition;
		}

		public void CollectAllKeywords()
		{
			KeywordCollectedEffectDto arg = new KeywordCollectedEffectDto
			{
				LocalizedTextProperty = new LocalizedTextProperty(_collectEffectText.GetLocalizedString(), null),
				TextSettingKey = _collectEffectText.TextSettingKey,
				FontSize = _collectEffectFontSize,
				UseMouseAsStartPosition = true
			};
			string[] keywords = _keywords;
			foreach (string arg2 in keywords)
			{
				OnKeywordCollected?.Invoke(arg2, arg);
			}
		}

		private bool ContainAllKeywords()
		{
			if (_isCollectable == null)
			{
				return false;
			}
			string[] keywords = _keywords;
			foreach (string keyword in keywords)
			{
				if (!_isCollectable(keyword))
				{
					return false;
				}
			}
			return true;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (IsActive() && IsInteractable() && eventData.button == PointerEventData.InputButton.Left && !ContainAllKeywords())
			{
				CollectAllKeywords();
				if (interactable)
				{
					interactable = false;
				}
			}
		}

		private void EvaluateInteractable()
		{
			if (!ContainAllKeywords())
			{
				if (!interactable)
				{
					interactable = true;
				}
			}
			else if (interactable)
			{
				interactable = false;
			}
		}
	}
}
