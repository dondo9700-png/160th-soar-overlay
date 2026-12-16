// VFORGE WARDOGS Optimizer - 설치 / 제거 프로그램
// 한 개의 exe 가 설치기와 제거기를 겸한다. (/uninstall 인자로 제거 모드)
// 빌드: build.ps1  (Windows 내장 csc.exe, C# 5 문법만 사용)
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("VFORGE WARDOGS Optimizer Setup")]
[assembly: AssemblyProduct("VFORGE WARDOGS Optimizer")]
[assembly: AssemblyCompany("VFORGE")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

static class App
{
    public const string Name = "VFORGE WARDOGS Optimizer";
    public const string Version = "2.0";
    public const string Publisher = "VFORGE";
    public const string ExeName = "VFORGE_WARDOGS_Optimizer.exe";
    public const string LegacyBat = "VFORGE_WARDOGS_Optimizer.bat";   // v1.0 (CMD 판) 잔여 파일
    public const string UninstName = "Uninstall.exe";
    public const string LinkName = "VFORGE WARDOGS Optimizer.lnk";
    public const string UninstLinkName = "VFORGE WARDOGS Optimizer 제거.lnk";
    public const string RegPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\VFORGE_WARDOGS_Optimizer";

#if TEST
    // 검증용 빌드: 관리자 권한 없이 VF_TEST_DIR 아래와 HKCU 만 사용한다.
    static string TestRoot { get { return Environment.GetEnvironmentVariable("VF_TEST_DIR"); } }
    public static RegistryKey RegRoot { get { return Registry.CurrentUser; } }
    public static string InstallDir { get { return Path.Combine(TestRoot, @"ProgramFiles\VFORGE\WARDOGS Optimizer"); } }
    public static string DesktopDir { get { return Path.Combine(TestRoot, "Desktop"); } }
    public static string StartMenuDir { get { return Path.Combine(TestRoot, @"StartMenu\VFORGE"); } }
#else
    public static RegistryKey RegRoot { get { return Registry.LocalMachine; } }
    public static string InstallDir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"VFORGE\WARDOGS Optimizer"); } }
    public static string DesktopDir { get { return Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory); } }
    public static string StartMenuDir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms), "VFORGE"); } }
