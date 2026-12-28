using LuXuan.Localization;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.InvestigationNotes
{
	public class InvestigationNoteInfoGroupToggle : LToggle
	{
		[SerializeField]
		private InvestigationNoteInfoGroupType _groupType;

		[SerializeField]
		private LocalizedText_TextMeshProUGUI _text;

		[SerializeField]
		private LocalizedString _textString;

		[SerializeField]
		private GameObject _gotNewOneTip;

		private InvestigationNoteInfoGroup _data;

		public InvestigationNoteInfoGroupType GroupType => _groupType;

		public bool IsActived => gameObject.activeSelf;

		protected override void AwakeIfApplicationPlaying()
		{
			base.AwakeIfApplicationPlaying();
			ShowGotNewOneTip(show: false);
		}

		public void Activate(bool activate)
		{
			if (gameObject.activeSelf != activate)
			{
				gameObject.SetActive(activate);
			}
		}

		public void SetInteractable(bool interactable)
		{
			if (interactable != base.interactable)
			{
				base.interactable = interactable;
			}
		}

		public void SetData(InvestigationNoteInfoGroup data)
		{
			_data = data;
		}

		public InvestigationNoteInfoGroup GetData()
		{
			return _data;
		}

		public void SetText(LocalizedTextProperty text)
		{
			text.Text = _textString.GetLocalizedString();
			_text.SetTextProperties(text);
		}

		public void ShowGotNewOneTip(bool show)
		{
			if (_gotNewOneTip.activeSelf != show)
			{
				_gotNewOneTip.SetActive(show);
			}
		}

		public void CheckIfHaveAnyNewKeyword()
		{
			if (_data != null)
			{
				ShowGotNewOneTip(_data.HaveAnyNewKeyword());
			}
		}
	}
}
