using UnityEngine;

namespace PeepingHG2.Model
{
	public class PPBagItemModel
	{
		public PPItemModel Item { get; private set; }

		public int Number { get; private set; }

		public static PPBagItemModel Create(PPItemModel item, int number)
		{
			return new PPBagItemModel(item, number);
		}

		private PPBagItemModel(PPItemModel item, int number)
		{
			Item = item;
			Number = number;
		}

		public void AddNumber(int number)
		{
			int a = Number + number;
			Number = Mathf.Max(a, 0);
		}
	}
}