#endif

    public static string ExePath { get { return Path.Combine(InstallDir, ExeName); } }

    // 실행 중인 본체를 닫는다 (파일 교체 / 삭제를 위해). 우리 프로그램만 대상.
    static void CloseRunning()
    {
        foreach (Process p in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(ExeName)))
        {
            try { p.Kill(); p.WaitForExit(5000); } catch { }
        }
    }
    public static string UninstPath { get { return Path.Combine(InstallDir, UninstName); } }

    static bool Has(string[] args, string flag)
    {
        foreach (string a in args)
            if (string.Equals(a, flag, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    [STAThread]
    static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        bool silent = Has(args, "/S");
        try
        {
            if (Has(args, "/uninstall"))
                return Uninstall(silent, Has(args, "/restore"));

            if (silent)
            {
                Install(!Has(args, "/nodesktop"));
                return 0;
            }
            Application.Run(new SetupForm());
            return 0;
        }
        catch (Exception ex)
        {
            if (!silent)
                MessageBox.Show("작업 중 오류가 발생했습니다.\n\n" + ex.Message, App.Name,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }

    // ---------------------------------------------------------------
    //  설치
    // ---------------------------------------------------------------
    public static void Install(bool desktopShortcut)
    {
        Directory.CreateDirectory(InstallDir);
        CloseRunning();
        TryDelete(Path.Combine(InstallDir, LegacyBat));

        // 1) 본체 풀기
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.exe"))
        {
            if (s == null) throw new InvalidOperationException("설치 파일이 손상되었습니다. (payload 없음)");
            using (FileStream f = new FileStream(ExePath, FileMode.Create, FileAccess.Write))
                s.CopyTo(f);
        }

        // 2) 제거 프로그램 = 이 exe 의 복사본
        string self = Assembly.GetExecutingAssembly().Location;
        if (!string.Equals(Path.GetFullPath(self), Path.GetFullPath(UninstPath), StringComparison.OrdinalIgnoreCase))
            File.Copy(self, UninstPath, true);

        // 3) 바로가기
        Directory.CreateDirectory(StartMenuDir);
        MakeShortcut(Path.Combine(StartMenuDir, LinkName), ExePath, "", "워독스 네트워크 / USB 안정화 최적화");
        MakeShortcut(Path.Combine(StartMenuDir, UninstLinkName), UninstPath, "/uninstall", App.Name + " 제거");
        string desk = Path.Combine(DesktopDir, LinkName);
        if (desktopShortcut)
        {
            Directory.CreateDirectory(DesktopDir);
            MakeShortcut(desk, ExePath, "", "워독스 네트워크 / USB 안정화 최적화");
        }
        else if (File.Exists(desk)) File.Delete(desk);

        // 4) [앱 및 기능] 등록
        using (RegistryKey k = RegRoot.CreateSubKey(RegPath))
        {
            k.SetValue("DisplayName", Name);
            k.SetValue("DisplayVersion", Version);
            k.SetValue("Publisher", Publisher);
            k.SetValue("InstallLocation", InstallDir);
            k.SetValue("DisplayIcon", UninstPath);
            k.SetValue("UninstallString", "\"" + UninstPath + "\" /uninstall");
            k.SetValue("QuietUninstallString", "\"" + UninstPath + "\" /uninstall /S /restore");
            k.SetValue("NoModify", 1, RegistryValueKind.DWord);
            k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            long kb = (new FileInfo(ExePath).Length + new FileInfo(UninstPath).Length) / 1024;
            k.SetValue("EstimatedSize", (int)Math.Max(1, kb), RegistryValueKind.DWord);
        }
    }

    static void MakeShortcut(string linkPath, string target, string arguments, string description)
    {
        Type t = Type.GetTypeFromProgID("WScript.Shell");
        object shell = Activator.CreateInstance(t);
        object lnk = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { linkPath });
        Type lt = lnk.GetType();
        lt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, lnk, new object[] { target });
        lt.InvokeMember("Arguments", BindingFlags.SetProperty, null, lnk, new object[] { arguments });
        lt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, lnk, new object[] { Path.GetDirectoryName(target) });
        lt.InvokeMember("Description", BindingFlags.SetProperty, null, lnk, new object[] { description });
        lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, lnk, null);
    }

    // ---------------------------------------------------------------
    //  제거
    // ---------------------------------------------------------------
    static int Uninstall(bool silent, bool restore)
    {
        if (!silent)
        {
            DialogResult r = MessageBox.Show(
                App.Name + " 을(를) 제거합니다.\n\n" +
                "제거하기 전에 최적화로 바꾼 Windows 설정을\n기본값으로 원상복구할까요?\n\n" +
                "  [예]  원상복구한 뒤 제거 (권장)\n" +
                "  [아니요]  설정은 그대로 두고 프로그램만 제거\n" +
                "  [취소]  제거하지 않음",
                App.Name + " 제거", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (r == DialogResult.Cancel) return 2;
            restore = (r == DialogResult.Yes);
        }

        CloseRunning();
        bool restored = false;
        if (restore && File.Exists(ExePath))
        {
            // 본체의 원상복구를 무인 모드로 실행
            ProcessStartInfo psi = new ProcessStartInfo(ExePath, "/restore");
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            using (Process p = Process.Start(psi))
            {
                p.WaitForExit(120000);
                restored = p.HasExited && p.ExitCode == 0;
                if (!p.HasExited) { try { p.Kill(); } catch { } }
            }
        }

        TryDelete(Path.Combine(DesktopDir, LinkName));
        TryDelete(Path.Combine(StartMenuDir, LinkName));
        TryDelete(Path.Combine(StartMenuDir, UninstLinkName));
        try { Directory.Delete(StartMenuDir, false); } catch { }
        try { RegRoot.DeleteSubKeyTree(RegPath, false); } catch { }
        TryDelete(ExePath);

        // 실행 중인 자기 자신은 지울 수 없으므로, 종료 직후 cmd 가 폴더를 지우게 한다.
        string dir = InstallDir;
        string parent = Path.GetDirectoryName(dir);
        ProcessStartInfo del = new ProcessStartInfo("cmd.exe",
            "/c ping -n 3 127.0.0.1 >nul & rd /s /q \"" + dir + "\" & rd \"" + parent + "\"");
        del.UseShellExecute = false;
        del.CreateNoWindow = true;
        del.WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.System);
        Process.Start(del);

        if (!silent)
        {
            string msg = "제거가 완료되었습니다.";
            if (restore && restored) msg += "\n\nWindows 설정을 기본값으로 되돌렸습니다.\nPC를 한 번 재시작해 주세요.";
            else if (restore) msg += "\n\n[주의] 설정 원상복구를 확인하지 못했습니다.\n필요하면 다시 설치한 뒤 [전체 원상복구] 를 눌러 주세요.";
            MessageBox.Show(msg, App.Name + " 제거", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        return (restore && !restored) ? 3 : 0;
    }

    static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }
}

