using System.Globalization;
using LuXuan.UI;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	public class PPSaveSelectionItemView : MonoBehaviour
	{
		[Header("Containers")]
		[SerializeField]
		private GameObject m_Container_Empty;

		[SerializeField]
		private GameObject m_Container_NotEmpty;

		[Header("Texts")]
		[SerializeField]
		private TextMeshProUGUI m_TitleText;

		[SerializeField]
		private TextMeshProUGUI m_NameText;

		[SerializeField]
		private LocalizeStringEvent m_WorkStateText;

		[SerializeField]
		private TextMeshProUGUI m_GoldText;

		[SerializeField]
		private TextMeshProUGUI m_PerformanceText;

		[SerializeField]
		private LocalizeStringEvent m_WeekdayText;

		[SerializeField]
		private LocalizeStringEvent m_TimeOfDayText;

		[SerializeField]
		private TextMeshProUGUI m_SaveTimeText;

		[SerializeField]
		private LButton m_DeleteButton;

		[Tooltip("右上角的存檔類型標示：只有自動存檔格顯示「自動」，手動格隱藏此物件。")]
		[SerializeField]
		private LocalizeStringEvent m_SlotTypeText;

		[Tooltip("整個存檔格的點擊按鈕。存檔模式下自動存檔格會被設為不可互動。")]
		[SerializeField]
		private LButton m_SelectButton;

		[Header("Localied Entries")]
		[SerializeField]
		private LocalizedString _workStateTraineeLocalized;

		[SerializeField]
		private LocalizedString _workStateStaffLocalized;

		[SerializeField]
		private LocalizedString _workStateManagerLocalized;

		[SerializeField]
		private LocalizedString _workStateBossLocalized;

		private int m_ProgressIndex;

		private IPPSaveSelectionItemViewDelegate m_Delegate;

		public void UpdateView(int index, int progressIndex, SavedRecordData_Game data, IPPSaveSelectionItemViewDelegate d, bool interactable = true, bool allowDelete = true)
		{
			m_ProgressIndex = progressIndex;
			m_Delegate = d;
			m_TitleText.text = $"# {index + 1}";
			UpdateSlotType(progressIndex);
			if (m_SelectButton != null)
			{
				m_SelectButton.interactable = interactable;
			}
			if (data != null)
			{
				m_Container_Empty.SetActive(value: false);
				m_Container_NotEmpty.SetActive(value: true);
				m_DeleteButton.gameObject.SetActive(allowDelete);
				m_NameText.text = data.PlayerName;
				UpdateWorkStates(data);
				m_GoldText.text = data.Gold.ToString();
				if (m_PerformanceText != null)
				{
					m_PerformanceText.text = data.WorkPerformance.ToString();
				}
				UpdateGameTime(data);
				m_SaveTimeText.text = data.SaveTime.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
			}
			else
			{
				m_Container_Empty.SetActive(value: true);
				m_Container_NotEmpty.SetActive(value: false);
				m_DeleteButton.gameObject.SetActive(value: false);
			}
		}

		public void HandleClick()
		{
			m_Delegate?.OnSaveSelectionItemViewClick(m_ProgressIndex);
		}

		public void HandleOnDeleteClick()
		{
			m_Delegate?.OnDeleteSave(m_ProgressIndex);
		}

		private void UpdateSlotType(int progressIndex)
		{
			if (!(m_SlotTypeText == null))
			{
				bool flag = progressIndex == 0;
				m_SlotTypeText.gameObject.SetActive(flag);
				if (flag)
				{
					m_SlotTypeText.StringReference = PPExtension.GetUILocalizedString("SaveSelectionMenu_Auto");
				}
			}
		}

		private void UpdateGameTime(SavedRecordData_Game data)
		{
			PPWeekday pPWeekday = (PPWeekday)data.WeekDay;
			if (pPWeekday < PPWeekday.Monday || pPWeekday > PPWeekday.Sunday)
			{
				pPWeekday = PPWeekday.Monday;
			}
			PPTimeOfDay pPTimeOfDay = (PPTimeOfDay)data.TimeOfDay;
			if (pPTimeOfDay < PPTimeOfDay.Morning || pPTimeOfDay > PPTimeOfDay.Night)
			{
				pPTimeOfDay = PPTimeOfDay.Morning;
			}
			if (m_WeekdayText != null)
			{
				m_WeekdayText.StringReference = PPExtension.GetUILocalizedString(pPWeekday.ToString());
			}
			if (m_TimeOfDayText != null)
			{
				m_TimeOfDayText.StringReference = PPExtension.GetUILocalizedString(pPTimeOfDay.ToString());
			}
		}

		private void UpdateWorkStates(SavedRecordData_Game data)
		{
			LocalizedString stringReference = (PPWorkState)data.WorkState switch
			{
				PPWorkState.Trainee => _workStateTraineeLocalized, 
				PPWorkState.Staff => _workStateStaffLocalized, 
				PPWorkState.Manager => _workStateManagerLocalized, 
				PPWorkState.Boss => _workStateBossLocalized, 
				_ => _workStateTraineeLocalized, 
			};
			m_WorkStateText.StringReference = stringReference;
		}
	}
}
