using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPageView_ElevatorHackTargetItem : MonoBehaviour
	{
		[SerializeField]
		[ParamLabel("角色 id（IoriSato／RinNakano／HimariKimura／AnnShimizu）")]
		private string m_ActorId;

		[SerializeField]
		[ParamLabel("選取用的切換鈕")]
		private LToggle m_Toggle;

		[Space]
		[SerializeField]
		[ParamLabel("H 樹名稱（一般）")]
		private string m_StoryId;

		[SerializeField]
		[ParamLabel("H 樹名稱（量子模式／分身差分）")]
		private string m_QuantumStoryId;

		public string ActorId => m_ActorId;

		public LToggle Toggle => m_Toggle;

		public string GetStoryId(bool isQuantumMode)
		{
			if (isQuantumMode && !string.IsNullOrEmpty(m_QuantumStoryId))
			{
				return m_QuantumStoryId;
			}
			return m_StoryId;
		}
	}
}
