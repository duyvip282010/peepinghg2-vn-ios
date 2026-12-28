using System;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	public class PPTaskThumbnailView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _taskNameLocalizeEvent;

		[SerializeField]
		private LButton _selectButton;

		[Header("Style Setting")]
		[SerializeField]
		private GameObject _selectedIndicatorGameObject;

		[SerializeField]
		private GameObject _unreadMark;

		[SerializeField]
		private TextMeshProUGUI _taskNameText;

		[SerializeField]
		private Color txtColor_Default;

		[SerializeField]
		private Color txtColor_Selected;

		private PPTaskModel _taskData;

		private Action<PPTaskModel> _onSelectedCallback;

		public void Init(PPTaskModel taskData, Action<PPTaskModel> onSelectedCallback)
		{
			_taskData = taskData;
			_onSelectedCallback = onSelectedCallback;
			_taskNameLocalizeEvent.StringReference = _taskData.TaskCaption;
			_taskNameLocalizeEvent.RefreshString();
			bool flag = Singleton<PPMainApplication>.Instance.TaskManager.IsTaskRead(_taskData.ID);
			bool flag2 = Singleton<PPMainApplication>.Instance.TaskManager.IsTaskCompleted(_taskData.ID);
			_unreadMark?.SetActive(_taskData.IsStoryTask && !flag && !flag2);
			_selectedIndicatorGameObject?.SetActive(value: false);
		}

		public void HandleOnSelectClicked()
		{
			_onSelectedCallback?.Invoke(_taskData);
		}

		public PPTaskModel GetData()
		{
			return _taskData;
		}

		public void SetIsActive(bool isActive)
		{
			_selectedIndicatorGameObject?.SetActive(isActive);
			if (isActive)
			{
				_taskNameText.color = txtColor_Selected;
			}
			else
			{
				_taskNameText.color = txtColor_Default;
			}
		}
	}
}
