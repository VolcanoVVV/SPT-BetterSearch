using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using EFT.UI.Browser;
using HarmonyLib;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace SearchBarExtended.Patch
{
	// The SPT shop is a Blazor page. Use a real HTML input for keyboard and IME
	// focus. Keep queries, localization and matching inside the client plugin.
	[HarmonyPatch(typeof(BrowserWindow), nameof(BrowserWindow.Show))]
	internal static class ShopSearchPatch
	{
		private static int _generation;
		private static int _revision;
		internal static void SettingsChanged() => _revision++;
		internal static void Shutdown() => _generation++;

		private static void Postfix(BrowserWindow __instance)
		{
			int generation = ++_generation;
			if (__instance.BrowserType == EBrowserType.Shop)
				SearchBarExtendedPlugin.Instance.RunCoroutine(Watch(__instance, generation));
		}

		private static IEnumerator Watch(BrowserWindow window, int generation)
		{
			var state = new Session();
			while (window != null && generation == _generation)
			{
				yield return new WaitForSecondsRealtime(0.15f);
				if (generation != _generation || window == null || !window.isActiveAndEnabled ||
					window.BrowserType != EBrowserType.Shop) yield break;
				try { state.Tick(window); }
				catch (Exception ex)
				{
					SearchBarExtendedPlugin.LogError("Shop search " + ex.GetType().Name);
					yield break;
				}
			}
		}

		private sealed class Session
		{
			private Task<List<ShopProduct>> _catalog;
			private string _language, _previous, _reply;
			private int _seenRevision = -1;
			private float _pendingUntil;
			private bool _installed;

			internal void Tick(BrowserWindow window)
			{
				var wrapper = window._webView;
				if (wrapper == null || !wrapper.IsInitialized) return;
				var web = wrapper.WebView;
				if (web == null || !Uri.TryCreate(window.InitialUrl, UriKind.Absolute, out var home) ||
					!Uri.TryCreate(web.Url, UriKind.Absolute, out var current) ||
					current.Scheme != home.Scheme || current.Authority != home.Authority ||
					!current.AbsolutePath.StartsWith("/shop/", StringComparison.Ordinal)) return;
				if (!Settings.IsModEnabled || !Settings.ShopSearch.Value)
				{
					if (_installed) web.ExecuteJavaScript("window.volcanoShop?.remove()");
					_installed = false;
					return;
				}

				if (_language != LanguageText.Code)
				{
					string code = _language = LanguageText.Code;
					string file = Path.Combine(BepInEx.Paths.GameRootPath, "SPT_Runtime", "SPT_Data", "database", "shop", "content.json");
					_catalog = Task.Run(() =>
					{
						using var stream = File.OpenRead(file);
						return ShopProduct.Load(stream, code);
					});
				}
				if (!_catalog.IsCompleted) return;
				var products = _catalog.GetAwaiter().GetResult();
				if (!_installed || _seenRevision != _revision || _reply == "mount")
				{
					_seenRevision = _revision;
					_installed = true;
					_previous = _reply = null;
					string hint = JsonSerializer.Serialize(LanguageText.Get("搜索在售商品"));
					web.ExecuteJavaScript(Install.Replace("HINT_TEXT", hint).Replace("BAR_HEIGHT", Settings.Height("扩展包商店搜索").ToString()));
				}

				if (_reply?.StartsWith("q:", StringComparison.Ordinal) == true)
				{
					string query = _reply[2..].Trim();
					_reply = null;
					if (query != _previous && query.Length is > 0 and <= 96)
					{
						var hits = new List<object>();
						foreach (var item in products)
						{
							if (!item.Matches(query)) continue;
							int start = item.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase), length = query.Length;
							if (start < 0 && PinyinSearch.HighlightEnabled)
								PinyinSearch.TryGetExtendedRange(item.Name, query, out start, out length);
							hits.Add(new { item.Id, item.Name, start = Settings.HighlightEnabled && Settings.ExtraHighlight.Value ? start : -1, length });
						}
						Color32 c = Settings.HighlightColorValue;
						string color = $"#{c.r:X2}{c.g:X2}{c.b:X2}{c.a:X2}";
						var results = new { query, hits, color, count = LanguageText.Count(hits.Count) };
						web.ExecuteJavaScript("window.volcanoShop?.show(" + JsonSerializer.Serialize(results) + ")");
					}
					_previous = query;
				}
				if (_pendingUntil > Time.unscaledTime) return;
				_pendingUntil = Time.unscaledTime + 2;
				var callback = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<string>>(
					(Action<string>)(value => { _reply = value; _pendingUntil = 0; }));
				web.ExecuteJavaScript("window.volcanoShop?.poll() ?? 'mount'", callback);
			}
		}

		private const string Install = """
			(() => {
				if (!document.body) return;
				const old = window.volcanoShop;
				const box = document.createElement('div'), input = document.createElement('input'),
					list = document.createElement('div');
				input.type = 'search';
				input.placeholder = HINT_TEXT;
				input.maxLength = 96;
				input.value = old?.input.value || '';
				old?.remove();
				box.style.cssText = 'position:fixed;z-index:20;color:#ece9d7;font:1vw sans-serif';
				input.style.cssText = 'width:100%;height:100%;background:#0c1013dd;border:1px solid #989d99;padding:0 .6em;color:inherit;font:inherit;user-select:text';
				list.style.cssText = 'position:absolute;width:100%;max-height:55vh;overflow:auto;background:#131719f7;border:1px solid #76786d';
				list.hidden = true;
				box.hidden = true;
				box.append(input,list);
				document.body.append(box);
				input.oninput = () => { list.hidden = !input.value.trim() || list.dataset.query !== input.value.trim(); };
				input.onfocus = () => { list.hidden = !input.value.trim() || list.dataset.query !== input.value.trim(); };
				input.onkeydown = e => {
					e.stopPropagation();
					if (e.isComposing) return;
					if (e.key === 'Escape') { input.value = ''; list.hidden = true; }
					if (e.key === 'Enter' && !list.hidden) list.querySelector('a')?.click();
				};
				box.onfocusout = e => { if (!box.contains(e.relatedTarget)) list.hidden = true; };
				window.volcanoShop = {
					input, remove() { box.remove(); delete window.volcanoShop; },
					poll() {
						const nav = document.querySelector('.shop-page .main-layout__item-nav');
						box.hidden = !nav || !/^\/shop\/[^/]+\/?$/.test(location.pathname);
						if (box.hidden) { list.hidden = true; return 'q:'; }
						const r = nav.getBoundingClientRect();
						box.style.right = (innerWidth - r.right + r.width * .015) + 'px';
						const height = r.height * BAR_HEIGHT / 50;
						box.style.top = (r.top + (r.height-height)/2) + 'px';
						box.style.height = height + 'px';
						box.style.fontSize = (height * .55) + 'px';
						box.style.width = (r.width * .29) + 'px';
						return 'q:' + input.value;
					},
					show({query,hits,color,count}) {
						if (input.value.trim() !== query || box.hidden) return;
						list.dataset.query = query;
						list.replaceChildren();
						const total = document.createElement('div');
						total.style.padding = '.45em';
						total.textContent = count;
						list.append(total);
						for (const {Id,Name,start,length} of hits) {
							const a = document.createElement('a');
							a.href = location.pathname.replace(/\/$/, '') + '/catalog-item/' + encodeURIComponent(Id) +
								'?code=' + encodeURIComponent(new URLSearchParams(location.search).get('code') || 'en');
							a.style.cssText = 'display:block;padding:.65em;color:inherit;cursor:pointer;border-top:1px solid #414443';
							a.onmouseenter = () => a.style.background = '#415056';
							a.onmouseleave = () => a.style.background = '';
							if (start >= 0) {
								const m = document.createElement('span');
								m.style.background = color;
								m.textContent = Name.slice(start,start+length);
								a.append(Name.slice(0,start),m,Name.slice(start+length));
							} else a.textContent = Name;
							list.append(a);
						}
						list.hidden = document.activeElement !== input;
					}
				};
			})()
			""";
	}
}
