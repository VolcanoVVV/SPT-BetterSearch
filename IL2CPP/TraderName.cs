namespace SearchBarExtended.Patch
{
	internal static class TraderName
	{
		internal static bool Matches(string label, string query, bool literal)
		{
			return SearchHighlight.Find(label, query, literal).Found;
		}
	}
}
