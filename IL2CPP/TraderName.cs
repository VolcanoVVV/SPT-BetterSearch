using System;

namespace SearchBarExtended.Patch
{
	internal static class TraderName
	{
		internal static bool Matches(string label, string query, bool literal)
		{
			if (string.IsNullOrEmpty(label) || string.IsNullOrEmpty(query)) return false;
			string name = SearchHighlight.StripTags(label);
			return literal ? name.Contains(query, StringComparison.OrdinalIgnoreCase) : PinyinSearch.Matches(name, query);
		}
	}
}
