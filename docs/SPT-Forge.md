## Volcano's Better Search · 火山家的搜索增强 {.tabset}

### English

**v1.7.1 · SPT 5.0 IL2CPP · EFT 1.3.5.48982 · Client only**

[Download v1.7.1](https://github.com/VolcanoVVV/SPT-BetterSearch/releases/download/v1.7.1/BetterSearch-1.7.1-SPT-5.0-IL2CPP.zip) · [GitHub release](https://github.com/VolcanoVVV/SPT-BetterSearch/releases/tag/v1.7.1) · [Source](https://github.com/VolcanoVVV/SPT-BetterSearch)

**Volcano's Better Search** is a multilingual search mod for SPT. Find items by short name, jump to a quest objective, or look up a skill by its effect right where you play.

Try typing `ak74` on the flea market to find AK-74, or `40%` on the Skills screen to see which skills grant that bonus.

#### Where you can search

Search rules and F12 labels follow your game language. The mod supports English, Chinese, Japanese, Korean and Russian.

| Where | What you can find |
| --- | --- |
| Traders | Search full and short names by default. Results move to the top left as you type. Category and loyalty filters still apply. |
| Skills | Search by name, current level (`40`) or visible effect (`40%`). Hover to read a matching bonus. Only matching text is highlighted. |
| Quests and story | Search visible objectives and collected notes. Unrelated chapters disappear while you type. Use the arrows to jump between hits. Clear the search to restore the list. |
| Clothing and customization | Filter tops and bottoms separately. Search heads and voices by name. The voice list stays open while you type. |
| Messages, shop and rewards | Filter conversations on the left and loaded messages on the right. Search across expansion shop categories and battle pass reward pages. |
| Existing search boxes | Find Hideout crafting outputs by full or short name. Extended matching also works in equipment selection, loadout and magazine presets, weapon mastery, notes and group lists. |

#### Try it in your game language

| Language | Type | Find |
| --- | --- | --- |
| English | `ak74` or `AK 74` | AK-74 |
| Chinese | `luoshuan` or `ls` | 螺栓 |
| Japanese | `ぼると` or `boruto` | ボルト |
| Korean | `ㅂㅌ` or `ㅂㅗㄹㅌㅡ` | 볼트 |
| Russian | `bolty` | Болты |

Item searches use the current interface language by default. Upgrades keep your saved setting. In a non-English interface, turn on **English item names** in F12 group 01 to find items by English names such as `Bolts` in the flea market and Hideout crafting. Trader stock uses the fields you select in the current game language.

#### Installation

1. Close the client. Extract the ZIP’s `BepInEx` folder next to `EscapeFromTarkov.exe`. Merge folders when prompted. No server installation is needed.
2. Check that `BepInEx/plugins/SearchBarExtended/` contains both `SearchBarExtended.dll` and `hyjiacan.py4n.dll`.
3. Start the game, open **F12** and search for **Volcano**.

#### F12 settings

- **01. General and language** — Adjust highlighting, remembered queries and search bar scale (70–150%, default 100%). Text scales with the field.
- **02. Market, handbook and stash** — Searches show items by default. Turn on **Include matching categories** to also see categories whose names match your query in the flea market, handbook and preset lists.
- **03. Trader items and clothing** — Select any combination of full names, short names, descriptions, stats and effects. Enable **Effects** to search for `heavy bleeding`. Select at least one field.
- **05. Achievements and character** — Turn on **Advanced settings** to include skill descriptions and leveling tips. Both are excluded by default.
- **07 / 08** — Advanced controls for remembering queries on six screens and setting individual heights for 13 types of search bar.

#### Quick fixes

**Missing results?** Check the active category and loyalty filters. Scroll up to load older messages. The expansion shop uses the local catalog, which can differ from a remote server’s inventory.

**Where are my settings saved?** Use F12 to adjust the mod in game. Your settings are stored in `BepInEx/config/com.volcano.bettersearch.cfg`.

[Report a problem](https://github.com/VolcanoVVV/SPT-BetterSearch/issues) with your game and mod versions, language, screen, search term and steps to reproduce it. Remove personal details from screenshots and logs.

[Language guide](https://github.com/VolcanoVVV/SPT-BetterSearch/blob/v1.7.1/docs/languages.md) · [Third-party notices](https://github.com/VolcanoVVV/SPT-BetterSearch/blob/v1.7.1/THIRD_PARTY_NOTICES.md)

### 中文

**v1.7.1 · SPT 5.0 IL2CPP · EFT 1.3.5.48982 · 仅客户端**

[下载 v1.7.1](https://github.com/VolcanoVVV/SPT-BetterSearch/releases/download/v1.7.1/BetterSearch-1.7.1-SPT-5.0-IL2CPP.zip) · [GitHub 发布页](https://github.com/VolcanoVVV/SPT-BetterSearch/releases/tag/v1.7.1) · [源代码](https://github.com/VolcanoVVV/SPT-BetterSearch)

**火山家的搜索增强** 是一款为 SPT 设计的多语言搜索模组。只记得物品的读音、任务里的一句话，或某个技能的加成数值？在对应界面输入你记得的部分，就能筛选结果。

试试在跳蚤市场输入 `ls` 找“螺栓”，在剧情页输入 `rukou` 定位“入口”，或在技能页输入 `40%` 查看哪些技能有这项加成。

#### 在哪些界面可以搜索？

搜索规则和 F12 设置界面会跟随游戏语言切换，支持英语、中文、日语、韩语和俄语。

| 界面 | 搜索技巧 |
| --- | --- |
| 商人商品 | 默认查全名和短名。输入或退格时，结果从左上角重新排列。类别和忠诚度筛选依然有效。 |
| 技能 | 输入 `liliang` 找“力量”，`40` 精确查当前等级，`40%` 查可见效果。仅效果命中时，悬停查看高亮的效果文字，技能名保持原样。 |
| 任务与剧情 | 搜索可见目标和已收集的记录。无关章节会自动隐藏，用左右箭头逐项定位。清空搜索后恢复列表和任务分组。 |
| 服装与自定义 | 分别筛选上衣和下装，也可按名字搜索头部和声音。输入时声音列表保持展开。 |
| 消息、商店与奖励 | 左侧筛选会话，右侧查已加载的消息。扩展包商店可跨分类查商品，战斗通行证可跨页查奖励。 |
| 原生搜索框 | 通过成品全名或短名筛选藏身处制造配方。装备选择、配装与弹匣预设、武器专精、笔记和组队列表也支持增强搜索。 |

#### 拼音和英文名怎么用

- **全拼与简拼**　输入 `luoshuan` 或 `ls` 都能匹配“螺栓”。原文优先，支持高亮的界面会标出读音对应的汉字。
- **英文物品别名**　新配置默认关闭，升级保留原设置。中文界面可用 `ls` 搜“螺栓”。在 F12 第 01 组开启后，跳蚤市场、藏身处制造等列表也可用 `Bolts` 搜“螺栓”。商人货架只查当前语言下勾选的字段。

#### 安装方法

1. 退出客户端，把压缩包里的 `BepInEx` 文件夹解压到 `EscapeFromTarkov.exe` 所在目录，合并同名文件夹。无需安装服务端模组。
2. 打开 `BepInEx/plugins/SearchBarExtended/`，确认里面有 `SearchBarExtended.dll` 和 `hyjiacan.py4n.dll`。
3. 启动游戏，按 **F12**，搜索 **火山**。

#### F12 设置

- **01. 基础与语言**　设置高亮、记住上次输入和整体缩放。默认 100%，范围 70%–150%，字号随搜索框高度变化。
- **02. 市场、手册与仓库**　跳蚤市场、手册和预设配装默认只显示匹配的物品。开启“搜索分类名称”后，也会显示名称匹配的分类。
- **03. 商人商品与服装**　可多选全名、短名、描述、属性与数值、使用功效。勾选“使用功效”后可搜“大出血”。请至少选择一个字段。
- **05. 成就与角色**　技能介绍和升级方式默认不参与搜索。需要时打开 F12 顶部的高级设置，勾选“搜索技能说明与升级方式”。
- **07 / 08**　在高级设置中可分别调整六个界面的输入记忆和 13 类搜索框的高度。

#### 常见问题

**搜不到结果？** 先检查当前分类、忠诚度筛选和拼音最小长度。较早的消息需要向上滚动加载。扩展包商店读取本机目录，可能与远端服务器的商品不同。

**配置文件在哪里？** 按 F12 即可在游戏内调整选项，设置保存在 `BepInEx/config/com.volcano.bettersearch.cfg`。

[反馈问题](https://github.com/VolcanoVVV/SPT-BetterSearch/issues)时请附上游戏和模组版本、语言、所在界面、搜索词和复现步骤。分享截图或日志前请移除个人信息。

[语言与词库说明](https://github.com/VolcanoVVV/SPT-BetterSearch/blob/v1.7.1/docs/languages.md) · [第三方许可](https://github.com/VolcanoVVV/SPT-BetterSearch/blob/v1.7.1/THIRD_PARTY_NOTICES.md)

### 日本語

**v1.7.1 · SPT 5.0 IL2CPP · EFT 1.3.5.48982 · クライアント専用**

[ダウンロード v1.7.1](https://github.com/VolcanoVVV/SPT-BetterSearch/releases/download/v1.7.1/BetterSearch-1.7.1-SPT-5.0-IL2CPP.zip) · [GitHub リリースページ](https://github.com/VolcanoVVV/SPT-BetterSearch/releases/tag/v1.7.1) · [ソースコード](https://github.com/VolcanoVVV/SPT-BetterSearch)

**Volcano's Better Search** は、SPT でアイテムやタスク、スキルを探しやすくする多言語対応の検索 MOD です。日本語では、漢字に変換せずにひらがなやローマ字で検索できます。

フリーマーケットで `ぼると` や `boruto` と入力すると「ボルト」が見つかります。「電子部品」なら `でんし` だけでも検索できます。

#### 検索できる画面と使い方

検索方法と F12 の表示はゲームの言語に合わせて切り替わります。英語・中国語・日本語・韓国語・ロシア語に対応しています。

| 画面 | 使い方 |
| --- | --- |
| トレーダー | 初期設定では商品名と略称を検索します。入力するたびに結果が左上から並びます。カテゴリーと信頼度の絞り込みも有効です。 |
| スキル | 名前のほか、`40` で現在のレベルが 40 のスキル、`40%` で効果に 40% が含まれるスキルを検索できます。効果だけが一致した場合は、カーソルを合わせると該当箇所が強調されます。 |
| タスクとストーリー | 表示中の目標や入手済みの記録を検索できます。該当しない章は一時的に隠れます。矢印で検索結果を移動し、入力を消すと元の一覧に戻ります。 |
| 衣装とカスタマイズ | 上着とズボンを別々に検索できます。顔とボイスも名前で絞り込めます。入力中はボイスの一覧が開いたままになります。 |
| メッセージ・ストア・報酬 | 左側で会話を絞り込み、右側で読み込み済みのメッセージを検索できます。拡張パックは全カテゴリー、バトルパス報酬は全ページが対象です。 |
| 既存の検索欄 | ハイドアウトでは完成品の名前や略称でレシピを検索できます。装備の選択、装備・マガジンのプリセット、武器の熟練度、メモ、グループ一覧にも対応しています。 |

#### 日本語入力のコツ

ゲーム言語を日本語にして、F12 の **01. 基本と言語** を開いてください。辞書は同梱されており、検索時にインターネット接続は不要です。

| 設定 | 入力例 | 検索結果 |
| --- | --- | --- |
| かな・全角半角の統一 | `ぼると`、`ﾎﾞﾙﾄ` | ボルト |
| ローマ字検索 | `boruto` | ボルト |
| 漢字の読みで検索 | `でんし` | 電子部品 |
| 漢字の読みとローマ字検索を両方オン | `denshi`、`densi` | 電子部品 |

ローマ字検索は **2 文字から** 有効です。人名や地名などは辞書の読みと異なる場合があります。見つからないときは、画面に表示されている文字の一部を入力してみてください。

初期設定では表示言語のアイテム名だけを検索します。更新時は以前の設定が引き継がれます。F12 のグループ 01 で「英語のアイテム名」をオンにすると、フリーマーケットやハイドアウトの製造画面で `Bolts` と入力して「ボルト」を探せます。トレーダーの商品一覧では、現在の言語で選択した項目を検索します。

#### インストール方法

1. ゲームを終了し、ZIP 内の `BepInEx` フォルダーを `EscapeFromTarkov.exe` と同じ場所に展開します。同名のフォルダーは統合してください。サーバー側の作業は不要です。
2. `BepInEx/plugins/SearchBarExtended/` に `SearchBarExtended.dll` と `hyjiacan.py4n.dll` があることを確認します。
3. ゲームを起動し、**F12** で **Volcano** または **検索強化** を検索します。

#### F12 の設定

- **01. 基本と言語** — 強調表示、前回の入力の保持、検索欄の倍率を変更できます。倍率は 70～150%（初期値 100%）で、文字の大きさも連動します。
- **02. フリマ・ハンドブック・スタッシュ** — フリーマーケット、ハンドブック、プリセットの検索結果には、初期設定ではアイテムだけが表示されます。「カテゴリー名も検索」をオンにすると、名前が一致するカテゴリーも表示されます。
- **03. トレーダーの商品と衣装** — 商品名、略称、説明、性能・数値、使用効果から検索対象を 1 つ以上選びます。出血を止める医薬品を探すときは「使用効果」をオンにしてください。
- **05. 実績とキャラクター** — スキルの説明とレベルアップ方法は初期設定では検索対象外です。F12 の詳細設定を表示し、「スキルの説明とレベルアップ方法も検索」をオンにすると追加できます。
- **07 / 08** — 詳細設定で、6 つの画面ごとに前回の入力を保持するかどうかを選べます。13 種類の検索欄の高さも個別に調整できます。

#### よくある質問

**トレーダーで読み検索が効かない場合は？** 「トレーダーの名称を原文で検索」がオンの場合はオフにしてください。カテゴリーと信頼度の絞り込みも確認してください。

**以前のメッセージや一部の商品が見つからない場合は？** 上にスクロールして過去のメッセージを読み込んでください。拡張パックのストアはローカルの商品データを使うため、接続先のサーバーと品ぞろえが異なる場合があります。

**設定はどこに保存されますか？** ゲーム内で F12 を押すと設定を変更できます。保存先は `BepInEx/config/com.volcano.bettersearch.cfg` です。

[不具合の報告](https://github.com/VolcanoVVV/SPT-BetterSearch/issues)には、ゲームと MOD のバージョン、言語、画面、入力した検索語、再現手順を添えてください。画像やログから個人情報を削除してください。

[言語と辞書について](https://github.com/VolcanoVVV/SPT-BetterSearch/blob/v1.7.1/docs/languages.md) · [ライセンス](https://github.com/VolcanoVVV/SPT-BetterSearch/blob/v1.7.1/THIRD_PARTY_NOTICES.md)

### 한국어

**v1.7.1 · SPT 5.0 IL2CPP · EFT 1.3.5.48982 · 클라이언트 전용**

[v1.7.1 다운로드](https://github.com/VolcanoVVV/SPT-BetterSearch/releases/download/v1.7.1/BetterSearch-1.7.1-SPT-5.0-IL2CPP.zip) · [GitHub 배포 페이지](https://github.com/VolcanoVVV/SPT-BetterSearch/releases/tag/v1.7.1) · [소스 코드](https://github.com/VolcanoVVV/SPT-BetterSearch)

**Volcano's Better Search**는 SPT에서 아이템, 퀘스트, 스킬을 쉽게 찾을 수 있도록 도와주는 다국어 검색 모드입니다. 한글로 검색할 때는 이름 전체를 입력하지 않고 초성만으로도 찾을 수 있습니다.

플리마켓에서 `ㅂㅌ`을 입력해 ‘볼트’를 찾아보세요. 완성된 글자와 자음을 섞어 `드ㄹ`을 입력하면 ‘드라이버’도 찾을 수 있습니다.

#### 검색할 수 있는 화면과 사용법

게임 언어에 따라 검색 방식과 F12 설정 메뉴의 언어가 바뀝니다. 영어, 중국어, 일본어, 한국어, 러시아어를 지원합니다.

| 화면 | 사용 방법 |
| --- | --- |
| 상인 | 기본적으로 상품명과 약칭을 검색합니다. 검색어를 수정하면 결과가 왼쪽 위부터 다시 정렬됩니다. 분류와 충성도 필터도 그대로 적용됩니다. |
| 스킬 | 이름 외에도 `40`을 입력하면 현재 레벨이 40인 스킬을, `40%`를 입력하면 효과에 40%가 포함된 스킬을 찾습니다. 효과만 일치할 때는 스킬에 마우스를 올리면 해당 문구만 강조됩니다. |
| 퀘스트와 스토리 | 화면에 표시된 목표와 수집한 기록을 검색합니다. 일치하지 않는 챕터는 잠시 숨겨집니다. 화살표로 결과를 이동하고 검색어를 지우면 원래 목록으로 돌아갑니다. |
| 의상과 캐릭터 꾸미기 | 상의와 하의를 따로 검색하고 얼굴과 목소리를 이름으로 찾을 수 있습니다. 입력하는 동안 목소리 목록은 열린 상태로 유지됩니다. |
| 메시지·상점·보상 | 왼쪽에서 대화를 찾고 오른쪽에서 불러온 메시지를 검색합니다. 확장팩 상점의 모든 분류와 배틀 패스 보상의 모든 페이지를 검색할 수 있습니다. |
| 은신처 및 기타 화면 | 은신처에서는 완성품 이름이나 약칭으로 제작법을 찾을 수 있습니다. 장비 선택, 장비 및 탄창 프리셋, 무기 숙련도, 메모, 그룹 목록에서도 검색할 수 있습니다. |

#### 한글 검색 활용법

게임 언어를 한국어로 설정하고 F12에서 **01. 기본 및 언어**를 열어 보세요. 초성 검색, 자모 검색, 띄어쓰기 무시를 각각 켜거나 끌 수 있습니다.

| 설정 | 입력 예시 | 검색 결과 |
| --- | --- | --- |
| 초성 검색 | `ㅂㅌ` | 볼트 |
| 자모 검색 | `ㅂㅗㄹㅌㅡ` | 볼트 |
| 자모 검색으로 완성된 글자와 자음 섞어 쓰기 | `드ㄹ` | 드라이버 |
| 띄어쓰기 무시 | `응급처치` | 응급 처치 |

초성은 단어에 나오는 순서대로 연속해서 입력하세요. 초성만 입력할 때는 ‘초성 검색’을, 완성된 글자와 자음을 섞어 입력할 때는 ‘자모 검색’을 켜세요.

기본적으로 게임 표시 언어의 아이템 이름만 검색합니다. 업데이트 시 기존 설정이 유지됩니다. F12의 01 그룹에서 ‘영어 아이템 이름’을 켜면 플리마켓이나 은신처 제작 화면에서 `Bolts`로 ‘볼트’를 찾을 수 있습니다. 상인 상품 목록에서는 현재 게임 언어로 선택한 항목만 검색합니다.

#### 설치 방법

1. 게임을 종료하고 ZIP 파일의 `BepInEx` 폴더를 `EscapeFromTarkov.exe`가 있는 폴더에 압축 해제하세요. 같은 이름의 폴더는 병합하세요. 서버에는 설치할 필요가 없습니다.
2. `BepInEx/plugins/SearchBarExtended/` 폴더에 `SearchBarExtended.dll`과 `hyjiacan.py4n.dll`이 모두 있는지 확인하세요.
3. 게임을 실행한 뒤 **F12**를 누르고 **Volcano** 또는 **검색 강화**를 검색하세요.

#### F12 설정

- **01. 기본 및 언어** — 검색 결과 강조, 마지막 검색어 기억, 검색창 배율을 조절합니다. 기본 배율은 100%이며 70–150% 범위에서 조정할 수 있습니다. 글자 크기도 함께 바뀝니다.
- **02. 플리마켓, 도감 및 보관함** — 플리마켓, 도감, 프리셋에서는 기본적으로 아이템만 검색합니다. ‘분류 이름도 검색’을 켜면 검색어와 이름이 일치하는 분류도 표시됩니다.
- **03. 상인 상품 및 의상** — 상품명, 약칭, 설명, 속성 및 수치, 사용 효과 중 하나 이상 선택하세요. 출혈을 치료하는 아이템을 찾으려면 ‘사용 효과’를 켜세요.
- **05. 업적 및 캐릭터** — 기본적으로 스킬 설명과 레벨을 올리는 방법은 검색에서 제외됩니다. F12 고급 설정에서 ‘스킬 설명 및 레벨 상승 방법 포함’을 켜면 함께 검색합니다.
- **07 / 08** — 고급 설정에서 화면 6곳의 검색어 기억 여부와 검색창 13종의 높이를 개별적으로 조절할 수 있습니다.

#### 자주 묻는 질문

**상인 화면에서 초성 검색이 안 돼요.** ‘상인 상품명 원문만 검색’이 켜져 있다면 끄세요. 상품 분류와 충성도 필터도 확인하세요.

**예전 메시지나 일부 상점 상품이 검색되지 않아요.** 위로 스크롤해 예전 메시지를 먼저 불러오세요. 확장팩 상점은 로컬 상품 목록을 사용하므로 접속한 서버의 상품과 다를 수 있습니다.

**설정은 어디에 저장되나요?** 게임에서 F12를 눌러 설정을 변경할 수 있습니다. 설정은 `BepInEx/config/com.volcano.bettersearch.cfg`에 저장됩니다.

[문제 신고](https://github.com/VolcanoVVV/SPT-BetterSearch/issues) 시 게임 및 모드 버전, 언어, 화면, 입력한 검색어와 재현 방법을 알려 주세요. 스크린샷이나 로그를 공유하기 전에 개인 정보를 지워 주세요.

[언어 및 사전 안내](https://github.com/VolcanoVVV/SPT-BetterSearch/blob/v1.7.1/docs/languages.md) · [라이선스](https://github.com/VolcanoVVV/SPT-BetterSearch/blob/v1.7.1/THIRD_PARTY_NOTICES.md)

{.endtabset}
