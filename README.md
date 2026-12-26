# MeetingAudio · 会议内录

Windows x64 系统声音录制工具。手动开始和停止，将默认播放设备上的声音保存为 WAV。录音无需联网、Python 或单独安装 .NET。

**[下载最新版本](https://github.com/iamshen/MeetingAudio/releases/latest)** · 选择名称包含 `win-x64.zip` 的附件。GitHub 自动生成的 Source code 是源码。

## 第一次录音

1. 将整个 ZIP 解压到有写入权限的目录，双击 `Meeting.exe`。
2. 确认会议软件使用 Windows 默认播放设备。征得参会者同意后，点击「开始录音」。
3. 播放声音并观察电平，建议先录几秒，停止后回放确认。
4. 点击「停止并保存」，从「录音文件夹」打开程序旁边的 `录音` 目录。

**不采集麦克风**。自己的讲话只有在通过播放设备回放时才会被录到。其他应用的提示音也可能被录入。中途更换耳机后请停止并重新开始。系统完全没有播放流时可能省略静音时长。单文件接近 3.9 GB 时自动停止，不会自动续录。

## 可选的本地音色对比

录音不会自动进入语音模型。仅导入本人或已获授权用于语音合成的素材。生成结果应标明为合成语音。

1. 安装带 Python Launcher 的 64 位 Python 3.13，确认 `py -3.13 --version` 可用。
2. 双击程序旁的 `setup-ai.cmd`，等到显示 `AI components ready.`。首次安装需联网访问 PyPI、GitHub、Hugging Face 和 PyTorch，下载数 GB 文件。建议预留 10 GB。失败后检查网络再重新运行。安装完成后不要移动虚拟环境，换目录请重新安装。
3. 输入简短的中文朗读稿。含伴奏时可勾选「分离伴奏」。点击「导入语音做对比」，选择 WAV、FLAC 或 MP3。程序最多取开头 12 秒，建议截取清晰的单人语音，避开长静音和其他说话人。分离伴奏无法保证去掉其他人声。
4. 等待 CPU 推理完成，期间保持窗口开启。程序会打开同级的 `AB-日期-时间` 目录。失败时检查其中的 `run.log`，分享日志前请隐藏本地路径。

| 文件 | 内容 |
| --- | --- |
| 01-reference.wav | 导入的参考片段，可选人声分离 |
| 02-Qwen.wav | Qwen3-TTS Base 根据参考音色朗读输入稿 |
| 03-MOSS-original.wav | MOSS 直接参考 01 朗读输入稿 |
| 04-MOSS-Qwen.wav | MOSS 参考 02 朗读输入稿 |
| all.wav | 按以上顺序连续试听，每段间隔一秒 |

参考片段保留原话，后三段使用同一份输入稿。音色相似度、语速和读音可能有差异，长文可能截断。安装脚本下载依赖和权重，程序没有上传录音的功能。更新或删除程序目录前请另存录音和生成结果。

## 从源码构建

Windows x64，安装 .NET 10 SDK，在 PowerShell 中执行以下命令。

```powershell
git clone https://github.com/iamshen/MeetingAudio.git
cd MeetingAudio
dotnet publish Meeting.csproj -c Release -r win-x64 --self-contained true -o dist -p:DebugType=None -p:DebugSymbols=false
.\dist\Meeting.exe
```

需要 AI 功能时运行 `dist\setup-ai.cmd`。只需在发布目录安装一次。默认 Git 忽略规则仅放行项目源文件和文档，新增源码时请同步更新白名单。

## 技术与第三方组件

录音使用 WinForms 和 [NAudio](https://github.com/naudio/NAudio) 的 WASAPI Loopback。发布包附带 .NET 运行时及相关许可。可选安装脚本获取 [Qwen3-TTS](https://github.com/QwenLM/Qwen3-TTS)、[MOSS-TTS-Nano](https://github.com/OpenMOSS/MOSS-TTS-Nano) 和 [Torchaudio](https://github.com/pytorch/audio) 的 HDemucs 模型。各组件和权重遵循各自的许可与使用条件。发布包不含模型、录音或 Python 环境。
