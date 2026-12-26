using NAudio.Wave;
using NAudio.CoreAudioApi;
using System.Diagnostics;
class Meeting : Form
{
    static string root = AppContext.BaseDirectory;
    string folder = Path.Combine(root, "录音");
    WasapiLoopbackCapture cap;
    WaveFileWriter writer;
    Stopwatch clock = new();
    volatile float peak;
    bool closing;
    Label state = new() { Text = "等待开始", AutoEllipsis = true };
    ProgressBar bar = new();
    Button start = new() { Text = "开始录音" }, stop = new() { Text = "停止并保存", Enabled = false }, import = new() { Text = "导入语音做对比" };
    CheckBox sep = new() { Text = "分离伴奏" };
    TextBox words = new() { Multiline = true, Text = "雨停了，远处的钟声响了三下。她推开窗，发现院子里多了一把蓝色的伞。" };
    Label result = new() { Text = "导入单人语音片段，使用开头最多 12 秒。" };
    [STAThread] static void Main() { ApplicationConfiguration.Initialize(); Application.Run(new Meeting()); }
    Meeting()
    {
        Directory.CreateDirectory(folder);
        Text = "会议内录"; Font = new Font("Microsoft YaHei UI", 10); ClientSize = new Size(530, 435); FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
        void add(Control c, int x, int y, int w, int h) { c.SetBounds(x, y, w, h); Controls.Add(c); }
        add(new Label { Text = "系统默认播放设备 · 不录麦克风" }, 20, 16, 490, 26);
        add(state, 20, 49, 490, 30); add(bar, 20, 82, 490, 9);
        add(start, 20, 110, 150, 42); add(stop, 188, 110, 150, 42);
        Button open = new() { Text = "录音文件夹" }; add(open, 356, 110, 154, 42);
        open.Click += (_, _) => ShowDir(folder);
        start.Click += (_, _) => Record(); stop.Click += (_, _) => End();
        add(new Label { Text = "独立音色对比   /   朗读文本" }, 20, 186, 480, 30);
        add(words, 20, 219, 490, 84); add(sep, 20, 318, 140, 40); add(import, 320, 318, 190, 40); add(result, 20, 372, 490, 55);
        import.Click += async (_, _) =>
        {
            if (!File.Exists(Path.Combine(root, "engine", "Scripts", "python.exe"))) { result.Text = "请先运行程序目录中的 setup-ai.cmd 安装语音组件。"; return; }
            using var d = new OpenFileDialog { Filter = "授权音频|*.wav;*.flac;*.mp3" };
            if (words.Text.Trim() == "" || d.ShowDialog() != DialogResult.OK) return;
            import.Enabled = false;
            try
            {
                var dir = Directory.CreateDirectory(Path.Combine(root, "AB-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"))).FullName;
                File.WriteAllText(Path.Combine(dir, "text.txt"), words.Text.Trim());
                var p = new ProcessStartInfo(Path.Combine(root, "engine", "Scripts", "python.exe")) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = root };
                foreach (var a in new[] { "compare.py", d.FileName, dir, sep.Checked ? "1" : "0" }) p.ArgumentList.Add(a);
                using var proc = Process.Start(p); result.Text = "本地生成中，请保持窗口打开…"; await proc.WaitForExitAsync();
                result.Text = proc.ExitCode == 0 ? "已完成，打开 all.wav 连续试听" : "处理失败，请查看 run.log"; ShowDir(dir);
            }
            catch (Exception e) { result.Text = e.Message; }
            finally { import.Enabled = true; }
        };
        var timer = new System.Windows.Forms.Timer { Interval = 150 };
        timer.Tick += (_, _) => { if (cap != null && stop.Enabled) { state.Text = clock.Elapsed.ToString(@"hh\:mm\:ss") + "   " + device; bar.Value = (int)Math.Clamp(peak * 150, 0, 100); peak = 0; if (writer.Length > 3900000000L) End(); } }; timer.Start();
        FormClosing += (_, e) => { if (cap != null) { closing = true; e.Cancel = true; End(); } };
    }
    string device;
    void ShowDir(string dir) => Process.Start(new ProcessStartInfo(dir) { UseShellExecute = true });
    void End() { if (!stop.Enabled) return; stop.Enabled = false; cap.StopRecording(); }
    void Record()
    {
        try
        {
            using var en = new MMDeviceEnumerator();
            var dev = en.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            device = dev.FriendlyName;
            cap = new WasapiLoopbackCapture(dev);
            var name = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".wav";
            writer = new WaveFileWriter(Path.Combine(folder, name), cap.WaveFormat);
            cap.DataAvailable += (_, a) => { writer.Write(a.Buffer, 0, a.BytesRecorded); if (cap.WaveFormat.BitsPerSample == 32) foreach (float v in System.Runtime.InteropServices.MemoryMarshal.Cast<byte, float>(a.Buffer.AsSpan(0, a.BytesRecorded))) peak = Math.Max(peak, Math.Abs(v)); };
            cap.RecordingStopped += (_, a) => BeginInvoke(new Action(() =>
            {
                var empty = writer.Length == 0; Cleanup(); state.Text = a.Exception?.Message ?? (empty ? "未收到播放音频" : "已保存  " + name); if (closing) Close();
            }));
            cap.StartRecording(); clock.Restart(); start.Enabled = false; stop.Enabled = true;
        }
        catch (Exception e) { Cleanup(); state.Text = e.Message; }
    }
    void Cleanup() { cap?.Dispose(); cap = null; writer?.Dispose(); writer = null; start.Enabled = true; stop.Enabled = false; bar.Value = 0; }
}
