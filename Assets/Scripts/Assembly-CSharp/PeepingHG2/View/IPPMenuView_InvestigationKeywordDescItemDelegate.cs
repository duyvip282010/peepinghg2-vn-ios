namespace PeepingHG2.View
{
	public interface IPPMenuView_InvestigationKeywordDescItemDelegate
	{
		void OnKeywordDescItemClicked(string keyword, PPMenuView_InvestigationKeywordDescItem selectedItem);

		void OnKeywordDescItemHovered(PPMenuView_InvestigationKeywordDescItem hoveredItem);
	}
}
