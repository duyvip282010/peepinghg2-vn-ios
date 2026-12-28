using Common.Utilities;
using PeepingHG2.Character;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPEnvironment_PlayerComputer_Mark : MonoBehaviour
	{
		[Header("條件設定")]
		[SerializeField]
		private PPConditionGroup m_Conditions = new PPConditionGroup();

		[SerializeField]
		private GameObject m_Mark;

		private PPComputerUnreadState m_UnreadState;

		private PPStoryManager m_StoryManager;

		private CharacterView_Protagonist m_PlayerView;

		public void Init()
		{
			Unsubscribe();
			m_UnreadState = Singleton<PPMainApplication>.Instance.ComputerUnreadState;
			m_StoryManager = Singleton<PPMainApplication>.Instance.StoryManager;
			m_PlayerView = Singleton<PPSceneFinder>.Instance.PlayerView;
			m_UnreadState.OnChanged += RefreshVisibility;
			m_StoryManager.OnStoryEventChanged += RefreshVisibility;
			m_StoryManager.OnConditionIdChanged += RefreshVisibility;
			if (m_PlayerView != null)
			{
				m_PlayerView.OnControllableChanged += HandleControllableChanged;
			}
			RefreshVisibility();
		}

		private void OnDestroy()
		{
			Unsubscribe();
		}

		private void Unsubscribe()
		{
			if (m_UnreadState != null)
			{
				m_UnreadState.OnChanged -= RefreshVisibility;
			}
			if (m_StoryManager != null)
			{
				m_StoryManager.OnStoryEventChanged -= RefreshVisibility;
				m_StoryManager.OnConditionIdChanged -= RefreshVisibility;
			}
			if (m_PlayerView != null)
			{
				m_PlayerView.OnControllableChanged -= HandleControllableChanged;
			}
		}

		private void HandleControllableChanged(bool isControllable)
		{
			RefreshVisibility();
		}

		private void RefreshVisibility()
		{
			if (m_UnreadState != null && !(m_Mark == null))
			{
				bool flag = m_Conditions.Evaluate(out var _);
				bool flag2 = m_PlayerView == null || m_PlayerView.IsControllable;
				bool active = (flag & flag2) && m_UnreadState.HasAny;
				m_Mark.SetActive(active);
			}
		}
	}
}
