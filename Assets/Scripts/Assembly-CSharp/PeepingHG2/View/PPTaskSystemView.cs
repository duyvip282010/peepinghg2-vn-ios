using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPTaskSystemView : CanvasOpenClose
	{
		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[Header("Basic Info")]
		[SerializeField]
		private TextMeshProUGUI _displayedName;

		[SerializeField]
		private LocalizeStringEvent _workStateLocalizeEvent;

		[SerializeField]
		private Slider _workPerformanceSlider;

		[SerializeField]
		private CanvasGroup _levelUpPopupCanvasGroup;

		[SerializeField]
		private LocalizeStringEvent _levelUpPopupLocalizeEvent;

		[Header("左側任務列表")]
		[SerializeField]
		private RectTransform _taskThumbnailContainer;

		[SerializeField]
		private PPTaskThumbnailView _taskThumbnailPrefab;

		[SerializeField]
		private PPTaskThumbnailView _purpleTaskThumbnailPrefab;

		[SerializeField]
		private PPTaskThumbnailView _yellowTaskThumbnailPrefab;

		[SerializeField]
		private GameObject _storyTaskSeparator;

		[SerializeField]
		private GameObject _dailyTaskSeparator;

		[SerializeField]
		private LocalizeStringEvent _minorTaskHeaderLabel;

		[SerializeField]
		private GameObject _completedTaskSeparator;

		[SerializeField]
		private bool _isHidingHeaderWhenEmpty = true;

		[Header("任務說明")]
		[SerializeField]
		private CanvasGroup _taskDetailsCanvasGroup;

		[SerializeField]
		private CanvasGroup _defaultCanvasGroup;

		[SerializeField]
		private LocalizeStringEvent _taskNameLocalizeEvent;

		[SerializeField]
		private LocalizeStringEvent _taskQuestionLocalizeEvent;

		[Header("任務說明_獎勵")]
		[SerializeField]
		private GameObject _goldRewardContainer;

		[SerializeField]
		private TextMeshProUGUI _goldRewardAmountText;

		[SerializeField]
		private GameObject _performanceRewardContainer;

		[SerializeField]
		private TextMeshProUGUI _performanceRewardAmountText;

		[Header("任務說明_互動欄位")]
		[SerializeField]
		private GameObject _answerBoxContainer;

		[SerializeField]
		private LButton _answerButton;

		[SerializeField]
		private LocalizeStringEvent _answerLocalizeEvent;

		[Tooltip("答案框的文字，需與 _answerLocalizeEvent 指向同一個物件（顯示關鍵字時會直接寫入，不經過本地化元件）")]
		[SerializeField]
		private TextMeshProUGUI _answerText;

		[SerializeField]
		private LButton _submitAnswerButton;

		[SerializeField]
		private GameObject _investigationBackground;

		[Tooltip("「數字鍵盤」類型的任務作答時彈出的鍵盤，與 NPC 電腦登入畫面共用同一個 prefab")]
		[SerializeField]
		private GameObject _numericKeypadViewPrefab;

		[Header("任務說明_行動指示")]
		[SerializeField]
		private GameObject _actionBoxContainer;

		[SerializeField]
		private GameObject _actionOngoingTextObject;

		[SerializeField]
		private GameObject _actionCompletedTextObject;

		[SerializeField]
		private LButton _actionRedeemButton;

		[Header("任務說明\uff3f任務完成")]
		[SerializeField]
		private GameObject _completedAnswerContainer;

		[Header("回答結果彈出視窗")]
		[SerializeField]
		private CanvasGroup _correctAnswerPopupCanvasGroup;

		[SerializeField]
		private LocalizeStringEvent _correctPopupTitleLocalizeEvent;

		[SerializeField]
		private CanvasGroup _incorrectAnswerPopupCanvasGroup;

		[Header("回答結果彈出視窗_獎勵")]
		[SerializeField]
		private GameObject _correctPopupGoldRewardContainer;

		[SerializeField]
		private TextMeshProUGUI _correctPopupGoldRewardAmountText;

		[SerializeField]
		private GameObject _correctPopupPerformanceRewardContainer;

		[SerializeField]
		private TextMeshProUGUI _correctPopupPerformanceRewardAmountText;

		[Header("Localization Patterns")]
		[SerializeField]
		private LocalizedString _defaultAnswerPrompt;

		[SerializeField]
		private LocalizedString _correctAnswerTitle;

		[SerializeField]
		private LocalizedString _actionCompletedTitle;

		[SerializeField]
		private LocalizedString _workStateTraineeLocalized;

		[SerializeField]
		private LocalizedString _workStateStaffLocalized;

		[SerializeField]
		private LocalizedString _workStateManagerLocalized;

		[SerializeField]
		private LocalizedString _workStateBossLocalized;

		[Header("Level Up Messages")]
		[SerializeField]
		private LocalizedString _levelUpMessageStaff;

		[SerializeField]
		private LocalizedString _levelUpMessageManager;

		[SerializeField]
		private LocalizedString _levelUpMessageBoss;

		private PPTaskManager _taskManager;

		private PPGameManager _gameManager;

		private List<PPTaskThumbnailView> _thumbnailInstances = new List<PPTaskThumbnailView>();

		private PPTaskModel _selectedTask;

		private string _selectedAnswerKey;

		private PPNumericKeypadView _numericKeypadView;

		private CancellationTokenSource _animationCts;

		private PPWorkState _preSubmissionWorkState;

		private int _preSubmissionPerformance;

		private bool _isPerformanceRewardPending;

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			_taskManager = Singleton<PPMainApplication>.Instance.TaskManager;
			_gameManager = Singleton<PPMainApplication>.Instance.GameManager;
			_taskManager.OnTasksUpdated += UpdateTaskListView;
			_investigationBackground.SetActive(value: false);
			_correctAnswerPopupCanvasGroup.gameObject.SetActive(value: false);
			_incorrectAnswerPopupCanvasGroup.gameObject.SetActive(value: false);
			_levelUpPopupCanvasGroup.gameObject.SetActive(value: false);
		}

		public async UniTask UpdateView()
		{
			_canvasGroup.alpha = 0f;
			UpdateTaskListView();
			UpdateWorkStateUI();
			await ShowDefaultState();
			_canvasGroup.DOFade(1f, 0.2f).ToUniTask().Forget();
		}

		public override void OnCancel()
		{
			Close();
			if (_taskManager != null)
			{
				_taskManager.OnTasksUpdated -= UpdateTaskListView;
			}
			_animationCts?.Cancel();
			_animationCts?.Dispose();
			_animationCts = null;
			UnityEngine.Object.Destroy(gameObject);
		}

		private void UpdateWorkStateUI()
		{
			if (_gameManager != null)
			{
				_displayedName.text = _gameManager.PlayerName;
				PPWorkState currentWorkState = _gameManager.CurrentWorkState;
				LocalizedString stringReference = currentWorkState switch
				{
					PPWorkState.Trainee => _workStateTraineeLocalized, 
					PPWorkState.Staff => _workStateStaffLocalized, 
					PPWorkState.Manager => _workStateManagerLocalized, 
					PPWorkState.Boss => _workStateBossLocalized, 
					_ => _workStateTraineeLocalized, 
				};
				_workStateLocalizeEvent.StringReference = stringReference;
				_workStateLocalizeEvent.RefreshString();
				_workPerformanceSlider.minValue = _gameManager.GameModel.GetRequiredPerformanceForState(currentWorkState);
				_workPerformanceSlider.maxValue = _gameManager.GameModel.GetRequiredPerformanceForNextState(currentWorkState);
				_workPerformanceSlider.value = _gameManager.CurrentWorkPerformance;
			}
		}

		private void ShowLevelUpPopup(PPWorkState newState)
		{
			LocalizedString stringReference = newState switch
			{
				PPWorkState.Staff => _levelUpMessageStaff, 
				PPWorkState.Manager => _levelUpMessageManager, 
				PPWorkState.Boss => _levelUpMessageBoss, 
				_ => _levelUpMessageStaff, 
			};
			_levelUpPopupLocalizeEvent.StringReference = stringReference;
			_levelUpPopupLocalizeEvent.RefreshString();
			ShowPopup(_levelUpPopupCanvasGroup);
		}

		private async UniTask AnimateWorkPerformanceUpdate()
		{
			_animationCts?.Cancel();
			_animationCts?.Dispose();
			_animationCts = new CancellationTokenSource();
			CancellationToken token = _animationCts.Token;
			int preSubmissionPerformance = _preSubmissionPerformance;
			int currentWorkPerformance = _gameManager.CurrentWorkPerformance;
			_workPerformanceSlider.value = preSubmissionPerformance;
			Tweener tweener = DOTween.To(() => _workPerformanceSlider.value, (float x) =>
			{
				_workPerformanceSlider.value = x;
			}, currentWorkPerformance, 1.5f).SetEase(Ease.OutCubic);
			await (Tween)tweener.OnUpdate(() =>
			{
				if (tweener != null && tweener.IsActive() && _workPerformanceSlider.value >= _workPerformanceSlider.maxValue)
				{
					UpdateWorkStateUI();
					if (_gameManager.CurrentWorkState == PPWorkState.Boss && _workPerformanceSlider.value >= _workPerformanceSlider.maxValue)
					{
						tweener.Kill();
					}
				}
			});
			try
			{
				await tweener.ToUniTask(TweenCancelBehaviour.Kill, token);
				if (!(this == null) && !token.IsCancellationRequested && _gameManager.CurrentWorkState != _preSubmissionWorkState)
				{
					ShowLevelUpPopup(_gameManager.CurrentWorkState);
				}
			}
			catch (OperationCanceledException)
			{
			}
			finally
			{
				if (this != null)
				{
					UpdateWorkStateUI();
					UpdateTaskListView();
				}
				_animationCts?.Dispose();
				_animationCts = null;
			}
		}

		private void UpdateTaskListView()
		{
			foreach (PPTaskThumbnailView thumbnailInstance in _thumbnailInstances)
			{
				if (thumbnailInstance != null)
				{
					UnityEngine.Object.Destroy(thumbnailInstance.gameObject);
				}
			}
			_thumbnailInstances.Clear();
			List<PPTaskModel> activeStoryTasks = _taskManager.GetActiveStoryTasks();
			List<PPTaskModel> tasks = activeStoryTasks.Where((PPTaskModel t) => !_taskManager.IsTaskCompleted(t)).ToList();
			List<PPTaskModel> tasks2 = activeStoryTasks.Where((PPTaskModel t) => _taskManager.IsTaskCompleted(t)).ToList();
			List<PPTaskModel> activeDailyTasks = _taskManager.GetActiveDailyTasks();
			ProcessSection(_storyTaskSeparator, tasks);
			ProcessSection(_dailyTaskSeparator, activeDailyTasks);
			if (_minorTaskHeaderLabel != null)
			{
				_minorTaskHeaderLabel.StringReference.Arguments = new object[2] { activeDailyTasks.Count, 5 };
				_minorTaskHeaderLabel.RefreshString();
			}
			ProcessSection(_completedTaskSeparator, tasks2);
		}

		private void ProcessSection(GameObject separator, List<PPTaskModel> tasks)
		{
			if (separator == null)
			{
				return;
			}
			bool flag = tasks.Count > 0 || !_isHidingHeaderWhenEmpty;
			separator.SetActive(flag);
			if (flag)
			{
				separator.transform.SetAsLastSibling();
			}
			foreach (PPTaskModel task in tasks)
			{
				PPTaskThumbnailView original = _taskThumbnailPrefab;
				if (!string.IsNullOrEmpty(task.Priority))
				{
					if (task.Priority.Equals("high", StringComparison.OrdinalIgnoreCase))
					{
						original = _purpleTaskThumbnailPrefab;
					}
					else if (task.Priority.Equals("medium", StringComparison.OrdinalIgnoreCase))
					{
						original = _yellowTaskThumbnailPrefab;
					}
				}
				PPTaskThumbnailView pPTaskThumbnailView = UnityEngine.Object.Instantiate(original, _taskThumbnailContainer);
				pPTaskThumbnailView.Init(task, OnTaskThumbnailSelected);
				pPTaskThumbnailView.transform.SetAsLastSibling();
				_thumbnailInstances.Add(pPTaskThumbnailView);
			}
		}

		public void ClearTaskSelection()
		{
			_selectedTask = null;
			_selectedAnswerKey = null;
			HideDetailsPanel().Forget();
			foreach (PPTaskThumbnailView thumbnailInstance in _thumbnailInstances)
			{
				if (thumbnailInstance != null)
				{
					thumbnailInstance.SetIsActive(isActive: false);
				}
			}
		}

		private void OnTaskThumbnailSelected(PPTaskModel task)
		{
			if (_selectedTask == task)
			{
				return;
			}
			bool flag = _selectedTask == null;
			_selectedTask = task;
			if (task.IsStoryTask)
			{
				_taskManager.MarkTaskAsRead(task.ID);
			}
			if (flag)
			{
				ShowTaskDetails(task, animatePanel: true);
			}
			else
			{
				ShowTaskDetails(task, animatePanel: false);
			}
			foreach (PPTaskThumbnailView thumbnailInstance in _thumbnailInstances)
			{
				thumbnailInstance.SetIsActive(thumbnailInstance.GetData() == task);
			}
		}

		private async UniTask ShowDefaultState()
		{
			_selectedTask = null;
			_selectedAnswerKey = null;
			await HideDetailsPanel();
		}

		private void ShowTaskDetails(PPTaskModel task, bool animatePanel)
		{
			_taskNameLocalizeEvent.StringReference = task.TaskCaption;
			_taskNameLocalizeEvent.RefreshString();
			_taskQuestionLocalizeEvent.StringReference = task.TaskDescription;
			_taskQuestionLocalizeEvent.RefreshString();
			_goldRewardContainer.SetActive(task.GoldAmount > 0);
			_performanceRewardContainer.SetActive(task.PerformanceAmount > 0);
			if (task.GoldAmount > 0)
			{
				_goldRewardAmountText.text = $"+{task.GoldAmount}";
			}
			if (task.PerformanceAmount > 0)
			{
				_performanceRewardAmountText.text = $"+{task.PerformanceAmount}";
			}
			_selectedAnswerKey = null;
			if (_taskManager.IsTaskCompleted(task))
			{
				_answerBoxContainer.SetActive(value: true);
				_actionBoxContainer.SetActive(value: false);
				_completedAnswerContainer.SetActive(value: true);
				_answerButton.gameObject.SetActive(value: false);
				_submitAnswerButton.gameObject.SetActive(value: false);
				if (task.ActionType == PPTaskAction.ActionInstruction && task.IsAnswerConditionId)
				{
					ShowAnswerPrompt(_actionCompletedTitle);
				}
				else if (task.ActionType == PPTaskAction.NumericKeypad)
				{
					ShowAnswerNumber(task.AnswerKey);
				}
				else
				{
					ShowAnswerKeyword(task.AnswerKey);
				}
			}
			else
			{
				_completedAnswerContainer.SetActive(value: false);
				ShowAnswerPrompt(_defaultAnswerPrompt);
				if (task.ActionType == PPTaskAction.KeywordCollection || task.ActionType == PPTaskAction.NumericKeypad)
				{
					_answerBoxContainer.SetActive(value: true);
					_actionBoxContainer.SetActive(value: false);
					_answerButton.gameObject.SetActive(value: true);
					_submitAnswerButton.gameObject.SetActive(value: true);
				}
				else
				{
					_answerBoxContainer.SetActive(value: false);
					_actionBoxContainer.SetActive(value: true);
					bool flag = _taskManager.IsActionTaskProgressCompleted(task);
					_actionOngoingTextObject.SetActive(!flag);
					_actionRedeemButton.gameObject.SetActive(flag);
					_actionCompletedTextObject.gameObject.SetActive(flag);
				}
			}
			if (animatePanel)
			{
				ShowDetailsPanel().Forget();
			}
		}

		private void OnAnswerSelected(string selectedKey)
		{
			_selectedAnswerKey = selectedKey;
			if (_selectedTask != null && _selectedTask.ActionType == PPTaskAction.NumericKeypad)
			{
				ShowAnswerNumber(_selectedAnswerKey);
			}
			else
			{
				ShowAnswerKeyword(_selectedAnswerKey);
			}
		}

		private void ShowAnswerPrompt(LocalizedString prompt)
		{
			_answerLocalizeEvent.StringReference = prompt;
			_answerLocalizeEvent.enabled = true;
			_answerLocalizeEvent.RefreshString();
		}

		private void ShowAnswerKeyword(string keywordKey)
		{
			_answerLocalizeEvent.enabled = false;
			_answerText.text = PPExtension.GetKeywordHighlightText(keywordKey);
		}

		private void ShowAnswerNumber(string input)
		{
			_answerLocalizeEvent.enabled = false;
			_answerText.text = input;
		}

		public void HandleOnRedeemActionRewardClick()
		{
			if (_selectedTask != null && _selectedTask.ActionType == PPTaskAction.ActionInstruction && !_taskManager.IsTaskCompleted(_selectedTask))
			{
				_isPerformanceRewardPending = _selectedTask.PerformanceAmount > 0;
				if (_isPerformanceRewardPending)
				{
					_preSubmissionWorkState = _gameManager.CurrentWorkState;
					_preSubmissionPerformance = _gameManager.CurrentWorkPerformance;
				}
				int goldAmount = _selectedTask.GoldAmount;
				int performanceAmount = _selectedTask.PerformanceAmount;
				_taskManager.RedeemActionTaskReward(_selectedTask);
				ShowDefaultState().Forget();
				_correctPopupTitleLocalizeEvent.StringReference = _actionCompletedTitle;
				_correctPopupTitleLocalizeEvent.RefreshString();
				_correctPopupGoldRewardContainer.SetActive(goldAmount > 0);
				_correctPopupPerformanceRewardContainer.SetActive(performanceAmount > 0);
				if (goldAmount > 0)
				{
					_correctPopupGoldRewardAmountText.text = $"+{goldAmount}";
				}
				if (performanceAmount > 0)
				{
					_correctPopupPerformanceRewardAmountText.text = $"+{performanceAmount}";
				}
				ShowPopup(_correctAnswerPopupCanvasGroup);
			}
		}

		public void HandleOnAnswerButtonClick()
		{
			if (_selectedTask == null || _taskManager.IsTaskCompleted(_selectedTask))
			{
				return;
			}
			if (_selectedTask.ActionType == PPTaskAction.NumericKeypad)
			{
				ShowNumericKeypad(_selectedTask);
				return;
			}
			_investigationBackground.SetActive(value: true);
			PPMenu.Instance.ShowInvestigationMenu(OnAnswerSelected, () =>
			{
				_investigationBackground.SetActive(value: false);
			});
		}

		private void ShowNumericKeypad(PPTaskModel task)
		{
			if (_numericKeypadView != null)
			{
				return;
			}
			if (_numericKeypadViewPrefab == null)
			{
				PPLog.Error("[PPTaskSystemView] 任務是數字鍵盤類型，但沒有指定數字鍵盤 prefab。", this);
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(_numericKeypadViewPrefab, transform);
			if (!gameObject.TryGetComponent<PPNumericKeypadView>(out var component))
			{
				PPLog.Error("[PPTaskSystemView] Prefab " + _numericKeypadViewPrefab.name + " 上找不到 PPNumericKeypadView。", _numericKeypadViewPrefab);
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			_numericKeypadView = component;
			_investigationBackground.SetActive(value: true);
			component.Initialize(_uILayerManager);
			component.SetupAsLiveInput((task.AnswerKey != null) ? task.AnswerKey.Length : 0, ShowAnswerNumber, (string input) =>
			{
				_numericKeypadView = null;
				_investigationBackground.SetActive(value: false);
				OnAnswerSelected(input);
			}, () =>
			{
				_numericKeypadView = null;
				_investigationBackground.SetActive(value: false);
				if (string.IsNullOrEmpty(_selectedAnswerKey))
				{
					ShowAnswerPrompt(_defaultAnswerPrompt);
				}
				else
				{
					ShowAnswerNumber(_selectedAnswerKey);
				}
			});
			component.Open();
		}

		public void HandleOnSubmitAnswerClick()
		{
			if (_selectedTask == null || string.IsNullOrEmpty(_selectedAnswerKey) || _taskManager.IsTaskCompleted(_selectedTask))
			{
				return;
			}
			_isPerformanceRewardPending = _selectedTask.PerformanceAmount > 0;
			if (_isPerformanceRewardPending)
			{
				_preSubmissionWorkState = _gameManager.CurrentWorkState;
				_preSubmissionPerformance = _gameManager.CurrentWorkPerformance;
			}
			int goldAmount = _selectedTask.GoldAmount;
			int performanceAmount = _selectedTask.PerformanceAmount;
			if (_taskManager.SubmitTaskAnswer(_selectedTask, _selectedAnswerKey))
			{
				ShowDefaultState().Forget();
				_correctPopupTitleLocalizeEvent.StringReference = _correctAnswerTitle;
				_correctPopupTitleLocalizeEvent.RefreshString();
				_correctPopupGoldRewardContainer.SetActive(goldAmount > 0);
				_correctPopupPerformanceRewardContainer.SetActive(performanceAmount > 0);
				if (goldAmount > 0)
				{
					_correctPopupGoldRewardAmountText.text = $"+{goldAmount}";
				}
				if (performanceAmount > 0)
				{
					_correctPopupPerformanceRewardAmountText.text = $"+{performanceAmount}";
				}
				ShowPopup(_correctAnswerPopupCanvasGroup);
			}
			else
			{
				ShowPopup(_incorrectAnswerPopupCanvasGroup);
			}
		}

		public void HandleOnCorrectPopupConfirmClick()
		{
			HidePopup(_correctAnswerPopupCanvasGroup);
			if (_isPerformanceRewardPending)
			{
				_isPerformanceRewardPending = false;
				AnimateWorkPerformanceUpdate().Forget();
			}
			else
			{
				UpdateTaskListView();
				UpdateWorkStateUI();
			}
		}

		public void HandleOnIncorrectPopupConfirmClick()
		{
			HidePopup(_incorrectAnswerPopupCanvasGroup);
			_selectedAnswerKey = null;
			ShowAnswerPrompt(_defaultAnswerPrompt);
		}

		public void HandleOnLevelUpConfirmClick()
		{
			HidePopup(_levelUpPopupCanvasGroup);
			UpdateWorkStateUI();
		}

		public void HandleOnCancelClick()
		{
			OnCancel();
		}

		public bool CheckUnreadStatus()
		{
			return _taskManager.CheckUnreadStatus();
		}

		private UniTask ShowDetailsPanel()
		{
			_taskDetailsCanvasGroup.interactable = true;
			_taskDetailsCanvasGroup.blocksRaycasts = true;
			_defaultCanvasGroup.alpha = 0f;
			return _taskDetailsCanvasGroup.DOFade(1f, 0.3f).ToUniTask();
		}

		private UniTask HideDetailsPanel()
		{
			_taskDetailsCanvasGroup.interactable = false;
			_taskDetailsCanvasGroup.blocksRaycasts = false;
			_taskDetailsCanvasGroup.alpha = 0f;
			return _defaultCanvasGroup.DOFade(1f, 0.3f).ToUniTask();
		}

		private void ShowPopup(CanvasGroup cg)
		{
			cg.gameObject.SetActive(value: true);
		}

		private void HidePopup(CanvasGroup cg)
		{
			cg.gameObject.SetActive(value: false);
		}
	}
}
