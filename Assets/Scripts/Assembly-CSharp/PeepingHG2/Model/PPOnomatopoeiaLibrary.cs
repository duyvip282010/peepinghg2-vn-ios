using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "onomatopoeia_library", menuName = "PeepingHG2/Onomatopoeia Library")]
	public class PPOnomatopoeiaLibrary : ScriptableObject
	{
		public const string DEFAULT_SOURCE_FOLDER = "Assets/Main/Images/UI/Onomatopoeia";

		public string SourceFolder = "Assets/Main/Images/UI/Onomatopoeia";

		public PPOnomatopoeiaMotion DefaultMotion = new PPOnomatopoeiaMotion();

		public List<PPOnomatopoeiaEntry> Entries = new List<PPOnomatopoeiaEntry>();

		public PPOnomatopoeiaEntry Find(string id)
		{
			if (string.IsNullOrEmpty(id) || Entries == null)
			{
				return null;
			}
			foreach (PPOnomatopoeiaEntry entry in Entries)
			{
				if (entry != null && entry.Id == id)
				{
					return entry;
				}
			}
			return null;
		}
	}
}
