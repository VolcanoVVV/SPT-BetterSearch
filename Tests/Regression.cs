using System;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using SearchBarExtended;
using SearchBarExtended.Patch;
using static SearchBarExtended.Patch.SearchHighlight;

const string mark = "<mark=#FFF00080>";
int total = 0;
void Check(bool ok, string name)
{
	if (!ok) throw new Exception("Failed: " + name);
	total++;
}

Check(PinyinSearch.Initialize(), "load pinyin library");
TraderItemTests.Run(Check);
foreach (bool literal in new[] { false, true })
{
	Check(TraderName.Matches("Luger CCI", "cc", literal), "case-insensitive trader name");
	Check(TraderName.Matches("THICC 武器箱", "武器箱", literal), "localized trader name");
	Check(!TraderName.Matches(null, "cc", literal), "missing trader name");
	Check(!TraderName.Matches("<color=#CC0000>导轨</color>", "cc", literal), "ignore markup");
	Check(TraderName.Matches("全尺寸导轨", "CC", literal) == !literal, "trader initials");
	Check(TraderName.Matches("多插槽", "chacao", literal) == !literal, "trader full pinyin");
	Check(TraderName.Matches("Nordic Corvette 7.62x51 AR-10膛口制退器", "CC", literal) == !literal, "trader word boundary");
}
foreach (string level in new[] { "40", "等级：40", "Lv. 40", "Level 40", "уровень 40", "レベル40", "레벨 40" })
	Check(new SkillQuery(level).Level == 40, "displayed skill level " + level);
const string buffLabel = "提升饮食的增益效果 <color=#54c1ff>40%</color>";
foreach (string q in new[] { "饮食", "提升饮食", "yinshi", "zyxg", "40%", "40％", "提升饮食的增益效果40%" })
	Check(new SkillQuery(q).Matches(buffLabel), "visible skill buff " + q);
