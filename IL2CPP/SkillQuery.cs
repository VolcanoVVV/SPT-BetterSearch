using System;
using System.Globalization;
using TMPro;

namespace SearchBarExtended.Patch
{
	internal readonly struct SkillQuery
	{
		internal readonly string Text;
		internal readonly int? Level;
		internal readonly bool IncludeDescription;

		internal SkillQuery(string value, bool includeDescription = false)
		{
			IncludeDescription = includeDescription;
			Text = value.Trim().Replace('％', '%');
			string number = Text;
			foreach (string prefix in Prefixes)
			{
				if (!number.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
				number = number[prefix.Length..].TrimStart(' ', '.', ':', '：');
				break;
			}
			Level = int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out int level) ? level : null;
		}

		private static readonly string[] Prefixes = { "等级", "等級", "level", "lvl", "lv", "уровень", "ур", "レベル", "레벨" };

		// A skill can qualify via another field. Only mark text matched in this label.
		internal void Mark(SearchMarks marks, TMP_Text label, bool description = false)
		{
			if (label != null) marks.Apply(label, Text, Matches(label.text, description));
		}

		internal bool Matches(string value, bool description = false)
		{
			if ((description && !IncludeDescription) || string.IsNullOrEmpty(value) || Level.HasValue) return false;
			var plain = SearchHighlight.StripTags(value).Replace('％', '%');
			if (!Text.Contains('%')) return PinyinSearch.Matches(plain, Text);

			// Keep the number boundary: 40% should not also find 140% or 1.40%.
			string needle = Text.Replace(" ", "");
			string source = plain.Replace(" ", "").Replace("\u00a0", "");
			int start = needle.Length - 1;
			if (needle[start] != '%') return source.Contains(needle, StringComparison.OrdinalIgnoreCase);
			while (start > 0 && IsNumberPart(needle[start - 1])) start--;
			if (start == needle.Length - 1) return source.Contains(needle, StringComparison.OrdinalIgnoreCase);
			string percent = needle[start..];
			for (int i = source.IndexOf(percent, StringComparison.Ordinal); i >= 0;
				i = source.IndexOf(percent, i + 1, StringComparison.Ordinal))
			{
				if (i > 0 && IsNumberPart(source[i - 1])) continue;
				if (start == 0 || PinyinSearch.Matches(source[..i], needle[..start])) return true;
			}
			return false;

			static bool IsNumberPart(char c) => char.IsDigit(c) || c == '.' || c == ',';
		}
	}
}
