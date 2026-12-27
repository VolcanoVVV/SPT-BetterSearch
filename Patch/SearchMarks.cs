using System.Collections.Generic;
using TMPro;
using static SearchBarExtended.Patch.SearchHighlight;

namespace SearchBarExtended.Patch
{
	// A label can be rebound to another row before the query changes. Only undo
	// text identical to the last value we wrote, never an arbitrary TMP mark.
	internal sealed class SearchMarks
	{
		private struct Entry
		{
			internal TMP_Text Label;
			internal string Source, Marked;
			internal bool Rich;
		}

		private readonly Dictionary<int, Entry> _marks = new Dictionary<int, Entry>();
		private int? _writing;
		internal int Count => _marks.Count;
		internal bool IsWriting(TMP_Text label) => _writing == label.GetInstanceID();

		internal string Source(TMP_Text label)
		{
			if (label == null) return null;
			var text = label.text;
			Entry previous;
			return _marks.TryGetValue(label.GetInstanceID(), out previous) && previous.Label == label &&
				text == previous.Marked ? previous.Source : text;
		}

		internal bool Apply(TMP_Text label, string query, bool enabled = true) =>
			Apply(label, enabled ? SearchHighlight.Find(Source(label), query) : default(TextMatch));

		internal bool Apply(TMP_Text label, TextMatch match)
		{
			if (label == null) return false;
			int key = label.GetInstanceID();
			string source = Source(label);
			string marked = Render(source, match);
			if (marked == source)
			{
				Clear(label);
				return false;
			}
			Entry previous;
			bool rich = _marks.TryGetValue(key, out previous) && previous.Label == label && label.text == previous.Marked
				? previous.Rich : label.richText;
			_marks[key] = new Entry { Label = label, Source = source, Marked = marked, Rich = rich };
			Write(label, marked, true);
			return true;
		}

		internal void Clear(TMP_Text label)
		{
			if (label == null) return;
			int key = label.GetInstanceID();
			Entry previous;
			if (!_marks.TryGetValue(key, out previous)) return;
			_marks.Remove(key);
			Restore(previous);
		}

		internal void Clear()
		{
			foreach (var entry in _marks.Values) Restore(entry);
			_marks.Clear();
		}

		internal void Prune()
		{
			List<int> removed = null;
			foreach (var pair in _marks)
			{
				if (pair.Value.Label != null) continue;
				if (removed == null) removed = new List<int>();
				removed.Add(pair.Key);
			}
			if (removed != null) foreach (var key in removed) _marks.Remove(key);
		}

		private void Restore(Entry entry)
		{
			if (entry.Label == null) return;
			if (entry.Label.text == entry.Marked) Write(entry.Label, entry.Source, entry.Rich);
			else if (!entry.Rich && (entry.Label.text ?? "").IndexOf('<') < 0) entry.Label.richText = false;
		}

		private void Write(TMP_Text label, string value, bool rich)
		{
			int? previous = _writing;
			_writing = label.GetInstanceID();
			try
			{
				if (label.richText != rich) label.richText = rich;
				if (label.text != value) label.text = value;
			}
			finally { _writing = previous; }
		}
	}
}