// -------------------------------------------------------------------
//  설치 화면
// -------------------------------------------------------------------
class SetupForm : Form
{
    CheckBox chkDesktop, chkRun;
    Button btnInstall, btnCancel;

    public SetupForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96f, 96f);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = App.Name + " 설치";
        Font = new Font("Malgun Gothic", 9f);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(500, 372);

        Panel head = new Panel();
        head.BackColor = Color.FromArgb(24, 28, 36);
        head.SetBounds(0, 0, 500, 74);
        Label title = new Label();
        title.Text = "VFORGE WARDOGS OPTIMIZER";
        title.ForeColor = Color.White;
        title.Font = new Font("Malgun Gothic", 14f, FontStyle.Bold);
        title.SetBounds(18, 12, 460, 30);
        Label sub = new Label();
        sub.Text = "v" + App.Version + "   워독스 네트워크 최적화 / USB 끊김 방지";
        sub.ForeColor = Color.FromArgb(190, 198, 212);
        sub.SetBounds(20, 44, 460, 20);
        head.Controls.Add(title);
        head.Controls.Add(sub);

        Label desc = new Label();
        desc.Text =
            "이 프로그램은 Windows 설정만 변경합니다.\n" +
            "게임 파일 · 게임 메모리 · 패킷은 건드리지 않습니다.\n\n" +
            "  · 시스템 : 고성능 전원 / USB 절전 해제 / 게임 우선순위 / 녹화 끄기\n" +
            "  · 네트워크 : Nagle 해제 / 스로틀링 해제 / 업데이트 P2P 끄기\n" +
            "  · 메모리 : 대기 캐시 정리 (수동 · 자동)\n\n" +
            "설치만으로는 아무 설정도 바뀌지 않습니다. 설치 후 프로그램에서\n" +
            "[선택 항목 최적화 적용] 을 눌러야 적용되며,\n" +
            "[전체 원상복구] 로 언제든 되돌릴 수 있습니다.";
        desc.SetBounds(20, 88, 460, 172);

        Label lblPath = new Label();
        lblPath.Text = "설치 위치";
        lblPath.SetBounds(20, 262, 70, 20);
        TextBox txtPath = new TextBox();
        txtPath.Text = App.InstallDir;
        txtPath.ReadOnly = true;
        txtPath.TabStop = false;
        txtPath.SetBounds(92, 259, 388, 23);

        chkDesktop = new CheckBox();
        chkDesktop.Text = "바탕화면에 바로가기 만들기";
        chkDesktop.Checked = true;
        chkDesktop.SetBounds(20, 292, 300, 22);

        chkRun = new CheckBox();
        chkRun.Text = "설치가 끝나면 바로 실행";
        chkRun.Checked = true;
        chkRun.SetBounds(20, 314, 300, 22);

        btnInstall = new Button();
        btnInstall.Text = "설치";
        btnInstall.SetBounds(296, 332, 90, 30);
        btnInstall.Click += OnInstall;

        btnCancel = new Button();
        btnCancel.Text = "취소";
        btnCancel.SetBounds(392, 332, 90, 30);
        btnCancel.Click += delegate { Close(); };

        Controls.Add(head);
        Controls.Add(desc);
        Controls.Add(lblPath);
        Controls.Add(txtPath);
        Controls.Add(chkDesktop);
        Controls.Add(chkRun);
        Controls.Add(btnInstall);
        Controls.Add(btnCancel);
        AcceptButton = btnInstall;
        CancelButton = btnCancel;
        ResumeLayout(false);
        PerformAutoScale();
    }

    void OnInstall(object sender, EventArgs e)
    {
        btnInstall.Enabled = false;
        btnCancel.Enabled = false;
        Cursor = Cursors.WaitCursor;
        try
        {
            App.Install(chkDesktop.Checked);
        }
        catch (Exception ex)
        {
            Cursor = Cursors.Default;
            MessageBox.Show(this, "설치에 실패했습니다.\n\n" + ex.Message, App.Name,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            btnInstall.Enabled = true;
            btnCancel.Enabled = true;
            return;
        }
        Cursor = Cursors.Default;
        MessageBox.Show(this,
            "설치가 완료되었습니다.\n\n시작 메뉴" + (chkDesktop.Checked ? "와 바탕화면" : "") +
            "의 [" + App.Name + "] 로 실행할 수 있습니다.\n" +
            "제거는 [설정 > 앱 > 설치된 앱] 에서 할 수 있습니다.",
            App.Name, MessageBoxButtons.OK, MessageBoxIcon.Information);
        if (chkRun.Checked)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(App.ExePath);
                psi.WorkingDirectory = App.InstallDir;
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch { }
        }
        Close();
    }
}
