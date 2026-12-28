using UnityEngine;
using VContainer;

namespace LuXuan.Checker
{
	public class UniversalChecker_Mono : MonoBehaviour
	{
		[Tooltip("接聽者的群組，可以接聽複數個事件後，在事件觸發時執行檢查。")]
		[SerializeField]
		private ListenerGroup _listenerGroup;

		[Tooltip("檢查器條件的群組，會檢查完條件後，再通知所有 actions 要如何執行。")]
		[SerializeField]
		private CheckerConditionGroup _conditionGroup;

		[Tooltip("檢查器行為的群組，會根據 conditionGroup 檢查完的狀態決定如何執行這邊的行為。也可以不設置並單純檢查條件後另外用 Check() 的回傳值來執行其他事。")]
		[SerializeField]
		private CheckerActionGroup _actionGroup;

		protected virtual void OnEnable()
		{
			_listenerGroup.RegisterEvents(OnListenerCallback);
		}

		protected virtual void OnDisable()
		{
			_listenerGroup.UnregisterEvents(OnListenerCallback);
		}

		public void InjectGroup(IObjectResolver container)
		{
			_listenerGroup.InjectListeners(container);
			_conditionGroup.InjectConditions(container);
			_actionGroup.InjectActions(container);
		}

		private void OnListenerCallback()
		{
			Check();
		}

		public bool Check()
		{
			bool flag = _conditionGroup.Check();
			if (flag)
			{
				CheckerActionGroup actionGroup = _actionGroup;
				if (actionGroup != null)
				{
					actionGroup.OnMeetCondition();
					return flag;
				}
				return flag;
			}
			CheckerActionGroup actionGroup2 = _actionGroup;
			if (actionGroup2 != null)
			{
				actionGroup2.OnNotMeetCondition();
				return flag;
			}
			return flag;
		}

		public void CheckVoid()
		{
			Check();
		}
	}
}
