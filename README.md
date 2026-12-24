<div align="center">
  <img src="images/icon.png" width="96" alt="XiaoBaPet" />
  <h1>小八桌宠 · XiaoBaPet</h1>
  <p>小八陪你敲键盘、听歌、开番茄钟 · 266 KB 单文件免安装 Windows 桌宠</p>

  <p>简体中文 | <a href="README.en.md">English</a></p>

  <p>
    <img alt="Platform" src="https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6?style=flat-square" />
    <img alt="Size" src="https://img.shields.io/badge/Size-~266%20KB%20%E5%8D%95%E6%96%87%E4%BB%B6-2EA44F?style=flat-square" />
    <a href="https://github.com/deko17x/XiaoBaPet/releases/latest"><img alt="Release" src="https://img.shields.io/github/v/release/deko17x/XiaoBaPet?style=flat-square&label=Release" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/deko17x/XiaoBaPet/total?style=flat-square&label=Downloads" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/actions/workflows/verify.yml"><img alt="CI" src="https://img.shields.io/github/actions/workflow/status/deko17x/XiaoBaPet/verify.yml?branch=main&style=flat-square&label=CI" /></a>
    <a href="LICENSE"><img alt="License" src="https://img.shields.io/github/license/deko17x/XiaoBaPet?style=flat-square" /></a>
  </p>

  <p>
    ⬇️ <b><a href="https://github.com/deko17x/XiaoBaPet/releases/latest/download/XiaoBaPet.exe">直接下载最新版 XiaoBaPet.exe</a></b> ·
    <a href="https://github.com/deko17x/XiaoBaPet/releases/latest">查看 Releases 与 SHA-256 校验</a> ·
    <a href="#常见问题-faq">安全提示与 FAQ</a>
  </p>
</div>

<p align="center">
  <img src="images/demo.gif" alt="小八桌宠动态演示：敲键盘、戴耳机听歌、晚上十点睡衣小台灯" width="520" />
</p>

> **非官方粉丝作品**，免费、非商业。代码采用 MIT 许可，角色与素材权利归原作者及相应权利人所有，详见 [LICENSE](LICENSE) 与 [NOTICE](NOTICE)。

## 核心亮点

- **266 KB 单文件免安装**：无需解压网盘大包、无需安装 Java 或额外运行库，依赖 Windows 自带 `.NET Framework 4.x`，双击即用。
- **纯离线、不联网**：不记录输入正文、不上传任何数据，源码全部公开并由 GitHub Actions 自动构建验证。
- **键鼠实时联动**：你敲键盘，小八双爪跟着敲并高亮键帽；你挪鼠标，它也同步学你。
- **放首歌自动戴耳机**：检测本地播放音量，松开键鼠约 3.5 秒后自动抱起手机戴耳机听歌。
- **晚十点换睡衣亮台灯**：本地时间 `22:00–05:30` 自动切换夜间造型，也可在菜单中设为常开。
- **番茄钟与久坐提醒**：支持 25/5 分钟番茄钟、45/10 分钟长专注与默认开启的 45 分钟久坐提醒，到点伸懒腰端茶/拉面。
- **低占用自适应帧率**：缓存桌面键盘图像，清醒待机降至 20 FPS，睡眠时刷新更低，支持全屏自动隐身与鼠标穿透。

| 跟着打字 | 一起听歌 | 晚上十点 |
| :---: | :---: | :---: |
| ![小八双爪敲键盘](images/typing.png) | ![戴耳机抱着手机的小八](images/music.png) | ![穿睡衣的小八和小台灯](images/night.png) |

## 快速上手

