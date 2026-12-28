using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SearchBarExtended.Patch
{
	internal sealed record ShopProduct(string Id, string LocalName, string English)
	{
		// Missing translations may use English for display, but never as an implicit search alias.
		internal string Name => LocalName ?? English;

		internal static List<ShopProduct> Load(Stream stream, string language)
		{
			using var document = JsonDocument.Parse(stream);
			var root = document.RootElement;
			var locales = root.GetProperty("locale");
			var en = locales.GetProperty("en");
			bool hasLocal = locales.TryGetProperty(language, out var local);
			var pages = new HashSet<string>();
			foreach (var tab in root.GetProperty("menu").EnumerateArray())
				if (tab.TryGetProperty("pageId", out var page)) pages.Add(page.GetString());

			var available = new HashSet<string>();
			foreach (var price in root.GetProperty("prices").EnumerateArray())
				if (price.GetProperty("status").GetString() == "AVAILABLE")
					available.Add(price.GetProperty("id").GetString());

			var results = new List<ShopProduct>();
			foreach (var page in root.GetProperty("pages").EnumerateArray())
			{
				if (!pages.Contains(page.GetProperty("id").GetString())) continue;
				foreach (var block in page.GetProperty("blocks").EnumerateArray())
				{
					if (!block.TryGetProperty("offerId", out var offer) || !block.TryGetProperty("nameKey", out var label)) continue;
					string id = offer.GetString(), key = label.GetString();
					if (key == null || !available.Contains(id)) continue;
					string english = en.TryGetProperty(key, out var fallback) ? fallback.GetString() : null;
					string name = hasLocal && local.TryGetProperty(key, out var value) ? value.GetString() : null;
					if (string.IsNullOrWhiteSpace(name)) name = null;
					if (name == null && string.IsNullOrWhiteSpace(english)) continue;
					results.Add(new(id, name, english));
					available.Remove(id);
				}
			}
			return results;
		}

		internal bool Matches(string query) => PinyinSearch.Matches(LocalName, query) ||
			(LanguageSearch.Has(SearchRules.EnglishNames) && PinyinSearch.Matches(English, query));
	}
}
