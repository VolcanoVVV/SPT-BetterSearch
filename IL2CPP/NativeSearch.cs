using System;
using System.Reflection;
using EFT;
using EFT.Builds;
using EFT.InventoryLogic;
using EFT.ProfileEditor.UI;
using EFT.UI;
using EFT.UI.Builds;
using EFT.UI.Matchmaker;
using HarmonyLib;
using UnityEngine;
using Mastery = Il2CppSystem.Collections.Generic.KeyValuePair<string, EFT.Mastering>;
using Players = Il2CppSystem.Collections.Generic.List<EFT.UI.Matchmaker.RaidPlayer>;

namespace SearchBarExtended.Patch
{
	// Native controls don't share a search event. Extend the local filter at the
	// list/predicate boundary. Never substitute text in the underlying input.
	internal static class NativeSearch
	{
		internal static bool Enabled(string query) => Settings.IsModEnabled &&
			Settings.NativeSearch.Value && !string.IsNullOrWhiteSpace(query);

		internal static bool Matches(string value, string query) =>
			PinyinSearch.Matches(SearchHighlight.StripTags(value), query);

		internal static bool ItemName(Item item, string query)
		{
			var template = item?.Template;
			if (template == null) return false;
			string key = template.NameLocalizationKey;
			return ProductName.Localized(key, query) || ProductName.Localized(template.ShortNameLocalizationKey, query) ||
				EnglishNames.Matches(key, query);
		}

		// Include only items already created by the native slot/availability filter.
		// The original handler still handles empty text, brief names and custom labels.
		internal static void IncludeMatches<T>(TemplateList<Item, T> list, string filter) where T : Component
		{
			if (!Enabled(filter) || list?.Views == null || !list.IsAlive) return;
			string query = filter.Trim();
			foreach (var pair in list.Views)
			{
				var row = pair.Value;
				if (row != null && !row.gameObject.activeSelf && ItemName(pair.Key, query))
					row.gameObject.SetActive(true);
			}
		}

		internal static void Weapon(Mastery skill, string type, string name, ref bool match)
		{
			if (match || !Enabled(name)) return;
			if (ProductName.Matches(skill.Key, name.Trim()) && MasteringContainer<MasteringPanel>.AcceptableWeaponType(skill, type))
				match = true;
		}
	}

	[HarmonyPatch(typeof(TasksScreen), nameof(TasksScreen.OnSearchTextChanged))]
	internal static class JournalSearchPatch
	{
		private static void Postfix(TasksScreen __instance, string __0)
		{
			if (!NativeSearch.Enabled(__0) || __instance._notes == null) return;
			string query = __0.Trim();
			int visible = 0;
			foreach (var row in __instance._notes)
			{
				if (row == null) continue;
				if (!row.gameObject.activeSelf && row.Note != null && NativeSearch.Matches(row.Note.Text, query))
					row.gameObject.SetActive(true);
				if (row.isActiveAndEnabled) visible++;
			}
			if (__instance._notesCounter != null)
				__instance._notesCounter.text = $"{visible}/{__instance._notes.Count}";
		}
	}

	[HarmonyPatch(typeof(EquipItemWindow), nameof(EquipItemWindow.CheckFilter))]
	internal static class EquipSearchPatch
	{
		private static void Postfix(EquipItemWindow __instance) =>
			NativeSearch.IncludeMatches(__instance._viewList, __instance._filter);
	}

	[HarmonyPatch(typeof(SimpleEquipmentItemSelector), nameof(SimpleEquipmentItemSelector.Search))]
	internal static class EquipmentSelectorPatch
	{
		private static void Postfix(SimpleEquipmentItemSelector __instance, string __0) =>
			NativeSearch.IncludeMatches(__instance._equipmentItemViews, __0);
	}

	[HarmonyPatch]
	internal static class EquipmentPresetSearchPatch
	{
		// CheckFilter is inlined. Locate the predicate used for both the initial
		// filter and asynchronously added builds without pinning its compiler index.
		private static MethodBase TargetMethod() => AccessTools.FirstMethod(typeof(EquipmentBuildsScreen), method =>
			method.Name.StartsWith("_CheckFilter_b__", StringComparison.Ordinal) && method.ReturnType == typeof(bool) &&
			method.GetParameters() is [{ ParameterType: var type }] && type == typeof(EquipmentBuildsScreen.EquipmentBuildWrapper));

		private static void Postfix(EquipmentBuildsScreen __instance, EquipmentBuildsScreen.EquipmentBuildWrapper __0, ref bool __result)
		{
			if (!__result && NativeSearch.Enabled(__instance._filter))
				__result = NativeSearch.Matches(__0?.Build?.Name, __instance._filter.Trim());
		}
	}

	[HarmonyPatch(typeof(MagPresetsListView), nameof(MagPresetsListView.SearchHandler))]
	internal static class MagazineSearchPatch
	{
		private static void Postfix(MagPresetsListView __instance, string __0)
		{
			if (!NativeSearch.Enabled(__0) || __instance._presets == null) return;
			string query = __0.Trim();
			foreach (var preset in __instance._presets)
			{
				var build = preset?.Build;
				if (build == null || preset.View == null || preset.View.gameObject.activeSelf) continue;
				if (NativeSearch.Matches(build.Name, query) ||
					NativeSearch.Matches(MagBuildsStorage.GetCaliberName(build.Caliber), query))
					preset.View.ShowGameObject();
			}
		}
	}

	// The two name-only helpers are inlined into AcceptableFilter on IL2CPP.
	[HarmonyPatch(typeof(MasteringContainer<MasteringPanel>), nameof(MasteringList.AcceptableFilter))]
	internal static class WeaponListSearchPatch
	{
		private static void Postfix(Mastery skill, string weaponType, string weaponName, ref bool __result) =>
			NativeSearch.Weapon(skill, weaponType, weaponName, ref __result);
	}

	[HarmonyPatch(typeof(MasteringContainer<MasteringIcon>), nameof(MasteringThumbs.AcceptableFilter))]
	internal static class WeaponGridSearchPatch
	{
		private static void Postfix(Mastery skill, string weaponType, string weaponName, ref bool __result) =>
			NativeSearch.Weapon(skill, weaponType, weaponName, ref __result);
	}

	[HarmonyPatch(typeof(RaidReadyList), nameof(RaidReadyList.RebuildDisplayList))]
	internal static class PartySearchPatch
	{
		internal sealed record Snapshot(Players Players, string Filter);

		private static void Prefix(RaidReadyList __instance, out Snapshot __state)
		{
			__state = null;
			string filter = __instance._filter;
			var players = __instance._sortedPlayersBuffer;
			if (!NativeSearch.Enabled(filter) || players == null) return;
			var matches = new Players();
			string query = filter.Trim();
			foreach (var player in players)
			{
				var info = player?.Info;
				if (info != null && (NativeSearch.Matches(info.Nickname, query) ||
					NativeSearch.Matches(info.CorrectedNickname, query))) matches.Add(player);
			}
			__state = new Snapshot(players, filter);
			__instance._sortedPlayersBuffer = matches;
			__instance._filter = string.Empty;
		}

		private static void Finalizer(RaidReadyList __instance, Snapshot __state)
		{
			if (__state == null || __instance == null) return;
			__instance._sortedPlayersBuffer = __state.Players;
			__instance._filter = __state.Filter;
		}
	}
}
