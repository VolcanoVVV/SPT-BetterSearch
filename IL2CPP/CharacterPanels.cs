using System;
using EFT;
using EFT.UI;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SearchBarExtended.Patch
{
	[HarmonyPatch(typeof(SkillsScreen), nameof(SkillsScreen.Show))]
	internal static class SkillsSearchPatch
	{
		private static void Postfix(SkillsScreen __instance) =>
			PanelSearch.Attach(__instance.UI, new SkillsSearch(__instance));
	}

	[HarmonyPatch(typeof(SkillIcon), nameof(SkillIcon.Show))]
	internal static class SkillRebindPatch
	{
		private static void Postfix(SkillIcon __instance) => SkillsSearch.Rebound(__instance);
	}

	internal sealed class SkillsSearch(SkillsScreen screen)
		: RowSearch(screen, Settings.SkillSearch, "搜索技能", false)
	{
		internal static void Rebound(SkillIcon icon)
		{
			var panel = icon.GetComponentInParent<SkillsScreen>(true);
			if (panel != null) Find<SkillsSearch>(panel)?.Invalidate();
		}

		private static SkillsSearch _active;
		private bool _listVisible;
		private int _filter, _sort, _children;
		protected override void Showing() => _active = this;
		protected override void Hiding(bool closing)
		{
			if (_active == this) _active = null;
			base.Hiding(closing);
		}

		protected override void Position()
		{
			bool list = screen._skillList.isActiveAndEnabled;
			int children = (list ? screen._skillList._skillsContainer : screen._skillThumbs._skillsContainer).childCount;
			if (_listVisible != list || _filter != screen._filterMethod.CurrentIndex ||
				_sort != screen._sortMethod.CurrentIndex || _children != children)
			{
				_listVisible = list;
				_children = children;
				_filter = screen._filterMethod.CurrentIndex;
				_sort = screen._sortMethod.CurrentIndex;
				Invalidate();
			}
			Rect filter = Bounds(screen._filterMethod);
			var tabs = screen.GetComponentInParent<SkillsAndMasteringScreen>(true);
			float left = tabs != null && tabs._masteringTab != null
				? Bounds(tabs._masteringTab).xMax + 8 : Bounds(screen).xMin + Bounds(screen).width * 0.32f;
			float right = filter.xMin - 65;
			Place(left, filter.center.y - 14, right - left, 28);
		}

		protected override ScrollRect Scroll => (screen._skillList.isActiveAndEnabled
			? screen._skillList._skillsContainer : screen._skillThumbs._skillsContainer)?.GetComponentInParent<ScrollRect>();

		private static bool MatchSkill(Skill skill, SkillQuery query, string label)
		{
			if (query.Level.HasValue) return skill.SummaryLevel == query.Level.Value;
			string key = skill.Id.ToString();
			if (query.Matches(label) || query.Matches(key.Localized(null)) ||
				(LanguageSearch.Has(SearchRules.EnglishNames) && query.Matches(key))) return true;
			bool Description(string suffix)
			{
				string id = key + suffix;
				string value = id.Localized(null);
				return value != id && query.Matches(value, description: true);
			}
			if (query.IncludeDescription && (Description("Description") || Description("LevelingUpDescription"))) return true;
			if (skill.SummaryLevel == 0 || skill.Buffs == null) return false;
			foreach (var buff in skill.Buffs)
			{
				// Match only buffs that BuffThumb.UpdateVisibility shows at this level.
				if (buff == null || buff.HidenForPlayers ||
					(buff.BuffType == SkillManager.EBuffType.Elite && !skill.IsEliteLevel) ||
					(buff.BuffType == SkillManager.EBuffType.Plebian && skill.IsEliteLevel)) continue;
				try
				{
					if (query.Matches(BuffIcon.GetBuffDescription(buff))) return true;
				}
				catch (Exception)
				{
					if (query.Matches(buff.Id.ToString().Localized(null))) return true;
				}
			}
			return false;
		}

		protected override void Scan()
		{
			var query = new SkillQuery(Query, Settings.SkillDescription.Value);
			if (!_listVisible)
			{
				foreach (var icon in screen._skillThumbs._skillsContainer.GetComponentsInChildren<SkillIcon>(false))
					if (icon._skill != null) Row(icon, MatchSkill(icon._skill, query, null));
				return;
			}
			foreach (var panel in screen._skillList._skillsContainer.GetComponentsInChildren<SkillPanel>(false))
			{
				if (panel._skill == null) continue;
				bool match = MatchSkill(panel._skill, query, panel._name.text);
				Row(panel, match);
				if (!match || !Highlight) continue;
				if (query.Level.HasValue) Marks.Apply(panel._level, query.Level.Value.ToString());
				else query.Mark(Marks, panel._name);
			}
		}

		internal static void Paint(SkillTooltip tooltip)
		{
			var bar = _active;
			if (bar == null || bar.Owner == null || !bar.Highlight || bar.Query.Length == 0 || !bar.Owner.isActiveAndEnabled) return;
			var query = new SkillQuery(bar.Query, Settings.SkillDescription.Value);
			if (query.Level.HasValue)
			{
				bar.Marks.Apply(tooltip._level, query.Level.Value.ToString());
				return;
			}
			query.Mark(bar.Marks, tooltip._name);
			query.Mark(bar.Marks, tooltip._description, description: true);
			if (tooltip._buffContainer == null) return;
			foreach (var buff in tooltip._buffContainer.GetComponentsInChildren<BuffPanel>(false))
				query.Mark(bar.Marks, buff._description);
		}
	}

	[HarmonyPatch(typeof(SkillTooltip), nameof(SkillTooltip.Show))]
	internal static class SkillTooltipPatch
	{
		private static void Postfix(SkillTooltip __instance) => SkillsSearch.Paint(__instance);
	}

	[HarmonyPatch(typeof(CharacterCustomizationScreen), nameof(CharacterCustomizationScreen.Show))]
	internal static class FacesPatch
	{
		private static void Postfix(CharacterCustomizationScreen __instance)
		{
			PanelSearch.Attach(__instance.UI, new Faces(__instance));
			if (__instance._appearanceSelector?._voiceSelector != null)
				PanelSearch.Attach(__instance.UI, new Voices(__instance, __instance._appearanceSelector._voiceSelector));
		}

		private sealed class Faces(CharacterCustomizationScreen screen)
			: RowSearch(screen, Settings.FaceSearch, "搜索头部", false)
		{
			private int _cardCount;
			private AppearanceSelector Selector => screen._appearanceSelector;
			protected override bool Available => Selector != null && Selector._faceCardsViewport != null;
			protected override ScrollRect Scroll => Selector._faceCardsViewport.GetComponentInParent<ScrollRect>(true);
			protected override void Position()
			{
				int count = Selector._faceCards?.Count ?? 0;
				if (_cardCount != count)
				{
					_cardCount = count;
					Invalidate();
				}
				Rect grid = Scroll != null ? Bounds(Scroll) : Bounds(Selector._faceCardsViewport);
				var voice = Selector._voiceSelector != null ? Bounds(Selector._voiceSelector) : new Rect(grid.xMin, grid.yMin - Height - 8, 0, 0);
				float center = (grid.yMin + voice.yMax) * 0.5f;
				Place(voice.xMin, center - Height / 2, grid.xMax - voice.xMin - 12, Height);
			}

			protected override void Scan()
			{
				if (Selector._faceCards == null) return;
				foreach (var card in Selector._faceCards)
				{
					if (card == null || !card.gameObject.activeInHierarchy || card._label == null) continue;
					bool found = Matches(card._label.text);
					Row(card, found);
					if (found) Mark(card._label);
				}
			}
		}
	}

	// The voice menu creates buttons on open. Keep their original indices and
	// callbacks so even duplicate or modded names select the right voice.
	internal sealed class Voices(CharacterCustomizationScreen screen, DropDownBox dropdown)
		: RowSearch(dropdown, Settings.VoiceSearch, "搜索声音")
	{
		private bool _wasOpen;
		protected override RectTransform Parent => screen.GetComponent<RectTransform>();
		protected override ScrollRect Scroll => dropdown.ElementsContainer?.GetComponentInParent<ScrollRect>(true);

		protected override void Position()
		{
			var menu = Bounds(dropdown);
			Place(menu.xMax + 12, menu.center.y - Height / 2, menu.width * 0.85f, Height);
			if (Field.isFocused && dropdown.Interactable && !dropdown.CurrentState) dropdown.ToggleMenu(true);
			if (_wasOpen == dropdown.CurrentState) return;
			_wasOpen = dropdown.CurrentState;
			Invalidate();
		}

		internal static bool IsSearchClick(BaseDropDownBox box)
		{
			var search = Find<Voices>(box);
			if (search?.Field == null || !search.Field.isActiveAndEnabled || !Input.GetMouseButtonDown(0)) return false;
			var rect = search.Field.GetComponent<RectTransform>();
			var canvas = rect.GetComponentInParent<Canvas>();
			return RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition,
				canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera);
		}

		protected override void Scan()
		{
			if (!dropdown.CurrentState || dropdown.ElementsContainer == null) return;
			foreach (var button in dropdown.ElementsContainer.GetComponentsInChildren<Button>(false))
			{
				var label = button.GetComponentInChildren<TMP_Text>(true);
				if (label == null) continue;
				bool match = Matches(label.text);
				Row(button, match);
				if (match) Mark(label);
			}
		}
	}

	[HarmonyPatch(typeof(BaseDropDownBox), nameof(BaseDropDownBox.ToggleMenu))]
	internal static class VoiceMenuPatch
	{
		private static bool Prefix(BaseDropDownBox __instance, bool __0) =>
			__0 || !__instance.CurrentState || !Voices.IsSearchClick(__instance);
	}

	[HarmonyPatch(typeof(InventoryClothingSelectionPanel), nameof(InventoryClothingSelectionPanel.Show))]
	internal static class WardrobePatch
	{
		private static void Postfix(InventoryClothingSelectionPanel __instance)
		{
			PanelSearch.Attach(__instance.UI, new Wardrobe(__instance._upperSelector, "搜索上衣"));
			PanelSearch.Attach(__instance.UI, new Wardrobe(__instance._lowerSelector, "搜索下装"));
		}

		private sealed class Wardrobe(InventoryCustomizationSelector selector, string hint)
			: RowSearch(selector, Settings.WardrobeSearch, hint)
		{
			private RectTransform _viewport;
			private float _oldBottom;
			protected override bool Available => selector._isOpen && selector._buttonsRoot != null;
			protected override ScrollRect Scroll => selector._buttonsContainer.GetComponentInParent<ScrollRect>(true);

			protected override void Showing()
			{
				var scroll = Scroll;
				_viewport = scroll != null ? scroll.viewport : null;
				if (_viewport == null && scroll != null) _viewport = scroll.GetComponent<RectTransform>();
				if (_viewport == null) return;
				_oldBottom = _viewport.offsetMin.y;

			}

			protected override void Position()
			{
				if (_viewport != null && !Mathf.Approximately(_viewport.offsetMin.y, _oldBottom + Height + 6))
					_viewport.offsetMin = new Vector2(_viewport.offsetMin.x, _oldBottom + Height + 6);
				var toggle = Bounds(selector._toggleButton);
				var area = Bounds(selector._buttonsRoot);
				Place(area.xMin + 2, toggle.yMax + 4, area.width - 4, Height);
			}

			protected override void Scan()
			{
				foreach (var button in selector._buttons)
				{
					if (button == null || button.CustomizationSuite == null ||
						RuntimeCompat.SameObject(button, selector._selectedItem) ||
						!button.transform.IsChildOf(selector._buttonsContainer)) continue;
					var suite = button.CustomizationSuite;
					Row(button, Matches(button._tooltipText) || Matches(suite.NameLocalizationKey.Localized(null)) ||
						Matches(suite.Name) || EnglishNames.Matches(suite.NameLocalizationKey, Query));
				}
			}

			protected override void Hiding(bool closing)
			{
				if (_viewport != null)
				{
					_viewport.offsetMin = new Vector2(_viewport.offsetMin.x, _oldBottom);
					_viewport = null;
				}
				base.Hiding(closing);
			}
		}
	}
}
