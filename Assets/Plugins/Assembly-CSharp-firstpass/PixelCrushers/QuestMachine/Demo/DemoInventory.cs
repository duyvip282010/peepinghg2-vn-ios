using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.QuestMachine.Demo
{
	public class DemoInventory : Saver, IMessageHandler
	{
		public enum ItemType
		{
			Carrot = 0,
			Wand = 1,
			Coin = 2
		}

		[Serializable]
		public class Slot
		{
			public Button itemButton;

			public Text countText;

			public Text useText;

			public int count;

			public int maxCount = 1;

			public bool usable;
		}

		[Serializable]
		public class SaveData
		{
			public int carrots;

			public int wands;

			public int coins;
		}

		public Slot[] slots;

		public GameObject wandBarrel;

		public EntityType wandEntityType;

		public DomainType playerInventoryDomainType;

		public static int CarrotSlot => 0;

		public static int WandSlot => 1;

		public static int CoinSlot => 2;

		public int usingIndex { get; private set; }

		public override void Awake()
		{
			base.Awake();
			usingIndex = -1;
		}

		public override void Start()
		{
			base.Start();
			QuestGeneratorEntity[] array = GameObjectUtility.FindObjectsByType<QuestGeneratorEntity>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].updateWorldModel += OnUpdateWorldModel;
			}
		}

		public override void OnEnable()
		{
			base.OnEnable();
			ListenForMessages();
		}

		public override void OnDisable()
		{
			base.OnDisable();
			MessageSystem.RemoveListener(this);
		}

		public void AddItem(int index)
		{
			ModifyItemCount(index, 1);
		}

		public void RemoveItem(int index)
		{
			ModifyItemCount(index, -1);
		}

		public void ModifyItemCount(int index, int delta)
		{
			SetItemCount(index, GetItemCount(index) + delta);
		}

		public void SetItemCount(int index, int count)
		{
			Slot slot = GetSlot(index);
			if (slot != null)
			{
				slot.count = Mathf.Clamp(count, 0, slot.maxCount);
				slot.itemButton.GetComponent<Image>().enabled = slot.count > 0;
				slot.itemButton.interactable = slot.usable && slot.count > 0;
				slot.countText.enabled = slot.count > 1;
				slot.countText.text = slot.count.ToString();
			}
		}

		public int GetItemCount(int index)
		{
			return GetSlot(index)?.count ?? 0;
		}

		public void UseItem(int index)
		{
			Slot slot = GetSlot(index);
			if (slot != null)
			{
				bool flag = usingIndex != index;
				slot.useText.enabled = flag;
				usingIndex = (flag ? index : (-1));
			}
		}

		private Slot GetSlot(int index)
		{
			if (0 > index || index >= slots.Length)
			{
				return null;
			}
			return slots[index];
		}

		private void OnUpdateWorldModel(WorldModel worldModel)
		{
			if (GetItemCount(WandSlot) >= 1)
			{
				worldModel.AddFact(new Fact(playerInventoryDomainType, wandEntityType, 1));
			}
		}

		private void ListenForMessages()
		{
			MessageSystem.AddListener(this, "Get", "Carrot");
			MessageSystem.AddListener(this, "Get", "Wand");
			MessageSystem.AddListener(this, "Get", "Coin");
			MessageSystem.AddListener(this, "Drop", "Carrot");
			MessageSystem.AddListener(this, "Drop", "Wand");
			MessageSystem.AddListener(this, "Drop", "Coin");
			MessageSystem.AddListener(this, "Activate Wand Barrel", string.Empty);
		}

		public void OnMessage(MessageArgs messageArgs)
		{
			if (wandBarrel == null)
			{
				return;
			}
			if (messageArgs.message == "Activate Wand Barrel")
			{
				wandBarrel.GetComponent<SpriteRenderer>().enabled = true;
				return;
			}
			int num = ((messageArgs.firstValue == null || !(messageArgs.firstValue.GetType() == typeof(int))) ? 1 : ((int)messageArgs.firstValue));
			if (messageArgs.message == "Drop")
			{
				num = -num;
			}
			int slotIndex = GetSlotIndex(messageArgs.parameter);
			ModifyItemCount(slotIndex, num);
		}

		private int GetSlotIndex(string slotType)
		{
			return slotType switch
			{
				"Carrot" => CarrotSlot, 
				"Wand" => WandSlot, 
				"Coin" => CoinSlot, 
				_ => -1, 
			};
		}

		public override string RecordData()
		{
			return SaveSystem.Serialize(new SaveData
			{
				carrots = GetItemCount(CarrotSlot),
				wands = GetItemCount(WandSlot),
				coins = GetItemCount(CoinSlot)
			});
		}

		public override void ApplyData(string data)
		{
			if (!string.IsNullOrEmpty(data))
			{
				SaveData saveData = SaveSystem.Deserialize<SaveData>(data);
				if (saveData != null)
				{
					SetItemCount(CarrotSlot, saveData.carrots);
					SetItemCount(WandSlot, saveData.wands);
					SetItemCount(CoinSlot, saveData.coins);
				}
			}
		}
	}
}
