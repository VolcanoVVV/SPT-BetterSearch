using System;
using System.Globalization;
using TMPro;
using static SearchBarExtended.Patch.SearchHighlight;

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

		internal void Mark(SearchMarks marks, TMP_Text label, bool description = false)
		{
			marks.Apply(label, Match(marks.Source(label), description));
		}

		internal bool Matches(string value, bool description = false) => Match(value, description).Found;

		internal TextMatch Match(string value, bool description = false)
		{
			if ((description && !IncludeDescription) || string.IsNullOrEmpty(value) || Level.HasValue ||
				string.IsNullOrEmpty(Text)) return default;
			if (!Text.Contains('%')) return SearchHighlight.Find(value, Text);

			string plain = StripTags(value).Replace('％', '%');
			string needle = Compact(Text);
			int start = needle.Length - 1;
			if (needle[start] != '%') return SearchHighlight.Find(plain, Text);
			while (start > 0 && IsNumberPart(needle[start - 1])) start--;
			if (start == needle.Length - 1) return SearchHighlight.Find(plain, Text);

			// Map the compact percentage back to the displayed text, preserving spaces and TMP tags.
			string percent = needle[start..];
			string source = Compact(plain);
			TextMatch result = default;
			for (int i = source.IndexOf(percent, StringComparison.Ordinal); i >= 0;
				i = source.IndexOf(percent, i + percent.Length, StringComparison.Ordinal))
			{
				if (i > 0 && IsNumberPart(source[i - 1])) continue;
				int from = Offset(i);
				if (start > 0 && !result.Found)
				{
					var prefix = SearchHighlight.Find(source[..i], needle[..start]);
					if (!prefix.Found) continue;
					int first = Offset(prefix.Start);
					result.Add(new TextMatch(first, Offset(prefix.Start + prefix.Length - 1) + 1 - first, prefix.Extended));
				}
				result.Add(new TextMatch(from, Offset(i + percent.Length - 1) + 1 - from));
			}
			return result;

			int Offset(int index)
			{
				if (source.Length == plain.Length) return index;
				for (int p = 0; p < plain.Length; p++)
					if (plain[p] != ' ' && plain[p] != '\u00a0' && index-- == 0) return p;
				return plain.Length;
			}

			static string Compact(string text) => text.Replace(" ", "").Replace("\u00a0", "");
			static bool IsNumberPart(char c) => char.IsDigit(c) || c == '.' || c == ',';
		}

		internal void MarkLevel(SearchMarks marks, TMP_Text label)
		{
			string plain = StripTags(marks.Source(label));
			string digits = Level.Value.ToString(CultureInfo.InvariantCulture);
			for (int i = plain.IndexOf(digits, StringComparison.Ordinal); i >= 0;
				i = plain.IndexOf(digits, i + 1, StringComparison.Ordinal))
			{
				int end = i + digits.Length;
				if ((i == 0 || !char.IsDigit(plain[i - 1])) && (end == plain.Length || !char.IsDigit(plain[end])))
				{
					marks.Apply(label, new TextMatch(i, digits.Length));
					return;
				}
			}
			marks.Clear(label);
		}
	}
}
