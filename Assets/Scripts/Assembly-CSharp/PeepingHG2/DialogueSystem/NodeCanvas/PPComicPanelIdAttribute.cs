using System;
using ParadoxNotion.Design;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[AttributeUsage(AttributeTargets.Field)]
	public class PPComicPanelIdAttribute : DrawerAttribute
	{
		public readonly string ComicIdField;

		public PPComicPanelIdAttribute(string comicIdField)
		{
			ComicIdField = comicIdField;
		}
	}
}
