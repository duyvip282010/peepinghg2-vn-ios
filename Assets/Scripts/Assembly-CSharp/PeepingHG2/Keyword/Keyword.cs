namespace PeepingHG2.Keyword
{
	public class Keyword
	{
		public bool IsNew;

		public Keyword(bool isNew)
		{
			IsNew = isNew;
		}

		public void SetIsNew(bool isNew)
		{
			IsNew = isNew;
		}

		public override string ToString()
		{
			return $"IsNew: {IsNew}";
		}
	}
}
