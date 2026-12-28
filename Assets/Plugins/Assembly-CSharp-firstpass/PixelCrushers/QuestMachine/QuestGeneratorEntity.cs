using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(QuestListContainer))]
	public class QuestGeneratorEntity : QuestEntity
	{
		public delegate void UpdateWorldModelDelegate(WorldModel worldModel);

		[Tooltip("Organize quests in this group. Leave blank for no group.")]
		[SerializeField]
		private StringField m_questGroup = new StringField();

		[Tooltip("The domain type where this quest giver is located.")]
		[SerializeField]
		private DomainType m_domainType;

		[Tooltip("The domains that this quest giver observes.")]
		[SerializeField]
		private QuestDomain[] m_domains = new QuestDomain[0];

		[Tooltip("Don't generate quests about entities that are already in quests in Quest Journals.")]
		[SerializeField]
		private bool m_excludeEntitiesInQuestJournals;

		[Tooltip("Require the quester to speak to the quest giver to finish the quest.")]
		[SerializeField]
		private bool m_requireReturnToComplete = true;

		[Tooltip("Allow generated quests to be abandoned.")]
		[SerializeField]
		private bool m_generateAbandonableQuests;

		[SerializeField]
		private UrgentFactSelectionMode m_goalSelectionMode = new UrgentFactSelectionMode(UrgentFactionSelectionCriterion.SameAsGlobalSetting, 1);

		[Tooltip("The UI content to show above the list of rewards offered for a quest.")]
		[SerializeField]
		private BasicUIContent m_rewardsUIContents = new BasicUIContent();

		[SerializeField]
		private List<RewardSystem> m_rewardSystems = new List<RewardSystem>();

		[Tooltip("Generate a quest on start. Note: Will only generate one quest on start. To generate additional, call GenerateQuest() method.")]
		[SerializeField]
		private bool m_generateQuestOnStart;

		[Tooltip("Generate a quest only if the quest list is smaller than this.")]
		[SerializeField]
		private int m_maxQuestsToGenerate = 1;

		[NonSerialized]
		private QuestListContainer m_questListContainer;

		private bool m_isGenerating;

		public StringField questGroup
		{
			get
			{
				return m_questGroup;
			}
			set
			{
				m_questGroup = value;
			}
		}

		public DomainType domainType
		{
			get
			{
				return m_domainType;
			}
			set
			{
				m_domainType = value;
			}
		}

		public bool excludeEntitiesInQuestJournals
		{
			get
			{
				return m_excludeEntitiesInQuestJournals;
			}
			set
			{
				m_excludeEntitiesInQuestJournals = value;
			}
		}

		public bool requireReturnToComplete
		{
			get
			{
				return m_requireReturnToComplete;
			}
			set
			{
				m_requireReturnToComplete = value;
			}
		}

		public bool generateAbandonableQuests
		{
			get
			{
				return m_generateAbandonableQuests;
			}
			set
			{
				m_generateAbandonableQuests = value;
			}
		}

		public QuestDomain[] domains
		{
			get
			{
				return m_domains;
			}
			set
			{
				m_domains = value;
			}
		}

		public UrgentFactSelectionMode goalSelectionMode
		{
			get
			{
				return m_goalSelectionMode;
			}
			set
			{
				m_goalSelectionMode = value;
			}
		}

		public BasicUIContent rewardsUIContents
		{
			get
			{
				return m_rewardsUIContents;
			}
			set
			{
				m_rewardsUIContents = value;
			}
		}

		public List<RewardSystem> rewardSystems
		{
			get
			{
				return m_rewardSystems;
			}
			set
			{
				m_rewardSystems = value;
			}
		}

		public bool generateQuestOnStart
		{
			get
			{
				return m_generateQuestOnStart;
			}
			set
			{
				m_generateQuestOnStart = value;
			}
		}

		public int maxQuestsToGenerate
		{
			get
			{
				return m_maxQuestsToGenerate;
			}
			set
			{
				m_maxQuestsToGenerate = value;
			}
		}

		public QuestListContainer questListContainer
		{
			get
			{
				return m_questListContainer;
			}
			set
			{
				m_questListContainer = value;
			}
		}

		public QuestGenerator questGenerator { get; private set; }

		public bool isGenerating
		{
			get
			{
				return m_isGenerating;
			}
			protected set
			{
				m_isGenerating = value;
			}
		}

		public event UpdateWorldModelDelegate updateWorldModel = delegate
		{
		};

		public event GeneratedQuestDelegate generatedQuest = delegate
		{
		};

		public override void Awake()
		{
			questGenerator = new QuestGenerator();
			questListContainer = GetComponent<QuestListContainer>();
			RecordRewardSystems();
		}

		public virtual void Start()
		{
			StartCoroutine(GenerateQuestOnStart());
		}

		protected IEnumerator GenerateQuestOnStart()
		{
			yield return null;
			yield return null;
			if (generateQuestOnStart)
			{
				GenerateQuest();
			}
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			if (questGenerator != null)
			{
				questGenerator.CancelGeneration();
			}
		}

		public void RecordRewardSystems()
		{
			RewardSystem[] componentsInChildren = GetComponentsInChildren<RewardSystem>();
			foreach (RewardSystem rewardSystem in componentsInChildren)
			{
				if (!rewardSystems.Contains(rewardSystem) && rewardSystem.enabled)
				{
					rewardSystems.Add(rewardSystem);
				}
			}
		}

		public int GetGeneratedQuestCount()
		{
			int num = 0;
			if (questListContainer == null || questListContainer.questList == null)
			{
				return 0;
			}
			for (int i = 0; i < questListContainer.questList.Count; i++)
			{
				Quest quest = questListContainer.questList[i];
				if (quest != null && quest.isProcedurallyGenerated)
				{
					num++;
				}
			}
			return num;
		}

		public virtual void GenerateQuest()
		{
			if (!m_isGenerating && !(questListContainer == null) && questListContainer.questList != null && GetGeneratedQuestCount() < maxQuestsToGenerate)
			{
				WorldModel worldModel = BuildWorldModel();
				questGenerator.GenerateQuest(this, questGroup, domainType, worldModel, requireReturnToComplete, rewardsUIContents.contentList, rewardSystems, GetExistingQuests(), OnGeneratedQuest, goalSelectionMode, generateAbandonableQuests);
				m_isGenerating = true;
			}
		}

		protected virtual List<Quest> GetExistingQuests()
		{
			List<Quest> list = questListContainer.questList;
			if (excludeEntitiesInQuestJournals)
			{
				list = new List<Quest>(questListContainer.questList);
				foreach (IdentifiableQuestListContainer value in QuestMachine.GetAllQuestListContainers().Values)
				{
					if (value != null && value != questListContainer && value is QuestJournal)
					{
						list.AddRange(value.questList);
					}
				}
			}
			return list;
		}

		protected virtual void OnGeneratedQuest(Quest quest)
		{
			m_isGenerating = false;
			if (quest != null)
			{
				if (GetGeneratedQuestCount() < maxQuestsToGenerate)
				{
					GetComponent<QuestGiver>().AddQuest(quest);
					generatedQuest(quest);
				}
				else
				{
					Quest.DestroyInstance(quest);
				}
			}
		}

		public virtual WorldModel BuildWorldModel()
		{
			WorldModel worldModel = BuildWorldModelFromDomains();
			updateWorldModel(worldModel);
			return worldModel;
		}

		public virtual WorldModel BuildWorldModelFromDomains()
		{
			WorldModel worldModel = new WorldModel(new Fact(domainType, entityType, 1));
			if (domains != null)
			{
				for (int i = 0; i < domains.Length; i++)
				{
					QuestDomain questDomain = domains[i];
					if (questDomain != null)
					{
						questDomain.AddEntitiesToWorldModel(worldModel);
					}
				}
			}
			return worldModel;
		}

		public virtual void StartDialogueWithPlayer()
		{
			StartDialogue(GameObject.FindWithTag("Player"));
		}

		public virtual void StartDialogue(GameObject player)
		{
			if (!(player == null))
			{
				StartCoroutine(GenerateQuestThenTalk(player));
			}
		}

		protected IEnumerator GenerateQuestThenTalk(GameObject player)
		{
			if (player == null)
			{
				yield break;
			}
			QuestJournal componentInChildren = player.GetComponentInChildren<QuestJournal>();
			QuestGiver questGiver = GetComponent<QuestGiver>();
			if (questGiver == null || componentInChildren == null)
			{
				yield break;
			}
			if (questGiver.questList.Count == 0 && !IsMyQuestActive(componentInChildren))
			{
				GenerateQuest();
				float maxTime = Time.time + 1f;
				while (questGiver.questList.Count == 0 && Time.time < maxTime)
				{
					yield return null;
				}
			}
			questGiver.StartDialogue(player);
		}

		public virtual bool IsMyQuestActive(QuestJournal questJournal)
		{
			QuestGiver questGiver = GetComponent<QuestGiver>();
			if (questGiver == null || questJournal == null)
			{
				return false;
			}
			return questJournal.questList.Find((Quest quest) => quest.GetState() == QuestState.Active && quest.questGiverID == questGiver.id) != null;
		}
	}
}
