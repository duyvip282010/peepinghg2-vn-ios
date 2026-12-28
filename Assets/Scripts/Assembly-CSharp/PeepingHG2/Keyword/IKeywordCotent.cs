namespace PeepingHG2.Keyword
{
	public interface IKeywordCotent<T>
	{
		string Keyword { get; set; }

		T Content { get; set; }
	}
}
