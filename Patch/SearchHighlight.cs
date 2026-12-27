using System;
using System.Text;
using System.Collections.Generic;
using UnityEngine;

namespace SearchBarExtended.Patch
{
	internal static class SearchHighlight
	{
		// Offsets refer to visible characters only. The renderer never searches the markup.
		internal struct TextMatch
		{
			internal readonly int Start, Length;
			internal readonly bool Extended;
			internal readonly string Literal;
			internal List<TextMatch> More;
			internal bool Found => Length > 0;

			internal TextMatch(int start, int length, bool extended = false, string literal = null)
			{
				Start = start;
				Length = length;
				Extended = extended;
				Literal = literal;
				More = null;
			}

			internal void Add(TextMatch next)
			{
				if (!Found) this = next;
				else
				{
					if (More == null) More = new List<TextMatch>();
					More.Add(next);
				}
			}
		}

		internal static TextMatch Find(string text, string query, bool literalOnly = false)
		{
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(query)) return default;
			string plain = StripTags(text);
			int start = plain.IndexOf(query, StringComparison.OrdinalIgnoreCase);
			if (start >= 0) return new TextMatch(start, query.Length, literal: query);
			int length;
			if (!literalOnly && PinyinSearch.TryGetExtendedRange(plain, query, out start, out length))
				return new TextMatch(start, length, extended: true);
			return default;
		}

		internal static string MarkMatchPreservingTags(string text, string query) =>
			Render(text, Find(text, query));

		internal static string Render(string text, TextMatch match)
		{
#if SPT_5_0_IL2CPP
			if (!Settings.HighlightEnabled) return text;
#endif
			if (!match.Found || string.IsNullOrEmpty(text) || ContainsMarkTag(text) ||
				(match.Extended && !PinyinSearch.HighlightEnabled)) return text;
			int start = match.Start, length = match.Length, extra = 0;
			string plain = match.Literal == null ? null : StripTags(text);
			Color32 color = Settings.HighlightColorValue;
			string mark = string.Format("<mark=#{0:X2}{1:X2}{2:X2}{3:X2}>", color.r, color.g, color.b, color.a);
			StringBuilder result = new StringBuilder(text.Length + 32);
			int visible = 0;
			int cursor = 0;
			// Each mark stays inside a single text run, even for matches spanning TMP tags.
			while (cursor < text.Length && start >= 0)
			{
				int tag = text.IndexOf('<', cursor);
				int end = tag < 0 ? -1 : text.IndexOf('>', tag + 1);
				int runEnd = end < 0 ? text.Length : tag;
				int visibleEnd = visible + runEnd - cursor;
				while (start >= 0 && start < visibleEnd)
				{
					int skip = Math.Max(0, start - visible);
					result.Append(text, cursor, skip);
					cursor += skip;
					visible += skip;
					int count = Math.Min(start + length, visibleEnd) - visible;
					if (count > 0) result.Append(mark).Append(text, cursor, count).Append("</mark>");
					cursor += count;
					visible += count;
					if (visible < start + length) break;
					if (match.More != null && extra < match.More.Count)
					{
						var nextHit = match.More[extra++];
						start = nextHit.Start;
						length = nextHit.Length;
					}
					else start = plain == null ? -1 : plain.IndexOf(match.Literal, visible, StringComparison.OrdinalIgnoreCase);
				}
				int next = end < 0 ? text.Length : end + 1;
				result.Append(text, cursor, next - cursor);
				visible = visibleEnd;
				cursor = next;
			}
			return result.Append(text, cursor, text.Length - cursor).ToString();
		}

		internal static bool ContainsMarkTag(string text)
		{
			return !string.IsNullOrEmpty(text) && text.IndexOf("<mark=", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		internal static string StripTags(string text)
		{
			if (string.IsNullOrEmpty(text)) return string.Empty;
			int tag = text.IndexOf('<');
			if (tag < 0) return text;
			StringBuilder result = new StringBuilder(text.Length);
			int cursor = 0;
			while (tag >= 0)
			{
				int end = text.IndexOf('>', tag + 1);
				if (end < 0) break;
				result.Append(text, cursor, tag - cursor);
				cursor = end + 1;
				tag = text.IndexOf('<', cursor);
			}
			return result.Append(text, cursor, text.Length - cursor).ToString();
		}
	}
}
