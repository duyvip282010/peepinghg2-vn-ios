using Common.Utilities;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem;
using LuXuan.UI;
using NodeCanvas.DialogueTrees;
using PeepingHG2.Manager;
using PeepingHG2.Messenger;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPageView_TutorialComputer : PPPageViewBase
	{
		[ParamLabel("電腦主人")]
		[SerializeField]
		private DialogueActorId _ownerID;

		[Space]
		[Header("頁面")]
		[ParamLabel("業績系統")]
		[SerializeField]
		private GameObject _taskSystemView;

		[ParamLabel("聊天室")]
		[SerializeField]
		private GameObject _messengerView;

		[ParamLabel("瀏覽器")]
		[SerializeField]
		private GameObject _browserView;

		[ParamLabel("子視窗生成位置")]
		[Tooltip("留空＝生在頁面 root。指定時要放在 root 最後一個子物件（子頁沒有自己的 Canvas，靠階層順序蓋過桌面）。")]
		[SerializeField]
		private RectTransform m_SubViewRoot;

		[Space]
		[SerializeField]
		[ParamLabel("需要完成的條件ID")]
		private string m_NeedFinishConditionId;

		[SerializeField]
		[ParamLabel("需要完成的任務 key_caption")]
		private string m_NeedFinishTaskId;

		[SerializeField]
		[ParamLabel("完成任務後的條件")]
		private string m_FinishConditionId;

		[SerializeField]
		[ParamLabel("需要完成的任務對話")]
		private DialogueTree m_NeedFinishTaskDialogue;

		[SerializeField]
		[ParamLabel("需要完成的條件對話")]
		private DialogueTree m_NeedFinishMsgDialogue;

		[SerializeField]
		[ParamLabel("完成任務後的劇情")]
		private string m_FinishComputerEventId;

		protected override bool LocksPlayerControl => true;

		public void UpdateView()
		{
		}

		private T CreateCanvasView<T>(GameObject prefab) where T : CanvasOpenClose
		{
			GameObject gameObject = Object.Instantiate(prefab, (m_SubViewRoot != null) ? m_SubViewRoot : transform);
			if (!gameObject.TryGetComponent<T>(out var component))
			{
				PPLog.Error("[PPPageView_Computer] Prefab " + prefab.name + " does not contain required component " + typeof(T).Name + ".", prefab);
				Object.Destroy(gameObject);
				return null;
			}
			component.Initialize(_uILayerManager);
			return component;
		}

		public void HandleOnPerformanceClick()
		{
			PPTaskSystemView pPTaskSystemView = CreateCanvasView<PPTaskSystemView>(_taskSystemView);
			pPTaskSystemView.UpdateView().Forget();
			pPTaskSystemView.Open();
			PPMenu.Instance?.TryShowTutorial("performance");
		}

		public void HandleOnMessengerClick()
		{
			PPMessengerView pPMessengerView = CreateCanvasView<PPMessengerView>(_messengerView);
			pPMessengerView.UpdateView(_ownerID);
			pPMessengerView.Open();
			PPMenu.Instance?.TryShowTutorial("messenger");
		}

		public void HandleOnBrowserClick()
		{
			CreateCanvasView<PPBrowserView>(_browserView).Open();
			PPMenu.Instance?.TryShowTutorial("browser");
		}

		public void HandleCloseClick()
		{
			OnCancel();
		}

		public override void OnCancel()
		{
			if (!Singleton<PPMainApplication>.Instance.TaskManager.IsTaskCompleted(m_NeedFinishTaskId))
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(m_NeedFinishTaskDialogue.name);
				return;
			}
			if (!Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(m_NeedFinishConditionId))
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(m_NeedFinishMsgDialogue.name);
				return;
			}
			Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId(m_FinishConditionId);
			Singleton<PPMainApplication>.Instance.TriggerStoryByDialogueId(m_FinishComputerEventId);
			Singleton<PPMainApplication>.Instance.GameTimeManager.JumpToTimeOfDay(PPTimeOfDay.Afternoon);
			base.OnCancel();
		}
	}
}
