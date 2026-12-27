## Volcano's Better Search · 火山家的搜索增强 {.tabset}

### 首页 · Overview

**v1.7.0　·　SPT 5.0 IL2CPP　·　EFT 1.3.5.48982　·　Client only / 仅客户端**

[下载 v1.7.0 / Download](https://github.com/VolcanoVVV/SPT-SearchBarExtended/releases/download/v1.7.0/BetterSearch-1.7.0-SPT-5.0-IL2CPP.zip) · [更新说明 / Release notes](https://github.com/VolcanoVVV/SPT-SearchBarExtended/releases/tag/v1.7.0) · [源码 / Source](https://github.com/VolcanoVVV/SPT-SearchBarExtended)

#### 中文

记得物品的读音，却想不起全名？在跳蚤市场输入 `ls` 找到“螺栓”，在商人货架输入简称缩小范围，或在技能页输入 `40%` 找到带有该效果数值的技能。

原「火山家的搜索栏修复&拓展」现已更名为 **火山家的搜索增强**。本次新增商人商品与服装、技能、自定义、消息、扩展包商店和战斗通行证奖励搜索，也增强了藏身处制造与装备选择等原生搜索栏。F12 跟随游戏语言切换，原有配置可以继续使用。

#### English

Type `ak74` to find AK-74 in the English interface. Search a trader’s stock by short name, or type `40%` on the Skills screen to find a matching bonus. Hover over a skill to see which effect matched.

**Volcano's Better Search** was previously called SearchBarExtended. Version 1.7.0 adds search to trader stock and clothing, skills, customization, messages, the expansion shop and battle pass rewards. It also extends existing filters in Hideout crafting and equipment selection. F12 follows the game language and keeps your previous settings.

#### 日本語

**v1.7.0 では日本語での検索に対応しました。** ひらがな・カタカナ、全角・半角の違いを吸収し、ローマ字や辞書に収録された漢字の読みでも検索できます。たとえば `ぼると` や `boruto` で「ボルト」、`でんし` で「電子部品」を探せます。固有名詞などは読みが一致しない場合があります。

トレーダーの商品・衣装、スキル、キャラクターのカスタマイズ、メッセージ、拡張パックのストア、バトルパス報酬に検索欄を追加しました。ハイドアウトの製造や装備選択でも検索機能を拡張しています。F12 の設定は日本語で表示され、検索欄の大きさや強調表示を調整できます。

#### 한국어

**v1.7.0부터 한국어 초성 검색과 자모 입력을 지원합니다.** 띄어쓰기를 무시하는 옵션도 추가했습니다. `ㅂㅌ`으로 ‘볼트’를, `드ㄹ`로 ‘드라이버’를 찾아보세요. 지원되는 화면에서는 영어 아이템 이름이나 약칭으로도 검색할 수 있습니다.

상인 상품과 의상, 스킬, 캐릭터 꾸미기, 메시지, 확장팩 상점, 배틀 패스 보상에 검색창을 추가했습니다. 은신처 제작과 장비 선택의 기존 검색 기능도 개선했습니다. F12에서 한국어로 설정을 확인하고 검색창 크기와 결과 강조 표시를 조절할 수 있습니다.

### 安装 · Install

#### 中文

1. 确认游戏为 **SPT 5.0 IL2CPP**，退出客户端。下载 `BetterSearch-1.7.0-SPT-5.0-IL2CPP.zip`。
2. 把压缩包中的 `BepInEx` 文件夹解压到包含 `EscapeFromTarkov.exe` 的游戏根目录，合并同名文件夹。
3. 从旧版升级时覆盖同名文件，移除重复安装的插件副本。保留原来的配置文件。不要把 3.11 或 4.x 的 Mono 插件装入 5.0。
4. 启动游戏，按 F12 查找「火山家的搜索增强」。不需要服务端模组。

#### English

1. Close the **SPT 5.0 IL2CPP** client and download `BetterSearch-1.7.0-SPT-5.0-IL2CPP.zip`.
2. Extract the included `BepInEx` folder next to `EscapeFromTarkov.exe`. Merge folders when prompted.
3. When upgrading, overwrite the files in the existing folder. Keep your configuration and remove duplicate plugin copies. Do not mix Mono builds for SPT 3.11 or 4.x with this release.
4. Launch the game and find **Volcano's Better Search** in F12. No server mod is required.

**安装后目录 / Installed files**

```text
BepInEx/plugins/SearchBarExtended/
├── SearchBarExtended.dll
├── hyjiacan.py4n.dll
└── THIRD_PARTY_NOTICES.md
```

### 搜索技巧 · Search tips

#### 中文

| 界面 | 怎么搜 |
| --- | --- |
| 商人商品 | 默认查当前语言的全名与短名。需要找能治疗“大出血”的物品时，在 F12 第 03 组勾选“使用功效”。类别和忠诚度筛选仍然生效。 |
| 技能 | `liliang` 查“力量”，`40` 精确查当前等级，`40%` 查可见效果。只有效果命中时，悬停查看对应文字，技能名保持原样。 |
| 剧情与任务 | 在剧情页输入 `rukou` 找“入口”，左右箭头切换命中位置。搜索时隐藏无关章节。清空商人任务搜索会恢复原有分组。 |
| 服装与自定义 | 在商人服装服务或角色总览中分别搜索上衣和下装。自定义页面可查头部和声音，输入时声音列表保持展开。 |
| 消息与奖励 | 从左侧筛选当前频道的会话，在右侧查已加载的消息。通行证可跨页搜索奖励，扩展包商店可跨类别查商品。 |
| 原生搜索栏 | 藏身处按制造成品名称或简称筛选。装备选择、装备与弹匣预设、武器专精、笔记和组队列表也支持扩展匹配。 |

#### English

| Screen | Try this |
| --- | --- |
| Traders | Search full and short names by default. Enable **Effects** in group 03 to look up a treatment such as `heavy bleeding`. Category and loyalty filters still apply. |
| Skills | `40` matches the current level exactly. `40%` looks for a visible effect. Hover for highlighted details. A matching buff alone does not highlight the skill name. |
| Story and quests | Search unlocked chapters, collected notes and visible objectives. Use the arrows to step through hits. Clearing a trader quest search restores the previous grouping. |
| Clothing and customization | Search tops and bottoms separately at the trader or in your wardrobe. Filter heads and voices by name. The voice list stays open while typing. |
| Messages and rewards | Filter conversations on the left and loaded messages on the right. Find rewards across battle pass pages and products across shop categories. |
| Existing filters | Search crafting outputs by full or short name. Extended matching also covers equipment selection, loadout and magazine presets, weapon mastery, notes and group lists. |

### 语言 · Languages

#### 中文

搜索规则跟随游戏语言。优先匹配原文，支持读音高亮的界面会标出对应的原文字段。非英文界面可开启英文物品别名，在支持的界面中直接输入 `Bolts` 等英文名。

#### English

Switching the game language changes the search rules and the F12 labels. Literal matches take priority. On supported screens, a phonetic match highlights the original characters. English item names and short names are optional in non-English interfaces.

| 游戏语言 / Language | 输入 / Input | 匹配 / Result |
| --- | --- | --- |
| 中文 | `luoshuan` / `ls` | 螺栓 |
| English | `ak74` | AK-74 |
| Русский | `bolty` / `елка` | Болты / Ёлка |
| 日本語 | `ぼると` / `boruto` | ボルト |
| 한국어 | `ㅂㅌ` / `드ㄹ` | 볼트 / 드라이버 |

[多语言用法与词库说明 / Language guide and dictionary credits](https://github.com/VolcanoVVV/SPT-SearchBarExtended/blob/v1.7.0/docs/languages.md)

### 设置 · F12

#### 中文

打开 **01. 基础与语言** 调整高亮、记住上次输入和整体缩放。默认 100%，可在 70% 到 150% 之间调整。每个搜索框有独立的高度限制。

- **03. 商人商品与服装** 可多选全名、短名、描述、属性与数值、使用功效。任一字段命中即可。全部取消时，输入关键词会显示未选择范围的提示。
- **05. 成就与角色** 的“搜索技能说明与升级方式”默认关闭。勾选 F12 顶部的高级设置即可找到。
- **07 / 08** 在高级设置中分别控制六个界面的输入记忆和 13 类搜索框的基础高度。关闭高级选项显示不会重置配置。

#### English

Use **01. General and language** to control highlights, remembered queries and search bar scale. The default is 100%. Scale ranges from 70% to 150%, subject to each field’s size limits.

- **03. Trader items and clothing** lets you combine names, short names, descriptions, stats and effects. Any selected field can match. If none are selected, the search bar displays a warning when you type.
- **05. Achievements and character** includes an optional setting for skill descriptions and leveling tips. It is off by default. Enable **Advanced settings** at the top of F12 to see it.
- **07 / 08** contain individual history toggles for six screens and base heights for 13 types of search bar. Hiding advanced settings keeps your choices.

### 常见问题 · FAQ

#### 中文

**为什么文件夹还叫 SearchBarExtended？** 为方便覆盖升级，目录、DLL 名称和插件 GUID 与旧版相同。配置文件仍为 `BepInEx/config/com.Volcano.searchbarextended.cfg`。

**为什么搜不到更早的消息或远端商店商品？** 消息只查当前已加载的内容，向上滚动可加载更早的消息。扩展包商店读取本机商品目录，远端自定义商品可能不同。

**遇到问题怎么办？** 请附上游戏版本、模组版本、语言、所在页面、搜索词和复现步骤。上传日志或截图前请移除账号和个人路径。

#### English

**Why is the folder still named SearchBarExtended?** The folder, DLL and plugin GUID stay the same for in-place upgrades. Settings remain in `BepInEx/config/com.Volcano.searchbarextended.cfg`.

**Why are older messages or remote shop items missing?** Scroll up to load older messages before searching. The expansion shop uses the local catalog, which may differ from a remote server’s custom products.

**How can I report a problem?** Include the game and mod versions, language, screen, query and steps to reproduce it. Remove account details and personal paths before sharing logs or screenshots.

[反馈 / Report an issue](https://github.com/VolcanoVVV/SPT-SearchBarExtended/issues) · [第三方许可 / Third-party notices](https://github.com/VolcanoVVV/SPT-SearchBarExtended/blob/v1.7.0/THIRD_PARTY_NOTICES.md)

{.endtabset}
