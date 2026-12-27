# 安全与隐私说明 (Security Policy)

感谢你关注 **小八桌宠 (XiaoBaPet)** 的安全性。

## 支持版本

| 版本 | 是否支持安全修复 |
| --- | :---: |
| Windows `v1.0.1`、macOS `mac-v1.0.1` | ✅ 支持 |
| Windows `v1.0.0` | ✅ 支持 |

## 架构与隐私承诺

本项目为面向个人桌面的轻量开源工具，安全与隐私边界如下：

- **100% 离线运行**：源码中不包含任何 HTTP/Socket/遥测请求，不上传任何数据。
- **键鼠联动**仅在内存中处理按键和鼠标事件。Windows 使用系统钩子，Mac 通过输入监控接收事件。程序不记录打字正文。共享屏幕或输入密码前建议退出小八，避免键帽高亮泄露输入。
- **听歌联动**使用播放音量峰值。Mac 需系统音频录制权限，音频在本机计算，不保存或上传。
- **本地设置**包含偏好、日期及累计次数。Windows 存于 `%LOCALAPPDATA%\XiaoBaPet\settings.ini`，Mac 存于 `~/Library/Application Support/XiaoBaPet/settings.ini`。
- **下载校验**请在 [Releases](https://github.com/deko17x/XiaoBaPet/releases) 选择对应平台。Windows EXE 对照 `SHA256SUMS.txt`，Mac ZIP 对照 `SHA256SUMS-mac.txt`。两种系统由 GitHub Actions 分别构建和测试。
- **首次启动**时 Windows 可能显示 SmartScreen 提示。Mac 应用为本地临时签名，未经 Apple 公证。请先确认下载来源和校验值，若系统报告恶意软件或损坏，请停止使用。

## 报告安全问题

如果你发现了潜在的安全隐患（如越权写入、异常文件操作、可利用的崩溃或钓鱼分身仓库），**请勿在公开 Issue 中直接贴出敏感信息或个人路径**：

1. 优先使用本仓库 **Security → Advisories → Report a vulnerability**（如已开启私密漏洞报告）。
2. 若私密报告通道未开启，可先开一个不含细节的简短 Issue（标题 `[Security] 请求私密联系`），维护者会及时跟进确认沟通方式。

确认有效的问题会尽快在下一版本修复，并同步更新 [CHANGELOG.md](CHANGELOG.md)。
