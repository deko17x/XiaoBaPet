<div align="center">
  <img src="images/icon.png" width="90" alt="XiaoBaPet" />
  <h1>小八桌宠 · XiaoBaPet</h1>
  <p>你打字，小八跟着敲键盘。你放歌，它戴上耳机。晚上十点，它换上睡衣，点亮小台灯。</p>
  <p>简体中文 · <a href='README.en.md'>English</a></p>
  <p>
    <a href="https://github.com/deko17x/XiaoBaPet/actions/workflows/verify.yml"><img alt="Windows CI" src="https://github.com/deko17x/XiaoBaPet/actions/workflows/verify.yml/badge.svg?branch=main" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/actions/workflows/macos.yml"><img alt="macOS CI" src="https://github.com/deko17x/XiaoBaPet/actions/workflows/macos.yml/badge.svg?branch=main" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/deko17x/XiaoBaPet/total?label=Downloads" /></a>
    <a href="LICENSE"><img alt="Code license MIT" src="https://img.shields.io/badge/Code-MIT-337a65" /></a>
  </p>
  <p><b>免费下载 · v1.0.1</b></p>
  <p>
    <a href="https://github.com/deko17x/XiaoBaPet/releases/latest/download/XiaoBaPet.exe"><img alt="Windows 10 / 11 · EXE" src="https://img.shields.io/badge/Windows%2010%20%2F%2011-EXE-1467bd?style=for-the-badge" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/releases/download/mac-v1.0.1/XiaoBaPet-osx-arm64.zip"><img alt="Mac · Apple silicon · ZIP" src="https://img.shields.io/badge/Mac-Apple%20Silicon-146f69?style=for-the-badge" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/releases/download/mac-v1.0.1/XiaoBaPet-osx-x64.zip"><img alt="Mac · Intel · ZIP" src="https://img.shields.io/badge/Mac-Intel-495579?style=for-the-badge" /></a>
  </p>
  <p>Mac 需要 macOS 14.2 或更高版本。打开苹果菜单 →「关于本机」。看到 Apple M 系列选 Apple 芯片，看到 Intel 选 Intel。</p>
  <p><a href="#windows-快速上手">Windows 安装</a> · <a href="#macos">Mac 安装与权限</a> · <a href="https://github.com/deko17x/XiaoBaPet/releases">全部版本与校验文件</a> · <a href="https://github.com/deko17x/XiaoBaPet/issues/new?template=01-bug-report.yml">反馈问题</a></p>
</div>

<p align="center">
  <img src="images/demo.gif" alt="小八桌宠动态演示：敲键盘、戴耳机听歌、晚上十点睡衣小台灯" width="520" />
</p>

> **非官方免费粉丝作品 · 严禁任何商用或倒卖牟利**：本项目完全免费、纯非盈利交流，仅限个人桌面陪伴与学习研究使用。源代码采用 MIT 许可；小八 / 吉伊卡哇角色形象及内置 15 张 GIF 动图版权归原作者 **Nagano（ナガノ）** 及相应权利人所有。若你在任何平台付费购得本程序，请立即申请退款并举报倒卖者。详见 [LICENSE](LICENSE) 与 [NOTICE](NOTICE)。

## 核心亮点

- **两种系统，同一只小八**。Windows 双击约 4.5 MB 的 EXE 即可运行。Mac 解压后拖入「应用程序」。两版均内置 15 张 GIF，共 384 帧，无需安装 Java。
- **纯离线、不联网**：不记录输入正文、不上传任何数据，源码全部公开并由 GitHub Actions 自动构建验证。
- **无框柔边「瞬间小剧场」**：触发动图时采用紧致圆角矩形（Squircle）微羽化遮罩与 **5 种因果短遮挡转场**（蒸汽 / 音符 / 翻页 / 暗灯 / 柔光），预解码切换零分身、不生硬。
- **键鼠实时联动 & 拖动悬空**：敲键盘双爪同步并高亮键帽；拖动超过阈值时切换全身悬空双脚摆动造型，松手回桌轻弹。
- **放首歌自动戴耳机＋彩蛋**：检测本地播放音量，松开键鼠约 3.5 秒后自动抱手机戴耳机；持续听歌静止 **50–70 秒**自动随机播一段摇摆 / 唱歌 / 吉他彩蛋，单击或右键也可手动切换。
- **悬浮快捷栏 & 免右键抽卡**：鼠标靠近平滑淡入「逗逗 / 干饭 / 切听歌 / 番茄钟」胶囊条；支持双击、中键、全局热键 `Ctrl + Alt + P` 随时随机逗逗。
- **四大饭点 & 晚十点睡衣台灯**：`07:00–09:00`、`11:00–12:50`、`17:30–19:00`、`21:00–23:00` 饭点干饭权重翻倍；`22:00–05:30` 自动换睡衣亮台灯（夜间才会抽到吓人小八）。
- **隐藏彩蛋与舒缓节奏**：闲置约 **1 分钟**（50–70s）随机触发一次，`120s` 失落、`150s` 犯困、`180s` 入睡；头顶连续蹭 **2.5 秒**触发吉伊贴贴彩蛋，敲击 `100 / 500 / 1000` 次、番茄钟结束或连按 **`888`** 触发鞠躬致谢。
- **低占用自适应帧率**：单次播放单帧复用 / 循环缓存分流、安静听歌 30 FPS、清醒静坐 15 FPS、稳态 GIF 重复帧跳过绘制（实测 `eat_noodle` 跳过约 65.2% 冗余提交）。

