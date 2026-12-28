using Common.Utilities;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPAccessControlView_List : MonoBehaviour
	{
		[Header("主角刷卡紀錄（條件成立才顯示）")]
		[SerializeField]
		private string m_ConditionId_PlayerRow = "has_tried_enter_manager_room";

		[SerializeField]
		private PPAccessControlView_PlayerLogRow m_PlayerRow;

		[Tooltip("條件成立時打開的物件（0002 的一般底色）")]
		[SerializeField]
		private GameObject[] m_ShowWhenPlayerRow;

		[Tooltip("條件成立時關閉的物件（0002 的紅色警示底色）")]
		[SerializeField]
		private GameObject[] m_HideWhenPlayerRow;

		private IPPAccessControlView_ListDelegate m_Delegate;

		public void Init(IPPAccessControlView_ListDelegate d)
		{
			m_Delegate = d;
		}

		public void UpdateView()
		{
			bool flag = !string.IsNullOrEmpty(m_ConditionId_PlayerRow) && Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(m_ConditionId_PlayerRow);
			if (m_PlayerRow != null)
			{
				m_PlayerRow.gameObject.SetActive(flag);
				if (flag)
				{
					m_PlayerRow.Setup();
				}
			}
			SetActiveAll(m_ShowWhenPlayerRow, flag);
			SetActiveAll(m_HideWhenPlayerRow, !flag);
		}

		private static void SetActiveAll(GameObject[] targets, bool isActive)
		{
			if (targets == null)
			{
				return;
			}
			foreach (GameObject gameObject in targets)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(isActive);
				}
			}
		}

		public void HandleOnSettingButtonClicked()
		{
			m_Delegate.OnSettingButtonClicked();
		}
	}
}
