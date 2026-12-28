using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using SearchBarExtended.Patch;
using static SearchBarExtended.Settings;

namespace SearchBarExtended
{
	// ConfigurationManager reads these public fields by name from ConfigDescription.Tags.
	// Keep the original ConfigDefinitions so switching languages never rewrites user settings.
	internal sealed class ConfigurationManagerAttributes
	{
		public string DispName, Category, Description;
		public bool? Browsable, IsAdvanced;
		public int? Order;
		public BepInPlugin PluginInfo;
	}

	internal sealed class LocalizedConfig(ConfigFile file)
	{
		internal const string LanguageSection = "8. 搜索语言";
		private readonly List<(ConfigEntryBase Entry, ConfigurationManagerAttributes Tag, string Language)> _entries = new();
		private readonly Dictionary<ConfigEntryBase, ConfigurationManagerAttributes> _tags = new();
		private readonly Dictionary<ConfigEntry<bool>, SearchRules> _rules = new();

		internal ConfigEntry<T> Bind<T>(string section, string key, T value, string description) =>
			Bind(section, key, value, new ConfigDescription(description));

		internal ConfigEntry<T> Bind<T>(string section, string key, T value, ConfigDescription description, string language = null)
		{
			var tag = new ConfigurationManagerAttributes();
			var entry = file.Bind(section, key, value, new ConfigDescription(description.Description, description.AcceptableValues, tag));
			_entries.Add((entry, tag, language));
			_tags.Add(entry, tag);
			return entry;
		}

		internal ConfigEntry<bool> ExtendedHighlight { get; private set; }

		internal void BindRules()
		{
			void Rule(SearchRules flag, string key, string language, string tip, bool defaultValue = true) =>
				_rules.Add(Bind(LanguageSection, key, defaultValue, new ConfigDescription(tip), language), flag);
			Rule(SearchRules.Separators, "Ignore separators", "en", "Match AK-74 with ak74.");
			Rule(SearchRules.Yo, "Fold Yo", "ru", "Не различать ё и е.");
			Rule(SearchRules.Transliteration, "Transliterate", "ru", "Искать кириллицу латиницей.");
			Rule(SearchRules.Kana, "Kana", "jp", "かな・全角半角の統一。");
			Rule(SearchRules.Romaji, "Romaji", "jp", "ローマ字で検索します。");
			Rule(SearchRules.Readings, "Kanji", "jp", "IPADICで漢字の読みを検索します。");
			Rule(SearchRules.Initials, "Choseong", "kr", "초성으로 검색합니다.");
			Rule(SearchRules.Jamo, "Jamo", "kr", "자모로 검색합니다.");
			Rule(SearchRules.Spaces, "Spaces", "kr", "띄어쓰기를 무시합니다.");
			Rule(SearchRules.EnglishNames, "英文物品别名", null,
				"默认只查当前语言的物品名。开启后也查英文全名和简称，例如用 Bolts 搜索螺栓。", defaultValue: false);
			ExtendedHighlight = Bind(LanguageSection, "扩展匹配高亮", true, "高亮使用语言规则命中的文字。");
			Translate();
			ApplyRules();
		}

		internal void Translate()
		{
			var plugin = new BepInPlugin(SearchBarExtendedPlugin.PluginGuid,
				LanguageText.Get(SearchBarExtendedPlugin.PluginName), SearchBarExtendedPlugin.PluginVersion);
			string code = LanguageText.Code;
			foreach (var (entry, tag, language) in _entries)
			{
				string key = entry.Definition.Key;
				string section = entry.Definition.Section;
				bool visible = language == null || language == code;
				if (section == "3. 拼音搜索") visible = code == "ch";
				if (key == "搜索栏中文最小长度") visible = code is "ch" or "kr" or "jp";
				if (key == "英文物品别名") visible = code != "en";
				if (entry == ExtendedHighlight) visible = code != "ch";
				tag.Browsable = visible;
				tag.PluginInfo = plugin;
				tag.Category = LanguageText.Get(section);
				tag.IsAdvanced = false;
				string[] parts = LanguageText.Get(key).Split('~', 2);
				tag.DispName = parts[0];
				if (entry == Settings.EnablePinyinResultHighlight && code == "ch") tag.DispName = "高亮拼音匹配";
				if (entry == CharacterPinyin && code == "ch") tag.DispName = "启用扩展匹配";
				if (entry == ExtraHighlight && code == "ch") tag.DispName = "附加界面文字高亮";
				tag.Description = section == Settings.HeightSection ? LanguageText.Get("按界面单位调整搜索框高度，字体随高度缩放。") :
					parts.Length == 2 ? parts[1] : entry.Description.Description;
				if (entry == Settings.EnablePinyinResultHighlight && code == "ch")
					tag.Description = "高亮拼音和首字母对应的文字，关闭后仍高亮原文。";
				if (entry == Settings.CharacterPinyin && code == "ch")
					tag.Description = "在支线与行动任务中补充拼音匹配。公开奖励是否匹配英文名由“英文物品别名”控制。";
			}
			Arrange();
		}

