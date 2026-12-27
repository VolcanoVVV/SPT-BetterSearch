using System;
using System.Collections.Generic;
using EFT;
using EFT.Hideout;
using EFT.Quests;
using EFT.SeasonBP;
using EFT.UI.Seasons;
using HarmonyLib;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace SearchBarExtended.Patch
{
	internal static class ProductName
	{
		internal static bool Matches(string id, string query) =>
			!string.IsNullOrWhiteSpace(id) && (Localized(id + " Name", query) ||
				Localized(id + " ShortName", query) || EnglishNames.Matches(id + " Name", query));

		internal static string LocalizedText(string key)
		{
			if (string.IsNullOrEmpty(key)) return null;
			string text = key.Localized(null);
			return text != key ? text : null;
		}

		internal static bool Localized(string key, string query) =>
			PinyinSearch.Matches(SearchHighlight.StripTags(LocalizedText(key)), query);
	}

	[HarmonyPatch(typeof(BattlePassPanel), nameof(BattlePassPanel.Show))]
	internal static class PassSearchPatch
	{
		private static void Postfix(BattlePassPanel __instance) =>
			PanelSearch.Attach(__instance.UI, new Rewards(__instance));

		private sealed class Rewards(BattlePassPanel panel) : PanelSearch(panel, Settings.PassSearch, "搜索奖励")
		{
			private readonly List<BattlePassReward> _matches = new();
			private int _index;
			private BattlePassReward _pending;
			protected override Action<int> Navigate => Move;
			protected override bool Available => panel._battlePass != null && panel._rewardPage != null;
			protected override void Position()
			{
				var grid = Bounds(panel._rewardPage);
				Place(grid.center.x, grid.yMax + 38, grid.width * 0.47f, 28);
				if (_pending != null && !panel._pageBlock) SelectPending();
			}

			private bool Match(BattlePassReward reward)
			{
				if (ProductName.Localized(reward.NameLocalizationKey, Query) ||
					EnglishNames.Matches(reward.NameLocalizationKey, Query)) return true;
				var grant = reward.PrestigeReward;
				if (grant == null || grant.unknown) return false;
				if (grant.type == ERewardType.Tarcoin && (ProductName.Localized("ERewardType/Tarcoin", Query) ||
					Matches("TarCoin") || Query.Equals("TC", StringComparison.OrdinalIgnoreCase))) return true;
				if (ProductName.Matches(grant.target, Query)) return true;
				if (grant.items != null)
					foreach (var item in grant.items)
						if (item != null && ProductName.Matches(item._tpl.ToString(), Query)) return true;
				return false;
			}

			protected override void Apply()
			{
				_pending = null;
				_matches.Clear();
				if (Query.Length == 0) return;
				foreach (var page in panel._battlePass._pages)
					foreach (var reward in page._rewards)
						if (reward != null && Match(reward)) _matches.Add(reward);
				// Rewards within a page are stored in a hash set.
				_matches.Sort((a, b) => a.Page.Index == b.Page.Index
					? a.Index.CompareTo(b.Index) : a.Page.Index.CompareTo(b.Page.Index));
				_index = 0;
				Move(0);
			}

			private void Move(int delta)
			{
				if (_matches.Count == 0) { Progress(0, 0); return; }
				_index = (_index + delta + _matches.Count) % _matches.Count;
				_pending = _matches[_index];
				Progress(_index + 1, _matches.Count);
			}

			private void SelectPending()
			{
				var hit = _pending;
				Marks.Clear();
				if (panel._currentPage?.Index != hit.Page.Index)
					panel._rewardPageControls.InvokePageSelect(hit.Page.Cast<IBattlePassPage>());
				if (panel._pageBlock) return;
				_pending = null;
				panel.SelectReward(hit);
				Mark(panel._rewardView._nameField);
				Mark(panel._rewardView._nameField2);
			}
		}
	}

	// All facilities share the same production panel and the game's async list.
	// FilterBy preserves the original favorite order and handles rows created later.
	[HarmonyPatch(typeof(ProductionPanel), nameof(ProductionPanel.Search))]
	internal static class ProductionSearchPatch
	{
		private static bool Prefix(ProductionPanel __instance, string __0)
		{
			if (!Settings.IsModEnabled || !Settings.ProductionSearch.Value ||
				string.IsNullOrEmpty(__0) || __instance._viewList == null) return true;
			try
			{
				string query = __0.Trim();
				Func<ProductionScheme, bool> filter = scheme => scheme != null &&
					(query.Length == 0 || ProductName.Matches(scheme.endProduct.ToString(), query));
				__instance._viewList.FilterBy(DelegateSupport.ConvertDelegate<Il2CppSystem.Func<ProductionScheme, bool>>(filter));
				return false;
			}
			catch (Exception ex)
			{
				SearchBarExtendedPlugin.LogError("Production search " + ex);
				return true;
			}
		}

		internal static void Refresh()
		{
			foreach (var panel in Resources.FindObjectsOfTypeAll<ProductionPanel>())
				if (panel.isActiveAndEnabled && panel._viewList != null &&
					!string.IsNullOrEmpty(panel._searchInputField?.text)) panel.Search(panel._searchInputField.text);
		}
	}
}
