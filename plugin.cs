using System;
using System.Collections;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using SearchBarExtended.Patch;
#if SPT_5_0_IL2CPP
using BaseUnityPlugin = BepInEx.Unity.IL2CPP.BasePlugin;
#endif

namespace SearchBarExtended
{
	[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
	public sealed partial class SearchBarExtendedPlugin : BaseUnityPlugin
	{
		internal const string PluginGuid = "com.volcano.bettersearch";
		internal const string PluginName = "火山家的搜索增强";
		internal const string PluginVersion = "1.7.1";

		internal static SearchBarExtendedPlugin Instance { get; private set; }

		private Harmony _harmony;

		internal static void LogInfo(string message)
		{
			Instance?.Logger.LogInfo(message);
		}

		internal static void LogError(string message)
		{
			Instance?.Logger.LogError(message);
		}

#if !SPT_5_0_IL2CPP
		private void Awake()
		{
			Initialize();
		}
#endif

		// BepInEx loads the GUID-based path before Initialize. Import before Bind saves defaults.
		private static void ImportLegacySettings(ConfigFile config)
		{
			string destination = config.ConfigFilePath;
			if (File.Exists(destination)) return;
			string source = Path.Combine(Path.GetDirectoryName(destination), "com.Volcano.searchbarextended.cfg");
			if (!File.Exists(source)) return;
			File.Copy(source, destination, overwrite: false);
			config.Reload();
		}

		private void Initialize()
		{
			Instance = this;
			try
			{
				ImportLegacySettings(Config);
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Better Search could not import legacy settings: " + ex.Message);
			}
			try
			{
				Settings.Bind(Config);
				Config.SettingChanged += OnSettingChanged;
			}
			catch (Exception ex)
			{
				Logger.LogError("SearchBarExtended settings bind failed: " + ex);
			}

			try
			{
				if (Settings.IsPinyinSearchEnabled)
				{
					PinyinSearch.Initialize();
				}
				_harmony = new Harmony(PluginGuid);
				ApplyPatchesIndividually();
#if SPT_5_0_IL2CPP
				RunCoroutine(WatchLanguage());
#endif
				Logger.LogInfo(string.Format(
					"SearchBarExtended {0} loaded. Flea min length: CJK={1}, Latin={2}, debounce={3:0.00}s.",
					PluginVersion,
					Settings.FleaSearchCjkMinLengthValue,
					Settings.FleaSearchLatinMinLengthValue,
					Settings.FleaSearchDebounceSecondsValue));
			}
			catch (Exception ex)
			{
				Logger.LogError("SearchBarExtended patch initialization failed: " + ex);
			}
		}

		internal void RunCoroutine(IEnumerator routine)
		{
#if SPT_5_0_IL2CPP
			StartIl2CppCoroutine(routine);
#else
			StartCoroutine(routine);
#endif
		}

		private void ApplyPatchesIndividually()
		{
			Type[] patchTypes =
			{
				typeof(CategoryNodeHighlightPatch),
				typeof(CategorySearchHighlightClosePatch),
				typeof(RagfairCategorySearchHistoryClosePatch),
				typeof(RagfairCategorySearchHistoryShowPatch),
				typeof(HandbookCategorySearchHistoryShowPatch),
				typeof(BuildsCategorySearchHistoryShowPatch),
				typeof(BrowseCategoriesPanelPinyinWarmupPatch),
				typeof(BrowseCategoriesPanelFilterPatch),
				typeof(BrowseCategoriesPanelSearchPredicatePatch),
				typeof(FleaSearchDelayPatch),
#if !SPT_3_11
				typeof(StashSearchWindowSearchPatch),
				typeof(StashSearchWindowHistoryShowPatch),
#endif
				typeof(QuestsListViewShowPatch),
				typeof(QuestSearchFilterClosePatch),
				typeof(QuestSearchFilterVisibilityPatch),
#if SPT_5_0_IL2CPP
				typeof(TieredQuestSearchFilterPatch),
				typeof(CharacterTaskTitlePatch),
				typeof(CharacterTaskDescriptionPatch),
				typeof(CharacterTaskTraderPatch),
				typeof(CharacterTaskLocationPatch),
				typeof(CharacterTaskTargetsPatch),
				typeof(CharacterTaskItemsPatch),
				typeof(SkillsSearchPatch),
				typeof(SkillRebindPatch),
				typeof(SkillTooltipPatch),
				typeof(FacesPatch),
				typeof(VoiceMenuPatch),
				typeof(WardrobePatch),
				typeof(TraderSearchPatch),
				typeof(TraderGridSearchPatch),
				typeof(ClothingServicePatch),
				typeof(ClothingFilterPatch),
				typeof(ClothingRefreshPatch),
				typeof(ContactSearchPatch),
				typeof(ContactFilterPatch),
				typeof(ContactPaintPatch),
				typeof(HistorySearchPatch),
				typeof(HistoryFilterPatch),
				typeof(HistoryPaintPatch),
				typeof(ShopSearchPatch),
				typeof(PassSearchPatch),
				typeof(ProductionSearchPatch),
				typeof(EquipSearchPatch),
				typeof(EquipmentSelectorPatch),
				typeof(EquipmentPresetSearchPatch),
				typeof(MagazineSearchPatch),
				typeof(WeaponListSearchPatch),
				typeof(WeaponGridSearchPatch),
				typeof(PartySearchPatch),
				typeof(StoryChaptersPatch),
				typeof(StorySelectionPatch),
				typeof(StoryHistoryPatch),
				typeof(AchievementHighlightPatch),
				typeof(AchievementTooltipPatch),
				typeof(AchievementShowPatch),
				typeof(AchievementListPatch),
				typeof(AchievementClosePatch),
#endif
				typeof(QuestListItemHighlightPatch),
				typeof(QuestViewHighlightPatch),
				typeof(NotesTaskDescriptionHighlightPatch),
				typeof(QuestObjectiveViewHighlightPatch)
			};

			for (int i = 0; i < patchTypes.Length; i++)
			{
				Type patchType = patchTypes[i];
				try
				{
					var methods = _harmony.CreateClassProcessor(patchType).Patch();
					if (methods == null || methods.Count == 0)
					{
						Logger.LogWarning("Skipped patch: " + patchType.Name);
						continue;
					}
					Logger.LogInfo("Applied patch: " + patchType.Name);
				}
				catch (Exception ex)
				{
					Logger.LogError("Failed to apply patch " + patchType.Name + ": " + ex);
				}
			}
		}

#if SPT_5_0_IL2CPP
		// Culture is initialized after the plugin. Poll on the Unity thread so a
		// recreated LocalizationManager does not leave a stale IL2CPP subscription.
		private IEnumerator WatchLanguage()
		{
			string last = null;
			bool reportedError = false;
			while (Instance == this)
			{
				yield return new UnityEngine.WaitForSecondsRealtime(0.5f);
				try
				{
					string culture = EFT.LocalizationManager._instance?.Culture;
					if (string.IsNullOrEmpty(culture) || culture == last) continue;
					last = culture;
					LanguageText.Select(culture);
					Settings.Localized.Translate();
					if (Settings.IsPinyinSearchEnabled) PinyinSearch.Initialize();
					Logger.LogInfo("Search language " + LanguageText.Code + " (" + culture + ")");
					QuestSearchBarBuilder.TranslatePlaceholders();
					OnSettingChanged(this, null);
					LocalizedConfig.RefreshWindow();
				}
				catch (Exception ex)
				{
					if (!reportedError) Logger.LogError("Search language refresh failed. " + ex);
					reportedError = true;
				}
			}
		}
#endif

		private void OnSettingChanged(object sender, SettingChangedEventArgs args)
		{
			try
			{
#if SPT_5_0_IL2CPP
				var setting = args?.ChangedSetting;
				string section = setting?.Definition.Section;
				bool scale = setting == Settings.BarScale;
				if (scale || section == Settings.HeightSection)
				{
					string key = setting.Definition.Key;
					PanelSearch.SettingsChanged(setting, false, false);
					if (scale || key == "搜索剧情") StorySearch.Resize();
					if (scale || key == "搜索成就") AchievementSearch.Resize();
					if (scale || key == "搜索任务") QuestSearchFilterManager.Resize();
					if (scale || key == Settings.ShopSearch.Definition.Key) ShopSearchPatch.SettingsChanged();
					return;
				}

				bool rules = setting == null || setting == Settings.ModEnabled ||
					(section == LocalizedConfig.LanguageSection && setting != Settings.Localized.ExtendedHighlight);
				if (rules)
				{
					Settings.Localized.ApplyRules();
					EnglishNames.Refresh();
				}
				bool shared = rules || setting == Settings.EnablePinyinSearch ||
					setting == Settings.EnablePinyinInitialSearch || setting == Settings.PinyinSearchMinimumLength;
				bool highlighting = setting == Settings.GlobalHighlight || setting == Settings.HighlightColor ||
					setting == Settings.EnablePinyinResultHighlight || setting == Settings.Localized.ExtendedHighlight;
				bool history = setting == Settings.GlobalHistory;
				if (shared) PinyinSearch.ClearCache();
				PanelSearch.SettingsChanged(setting, shared, highlighting);
				if (shared || highlighting || setting == Settings.ExtraHighlight || setting == Settings.ShopSearch)
					ShopSearchPatch.SettingsChanged();
				if (shared || highlighting || section == Settings.StorySection)
					StorySearch.OnSettingsChanged(highlighting || setting == Settings.StoryHighlight);
				if (shared || highlighting || history || section == Settings.AchievementsSection)
					AchievementSearch.OnSettingsChanged(highlighting || setting == Settings.AchievementHighlight);
				if (shared || section == Settings.CharacterTasksSection) CharacterTaskSearch.Refresh();
				if (shared || setting == Settings.ProductionSearch) ProductionSearchPatch.Refresh();
				if (shared || history || setting == Settings.FixStashSearch ||
					section == Settings.KeepStashSearchHistory.Definition.Section)
					StashSearchWindowSearchPatch.OnSettingsChanged();
				if (shared || history || setting == Settings.KeepFleaSearchHistory ||
					setting == Settings.KeepHandbookSearchHistory || setting == Settings.KeepBuildsSearchHistory)
					CategorySearchHistoryManager.OnSettingsChanged();
				if (shared || highlighting || setting == Settings.FixFleaSearch || setting == Settings.FixHandbookSearch ||
					setting == Settings.IncludeCategories)
					CategorySearchHighlightManager.OnSettingsChanged(rules || setting == Settings.IncludeCategories);
				if (shared || highlighting || history || setting == Settings.EnableTaskListSearchBar ||
					section == Settings.SearchTaskTitle.Definition.Section)
					QuestSearchFilterManager.OnSettingsChanged();
#else
				PinyinSearch.ClearCache();
#if !SPT_3_11
				StashSearchWindowSearchPatch.OnSettingsChanged();
#endif
				CategorySearchHistoryManager.OnSettingsChanged();
				CategorySearchHighlightManager.OnSettingsChanged();
				QuestSearchFilterManager.OnSettingsChanged();
#endif
			}
			catch (Exception ex)
			{
				Logger.LogError("SearchBarExtended setting refresh failed: " + ex);
			}
		}

#if !SPT_5_0_IL2CPP
		private void OnDestroy()
		{
			Shutdown();
		}
#endif

		private void Shutdown()
		{
			try
			{
				Config.SettingChanged -= OnSettingChanged;
#if SPT_5_0_IL2CPP
				ShopSearchPatch.Shutdown();
				PanelSearch.Shutdown();
				LanguageSearch.Configure(SearchRules.None);
				EnglishNames.Shutdown();
				StorySearch.Shutdown();
				AchievementSearch.Shutdown();
#endif
				QuestSearchFilterManager.Shutdown();
				QuestSearchBarBuilder.Shutdown();
				PinyinSearch.Shutdown();
#if !SPT_3_11
				StashSearchWindowSearchPatch.Shutdown();
#endif
				CategorySearchHistoryManager.Shutdown();
				CategorySearchHighlightManager.Shutdown();
				_harmony?.UnpatchSelf();
#if SPT_5_0_IL2CPP
				ShutdownIl2Cpp();
#endif
			}
			catch (Exception ex)
			{
				Logger.LogError("SearchBarExtended shutdown failed: " + ex);
			}
			finally
			{
				Instance = null;
			}
		}
	}
}
