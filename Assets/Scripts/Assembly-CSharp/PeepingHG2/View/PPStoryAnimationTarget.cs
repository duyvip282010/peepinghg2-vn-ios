using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPStoryAnimationTarget : MonoBehaviour
	{
		[Header("劇情動畫目標設定")]
		[SerializeField]
		private string m_TargetId;

		[SerializeField]
		private Animator m_Animator;

		private static readonly Dictionary<string, PPStoryAnimationTarget> s_Registry = new Dictionary<string, PPStoryAnimationTarget>();

		private void OnEnable()
		{
			if (string.IsNullOrEmpty(m_TargetId))
			{
				PPLog.Warning("[PPStoryAnimationTarget] " + name + " 沒有設定 TargetId，不會被註冊");
				return;
			}
			if (s_Registry.TryGetValue(m_TargetId, out var value) && value != this && value != null)
			{
				PPLog.Warning("[PPStoryAnimationTarget] TargetId 重複：" + m_TargetId + "（" + value.name + " 與 " + name + "），以後註冊的為準");
			}
			s_Registry[m_TargetId] = this;
		}

		private void OnDisable()
		{
			if (!string.IsNullOrEmpty(m_TargetId) && s_Registry.TryGetValue(m_TargetId, out var value) && value == this)
			{
				s_Registry.Remove(m_TargetId);
			}
		}

		public static bool TryPlay(string targetId, string triggerName)
		{
			if (!s_Registry.TryGetValue(targetId, out var value) || value == null)
			{
				return false;
			}
			if (value.m_Animator == null)
			{
				PPLog.Warning("[PPStoryAnimationTarget] " + value.name + " 沒有設定 Animator，無法播放 trigger: " + triggerName);
				return false;
			}
			value.m_Animator.SetTrigger(triggerName);
			return true;
		}
	}
}
