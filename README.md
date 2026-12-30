# Frostfire Odyssey

> 学校内部游戏比赛作品 · Unity 2D 平台跳跃游戏 · Windows x86-64 试玩版

[English version](README_EN.md) · [下载 Windows 试玩版](https://github.com/miqiulu/frostfire-odyssey/releases/latest) · [查看全部 Releases](https://github.com/miqiulu/frostfire-odyssey/releases)

## 项目背景

《Frostfire Odyssey》是为学校内部游戏比赛制作的学生游戏项目。本仓库用于展示比赛作品，提供可直接游玩的 Windows 版本，也保留 Unity 工程目录，方便查看场景、脚本和项目结构。


## 项目概览

| 项目 | 信息 |
| --- | --- |
| 游戏类型 | 2D 平台跳跃 / 温度控制 |
| 当前版本 | `v0.1.1` |
| 关卡数量 | 15 个编号关卡，主线从 `Start` 到 `Finish` |
| 可玩平台 | Windows 64 位（x86-64） |
| 开发引擎 | Unity `2022.3.53f1c1` |
| 推荐入口 | [v0.1.1 Release](https://github.com/miqiulu/frostfire-odyssey/releases/tag/v0.1.1) |

如果你只想玩游戏，请下载 Release 页面里的 Windows ZIP。仓库中的 Unity 工程主要用于查看和继续编辑项目结构。

## 游戏画面

下面的 GIF 展示了冰区、火区、温度条、平台、金币和陷阱。

![Frostfire Odyssey 标题画面](docs/images/title-screen.jpg)

![Frostfire Odyssey 实机片段](docs/media/gameplay.gif)

## 游戏里有什么

- 15 个编号关卡，主线顺序为 `Start` → `1` 到 `15` → `Finish`
- 蓝色冰区与红色火区，会持续改变角色温度
- 温度控制与跳跃高度结合在一起，需要根据平台路线调整温度
- 金币目标会影响部分关卡是否可以通过出口
- 尖刺和其他危险物会让当前关卡重新开始
- 后期关卡会组合更复杂的平台、温区、金币和陷阱

## 游戏目标

从标题画面进入关卡后，控制角色穿过平台并抵达绿色出口。部分关卡还要求先收集指定数量的金币。

1. 在标题画面点击 `Start`，从第 1 关开始。点击 `Select` 可以打开选关界面
2. 使用 `A` 或 `D` 在平台之间移动，观察前方平台和落点
3. 经过冰区或火区，把温度调整到适合当前路线的范围
4. 需要金币的关卡先收集目标数量，再前往出口
5. 避开尖刺和其他陷阱，抵达绿色出口后进入下一关

## 温度与跳跃

角色初始温度为 50。温度越接近 50，跳跃越低。温度越远离 50，跳跃越高。

- 蓝色冰区会降低温度
- 红色火区会提高温度
- 右上角的温度条显示当前状态
- 温度达到 0 或 100 时，角色会死亡并重新开始当前关卡
- 通过平台缺口前，先判断需要的跳跃高度，再选择经过冰区或火区

![蓝色冰区与红色火区](docs/images/temperature-zones.jpg)

## 操作

| 动作 | 输入 | 说明 |
| --- | --- | --- |
| 向左移动 | `A` | 向左走 |
| 向右移动 | `D` | 向右走 |
| 选择菜单项 | 鼠标左键 | 点击 `Start` 开始主线，点击 `Select` 打开选关界面 |
| 起跳 | 自动 | 在启用跳跃的关卡里，角色站在地面时自动起跳 |

## 金币、出口与陷阱

### 金币

碰到金币即可收集。部分关卡会检查金币数量，达到本关目标后才能通过出口。

### 出口

抵达绿色出口后，游戏会检查当前关卡条件并进入下一场景。主线从 `Start` 开始，经过第 1 至第 15 关后到达 `Finish`。

### 陷阱

尖刺等危险物会让当前关卡重新开始。重新观察平台和温度区域，再调整路线。

![平台与移动路线](docs/images/platforming.jpg)

![尖刺与其他陷阱](docs/images/hazards.jpg)

![后期关卡中的平台、金币和陷阱](docs/images/advanced-level.jpg)

## Windows 下载与启动

1. 打开 [v0.1.1 Release](https://github.com/miqiulu/frostfire-odyssey/releases/tag/v0.1.1)
2. 下载 `Frostfire-Odyssey-Windows-v0.1.1.zip`
3. 将整个 ZIP 解压到一个新文件夹
4. 进入解压后的 `Frostfire_Odyssey` 文件夹
5. 双击运行 `Frostfire_Odyssey.exe`

请保留完整的解压目录结构。主程序需要与 `Frostfire_Odyssey_Data` 目录及 Unity 运行文件保持在同一套文件夹中。

```text
Frostfire_Odyssey/
├── Frostfire_Odyssey.exe
├── Frostfire_Odyssey_Data/
├── MonoBleedingEdge/
├── UnityPlayer.dll
└── UnityCrashHandler64.exe
```

这个试玩包面向 Windows x86-64。当前主线场景顺序为 `Start` → `1` → `2` → … → `15` → `Finish`，标题画面的 `Select` 按钮用于打开选关界面。

### 文件完整性

下载后可以在 Windows PowerShell 中计算 ZIP 的 SHA-256，用于核对文件是否完整。

```powershell
Get-FileHash .\Frostfire-Odyssey-Windows-v0.1.1.zip -Algorithm SHA256
```

预期 SHA-256：

```text
189e145eba9aa2ad6f174ddefe3026b507fb374474c8f94d3821e95f82b4d141
```

## Unity 源项目

仓库根目录就是 Unity 工程目录。使用 Unity Hub 添加仓库根目录后，可以从下面的场景开始查看。

```text
Assets/Scenes/Start.unity
```

项目记录的 Unity 编辑器版本为 `2022.3.53f1c1`。克隆方式如下：

```bash
git clone https://github.com/miqiulu/frostfire-odyssey.git
cd frostfire-odyssey
```

| 目录 | 内容 |
| --- | --- |
| `Assets/Scenes` | 标题画面、15 个关卡和结束场景 |
| `Assets/Scripts` | 角色移动、温度、金币、按钮和返回逻辑 |
| `Assets/Background`、`Assets/Charactor` | 游戏背景和角色素材 |
| `Packages` | Unity 包清单与锁定版本 |
| `ProjectSettings` | 工程设置与构建场景顺序 |
| `docs/images` | README 截图 |
| `docs/media` | README 实机 GIF |

Unity 的 `Library`、`Logs`、`UserSettings` 和 IDE 工程文件等本地缓存不包含在仓库中。第一次打开工程时，Unity 会在本机重新生成这些文件。

## 当前版本

### v0.1.1

- Windows x86-64 试玩版
- 15 个编号关卡
- 主线从 `Start` 经过 1 至 15，最后到达 `Finish`
- 包含标题画面和选关入口

## 反馈

发现问题、想分享试玩感受或希望提出改进建议时，可以到 [GitHub Issues](https://github.com/miqiulu/frostfire-odyssey/issues) 留言。