Check(!new SkillQuery("40").Matches(buffLabel), "a bare level must not match buff values");
Check(!new SkillQuery("40%").Matches("降低时间 4%"), "distinct percentages");
Check(!new SkillQuery("40%").Matches("降低时间 140%"), "exclude longer percentages");
Check(!new SkillQuery("40%").Matches("降低时间 1.40%"), "exclude decimal suffix");
Check(new SkillQuery("zyxg40%").Matches(buffLabel), "skill initials with percentage");
Check(new SkillQuery("负面效果").Matches("降低针剂和饮食的负面效果作用时间 40%"), "second metabolism buff");
Check(!new SkillQuery("54c1ff").Matches(buffLabel), "exclude TMP color data");
Check(new SkillQuery("dx").Matches("代谢"), "skill initials");
Check(new SkillQuery("daixie").Matches("代谢"), "skill pinyin");
foreach (string input in new[] { "力量", "liliang", "ll" })
{
	var query = new SkillQuery(input);
	var extended = new SkillQuery(input, includeDescription: true);
	var skillMarks = new SearchMarks();
	foreach (var (name, description) in new[] {
		("耐力", "耐力影响跑步或跳跃时的耐力量和耐力消耗率"),
		("健康", "健康技能可以在提升力量、耐力和活力技能时间接得到提升。") })
	{
		var title = new TMPro.TMP_Text { text = name };
		var body = new TMPro.TMP_Text { text = description };
		Check(!query.Matches(name) && !query.Matches(description, description: true), "skip descriptions " + input + name);
		Check(extended.Matches(description, description: true), "opt-in description " + input + name);
		extended.Mark(skillMarks, title);
		extended.Mark(skillMarks, body, description: true);
		Check(title.text == name && body.text.Contains(mark + "力量</mark>"), "mark only the description " + input + name);
		query.Mark(skillMarks, body, description: true);
		Check(body.text == description, "clear disabled description " + input + name);
	}
	var strength = new TMPro.TMP_Text { text = "力量" };
	query.Mark(skillMarks, strength);
	Check(strength.text == mark + "力量</mark>", "mark actual skill name " + input);
	var unrelated = new TMPro.TMP_Text { text = "代谢" };
	var effect = new TMPro.TMP_Text { text = "提升力量 5%" };
	query.Mark(skillMarks, unrelated);
	query.Mark(skillMarks, effect);
	Check(unrelated.text == "代谢" && effect.text.Contains(mark + "力量</mark>"), "buff-only hit " + input);
	skillMarks.Clear();
	Check(strength.text == "力量" && effect.text == "提升力量 5%", "clear skill results " + input);
}
var unrelatedPercent = new TMPro.TMP_Text { text = "降低时间 140%" };
new SkillQuery("40%").Mark(new SearchMarks(), unrelatedPercent);
Check(unrelatedPercent.text == "降低时间 140%", "do not mark unrelated percent in another buff");
var mixed = new TMPro.TMP_Text { text = "140% / <b>40%</b> / 1.40% / 40 ％ / 140%" };
var numericMarks = new SearchMarks();
new SkillQuery("40%").Mark(numericMarks, mixed);
Check(mixed.text == $"140% / <b>{mark}40%</mark></b> / 1.40% / {mark}40 ％</mark> / 140%", "only exact percentages in one buff");
new SkillQuery("140%").Mark(numericMarks, mixed);
Check(mixed.text == $"{mark}140%</mark> / <b>40%</b> / 1.40% / 40 ％ / {mark}140%</mark>", "switch percentage without nesting");
numericMarks.Clear();
var compound = new TMPro.TMP_Text { text = buffLabel };
new SkillQuery("zyxg40%").Mark(numericMarks, compound);
Check(compound.text == $"提升饮食的{mark}增益效果</mark> <color=#54c1ff>{mark}40%</mark></color>", "initials and percentage preserve markup");
var levelLabel = new TMPro.TMP_Text { text = "等级 4 / 40" };
new SkillQuery("4").MarkLevel(numericMarks, levelLabel);
Check(levelLabel.text == $"等级 {mark}4</mark> / 40", "exact level highlight");
numericMarks.Clear();
var goals = new[] { "上交物品：“汽车蓄电池”", "上交物品：“火花塞”" };
Check(PinyinSearch.Matches(string.Join(" ", goals), "cs"), "reproduce joined objective false positive");
foreach (bool extendedOnly in new[] {true, false})
{
	Check(!PinyinSearch.MatchesAny(goals, "cs", extendedOnly), "do not cross objective boundaries");
	Check(PinyinSearch.MatchesAny(goals, "hhs", extendedOnly), "match an individual objective");
}
Check(!PinyinSearch.MatchesAny(new[] { "寻找", "飞机" }, "寻找飞机"), "separate literal objectives");
Check(!PinyinSearch.MatchesAny(null, "abc"), "objectives disabled");
Check(!PinyinSearch.Matches("<color=#00FF00>螺栓</color>", "00ff00"), "ignore markup in shared matching");
Check(!PinyinSearch.Matches(mark + "力量</mark>", "mark"), "ignore old highlights");
Check(PinyinSearch.Matches("6B23-1 防弹衣（数码丛林迷彩）","fdy") &&
	PinyinSearch.Matches("6B23-1 防弹衣（数码丛林迷彩）","fangdanyi"), "slot item full and abbreviated search");
Check(PinyinSearch.Matches("阿斯缇亚","asty"), "voice initials");
Check(PinyinSearch.Matches("螺栓", "螺"), "one character");
Check(PinyinSearch.Matches("螺栓", "LUO SHUAN"), "full pinyin");
Check(PinyinSearch.Matches("螺栓", "ls"), "initials");
foreach (var query in new[] { "lvxingjia", "LÜ XING JIA", "lu:xingjia", "luxingjia", "lxj" })
	Check(PinyinSearch.Matches("旅行家", query), "traveller " + query);