1. **下载与启动**：从 [Releases](https://github.com/deko17x/XiaoBaPet/releases/latest) 的 **Assets** 下载 `XiaoBaPet.exe`（可同时对照 `SHA256SUMS.txt` 校验），放到固定文件夹双击运行。`Source code` 压缩包供自行编译。
2. **摆好小桌子**：左键拖动位置，滚轮或「长按右键上下拖」连续缩放。打开记事本打几个字、动动鼠标，看看小八的爪子。
3. **摸头与互动**：鼠标在头顶轻轻左右蹭，会飘出爱心。右键打开「逗逗小八」可拍照、开心跳；「外观与配饰」可换桌型、坐姿、主题、配饰和镜像翻转。
4. **鼠标穿透与托盘**：轻按 `Ctrl + Alt + H` 切换鼠标穿透；左键点任务栏托盘小八可隐藏/显示，右键可设全屏自动隐身、开机自启或退出。

> **录屏前请留意**　因为画面上的键帽会随按键高亮，共享屏幕、录屏或输入敏感信息前，建议右键托盘图标退出（隐藏后程序仍在运行）。

### 操作速查

| 操作 | 效果 |
| --- | --- |
| 左键拖动 | 移动小八位置 |
| 滚轮 / 长按右键上下拖 | 缩放大小（支持连续缩放） |
| 鼠标在头顶轻轻左右蹭 | 摸头飘爱心 |
| 右键小八 | 打开菜单（动作、外观配饰、番茄钟、性能） |
| `Ctrl + Alt + H` | 切换鼠标穿透 |
| 左键 / 右键托盘小八 | 隐藏或显示 / 全屏自动隐身、自启、退出 |

## 番茄钟与久坐提醒

右键打开「番茄钟与休息」：

| 想怎么用 | 选哪一项 | 什么时候提醒 |
| --- | --- | --- |
| 写一小段就歇会儿 | 开始番茄钟 | 专注 25 分钟，休息 5 分钟 |
| 留一整段时间工作 | 开始长专注 | 专注 45 分钟，休息 10 分钟 |
| 不想手动开计时 | 45分钟久坐提醒（默认开启） | 没开番茄钟时，键鼠活跃累计约 45 分钟，等你停手再提醒 |

番茄钟会循环，在原菜单选择「停止番茄钟」即可；计时期间久坐提醒暂停累计。单纯打开程序挂着或一直看视频，不会固定每隔 45 分钟提醒一次。小八会先伸懒腰，再端茶或端面，想直接预览可选「立刻预览休息提醒」。

## 听歌联动与常用设置

右键打开「陪伴与性能」，确认勾选「检测到音乐时抱手机听歌」。播放歌曲或有声视频，默认设置下键鼠都停用**约 3.5 秒**、等当前动作结束后触发（读取本地播放音量峰值，声音太小可能不触发）。

- 想一边移动鼠标一边听？取消「听歌时移动鼠标也回桌」。
- 想在安静时也看到耳机？选「外观与配饰 → 随身配饰 → 空闲时戴耳机听歌」；恢复自动模式时换回「无（纯净经典）」。
- 卡顿时可在「陪伴与性能」降低帧率上限、关闭闲置随机动作或调整气泡。

## 输入与隐私

**不记录输入内容、不联网、不上传任何数据。**

程序使用系统级键鼠钩子，仅用于在后台响应其他窗口的打字和鼠标移动，驱动小八爪子动作与键帽高亮；听歌检测仅读取默认播放设备的本地音量峰值。本地配置文件 `%LOCALAPPDATA%\XiaoBaPet\settings.ini` 只保存你的外观偏好、日期，以及敲击和点击的总次数。全部源码在本仓库公开，欢迎随时审阅或自行编译。安全说明与漏洞报告方式见 [SECURITY.md](SECURITY.md)。

## 常见问题 (FAQ)

<details>
<summary><b>和常见的 Shimeji 桌宠有什么区别？</b></summary>
<br />
常见的小八 Shimeji 网盘整合包通常需要解压多文件目录并安装 Java 运行库；XiaoBaPet 是 <b>266 KB 单文件免安装</b>（无需 Java），定位为「桌面陪伴搭子」——聚焦打字/挪鼠标同步、听歌戴耳机、晚十点睡衣台灯、番茄钟与久坐提醒，且源码 100% 公开、纯离线运行。
</details>

<details>
<summary><b>双击提示「Windows 已保护你的电脑」（SmartScreen）或杀软误报怎么办？</b></summary>
<br />
本程序为个人开源小工具，未购买付费代码签名证书，且包含用于驱动动画的全局键鼠钩子，因此 Windows 第一次可能会拦截，个别杀毒软件也可能出现启发式误报。确认是从本仓库 <b>Releases</b> 下载并与 <code>SHA256SUMS.txt</code> 核对无误后，在弹窗点击「<b>更多信息 → 仍要运行</b>」即可。源码完全公开，也可以自行运行 <code>.\build.ps1</code> 编译。
</details>

<details>
<summary><b>听歌没有戴耳机？</b></summary>
<br />
请确认右键「陪伴与性能」中已勾选「检测到音乐时抱手机听歌」，电脑有实际播放声音（非静音或极小音量），并且松开键盘与鼠标等待约 3.5 秒、等当前动作结束。
</details>

<details>
<summary><b>点不到小八 / 窗口不见了怎么办？</b></summary>
<br />
点不到时轻按一次 <code>Ctrl + Alt + H</code> 关闭鼠标穿透，或右键托盘小八取消穿透。看不到窗口时，先检查任务栏托盘折叠区里的小八图标（点击显示/隐藏）；全屏应用下请检查「全屏自动隐身」设置；若启动过旧版，请先退出旧版。
</details>

<details>
<summary><b>闪退或打不开怎么办？</b></summary>
<br />
异常退出时程序会自动写入 <code>%TEMP%\xiaoba_fatal.txt</code>。提 Issue 时可粘贴其中报错信息（请先遮挡个人信息与用户名路径），并附上 Windows 版本、显示缩放比例和复现步骤。
</details>

<details>
<summary><b>如何更新、备份设置或彻底卸载？</b></summary>
<br />
更新前请先取消旧版开机自启并从托盘退出；需要保留设置时备份 <code>%LOCALAPPDATA%\XiaoBaPet\settings.ini</code>。彻底卸载只需取消自启、从托盘退出，然后直接删除 <code>XiaoBaPet.exe</code>（若无需保留设置可一并删除上述配置目录）。
</details>

<details>
<summary><b>是否支持 macOS / Linux / 手机？</b></summary>
<br />
目前仅支持 Windows 10 / 11（依赖 <code>.NET Framework 4.x</code> 与 Win32 接口），暂未适配 macOS、Linux 或移动端。
</details>

## 自行编译与贡献

在 Windows PowerShell 的源码根目录执行：

```powershell
.\build.ps1
```

脚本会自动查找 `.NET Framework 4.x` 编译器（优先 `Framework64`，缺失时回退 32 位 `Framework`）生成 x86 单文件 `XiaoBaPet.exe`。请在单独目录编译，以免覆盖正在运行的版本。

- 贡献指南与自检命令：[CONTRIBUTING.md](CONTRIBUTING.md)
- 更新日志：[CHANGELOG.md](CHANGELOG.md)
- 安全说明：[SECURITY.md](SECURITY.md)
- 提交问题与建议：[Issues](https://github.com/deko17x/XiaoBaPet/issues)

## 支持一下 ⭐

如果小八有陪你度过一段敲键盘、听歌或深夜加班的时光，欢迎在页面右上角顺手点一颗 **⭐ Star**！这是开源作者继续画新动作、做新配饰的最大动力 🐾

## 开源协议与版权声明

- 源代码采用 **MIT License**，详见 [LICENSE](LICENSE)。
- 小八（Hachiware）及吉伊卡哇（Chiikawa）相关角色归原作者 Nagano（ナガノ）及相应权利人所有。本项目为非官方、免费、非商业的粉丝作品，代码许可不代表授予角色、图标或第三方素材的使用权，详见 [NOTICE](NOTICE)。
