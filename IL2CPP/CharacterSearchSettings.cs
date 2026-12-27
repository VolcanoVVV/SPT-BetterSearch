using BepInEx.Configuration;
using System.Collections.Generic;

namespace SearchBarExtended
{
	internal static partial class Settings
	{
		internal const string CharacterTasksSection = "5. 角色任务页";
		internal const string StorySection = "7. 剧情";
		internal const string AchievementsSection = "6. 成就";

		internal static ConfigEntry<bool> GlobalHighlight, GlobalHistory;
		internal static ConfigEntry<int> BarScale;
		internal static bool HighlightEnabled => IsModEnabled && GlobalHighlight?.Value != false;
		internal static bool KeepAchievementInput => RememberSearch && AchievementHistory?.Value == true;
		internal static ConfigEntry<bool> CharacterPinyin, CharacterTitle, CharacterDescription,
			CharacterTrader, CharacterLocation, CharacterTargets, CharacterRewards;
		internal static ConfigEntry<bool> AchievementBar, AchievementTitle, AchievementDescription, AchievementObjectives,
			AchievementRarity, AchievementSide, AchievementStatus, AchievementHistory, AchievementHighlight;
		internal static ConfigEntry<bool> StoryBar, StoryTitle, StoryNotes, StoryObjectives, StoryHighlight;
		internal static ConfigEntry<bool> SkillSearch, SkillDescription, FaceSearch, VoiceSearch, NativeSearch, WardrobeSearch, MerchandiseSearch, TraderLiteralNames,
			ContactSearch, HistorySearch, ClothingSearch, ExtraHighlight, ShopSearch, PassSearch, ProductionSearch;
		internal static ConfigEntry<bool> TraderFullName, TraderShortName, TraderDescription, TraderStats, TraderEffects;
		internal static bool ShowStoryBar => IsModEnabled && StoryBar?.Value == true;

		internal static bool ShowAchievementBar => IsModEnabled && AchievementBar?.Value == true;

		internal const string TraderFieldsSection = "11. 商人商品搜索范围";
		internal const string HeightSection = "10. 搜索框高度";
		private static readonly Dictionary<string, ConfigEntry<int>> Heights = new();
		internal static int Height(string key)
		{
			var entry = Heights[key];
			int scaled = (entry.Value * BarScale.Value + 50) / 100;
			var range = (AcceptableValueRange<int>)entry.Description.AcceptableValues;
			return System.Math.Clamp(scaled, range.MinValue, range.MaxValue);
		}

