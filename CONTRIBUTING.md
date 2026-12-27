# 贡献指南 (Contributing)

欢迎为 **小八桌宠 (XiaoBaPet)** 提交 Bug 反馈、新表情、新桌面主题或性能优化 PR！

## 环境要求

### macOS

在对应架构的 Mac 上安装 .NET 10 SDK 和 Xcode 命令行工具，在仓库根目录执行 `bash macos/build.sh`。脚本会运行共享回归、原生编译、签名校验和解压启动测试，ZIP 输出到 `macos/bin/`。提交时注明实测系统、芯片及未验证项目。

### Windows

- Windows 10 / 11
- 无需安装 Visual Studio / .NET SDK，直接运行 `.\build.ps1` 即可（脚本会自动使用系统自带的 `.NET Framework 4.x` `csc.exe`，优先 `Framework64`，若不存在则回退到 32 位 `Framework`）。
- **Windows 与共享源码的语法要求**：编译器为 **C# 5.0**，请勿使用 C# 6+ 语法（如 `$"..."`、`?.`、`out var`、表达式体成员等）。

## 代码结构

- `macos/Host.m`、`macos/Messages.cs` 连接 AppKit 窗口、菜单栏和共享交互代码。
- `macos/Audio.m` 处理系统播放音量，`macos/DrawingCompat/` 使用 SkiaSharp 绘制。

- `src/App.cs`：窗口生命周期、解耦低级钩子、自适应渲染调度、全屏检测调用、设置与托盘菜单
- `src/Brain.cs`：行为状态机、二阶弹簧物理、连续 rua 头、音频节拍、中主日辅气泡与计数
- `src/DeskScene.cs`：零分配矢量绘制器（冻结画笔/路径/文本缓存、三套主题、桌面小物、精简键盘）
- `src/Character.cs`：`Pose` 数据结构、常量、特效粒子与独立正向气泡层
- `src/SystemSense.cs`：全屏窗口检测与零依赖 WASAPI 峰值监听
- `src/Geo.cs`：几何辅助、缓动函数、二阶弹簧 `Spring` 与协程
- `src/Keys.cs`：虚拟键码与键帽布局映射
- `src/Tools.cs`：离线视觉回归测试与动作展示图输出

## Windows 提交前验收命令

```powershell
.\build.ps1
.\verify.ps1
.\XiaoBaPet.exe --desk-check "$env:TEMP\xiaoba-desk.png"
.\XiaoBaPet.exe --sheet "$env:TEMP\xiaoba-actions.png" 0.75 4 "typing,pet,rub,startle,think,blep,celebrate,photo,smile,tear,yawn,music"
.\XiaoBaPet.exe --props "$env:TEMP\xiaoba-props.png"
```

请勿在 PR 中加入任何网络请求或按键字符内容记录代码。