| 跟着打字 | 一起听歌 | 晚上十点 |
| :---: | :---: | :---: |
| ![小八双爪敲键盘](images/typing.png) | ![戴耳机抱着手机的小八](images/music.png) | ![穿睡衣的小八和小台灯](images/night.png) |

## macOS

适用于 macOS 14.2 及以上。请在苹果菜单的「关于本机」中查看芯片类型。两个 ZIP 都内含 .NET 运行时，无需另装依赖。

1. 从 [Mac 发布页](https://github.com/deko17x/XiaoBaPet/releases/tag/mac-v1.0.1) 下载。Apple 芯片（M 系列）选 [arm64](https://github.com/deko17x/XiaoBaPet/releases/download/mac-v1.0.1/XiaoBaPet-osx-arm64.zip)，Intel 处理器选 [x64](https://github.com/deko17x/XiaoBaPet/releases/download/mac-v1.0.1/XiaoBaPet-osx-x64.zip)。可用 `shasum -a 256 文件名.zip` 与同页的 `SHA256SUMS-mac.txt` 核对。
2. 解压，将 `XiaoBaPet.app` 拖入「应用程序」后双击。应用使用本地临时签名，没有 Developer ID 签名或 Apple 公证。若 Gatekeeper 提示无法验证开发者，确认文件可信后，到「系统设置 → 隐私与安全性」找到该应用，点「仍要打开」并确认。若系统报告恶意软件或文件损坏，请停止使用。[Apple 首次打开说明](https://support.apple.com/zh-cn/guide/mac-help/mh40616/mac)
3. 允许「输入监控」后退出并重开，才能在其他应用中联动键鼠及快捷键。Alt 对应 Option。听歌联动需允许系统音频录制，程序只在内存中计算播放音量峰值，不保存或上传音频。拒绝相应权限会影响该项联动。
4. 单击菜单栏小八图标可隐藏或显示。右击可取消穿透、管理登录启动或退出。若登录项待批准，请在系统设置中确认。配置保存在 `~/Library/Application Support/XiaoBaPet/settings.ini`。卸载前请关闭开机自启并退出，再将应用移至废纸篓。

从源码构建需在目标架构的 Mac 上安装 .NET 10 SDK 和 Xcode 命令行工具，在仓库根目录执行 `bash macos/build.sh`。测试通过后，ZIP 位于 `macos/bin/`。发布维护者推送 `mac-v*` 标签时，GitHub Actions 分别构建两种架构，全部通过后发布独立 Mac Release，保留 Windows 最新版下载入口。

## Windows 快速上手

1. **下载与启动**：从 [Releases](https://github.com/deko17x/XiaoBaPet/releases/latest) 的 **Assets** 下载 `XiaoBaPet.exe`（可同时对照 `SHA256SUMS.txt` 校验），放到固定文件夹双击运行。`Source code` 压缩包供自行编译。
2. **摆好小桌子**：左键拖动位置（拖动时会悬空蹬脚），滚轮或「长按右键上下拖」连续缩放。打开记事本打几个字、动动鼠标，看看小八的爪子。
3. **摸头、快捷栏与抽卡**：鼠标靠近会弹出悬浮快捷栏；在头顶轻轻左右蹭满 **2.5 秒**会触发贴贴彩蛋；双击小八、点中键或按 `Ctrl + Alt + P` 随时随机逗逗。
4. **鼠标穿透与托盘**：轻按 `Ctrl + Alt + H` 切换鼠标穿透；左键点任务栏托盘小八可隐藏/显示，右键可设全屏自动隐身、开机自启或退出。

> **录屏前请留意**　因为画面上的键帽会随按键高亮，共享屏幕、录屏或输入敏感信息前，建议右键托盘图标退出（隐藏后程序仍在运行）。

## 两个平台的操作速查

Mac 上用 `Control + Option` 代替表中的 `Ctrl + Alt`，并在「系统设置 → 隐私与安全性」允许输入监控后重启小八。

| 操作 | 效果 |
| --- | --- |
| 左键拖动 | 移动小八位置（触发悬空摆脚动画，松手轻弹回桌） |
| 滚轮 / 长按右键上下拖 | 缩放大小（支持连续缩放） |
| 鼠标靠近小八 | 显示悬浮快捷栏（逗逗 / 干饭 / 切听歌 / 番茄钟） |
| 鼠标在头顶轻轻左右蹭 | 飘爱心并显示蹭头进度条，满 2.5 秒触发贴贴彩蛋 |
| 左键单击（听歌时） | 手动切换一次摇摆 / 唱歌 / 吉他彩蛋 |
| 左键双击 / 鼠标中键 / `Ctrl + Alt + P` | 随机逗逗抽卡（`Ctrl + Alt + P` 穿透下也可用） |
| 隐藏口令连按 `888` | 触发鞠躬致谢彩蛋（同 100 / 500 / 1000 击与番茄钟结束） |
| 右键小八 | 打开菜单（动作、外观配饰、番茄钟、悬浮栏开关、性能） |
| `Ctrl + Alt + H` | 切换鼠标穿透 |
| 单击 / 右键小八图标（Windows 托盘或 Mac 菜单栏） | 隐藏或显示 / 全屏自动隐身、自启、退出 |

## 番茄钟与久坐提醒

右键打开「番茄钟与休息」或直接点击悬浮快捷栏的「番茄钟」：

| 想怎么用 | 选哪一项 | 什么时候提醒 |
| --- | --- | --- |
| 写一小段就歇会儿 | 开始番茄钟 | 专注 25 分钟，休息 5 分钟 |
| 留一整段时间工作 | 开始长专注 | 专注 45 分钟，休息 10 分钟 |
| 不想手动开计时 | 45分钟久坐提醒（默认开启） | 没开番茄钟时，键鼠活跃累计约 45 分钟，等你停手再提醒 |

番茄钟会循环，在原菜单或悬浮栏点击「停止」即可；计时期间久坐提醒暂停累计。专注结束先鞠躬致谢再进入休息动作（伸懒腰、端茶或干饭小剧场），休息结束打气鼓励。

## 听歌联动与常用设置

右键打开「陪伴与性能」，确认勾选「检测到音乐时抱手机听歌」。播放歌曲或有声视频，默认设置下键鼠都停用**约 3.5 秒**、等当前动作结束后触发（读取本地播放音量峰值，声音太小可能不触发）。

- 持续听歌且键鼠静止 **50–70 秒**，会自动从摇摆 / 唱歌 / 吉他中随机播一遍原版彩蛋再回抱手机；单击小八或点击悬浮栏「切听歌」可立刻手动点播。
- 想一边移动鼠标一边听？取消「听歌时移动鼠标也回桌」。
- 想在安静时也看到耳机？选「外观与配饰 → 随身配饰 → 空闲时戴耳机听歌」；恢复自动模式时换回「无（纯净经典）」。
- 可在右键菜单开关「悬浮快捷栏与蹭头进度」「闲置约 1 分钟随机动作」，或调整帧率上限与气泡模式。

## 输入与隐私

**不记录输入内容、不联网、不上传任何数据。**

键鼠事件只在内存中用于动作和统计。听歌联动只需播放音量峰值，Mac 在本机计算，不保存音频。共享屏幕、录屏或输入密码前建议退出小八，避免键帽高亮泄露输入。

本地偏好、日期和累计次数保存在以下位置。详见 [安全与隐私说明](SECURITY.md)。

- Windows　`%LOCALAPPDATA%\XiaoBaPet\settings.ini`
- Mac　`~/Library/Application Support/XiaoBaPet/settings.ini`

## 常见问题 (FAQ)

<details>
<summary><b>Mac 上小八不跟着打字，或听歌时没反应？</b></summary>

在「系统设置 → 隐私与安全性」检查输入监控和系统音频录制权限。修改权限后，从菜单栏退出小八再打开。仍有问题时，请在反馈中注明 macOS 版本、芯片和复现步骤。
</details>

<details>
<summary><b>和常见的 Shimeji 桌宠有什么区别？</b></summary>
<br />
小八无需安装 Java。Windows 版是单个 EXE，Mac 版是自带运行时的应用。两版都支持键鼠联动、听歌、番茄钟和 GIF 小剧场。
</details>

<details>
<summary><b>双击提示「Windows 已保护你的电脑」（SmartScreen）或杀软误报怎么办？</b></summary>
<br />
本程序为个人开源小工具，未购买付费代码签名证书，且包含用于驱动动画的全局键鼠钩子，因此 Windows 第一次可能会拦截，个别杀毒软件也可能出现启发式误报。确认是从本仓库 <b>Releases</b> 下载并与 <code>SHA256SUMS.txt</code> 核对无误后，在弹窗点击「<b>更多信息 → 仍要运行</b>」即可。源码完全公开，也可以自行运行 <code>.\build.ps1</code> 编译。
</details>

<details>
<summary><b>听歌没有戴耳机或没播唱歌/吉他 GIF？</b></summary>
<br />
请确认右键「陪伴与性能」中已勾选「检测到音乐时抱手机听歌」，电脑有实际播放声音（非静音或极小音量），并且松开键盘与鼠标等待约 3.5 秒进入抱手机姿势；持续静止 50–70 秒会自动播放彩蛋，或直接单击小八 / 点悬浮栏「切听歌」手动体验。
</details>

<details>
<summary><b>点不到小八 / 窗口不见了怎么办？</b></summary>
<br />
Windows 按 <code>Ctrl + Alt + H</code>，Mac 按 <code>Control + Option + H</code> 切换穿透。也可以右键单击 Windows 托盘或 Mac 菜单栏的小八图标取消穿透。单击图标可恢复显示，全屏时请检查自动隐身设置。
</details>

<details>
<summary><b>闪退或右键菜单报错怎么办？</b></summary>
<br />
请<a href="https://github.com/deko17x/XiaoBaPet/issues/new?template=01-bug-report.yml">提交问题反馈</a>，写明系统版本、小八版本和复现步骤。Mac 用户请注明 Apple 芯片或 Intel，以及相关权限是否已开启。Windows 用户可附上 <code>%TEMP%\xiaoba_fatal.txt</code> 或 <code>%TEMP%\xiaoba_menu_error.txt</code> 的报错片段。请先遮挡个人路径和敏感信息。
</details>

<details>
<summary><b>如何更新、备份设置或彻底卸载？</b></summary>
<br />
先关闭开机自启并退出小八。如需保留设置，请备份上方「输入与隐私」中的配置文件。更新时替换 Windows 的 <code>XiaoBaPet.exe</code> 或 Mac 的 <code>XiaoBaPet.app</code>。卸载时删除对应程序即可。
</details>

<details>
<summary><b>是否支持 macOS / Linux / 手机？</b></summary>
<br />
支持 Windows 10 / 11 和 macOS 14.2 及以上，暂未适配 Linux 或移动端。
</details>

## 自行编译与验证

Mac 请参阅 [macOS 构建说明](#macos) 和 [贡献指南](CONTRIBUTING.md)。

在 Windows PowerShell 的源码根目录执行：

```powershell
.\build.ps1
.\verify.ps1
```

脚本会自动查找 `.NET Framework 4.x` 编译器（优先 `Framework64`，缺失时回退 32 位 `Framework`）生成 x86 单文件 `XiaoBaPet.exe`，并通过 `verify.ps1` 运行 GIF 周期、防背靠背、菜单句柄与重复帧跳过等回归自检。请在单独目录编译，以免覆盖正在运行的版本。

- 贡献指南与自检命令：[CONTRIBUTING.md](CONTRIBUTING.md)
- 更新日志：[CHANGELOG.md](CHANGELOG.md)
- 安全说明：[SECURITY.md](SECURITY.md)
- 提交问题与建议：[Issues](https://github.com/deko17x/XiaoBaPet/issues)

## 支持一下 ⭐

如果小八有陪你度过一段敲键盘、听歌或深夜加班的时光，欢迎在页面右上角顺手点一颗 **⭐ Star**！这是开源作者继续打磨细节、做新动作的最大动力 🐾

## 开源协议与版权免责声明

- **源代码许可**：本项目原创源代码采用 **MIT License**，详见 [LICENSE](LICENSE)。
- **角色与 GIF 素材权利**：小八（Hachiware / ハチワレ）、吉伊卡哇（Chiikawa / ちいかわ）相关角色形象、名称、商标、图标及内置的 **15 张动态 GIF 素材**，其著作权与相关权利均归原作者 **Nagano（ナガノ）** 及相应权利人所有。MIT 许可**不授予**任何角色形象、美术作品、内嵌 GIF 或第三方素材的版权、许可或再分发权利。
- **非盈利与严禁倒卖**：本项目为非官方、完全免费、纯非盈利的粉丝二创交流作品，仅限个人桌面陪伴与学习研究使用。**严禁任何个人或组织以任何形式进行商用、付费分发、捆绑销售或倒卖牟利。**
- **下架承诺**：如相关权利人认为本项目内嵌的任何素材涉及侵权，请通过 [Issues](https://github.com/deko17x/XiaoBaPet/issues) 告知，将在收到通知后第一时间予以移除或替换。完整双语声明见 [NOTICE](NOTICE)。