Check(PinyinSearch.TryGetPinyinMatchRange("V 旅行家", "lvxingjia", out int offset, out int size)
	&& offset == 2 && size == 3, "umlaut offsets");
Check(!PinyinSearch.Matches("V 旅行家", "uluxingjia"), "preserve literal v");
Check(PinyinSearch.Matches("四海为家", "shwj"), "achievement initials");
Check(PinyinSearch.Matches("生存大师", "shengcundashi"), "achievement title");
Check(PinyinSearch.Matches("从任意地点撤离", "cheli"), "achievement description");
Check(PinyinSearch.Matches("尚未达成", "wdc"), "achievement status");
Check(PinyinSearch.Matches("冰淇淋蛋筒", "bqldt"), "task title");
Check(PinyinSearch.Matches("海关", "haiguan"), "task location");
Check(PinyinSearch.Matches("上交物品", "sjwp"), "task objective");
Check(!PinyinSearch.CanMatchPinyin("海关") && !PinyinSearch.CanMatchPinyin("h"), "native task queries");
Check(!PinyinSearch.Matches("螺栓", "l"), "minimum length");
Check(!PinyinSearch.Matches("螺栓", ""), "empty input");
Check(PinyinSearch.TryGetPinyinMatchRange("A 螺栓 B", "ls", out int start, out int length)
	&& start == 2 && length == 2, "pinyin source range");
