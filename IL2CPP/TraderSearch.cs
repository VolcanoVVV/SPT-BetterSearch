using System;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace SearchBarExtended.Patch
{
	[HarmonyPatch(typeof(TraderDealScreen), nameof(TraderDealScreen.Show))]
	internal static class TraderSearchPatch
	{
		private static void Postfix(TraderDealScreen __instance) =>
			PanelSearch.Attach(__instance.UI, new Merchandise(__instance));
	}

	internal sealed class Merchandise(TraderDealScreen screen)
		: PanelSearch(screen, Settings.MerchandiseSearch, "搜索商品")
	{
		protected override bool Available => screen._traderScroll != null && screen._traderScroll.isActiveAndEnabled;
		private RectTransform _deal;
		private TraderItemIndex _index;
		private float _top;
		private float _normalRight;
		private bool _warning;
		protected override void Showing()
		{
			_deal = screen.GetComponent<RectTransform>();
			_top = _deal.offsetMax.y;
			_normalRight = Field.textViewport.offsetMax.x;
		}

		protected override void Position()
		{
			// Reserve a row below the trader cards. Keep the lower edge fixed.
			float top = _top - Height - 4;
			if (!Mathf.Approximately(_deal.offsetMax.y, top))
				_deal.offsetMax = new Vector2(_deal.offsetMax.x, top);
			var area = Bounds(screen._traderScroll);
			float toolbar = Mathf.Max(Bounds(screen._allItemsTab).yMax, Bounds(screen._updateAssort).yMax);
			Place(area.xMin, toolbar + 3, area.width, Height);
		}

		protected override void Hiding(bool closing)
		{
			if (_deal != null) _deal.offsetMax = new Vector2(_deal.offsetMax.x, _top);
			_deal = null;
			_index = null;
		}

		protected override void Apply()
		{
			bool warn = Query.Length > 0 && SelectedFields() == default;
			if (warn != _warning)
			{
				_warning = warn;
				var viewport = Field.textViewport;
				viewport.offsetMax = new Vector2(_normalRight - (warn ? 160f : 0f), viewport.offsetMax.y);
				Counter.gameObject.SetActive(warn);
			}
			if (warn)
			{
				Counter.rectTransform.offsetMin = new Vector2(-184f, 2f);
				Counter.rectTransform.offsetMax = new Vector2(-26f, -2f);
				Counter.text = LanguageText.Get("未选择商品搜索范围");
			}
			var grid = screen._traderGridView;
			if (grid == null || grid._items == null || grid._parentStash == null || !grid.isActiveAndEnabled) return;
			grid.ApplyFilter();
			// Magnification uses the current viewport to create and recycle item
			// views. Move it to the first row before requesting the new visible set.
			if (Query.Length == 0)
			{
				_index = null;
				ResetViewport(grid);
			}
			grid.MagnifyIfPossible();
		}

		private void ResetViewport(TradingGridView view)
		{
			if (view.Grid == null || screen._traderScroll == null) return;
			screen._traderScroll.StopMovement();
			if (view._rectTransform != null)
				view.OnGridResized(view.Grid.GridWidth, view.Grid.GridHeight);
			screen.ResetTraderGridScroll();
			screen._traderScroll.verticalNormalizedPosition = 1f;
		}

		private static TraderFields SelectedFields() =>
			new(Settings.TraderFullName.Value, Settings.TraderShortName.Value, Settings.TraderDescription.Value,
				Settings.TraderStats.Value, Settings.TraderEffects.Value);

		internal static void Repack(TradingGridView view)
		{
			if (view._items == null || view._parentStash == null || view.Grid == null) return;
			var owner = view.GetComponentInParent<TraderDealScreen>(true);
			if (owner == null || !RuntimeCompat.SameObject(view, owner._traderGridView)) return;
			var bar = Find<Merchandise>(owner);
			if (bar == null || bar.Query.Length == 0) return;

			// Take the game's newly sorted, category/loyalty-filtered assortment.
			// Pack only matching offers into a fresh display grid, never the stash.
			var original = view.Grid;
			var packed = new ReferenceGrid(original.ID, original.GridWidth, 25, true, false,
				Array.Empty<ItemFilter>(), view._parentStash, false);
			bool literal = Settings.TraderLiteralNames.Value;
			var fields = SelectedFields();
			var index = bar._index ??= new TraderItemIndex();
			index.Begin(view._items.Pointer, fields);
			foreach (var item in original.ItemCollection.ItemsKeyList)
				if (index.Matches(item, bar.Query, literal)) packed.AddAnywhere(item, EErrorHandlingType.Log);
			view.Grid = packed;

			// MagnifyIfPossible creates missing views, but existing ones can keep
			// stale cell coordinates across edits (e.g. C -> CC -> C).
			if (view.ItemViews != null)
			{
				foreach (var icon in view.ItemViews.Values)
				{
					if (icon == null || icon.BeingDragged) continue;
					var item = icon.Item;
					var cell = item != null ? packed.GetItemLocation(item) : null;
					bool visible = cell != null;
					if (icon.gameObject.activeSelf != visible) icon.gameObject.SetActive(visible);
					if (!visible) continue;
					if (icon.ItemRotation != cell.r) icon.Rotate();
					view.SetItemViewPosition(icon, cell);
				}
			}
			bar.ResetViewport(view);
		}
	}

	[HarmonyPatch(typeof(TradingGridView), nameof(TradingGridView.ApplyFilter))]
	internal static class TraderGridSearchPatch
	{
		private static void Postfix(TradingGridView __instance)
		{
			try { Merchandise.Repack(__instance); }
			catch (Exception ex) { SearchBarExtendedPlugin.LogError("Trader search " + ex); }
		}
	}

	// Bind to the clothing service itself. No trader IDs or assumptions about
	// which side, offers or purchase states are available on a given server.
	[HarmonyPatch(typeof(TacticalClothingView), nameof(TacticalClothingView.Show))]
	internal static class ClothingServicePatch
	{
		private static void Postfix(TacticalClothingView __instance)
		{
			PanelSearch.Attach(__instance.UI, new ClothingColumn(__instance, true));
			PanelSearch.Attach(__instance.UI, new ClothingColumn(__instance, false));
		}
	}

	internal sealed class ClothingColumn(TacticalClothingView service, bool upper)
		: RowSearch(service, Settings.ClothingSearch, upper ? "搜索上衣" : "搜索下装")
	{
		private RectTransform Rows => upper ? service._upperBodyList : service._lowerBodyList;
		protected override bool Available => Rows != null && Rows.gameObject.activeInHierarchy;
		protected override ScrollRect Scroll => Rows.GetComponentInParent<ScrollRect>(true);
		private int _children = -1;

		protected override void Position()
		{
			var area = Scroll != null ? Bounds(Scroll) : Bounds(Rows);
			Place(area.xMin + area.width * 0.24f, area.yMax + 4, area.width * 0.71f, 25);
			if (_children == Rows.childCount) return;
			_children = Rows.childCount;
			Invalidate();
		}

		protected override void Scan()
		{
			foreach (var item in Rows.GetComponentsInChildren<ClothingItem>(false))
			{
				bool match = TraderName.Matches(item._clothingName?.text, Query, Settings.TraderLiteralNames.Value);
				Row(item, match);
				if (match) Mark(item._clothingName);
			}
		}

		internal static void Refresh(TacticalClothingView service) => InvalidateAll<ClothingColumn>(service);
	}

	[HarmonyPatch(typeof(TacticalClothingView), nameof(TacticalClothingView.ValidateFilter))]
	internal static class ClothingFilterPatch
	{
		private static void Postfix(TacticalClothingView __instance) => ClothingColumn.Refresh(__instance);
	}

	[HarmonyPatch(typeof(TacticalClothingView), nameof(TacticalClothingView.UpdateViews))]
	internal static class ClothingRefreshPatch
	{
		private static void Postfix(TacticalClothingView __instance) => ClothingColumn.Refresh(__instance);
	}
}
