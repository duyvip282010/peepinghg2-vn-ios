using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "PPResearchLogData", menuName = "PeepingHG2/研究日誌資料")]
	public class PPResearchLogMeta : ScriptableObject
	{
		[SerializeField]
		private List<PPResearchLogEntry> _entries = new List<PPResearchLogEntry>();

		public IReadOnlyList<PPResearchLogEntry> Entries => _entries;
	}
}