Check(MarkMatchPreservingTags("<b>螺</b>栓", "ls") == $"<b>{mark}螺</mark></b>{mark}栓</mark>", "pinyin across tags");
Check(MarkMatchPreservingTags("螺<b>栓</b>螺栓", "螺栓") == $"{mark}螺</mark><b>{mark}栓</mark></b>{mark}螺栓</mark>", "repeated text across tags");
Check(MarkMatchPreservingTags("<color=red>red</color> RED", "red") == $"<color=red>{mark}red</mark></color> {mark}RED</mark>", "ignore tag attributes");
Check(MarkMatchPreservingTags("a < 5", "5") == $"a < {mark}5</mark>", "literal less-than");
Check(MarkMatchPreservingTags("abc", "xx") == "abc", "no match");
Check(MarkMatchPreservingTags("abab", "ab") == $"{mark}ab</mark>{mark}ab</mark>", "adjacent matches");
Check(PinyinSearch.Matches("陨落星辰", "ylxc"), "story chapter");
Check(PinyinSearch.Matches("陨落星辰", "yunluoxingchen"), "story full pinyin");
Check(PinyinSearch.Matches("我和 Mechanic 聊到了坠毁的飞机", "mechanic"), "story mixed text");
Check(PinyinSearch.Matches("在森林找到飞机", "feiji"), "story objective");
var marks = new SearchMarks();
var label = new TMPro.TMP_Text { text = "作为PMC，从塔科夫的每个地区撤离" };
Check(marks.Apply(label, "cheli") && label.text.EndsWith(mark + "撤离</mark>"), "achievement pinyin highlight");
Check(marks.Apply(label, "PMC") && !label.text.Contains(mark + "撤离"), "replace query");
marks.Clear();
Check(!label.richText && label.text == "作为PMC，从塔科夫的每个地区撤离", "restore original");
label.text = "旅行家";
marks.Apply(label, "lxj");
label.text = "四海为家";
marks.Clear();
Check(label.text == "四海为家", "do not overwrite pooled row");
Check(!marks.Apply(label, "四海", false) && !label.richText, "section highlight off");
Check(!marks.Apply(label, "PMC") && label.text == "四海为家", "metadata does not highlight the title");
// The flea market can return an English full/short name while displaying Chinese.
// Reuse the same label across query changes, as the market does when scrolling.
var marketLabel = new TMPro.TMP_Text();
foreach (var (name, alias) in new[]
{
	("SIG Sauer 枪托锁定铰链套件", "SIG LSHA"),
	("SR-3MP 侧导轨（黑红色）", "SR-3MP side rails (Plum)"),
	("SR-3MP 侧导轨（黑色）", "SR-3MP side rails (Black)"),
	("一包钉子", "Pack of nails"),
	("一套工具", "Toolset"),
	("云尔斯顿香烟", "Wilston cigarettes"),
	("力百汀抗生素药片", "Augmentin antibiotic pills"),
	("医疗工具", "Medical tools")
})
{
	marketLabel.text = name;
	Check(PinyinSearch.Matches(alias, "ls") && !PinyinSearch.Matches(name, "ls"), "English-only ls hit " + name);
	Check(marks.Apply(marketLabel, name) && !marks.Apply(marketLabel, "ls") &&
		marketLabel.text == name && !marketLabel.richText, "clear previous mark on alias hit " + name);
}
marketLabel.text = "TerraGroup 蓝色 文件夹";
Check(marks.Apply(marketLabel, "ls") && marketLabel.text == $"TerraGroup {mark}蓝色</mark> 文件夹", "visible initials only");
marketLabel.text = "Twitch Rivals 2020 半面巾";
Check(marks.Apply(marketLabel, "ls") && marketLabel.text == $"Twitch Riva{mark}ls</mark> 2020 半面巾", "visible literal only");
marks.Clear(marketLabel);
marks.Apply(label, "四海");
Check(marks.Source(label) == "四海为家", "search source is unmarked");
marks.Apply(label, "四海");
Check(label.text == mark + "四海</mark>为家", "same result never nests marks");
label.text = "<mark=#FF0000>新内容</mark>";
marks.Clear();
Check(label.text == "<mark=#FF0000>新内容</mark>" && label.richText, "keep external marks when a pooled label changes");
Check(!marks.Apply(label, "新内容"), "never nest a mod mark in an external mark");
marks.Clear();
label = new TMPro.TMP_Text();
const string objective = "以幸存状态撤离海关: 0/1";
foreach (string term in new[] { "海关", "haiguan", "hg" })
{
	label.text = objective;
	Check(PinyinSearch.Matches(objective, term) && marks.Apply(label, term) &&
		label.text == $"以幸存状态撤离{mark}海关</mark>: 0/1", "objective tooltip " + term);
	marks.Clear();
	Check(label.text == objective && !label.richText, "restore objective tooltip " + term);
}
label.text = "我和 <b>Mechanic</b> 聊到了飞机";
label.richText = true;
Check(marks.Apply(label, "feiji") && label.text == "我和 <b>Mechanic</b> 聊到了" + mark + "飞机</mark>", "story note pinyin");
marks.Clear();
Check(label.richText && label.text == "我和 <b>Mechanic</b> 聊到了飞机", "restore story markup");
Settings.IsPinyinResultHighlightEnabled = false;
Check(PinyinSearch.Matches("普通", "putong") && MarkMatchPreservingTags("普通", "putong") == "普通", "disabled highlighting leaves filtering enabled");
Check(!marks.Apply(label, "feiji") && marks.Apply(label, "飞机"), "literal highlight when pinyin highlight off");
marks.Clear();
Check(MarkMatchPreservingTags("螺栓", "ls") == "螺栓", "pinyin highlight off");
Settings.IsPinyinInitialSearchEnabled = false;
Check(!PinyinSearch.Matches("螺栓", "ls"), "initials off");
Check(PinyinSearch.Matches("螺栓", "luoshuan"), "full pinyin still works");
Check(!PinyinSearch.Matches("旅行家", "lxj"), "achievement initials off");
Settings.IsPinyinSearchEnabled = false;
Check(!PinyinSearch.CanMatchPinyin("haiguan"), "task pinyin off");
Check(PinyinSearch.Matches("旅行家", "旅行") && !PinyinSearch.Matches("旅行家", "lvxingjia"), "literal achievement only");
Check(!PinyinSearch.Matches("螺栓", "luoshuan"), "pinyin off");
Check(PinyinSearch.Matches("Test", "TEST"), "literal still works");
PinyinSearch.Shutdown();

