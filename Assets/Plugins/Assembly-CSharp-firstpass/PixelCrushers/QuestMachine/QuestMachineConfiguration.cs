using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestMachineConfiguration : MonoBehaviour
	{
		[Tooltip("Quest asset databases to load into memory.")]
		[SerializeField]
		private List<QuestDatabase> m_questDatabases;

		[Tooltip("Default quest dialogue UI.")]
		[SerializeField]
		[IQuestDialogueUIInspectorField]
		private UnityEngine.Object m_questDialogueUI;

		[Tooltip("Default quest journal UI.")]
		[SerializeField]
		[IQuestJournalUIInspectorField]
		private UnityEngine.Object m_questJournalUI;

		[Tooltip("Default quest alert UI.")]
		[SerializeField]
		[IQuestAlertUIInspectorField]
		private UnityEngine.Object m_questAlertUI;

		[Tooltip("Default quest HUD.")]
		[SerializeField]
		[IQuestHUDInspectorField]
		private UnityEngine.Object m_questHUD;

		[Tooltip("What to show in dialogue when quest givers only have completed quests.")]
		[SerializeField]
		private CompletedQuestGlobalDialogueMode m_completedQuestDialogueMode;

		[Tooltip("When saving and loading quests to JSON, format the output for readability over minimum size.")]
		[SerializeField]
		private bool m_prettyPrintJson;

		[Tooltip("Only allow one instance at a time.")]
		[SerializeField]
		private bool m_allowOnlyOneInstance = true;

		[Tooltip("In most cases, dialogue UI should be hidden on start.")]
		[SerializeField]
		private bool m_hideDialogueUIOnStart = true;

		[Tooltip("In most cases, journal UI should be hidden on start.")]
		[SerializeField]
		private bool m_hideJournalUIOnStart = true;

		[Tooltip("Set 'Show In Track HUD' false when quest is completed.")]
		[SerializeField]
		private bool m_untrackCompletedQuests = true;

		[Tooltip("Quest generation performance settings.")]
		[SerializeField]
		private QuestGeneratorSettings m_generatorSettings = new QuestGeneratorSettings();

		[Tooltip("Debug settings.")]
		[SerializeField]
		private QuestMachineConfigurationDebugSettings m_debugSettings = new QuestMachineConfigurationDebugSettings();

		public static bool isQuitting = false;

		private static QuestMachineConfiguration m_instance = null;

		private static List<QuestMachineConfiguration> m_instances = new List<QuestMachineConfiguration>();

		public List<QuestDatabase> questDatabases
		{
			get
			{
				return m_questDatabases;
			}
			set
			{
				m_questDatabases = value;
				RegisterQuestDatabases();
			}
		}

		public IQuestDialogueUI questDialogueUI
		{
			get
			{
				return m_questDialogueUI as IQuestDialogueUI;
			}
			set
			{
				m_questDialogueUI = value as UnityEngine.Object;
				if (instance == this)
				{
					QuestMachine.defaultQuestDialogueUI = value;
				}
			}
		}

		public IQuestJournalUI questJournalUI
		{
			get
			{
				return m_questJournalUI as IQuestJournalUI;
			}
			set
			{
				m_questJournalUI = value as UnityEngine.Object;
				if (instance == this)
				{
					QuestMachine.defaultQuestJournalUI = value;
				}
			}
		}

		public IQuestAlertUI questAlertUI
		{
			get
			{
				return m_questAlertUI as IQuestAlertUI;
			}
			set
			{
				m_questAlertUI = value as UnityEngine.Object;
				if (instance == this)
				{
					QuestMachine.defaultQuestAlertUI = value;
				}
			}
		}

		public IQuestHUD questHUD
		{
			get
			{
				return m_questHUD as IQuestHUD;
			}
			set
			{
				m_questHUD = value as UnityEngine.Object;
				if (instance == this)
				{
					QuestMachine.defaultQuestHUD = value;
				}
			}
		}

		public bool hideDialogueUIOnStart
		{
			get
			{
				return m_hideDialogueUIOnStart;
			}
			set
			{
				m_hideDialogueUIOnStart = value;
			}
		}

		public bool hideJournalUIOnStart
		{
			get
			{
				return m_hideJournalUIOnStart;
			}
			set
			{
				m_hideJournalUIOnStart = value;
			}
		}

		public bool untrackCompletedQuests
		{
			get
			{
				return m_untrackCompletedQuests;
			}
			set
			{
				m_untrackCompletedQuests = value;
			}
		}

		public CompletedQuestGlobalDialogueMode completedQuestDialogueMode
		{
			get
			{
				return m_completedQuestDialogueMode;
			}
			set
			{
				m_completedQuestDialogueMode = value;
			}
		}

		public bool prettyPrintJson
		{
			get
			{
				return m_prettyPrintJson;
			}
			set
			{
				m_prettyPrintJson = value;
				if (instance == this)
				{
					QuestMachine.prettyPrintJson = value;
				}
			}
		}

		public bool allowOnlyOneInstance
		{
			get
			{
				return m_allowOnlyOneInstance;
			}
			set
			{
				m_allowOnlyOneInstance = value;
			}
		}

		public QuestGeneratorSettings generatorSettings
		{
			get
			{
				return m_generatorSettings;
			}
			set
			{
				m_generatorSettings = value;
			}
		}

		public QuestMachineConfigurationDebugSettings debugSettings
		{
			get
			{
				return m_debugSettings;
			}
			set
			{
				m_debugSettings = value;
			}
		}

		public static QuestMachineConfiguration instance
		{
			get
			{
				if (m_instance == null)
				{
					m_instance = GameObjectUtility.FindFirstObjectByType<QuestMachineConfiguration>();
				}
				return m_instance;
			}
		}

		public event System.Action quitting = () =>
		{
		};

		private void Awake()
		{
			if (m_allowOnlyOneInstance && m_instance != null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			m_instance = this;
			QuestMachine.debug = debugSettings.debug;
			QuestMachine.allowExceptions = debugSettings.allowExceptions;
			RegisterQuestDatabases();
			AddInstance(this);
			HideUIs();
		}

		private void OnDestroy()
		{
			RemoveInstance(this);
		}

		private void AddInstance(QuestMachineConfiguration instance)
		{
			if (!(instance == null))
			{
				if (!m_instances.Contains(instance))
				{
					m_instances.Add(instance);
				}
				instance.SetAsPrimaryInstance();
			}
		}

		private void RemoveInstance(QuestMachineConfiguration instance)
		{
			if (!(instance == null))
			{
				m_instances.Remove(instance);
				m_instances.RemoveAll((QuestMachineConfiguration x) => x == null);
				if (instance == m_instance)
				{
					m_instance = ((m_instances.Count > 0) ? m_instances[m_instances.Count - 1] : null);
				}
			}
		}

		private void SetAsPrimaryInstance()
		{
			m_instance = this;
			QuestMachine.defaultQuestDialogueUI = questDialogueUI;
			QuestMachine.defaultQuestJournalUI = questJournalUI;
			QuestMachine.defaultQuestAlertUI = questAlertUI;
			QuestMachine.defaultQuestHUD = questHUD;
			QuestMachine.completedQuestDialogueMode = completedQuestDialogueMode;
			QuestMachine.prettyPrintJson = prettyPrintJson;
			QuestMachine.debug = debugSettings.debug;
			MessageSystem.debug = debugSettings.debugMessageSystem;
			MessageSystem.allowExceptions = debugSettings.allowMessageSystemExceptions;
			QuestGenerator.detailedDebug = debugSettings.debugQuestGenerator;
			QuestGenerator.maxSimultaneousPlanners = generatorSettings.maxSimultaneousPlanners;
			QuestGenerator.maxGoalActionChecksPerFrame = generatorSettings.maxGoalActionChecksPerFrame;
			QuestGenerator.maxStepsPerFrame = generatorSettings.maxStepsPerFrame;
			DomainType.SetPlayerDomainInstance(generatorSettings.defaultPlayerDomainType);
		}

		private void HideUIs()
		{
			if (hideDialogueUIOnStart && m_questDialogueUI is MonoBehaviour && (m_questDialogueUI as MonoBehaviour).gameObject.activeSelf)
			{
				(m_questDialogueUI as MonoBehaviour).gameObject.SetActive(value: false);
			}
			if (hideJournalUIOnStart && m_questJournalUI is MonoBehaviour && (m_questJournalUI as MonoBehaviour).gameObject.activeSelf)
			{
				(m_questJournalUI as MonoBehaviour).gameObject.SetActive(value: false);
			}
		}

		public void RegisterQuestDatabases()
		{
			if (questDatabases == null)
			{
				return;
			}
			for (int i = 0; i < questDatabases.Count; i++)
			{
				QuestDatabase questDatabase = questDatabases[i];
				if (!(questDatabase == null) && questDatabase.questAssets != null)
				{
					for (int j = 0; j < questDatabase.questAssets.Count; j++)
					{
						QuestMachine.RegisterQuestAsset(questDatabase.questAssets[j]);
					}
					for (int k = 0; k < questDatabase.images.Count; k++)
					{
						QuestMachine.RegisterImage(questDatabase.images[k]);
					}
				}
			}
		}

		private void OnApplicationQuit()
		{
			QuestMachine.debug = false;
			MessageSystem.debug = false;
			isQuitting = true;
			if (QuestMachine.allowExceptions)
			{
				quitting();
				return;
			}
			try
			{
				quitting();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}
	}
}
