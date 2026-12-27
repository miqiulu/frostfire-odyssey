# Frostfire Odyssey

《Frostfire Odyssey》是一款以温度控制为核心的 2D 平台跳跃游戏。你要在冰区与火区之间移动，调整角色温度，再利用不同的跳跃高度通过平台、金币与陷阱。

**当前试玩版包含 15 个编号关卡，目标平台为 Windows 64 位。**

[下载 Windows 试玩版](https://github.com/miqiulu/frostfire-odyssey/releases/download/v0.1.1/Frostfire-Odyssey-Windows-v0.1.1.zip) · [查看 Release 页面](https://github.com/miqiulu/frostfire-odyssey/releases/latest) · [English](README_EN.md)

![Frostfire Odyssey 标题画面](docs/images/title-screen.jpg)

## 游戏画面

下面的短 GIF 展示了冰区、火区、温度条、平台、金币和陷阱。

![Frostfire Odyssey 实机片段](docs/media/gameplay.gif)



## 游戏目标

从标题画面进入关卡后，控制角色穿过平台并抵达出口。部分关卡还要求先收集指定数量的金币。

- 主线有 15 个编号关卡，从 `Start` 经过 `1` 到 `15`，最后抵达 `Finish`
- 蓝色冰区降低温度，红色火区提高温度
- 当前温度会改变角色的跳跃高度
- 金币数量会影响部分关卡能否通过出口
- 碰到陷阱或温度到达边界时，会重新开始当前关卡

## 怎么玩

1. 在标题画面点击 `Start`，从第 1 关开始。也可以点击 `Select` 打开选关界面
2. 按 `A` 或 `D` 移动，观察前方平台与落点
3. 经过冰区或火区，把温度调到适合当前路线的范围
4. 需要金币的关卡先收集目标数量，再前往出口
5. 落到平台后继续规划下一次移动，避开尖刺和其他陷阱

## 温度与跳跃

角色初始温度为 50。温度接近 50 时跳得较低，温度离 50 越远时跳得越高。蓝色冰区会降低温度，红色火区会提高温度。

温度达到 0 或 100 时角色会死亡，并重新开始当前关卡。通过平台前，先判断需要的跳跃高度，再决定要经过哪种温度区域。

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

碰到金币即可收集。部分关卡会检查金币数量，达到该关目标后才能通过出口。

### 出口

抵达出口后，游戏检查当前关卡条件并进入下一场景。主线从 `Start` 开始，经过第 1 至第 15 关后到达 `Finish`。

### 陷阱

尖刺等危险物会让当前关卡重新开始。重新观察平台和温度区域，再调整路线。

![平台与移动路线](docs/images/platforming.jpg)

![尖刺与其他陷阱](docs/images/hazards.jpg)

![后期关卡中的平台、金币和陷阱](docs/images/advanced-level.jpg)

## Windows 下载与启动

1. 打开 [最新 Release](https://github.com/miqiulu/frostfire-odyssey/releases/latest)
2. 下载 `Frostfire-Odyssey-Windows-v0.1.1.zip`
3. 将整个 ZIP 解压到一个文件夹
4. 进入解压后生成的 `Frostfire_Odyssey` 文件夹
5. 双击运行 `Frostfire_Odyssey.exe`

请保留完整的解压目录结构。主程序需要与 `Frostfire_Odyssey_Data` 目录及 Unity 运行文件保持在同一套文件夹中。这个试玩包是 Windows x86-64 版本。

下载后可以在 Windows PowerShell 中计算 SHA-256，用于核对文件是否完整。

```powershell
Get-FileHash .\Frostfire-Odyssey-Windows-v0.1.1.zip -Algorithm SHA256
```

预期 SHA-256

```text
189e145eba9aa2ad6f174ddefe3026b507fb374474c8f94d3821e95f82b4d141
```

## Unity 工程

仓库包含 Unity 工程目录。项目记录的编辑器版本为 `2022.3.53f1c1`。

| 目录 | 内容 |
| --- | --- |
| `Assets` | 场景、脚本、动画和游戏素材 |
| `Packages` | Unity 包清单 |
| `ProjectSettings` | 工程设置与场景配置 |
| `docs/images` | README 截图 |
| `docs/media` | README 实机 GIF |

## 反馈

发现问题或想分享试玩感受时，可以到 [GitHub Issues](https://github.com/miqiulu/frostfire-odyssey/issues) 留言。