void Find(SearchRules rules, string text, string query, string expected)
{
	LanguageSearch.Configure(rules);
	Check(PinyinSearch.Matches(text, query), text + " / " + query);
	Check(PinyinSearch.TryGetExtendedRange(text, query, out int start, out int length) &&
		text.Substring(start, length) == expected, "source range " + query);
}
Settings.IsPinyinResultHighlightEnabled = true;
Find(SearchRules.Separators, "Rifle AK-74M", "ak 74m", "AK-74M");
Check(!PinyinSearch.MatchesAny(new[] { "AK", "74M" }, "ak74"), "separator removal must not merge goals");
Check(MarkMatchPreservingTags("AK-<b>74</b>M", "ak74") == mark + "AK-</mark><b>" + mark + "74</mark></b>M", "separators across tags");
Check(!PinyinSearch.Matches("no match", "---"), "empty folded query");
Check(!PinyinSearch.Matches("AK-74", "ак74"), "no mixed-script substitution");
Find(SearchRules.Yo, "Зелёный", "зелены", "Зелёны");
Find(SearchRules.Yo | SearchRules.Transliteration, "Ключ от ёлки", "yolki", "ёлки");
Find(SearchRules.Transliteration, "Тайник Болты", "bolty", "Болты");
Find(SearchRules.Transliteration, "Площадь", "shch", "щ");
const SearchRules jp = SearchRules.Kana | SearchRules.Romaji | SearchRules.Readings;
Find(jp, "工具 ボルト", "ぼると", "ボルト");
Find(jp, "工具 ﾎﾞﾙﾄ", "ぼると", "ﾎﾞﾙﾄ");
Find(jp, "部品 ボルト", "ﾎﾞﾙﾄ", "ボルト");
Find(jp, "プラスドライバー", "doraibaa", "ドライバー");
Find(jp, "ボルト", "boruto", "ボルト");
Find(jp, "リュック", "ryukku", "リュック");
Find(jp, "電子部品", "でんし", "電子");
Find(jp, "圧力計", "atsuryokukei", "圧力計");
Find(jp, "白熱電球", "denkyuu", "電球");
Find(jp, "プラスドライバー", "doraiba-", "ドライバー");
Find(jp, "電子部品", "densi", "電子");
Find(jp, "税関", "zeikan", "税関");
Find(jp, "ＡＫ７４", "ak74", "ＡＫ７４");
Check(!PinyinSearch.Matches("電子部品", "dianzi"), "no Mandarin readings for Japanese");
LanguageSearch.Configure(SearchRules.Kana);
Check(!PinyinSearch.Matches("電子部品", "den shi") && !PinyinSearch.Matches("ボルト", "boruto"), "romaji off");
const SearchRules kr = SearchRules.Initials | SearchRules.Jamo | SearchRules.Spaces;
Find(kr, "부품 볼트", "ㅂㅌ", "볼트");
Find(kr, "세관", "ᄉᄀ", "세관");
Find(kr, "볼트", "ㅂㅗㄹㅌㅡ", "볼트");
Find(kr, "드라이버", "드ㄹ", "드라");
Find(kr, "응급 처치 키트", "응급처치", "응급 처치");
Find(kr, "탄약", "탄", "탄");
LanguageSearch.Configure(SearchRules.Jamo);
Check(!PinyinSearch.Matches("볼트", "ㅂㅌ"), "initials off");
LanguageSearch.Configure(SearchRules.None);
Check(!PinyinSearch.Matches("AK-74", "ak74"), "language cache cleared");
Check(LanguageSearch.IsEastAsian('ㅂ') && LanguageSearch.IsEastAsian('ボ') &&
	LanguageSearch.IsEastAsian('ﾎ') && !LanguageSearch.IsEastAsian('ю'), "minimum length classification");