		private static void BindCharacterSearch(LocalizedConfig config)
		{
			const string general = "1. 通用";
			GlobalHighlight = config.Bind(general, "全局搜索结果高亮", true, "控制本模组的结果高亮。关闭时保留各界面的独立设置。");
			GlobalHistory = config.Bind(general, "记住上次输入", true, "本次游戏内再次打开界面时恢复上次输入。关闭会清空已记住的文字，保留各界面的独立设置。");
			BarScale = config.Bind(general, "搜索框整体缩放（%）", 100,
				new ConfigDescription("按各界面的独立高度缩放搜索框和文字，并限制在各自可用范围内。100% 使用原高度。",
					new AcceptableValueRange<int>(70, 150)));

			const string pages = "9. 更多界面";
			SkillSearch = config.Bind(pages, "技能搜索", true, "按技能名称、当前等级和可见效果搜索。输入 40 精确匹配等级，输入 40% 搜索效果数值。");
			SkillDescription = config.Bind(pages, "搜索技能说明与升级方式", false, "额外搜索技能介绍和升级方式。仅命中说明或效果时，不高亮技能名称。");
			VoiceSearch = config.Bind(pages, "声音搜索", true, "在自定义页面按声音名称搜索，输入时保持下拉列表展开。");
			NativeSearch = config.Bind(pages, "原生列表搜索增强", true, "在装备选择、装备预设、弹匣预设、武器专精、笔记和组队列表中补充当前语言的搜索规则。");
			FaceSearch = config.Bind(pages, "头部搜索", true, "按自定义页面的头部名称筛选。");
			WardrobeSearch = config.Bind(pages, "已有服装搜索", true, "展开总览中的上衣或下装时，单独筛选已拥有的服装。");
			MerchandiseSearch = config.Bind(pages, "商人商品搜索", true, "在当前商人、分类和忠诚度内搜索。下方五个商品字段可多选，全部取消时输入关键词将没有结果。");
			TraderLiteralNames = config.Bind(pages, "商人名称仅匹配原文", false, "只匹配所选商品字段和服装名称中连续出现的文字，不区分大小写。开启后不使用拼音、简拼等扩展匹配。");
			ContactSearch = config.Bind(pages, "会话名称搜索", true, "在当前消息频道按会话名称筛选。");
			HistorySearch = config.Bind(pages, "消息正文搜索", true, "搜索当前会话已经加载的历史消息。");
			ClothingSearch = config.Bind(pages, "商人服装搜索", true, "分别搜索服装服务中的上衣和下装名称。");
			ShopSearch = config.Bind(pages, "扩展包商店搜索", true, "按商品名跨分类搜索本地扩展包商店，点击结果查看商品详情。");
			PassSearch = config.Bind(pages, "通行证奖励搜索", true, "按奖励名搜索战斗通行证的全部页面，使用左右箭头切换结果。");
			ProductionSearch = config.Bind(pages, "藏身处制造搜索", true, "在各设施原有的制造搜索框中增强成品全名、简称搜索。");
			ExtraHighlight = config.Bind(pages, "新界面结果高亮", true, "控制技能、消息、扩展包商店等界面的文字高亮，剧情和成就可分别设置。");

			const string trader = TraderFieldsSection;
			TraderFullName = config.Bind(trader, "商品全名", true, "搜索当前语言的完整物品名称。任意勾选项命中即可显示商品。");
			TraderShortName = config.Bind(trader, "商品短名", true, "搜索物品图标上显示的简称。");
			TraderDescription = config.Bind(trader, "商品描述", false, "搜索物品详情中的介绍文字。");
			TraderStats = config.Bind(trader, "属性与数值", false, "搜索物品属性名称和数值，例如穿透力、子弹初速、重量或使用时间。");
			TraderEffects = config.Bind(trader, "使用功效", false, "搜索医疗、饮食和针剂的效果及数值，例如大出血、水分或能量恢复。");

			void Size(string key, int height, int max = 44, int min = 22) =>
				Heights[key] = config.Bind(HeightSection, key, height,
					new ConfigDescription("按界面单位调整搜索框高度，字体随高度缩放。", new AcceptableValueRange<int>(min, max)));
			Size("搜索任务", 60, 80, 36);
			Size("搜索剧情", 32);
			Size("搜索成就", 30, 54);
			Size("技能搜索", 30, 40);
			Size("头部搜索", 32, 50);
			Size("声音搜索", 36, 40);
			Size("已有服装搜索", 28);
			Size("商人商品搜索", 30, 50);
			Size("会话名称搜索", 24, 28);
			Size("消息正文搜索", 24, 30);
			Size("商人服装搜索", 25, 32);
			Size("通行证奖励搜索", 28);
			Size("扩展包商店搜索", 34);

			CharacterPinyin = config.Bind(CharacterTasksSection, "启用拼音搜索", true, "在支线任务和行动任务的原生搜索栏中补充拼音匹配，沿用全局拼音设置。关闭下列选项只影响拼音，不改变原生搜索。");
			CharacterTitle = config.Bind(CharacterTasksSection, "任务标题", true, "使用拼音搜索任务名称。");
			CharacterDescription = config.Bind(CharacterTasksSection, "任务说明", true, "使用拼音搜索任务说明。");
			CharacterTrader = config.Bind(CharacterTasksSection, "商人", true, "使用拼音搜索商人昵称和全名。");
			CharacterLocation = config.Bind(CharacterTasksSection, "地点", true, "使用拼音搜索任务地图。");
			CharacterTargets = config.Bind(CharacterTasksSection, "任务目标", true, "使用拼音搜索已接任务的目标和子目标。");
			CharacterRewards = config.Bind(CharacterTasksSection, "奖励物品", true, "扩展匹配已公开奖励的全名、简称和英文物品别名。");

			AchievementBar = config.Bind(AchievementsSection, "显示搜索栏", true, "在成就统计文字和进度条之间显示搜索栏，支持中文、英文、全拼和首字母。");
			AchievementTitle = config.Bind(AchievementsSection, "成就名称", true, "搜索成就名称，如旅行家、lvxingjia 或 lxj。");
			AchievementDescription = config.Bind(AchievementsSection, "成就描述", true, "搜索达成要求，如撤离、移动服务。");
			AchievementObjectives = config.Bind(AchievementsSection, "成就目标", true, "搜索悬浮提示中的公开目标。例如输入海关、haiguan 或 hg 可找到旅行家，悬停进度条可查看匹配文字。");
			AchievementRarity = config.Bind(AchievementsSection, "稀有度", true, "搜索普通、罕见、传奇、赛季或对应的英文名称。");
			AchievementSide = config.Bind(AchievementsSection, "适用阵营", true, "按成就标注的阵营搜索，如 PMC 或全部阵营。");
			AchievementStatus = config.Bind(AchievementsSection, "达成状态", true, "搜索已达成、未达成、已完成或未完成。");
			AchievementHighlight = config.Bind(AchievementsSection, "高亮搜索结果", true, "成就卡片和目标悬浮提示使用全局高亮颜色。匹配稀有度或阵营时标记成就名称，匹配状态时标记达成时间。");
			AchievementHistory = config.Bind(AchievementsSection, "保持搜索历史", true, "再次打开成就页时保留本次游戏中的上一次输入。");

			StoryBar = config.Bind(StorySection, "显示搜索栏", true, "在剧情页右上方搜索已开放的章节。自动定位到第一项，用左右箭头切换结果。");
			StoryTitle = config.Bind(StorySection, "章节名称", true, "搜索当前角色可见的章节标题。");
			StoryNotes = config.Bind(StorySection, "剧情记录", true, "搜索已经获得的剧情记录，自动展开并滚动到命中段落。");
			StoryObjectives = config.Bind(StorySection, "剧情目标", true, "搜索可见的主要目标、可选目标和提示。");
			StoryHighlight = config.Bind(StorySection, "高亮搜索结果", true, "高亮当前章节中的匹配文本。使用全局高亮颜色，拼音命中遵循全局拼音高亮开关。");
		}
	}
}
