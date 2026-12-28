using System;
using LuXuan.UI;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPManualPageIndicator : MonoBehaviour
	{
		[SerializeField]
		private Animator _anim;

		[SerializeField]
		private TMP_Text _numberText;

		[SerializeField]
		private LToggle _toggle;

		private bool _isActive;

		public int PageIndex { get; private set; } = -1;

		public LToggle Toggle => _toggle;

		public event Action<PPManualPageIndicator> OnSelectedByUser;

		private void Awake()
		{
			if (_toggle != null)
			{
				_toggle.SetOnSwitchAction(HandleOnSwitch);
			}
		}

		private void OnEnable()
		{
			UpdateAnimator();
		}

		public void SetActiveState(bool isActive)
		{
			_isActive = isActive;
			if (isActiveAndEnabled)
			{
				UpdateAnimator();
			}
		}

		public void SetPageNumber(int pageNumber)
		{
			PageIndex = pageNumber - 1;
			if ((bool)_numberText)
			{
				_numberText.SetText(pageNumber.ToString());
			}
		}

		private void HandleOnSwitch(bool isOn)
		{
			if (isOn)
			{
				OnSelectedByUser?.Invoke(this);
			}
		}

		private void UpdateAnimator()
		{
			if ((bool)_anim)
			{
				_anim.SetBool("active", _isActive);
			}
		}
	}
}