foreach (var (input, code, hint) in new[] {
	("zh-CN", "ch", "搜索任务"), ("ja_JP", "jp", "タスクを検索"), ("ko", "kr", "임무 검색"),
	("ru-RU", "ru", "Поиск заданий"), ("en", "en", "Search quests"), ("unknown", "en", "Search quests") })
{
	LanguageText.Select(input);
	Check(LanguageText.Code == code && LanguageText.Get("搜索任务") == hint, "locale " + input);
	Check(LanguageText.Count(17).Contains("17"), "count " + input);
}

foreach (var code in new[] { "en", "ru", "jp", "kr" })
{
	LanguageText.Select(code);
	foreach (string option in new[] { "商人名称仅匹配原文", "商品全名", "商品短名", "商品描述", "属性与数值", "使用功效", "搜索框整体缩放（%）", "记住上次输入", "全局搜索结果高亮", "技能搜索", "搜索技能说明与升级方式" })
	{
		var parts = LanguageText.Get(option).Split('~');
		Check(parts.Length == 2 && Array.TrueForAll(parts, s => !string.IsNullOrWhiteSpace(s)), code + " option and tooltip " + option);
	}
	foreach (var key in new[] { "01. 基础与语言", "02. 市场、手册与仓库", "03. 商人商品与服装", "04. 任务与剧情",
		"05. 成就与角色", "06. 消息与其他界面", "07. 记住上次输入", "08. 搜索框高度", "未选择商品搜索范围", "搜索声音", "搜索技能", "搜索头部", "搜索上衣", "搜索下装", "搜索商品", "搜索会话", "搜索历史消息", "搜索在售商品", "搜索奖励" })
		Check(LanguageText.Get(key) != key && !LanguageText.Get(key).Contains('~'), code + " " + key);
}

using (var stream = new MemoryStream("""
	{
	  "menu":[{"pageId":"popular"},{"pageId":"clothing"}],
	  "pages":[
	    {"id":"popular","blocks":[{"offerId":"a","nameKey":"item"}]},
	    {"id":"clothing","blocks":[{"offerId":"a","nameKey":"item"},{"offerId":"b","nameKey":"set"},{"offerId":"c","nameKey":"item"}]},
	    {"id":"archived","blocks":[{"offerId":"d","nameKey":"item"}]}
	  ],
	  "prices":[{"id":"a","status":"AVAILABLE"},{"id":"b","status":"AVAILABLE"},{"id":"c","status":"UNAVAILABLE"},{"id":"d","status":"AVAILABLE"}],
	  "locale":{"ch":{"item":"仓库扩容","set":"秋日装备礼包"},"en":{"item":"Expansion","set":"Autumn bundle"}}
	}
	"""u8.ToArray()))
{
	var products = ShopProduct.Load(stream, "ch");
	Check(products.Count == 2 && products[1].Id == "b", "all shop pages, distinct available offers only");
	Check(!products[1].Matches("qiuri"), "shop pinyin disabled");
	Settings.IsPinyinSearchEnabled = Settings.IsPinyinInitialSearchEnabled = true;
	Check(products[1].Matches("qiuri") && products[1].Matches("qrzb"), "shop pinyin and initials");
	Check(!products[1].Matches("Autumn"), "shop alias disabled");
	stream.Position = 0;
	var untranslated = ShopProduct.Load(stream, "jp")[1];
	Check(untranslated.Name == "Autumn bundle" && !untranslated.Matches("Autumn"), "missing locale cannot bypass alias switch");
	stream.Position = 0;
	Check(ShopProduct.Load(stream, "en")[1].Matches("autumn"), "English UI still matches English names");
	LanguageSearch.Configure(SearchRules.EnglishNames);
	Check(products[1].Matches("autumn") && untranslated.Matches("autumn"), "shop English alias");
	LanguageSearch.Configure(SearchRules.None);
	Check(!products[1].Matches("autumn") && !untranslated.Matches("autumn"), "disable aliases on existing results");
}

