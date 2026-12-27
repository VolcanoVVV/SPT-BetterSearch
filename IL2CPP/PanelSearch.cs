using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Configuration;
using EFT.UI;
using Il2CppInterop.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SearchBarExtended.Patch
{
	// A screen can own several independent inputs. UIParent disposes them with the
	// screen, even when the same GameObject is reused for another profile/trader.
	internal abstract class PanelSearch(Behaviour owner, ConfigEntry<bool> option, string hint, bool compact = true)
	{
		private static readonly List<PanelSearch> Open = new();
		private static bool _running;
		private bool _resize;
		private string HeightKey => option.Definition.Key;
		private float _changed;
		private bool _dirty, _visible, _reported;
		private TMP_InputField _field;
		private TMP_Text _counter;
		private RectTransform _root, _box;
		protected float Height => Settings.Height(HeightKey);
		protected TMP_InputField Field => _field;
		protected TMP_Text Counter => _counter;
		protected readonly SearchMarks Marks = new();
		protected bool Highlight => Settings.HighlightEnabled && Settings.ExtraHighlight.Value;
		protected virtual Action<int> Navigate => null;
		protected virtual bool Available => true;
		protected virtual RectTransform Parent => owner.GetComponent<RectTransform>();
		internal string Query { get; private set; } = "";
		private bool Enabled => Settings.IsModEnabled && option.Value && owner != null && owner.isActiveAndEnabled && Available;
		internal static void SettingsChanged(ConfigEntryBase setting, bool shared, bool highlighting)
		{
			foreach (var bar in Open)
			{
				// Sizing is independent of filtering. In particular, reapplying a trader
				// query repacks the grid and scrolls it back to the first item.
				if (setting == null || setting == Settings.BarScale ||
					(setting.Definition.Section == Settings.HeightSection && setting.Definition.Key == bar.HeightKey))
					bar._resize = true;
				bool traderFields = bar is Merchandise && setting?.Definition.Section == Settings.TraderFieldsSection;
				bool literal = setting == Settings.TraderLiteralNames && (bar is Merchandise or ClothingColumn);
				if (shared || traderFields || literal || (bar is SkillsSearch && setting == Settings.SkillDescription) ||
					((highlighting || setting == Settings.ExtraHighlight) && bar is not Merchandise))
					bar.Invalidate();
			}
		}

		internal static void Attach(UIParent lifetime, PanelSearch bar)
		{
			try
			{
				for (int i = Open.Count - 1; i >= 0; --i)
					if (Open[i].Key == bar.Key && RuntimeCompat.SameObject(Open[i].Owner, bar.Owner))
						Open[i].Dispose();

				lifetime.AddDisposable(DelegateSupport.ConvertDelegate<Il2CppSystem.Action>((Action)bar.Dispose));
				Open.Add(bar);
				if (_running) return;
				_running = true;
				SearchBarExtendedPlugin.Instance.RunCoroutine(Pump());
			}
			catch (Exception ex) { bar.Report(ex); }
		}

		private string Key => hint;
		protected Behaviour Owner => owner;
		protected static T Find<T>(Behaviour target) where T : PanelSearch
		{
			foreach (var entry in Open)
				if (entry is T bar && RuntimeCompat.SameObject(bar.Owner, target)) return bar;
			return null;
		}

		private static IEnumerator Pump()
		{
			while (Open.Count > 0)
			{
				yield return new WaitForSecondsRealtime(0.10f);
				foreach (var bar in Open.ToArray())
				{
					if (!Open.Contains(bar)) continue;
					try { bar.Tick(); }
					catch (Exception ex)
					{
						bar.Report(ex);
						bar.Dispose();
					}
				}
			}
			_running = false;
		}

		private void Report(Exception ex)
		{
			if (_reported) return;
			_reported = true;
			SearchBarExtendedPlugin.LogError(option.Definition.Key + " " + ex);
		}

		private void Tick()
		{
			if (owner == null) { Dispose(); return; }
			if (!Enabled)
			{
				if (_visible) Hide(false);
				return;
			}
			if (_field == null)
			{
				_resize = true;
				_root = Parent;
				if (_root == null) return;
				_field = CharacterSearchBox.Create("VolcanoSearch_" + hint, _root, owner.GetComponentInChildren<TMP_Text>(true),
					LanguageText.Get(hint), () => _field.text = "", out _counter, Navigate, compact);
				_field.GetComponent<LayoutElement>().ignoreLayout = true;
				_box = _field.GetComponent<RectTransform>();
				_box.anchorMin = _box.anchorMax = _root.pivot;
				_box.pivot = Vector2.zero;
				_field.onValueChanged.AddListener(RuntimeCompat.CreateUnityAction<string>(_ =>
				{
					_changed = Time.unscaledTime + 0.15f;
					_dirty = true;
				}));
			}
			if (!_visible)
			{
				_visible = true;
				Showing();
				_field.gameObject.SetActive(true);
				_box.SetAsLastSibling();
				_dirty = true;
			}
			if (_resize)
			{
				_resize = false;
				RuntimeCompat.As<TMP_Text>(_field.placeholder).text = LanguageText.Get(hint);
				CharacterSearchBox.Resize(_field, Height);
			}
			Position();
			if (!_dirty || Time.unscaledTime < _changed) return;
			_dirty = false;
			string before = Query;
			Query = _field.text?.Trim() ?? "";
			Marks.Clear();
			if (before.Length != 0 || Query.Length != 0) Apply();
			if (Query.Length == 0) _counter.text = "";
		}

		protected virtual void Showing() { }
		protected virtual void Hiding(bool closing) { }
		protected abstract void Apply();
		protected abstract void Position();

		private void Hide(bool closing)
		{
			_visible = false;
			if (_field != null)
			{
				_field.SetTextWithoutNotify("");
				_field.gameObject.SetActive(false);
			}
			Marks.Clear();
			var filtered = Query.Length != 0;
			Query = "";
			if (filtered && !closing && owner != null) Apply();
			Hiding(closing);
		}

		private void Dispose()
		{
			if (!Open.Remove(this)) return;
			try { Hide(true); }
			catch (Exception ex) { Report(ex); }
			finally { if (_field != null) Object.Destroy(_field.gameObject); }
		}

		internal static void Shutdown()
		{
			foreach (var entry in Open.ToArray())
			{
				try { if (entry._visible) entry.Hide(false); }
				catch (Exception ex) { entry.Report(ex); }
				entry.Dispose();
			}
			_running = false;
		}

		protected static void InvalidateAll<T>(Behaviour target) where T : PanelSearch
		{
			foreach (var entry in Open)
				if (entry is T && RuntimeCompat.SameObject(entry.Owner, target)) entry.Invalidate();
		}

		protected void Invalidate() => _dirty = true;
		protected void Progress(int current, int total) => _counter.text = $"{current}/{total}";
		protected void Count(int n) => _counter.text = LanguageText.Count(n);
		protected bool Matches(string text) => PinyinSearch.Matches(text, Query);
		protected bool MatchLabel(TMP_Text label, bool literalOnly = false)
		{
			var match = SearchHighlight.Find(Marks.Source(label), Query, literalOnly);
			if (Highlight) Marks.Apply(label, match);
			return match.Found;
		}
		protected void Mark(TMP_Text text)
		{
			if (Highlight) Marks.Apply(text, Query);
		}

		// All coordinates are relative to the screen, not window pixels. The same
		// anchors continue to work with different canvas scales and aspect ratios.
		protected Rect Bounds(Component reference)
		{
			var rect = reference.GetComponent<RectTransform>();
			var a = _root.InverseTransformPoint(rect.TransformPoint(rect.rect.min));
			var b = _root.InverseTransformPoint(rect.TransformPoint(rect.rect.max));
			return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
		}

		protected void Place(float left, float bottom, float width, float height = 26)
		{
			var pos = new Vector2(left, bottom + (height - Height) * 0.5f);
			var size = new Vector2(Mathf.Max(60, width), Height);
			if (_box.anchoredPosition != pos) _box.anchoredPosition = pos;
			if (_box.sizeDelta != size) _box.sizeDelta = size;
		}
	}

	// Exclude filtered rows from Unity layout without altering any native active
	// flags, toggle selections, equipment, or the underlying collections.
	internal abstract class RowSearch(Behaviour owner, ConfigEntry<bool> setting, string hint, bool compact = true)
		: PanelSearch(owner, setting, hint, compact)
	{
		private sealed record HiddenRow(LayoutElement Layout, bool Added, bool Ignored,
			CanvasGroup Group, bool AddedGroup, float Alpha, bool Raycasts, bool Interactable);
		private readonly Dictionary<int, HiddenRow> _hidden = new();
		private readonly HashSet<int> _keepHidden = new();
		private int _count;
		protected abstract void Scan();
		protected virtual ScrollRect Scroll => null;

		protected sealed override void Apply()
		{
			_count = 0;
			_keepHidden.Clear();
			if (Query.Length > 0) Scan();
			Restore();
			Count(_count);
			var viewport = Scroll;
			if (viewport != null && viewport.content != null)
			{
				LayoutRebuilder.MarkLayoutForRebuild(viewport.content);
				viewport.StopMovement();
				viewport.verticalNormalizedPosition = 1;
			}
		}

		protected void Row(Component row, bool match)
		{
			if (match) { _count++; return; }
			var id = row.GetInstanceID();
			_keepHidden.Add(id);
			if (_hidden.ContainsKey(id)) return;
			var layout = row.GetComponent<LayoutElement>();
			var group = row.GetComponent<CanvasGroup>();
			bool added = layout == null, addedGroup = group == null;
			if (added) layout = row.gameObject.AddComponent<LayoutElement>();
			if (addedGroup) group = row.gameObject.AddComponent<CanvasGroup>();
			_hidden[id] = new HiddenRow(layout, added, layout.ignoreLayout, group, addedGroup,
				group.alpha, group.blocksRaycasts, group.interactable);
			layout.ignoreLayout = true;
			group.alpha = 0;
			group.blocksRaycasts = false;
			group.interactable = false;
		}

		private void Restore()
		{
			foreach (int id in new List<int>(_hidden.Keys))
			{
				if (_keepHidden.Contains(id)) continue;
				var state = _hidden[id];
				var layout = state.Layout;
				var group = state.Group;
				_hidden.Remove(id);
				if (layout != null)
				{
					layout.ignoreLayout = state.Ignored;
					if (state.Added) Object.Destroy(layout);
				}
				if (group == null) continue;
				group.alpha = state.Alpha;
				group.blocksRaycasts = state.Raycasts;
				group.interactable = state.Interactable;
				if (state.AddedGroup) Object.Destroy(group);
			}
		}

		protected override void Hiding(bool closing)
		{
			_keepHidden.Clear();
			Restore();
		}
	}
}