		// Only alter F12 metadata. Persisted keys and language eligibility stay independent
		// of ConfigurationManager's Advanced filter, including after language switches.
		private void Arrange()
		{
			string category = null;
			int order = 0;
			void Group(string key) => category = LanguageText.Get(key);
			void Add(ConfigEntryBase entry, bool advanced = false, string prefix = null, string label = null)
			{
				var tag = _tags[entry];
				tag.Category = category;
				tag.Order = --order; // ConfigurationManager sorts higher values first.
				tag.IsAdvanced = advanced;
				if (label != null) tag.DispName = LanguageText.Get(label).Split('~', 2)[0];
				if (prefix != null) tag.DispName = LanguageText.Get(prefix) + " · " + tag.DispName;
			}
			void Details(string prefix, params ConfigEntryBase[] entries)
			{
				foreach (var entry in entries) Add(entry, true, prefix);
			}

			Group("01. 基础与语言");
			Add(ModEnabled);
			Add(EnablePinyinSearch);
			Add(EnablePinyinInitialSearch);
			foreach (var entry in _rules.Keys) Add(entry);
			Add(GlobalHighlight);
			Add(HighlightColor, label: "全局高亮颜色");
			Add(GlobalHistory);
			Add(BarScale);
			Details(null, PinyinSearchMinimumLength, EnablePinyinResultHighlight, ExtendedHighlight, ExtraHighlight);

			Group("02. 市场、手册与仓库");
			Add(FixFleaSearch);
			Add(FixHandbookSearch);
			Add(IncludeCategories);
			Add(FixStashSearch);
			Details("跳蚤市场", FleaSearchCjkMinLength, FleaSearchLatinMinLength, FleaSearchDebounceSeconds);
			Details("手册与配装", HandbookSearchCjkMinLength, HandbookSearchLatinMinLength, HandbookSearchDebounceSeconds);
			Details("仓库", StashSearchDebounceSeconds);

			Group("03. 商人商品与服装");
			Add(MerchandiseSearch);
			Add(TraderFullName);
			Add(TraderShortName);
			Add(TraderDescription);
			Add(TraderStats);
			Add(TraderEffects);
			Add(ClothingSearch);
			Add(TraderLiteralNames, label: "商品与商人服装仅匹配原文");

			Group("04. 任务与剧情");
			Add(EnableTaskListSearchBar, label: "商人任务搜索栏");
			Add(CharacterPinyin, prefix: "角色任务");
			Add(StoryBar, prefix: "剧情");
			Details("商人任务", SearchTaskTitle, SearchTaskDescription, SearchTaskObjectives, SearchTaskLocation, SearchUnacceptedObjectives);
			Details("角色任务", CharacterTitle, CharacterDescription, CharacterTrader, CharacterLocation, CharacterTargets, CharacterRewards);
			Details("剧情", StoryTitle, StoryNotes, StoryObjectives, StoryHighlight);

			Group("05. 成就与角色");
			Add(AchievementBar, prefix: "成就");
			Add(SkillSearch);
			Add(FaceSearch);
			Add(VoiceSearch);
			Add(WardrobeSearch);
			Add(SkillDescription, true);
			Details("成就", AchievementTitle, AchievementDescription, AchievementObjectives, AchievementRarity, AchievementSide,
				AchievementStatus, AchievementHighlight);

			Group("06. 消息与其他界面");
			Add(ContactSearch);
			Add(HistorySearch);
			Add(ProductionSearch);
			Add(ShopSearch);
			Add(PassSearch);
			Add(Settings.NativeSearch);

			Group("07. 记住上次输入");
			Add(KeepFleaSearchHistory, true, "跳蚤市场", "记住上次输入");
			Add(KeepHandbookSearchHistory, true, "手册", "记住上次输入");
			Add(KeepBuildsSearchHistory, true, "预设配装", "记住上次输入");
			Add(KeepStashSearchHistory, true, "仓库", "记住上次输入");
			Add(KeepTaskSearchHistoryOnFocus, true, "商人任务", "记住上次输入");
			Add(AchievementHistory, true, "成就", "记住上次输入");

			Group("08. 搜索框高度");
			foreach (var (entry, _, _) in _entries)
				if (entry.Definition.Section == HeightSection) Add(entry, true, "高度");
		}

		internal void ApplyRules()
		{
			SearchRules flags = SearchRules.None;
			foreach (var (entry, tag, _) in _entries)
				if (tag.Browsable == true && entry is ConfigEntry<bool> option && option.Value &&
					_rules.TryGetValue(option, out var flag)) flags |= flag;
			LanguageSearch.Configure(Settings.IsModEnabled ? flags : SearchRules.None);
			if (LanguageSearch.Has(SearchRules.Readings)) Japanese.WarmDictionary();
		}

		internal static void RefreshWindow()
		{
			foreach (var plugin in IL2CPPChainloader.Instance.Plugins.Values)
			{
				object manager = plugin.Instance;
				if (manager?.GetType().FullName != "ConfigurationManager.ConfigurationManager") continue;
				manager.GetType().GetMethod("BuildSettingList", Type.EmptyTypes)?.Invoke(manager, null);
				break;
			}
		}
	}
}