LanguageText.Select("en");
Check(!LanguageText.AllowsStatus(true, "locked") && LanguageText.AllowsStatus(false, "Locked"), "locked vs unlocked");
Check(LanguageText.AllowsStatus(true, "earned") && !LanguageText.AllowsStatus(false, "earned"), "earned status");
LanguageText.Select("kr");
Check(!LanguageText.AllowsStatus(false, "달성") && LanguageText.AllowsStatus(true, "달성"), "Korean status");
LanguageText.Select("ch");
Check(!LanguageText.AllowsStatus(false, "已完成") && LanguageText.AllowsStatus(true, "已完成"), "Chinese status");
// With an IL2CPP build supplied, check the overload selected by the compiler.
if (args.Length > 1)
{
	foreach (string code in new[] { "ch", "en", "ru", "jp", "kr" })
	{
		using var catalog = File.OpenRead(args[1]);
		var rows = ShopProduct.Load(catalog, code);
		Check(rows.Count > 0 && rows.TrueForAll(x => x.Matches(x.Name) == (x.LocalName != null)), "local catalog " + code);
		if (code == "ch") Check(rows.Exists(x => x.Matches("qiuri") && x.Name.Contains("秋日")), "local autumn bundle");
		Console.WriteLine($"Shop {code} {rows.Count} distinct products");
	}
}
if (args.Length >= 1)
{
	using var pe = new PEReader(File.OpenRead(args[0]));
	var metadata = pe.GetMetadataReader();
	var entry = metadata.TypeDefinitions.Select(metadata.GetTypeDefinition)
		.Single(t => metadata.GetString(t.Name) == "SearchBarExtendedPlugin");
	var plugin = entry.GetCustomAttributes().Select(metadata.GetCustomAttribute).Single(a =>
	{
		if (a.Constructor.Kind != HandleKind.MemberReference) return false;
		var owner = metadata.GetMemberReference((MemberReferenceHandle)a.Constructor).Parent;
		return owner.Kind == HandleKind.TypeReference &&
			metadata.GetString(metadata.GetTypeReference((TypeReferenceHandle)owner).Name) == "BepInPlugin";
	});
	var argsBlob = metadata.GetBlobReader(plugin.Value);
	Check(argsBlob.ReadUInt16() == 1 && argsBlob.ReadSerializedString() == "com.volcano.bettersearch", "BepInPlugin GUID");
	bool found = false;
	foreach (var handle in metadata.MemberReferences)
	{
		var member = metadata.GetMemberReference(handle);
		if (metadata.GetString(member.Name) != "AddDisposable" || member.Parent.Kind != HandleKind.TypeReference)
			continue;
		var owner = metadata.GetTypeReference((TypeReferenceHandle)member.Parent);
		if (metadata.GetString(owner.Name) != "CompositeDisposable") continue;
		var signature = metadata.GetBlobReader(member.Signature);
		Check(!signature.ReadSignatureHeader().IsGeneric, "avoid AddDisposable<System.Action>");
		found = true;
	}
	Check(found, "IL2CPP cleanup callback registered");
}
Console.WriteLine($"PASS {total} regression checks");

namespace SearchBarExtended
{
	internal static class Settings
	{
		internal static bool IsPinyinSearchEnabled = true;
		internal static bool IsPinyinInitialSearchEnabled = true;
		internal static bool IsPinyinResultHighlightEnabled = true;
		internal static int PinyinSearchMinimumLengthValue => 2;
		internal static UnityEngine.Color32 HighlightColorValue => new(255, 240, 0, 128);
	}

	internal static class SearchBarExtendedPlugin
	{
		internal static void LogInfo(string message) => Console.WriteLine(message);
		internal static void LogError(string message) => throw new Exception(message);
	}
}

namespace TMPro
{
	internal sealed class TMP_Text
	{
		public string text;
		public bool richText;
		public int GetInstanceID() => GetHashCode();
	}
}

namespace UnityEngine
{
	internal record struct Color32(byte r, byte g, byte b, byte a);
}
