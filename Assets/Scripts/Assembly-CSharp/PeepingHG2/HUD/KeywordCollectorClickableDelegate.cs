using PeepingHG2.Keyword;

namespace PeepingHG2.HUD
{
	public interface KeywordCollectorClickableDelegate
	{
		void OnKeywordCollectorClickableCollect(string keyword, KeywordCollectedEffectDto effectDto);
	}
}
