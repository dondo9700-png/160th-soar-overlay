// =====================================================================
//  [TOPG] TOPGUN 오버레이 설치 프로그램  v1.4.0
//   · 관리자 권한 없이 현재 사용자 계정에만 설치합니다.
//       %LOCALAPPDATA%\Programs\TOPGUN\TOPGUN_Overlay.exe
//   · 시작 메뉴 / 바탕화면 바로가기, "앱 및 기능" 제거 항목을 만듭니다.
//   · 같은 파일이 Uninstall.exe 로 복사되어 제거(/uninstall)도 담당합니다.
//   · 조용한 설치 : Setup.exe /S [/NODESKTOP] [/NORUN]   제거 : /uninstall /S
//   · v1.4.0 : 160th_SOAR → TOPGUN 으로 이름을 바꾸면서 예전 폴더 · 바로가기 ·
//              제거 항목 · 자동 실행 값 · 설정 파일(%APPDATA%)을 새 위치로 옮기고 정리합니다.
//   · 빌드 : Build_TOPGUN_Overlay.bat (오버레이 EXE 를 리소스로 품습니다)
// =====================================================================

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("TOPGUN 오버레이 설치")]
[assembly: AssemblyProduct("TOPGUN Overlay")]
[assembly: AssemblyCompany("TOPGUN")]
[assembly: AssemblyVersion("1.4.0.0")]
[assembly: AssemblyFileVersion("1.4.0.0")]

namespace TopgunSetup
{
    internal static class Program
    {
        private const string AppName = "TOPGUN 오버레이";
        private const string Version = "1.4.0";
        private const string ExeName = "TOPGUN_Overlay.exe";
        private const string ProcName = "TOPGUN_Overlay";
        private const string UninstName = "Uninstall.exe";
        private const string RegKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\TOPGUN_Overlay";
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValue = "TOPGUN_Overlay";
        private const string DataFolder = "TOPGUN";

        // v1.3.0 이하(160th_SOAR)에서 쓰던 이름 — 설치할 때 옮기고 정리합니다.
        private const string OldAppName = "160th_SOAR 오버레이";
        private const string OldProcName = "160th_SOAR_Overlay";
        private const string OldInstallFolder = "160th_SOAR";
        private const string OldRegKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\160th_SOAR_Overlay";
        private const string OldRunValue = "160th_SOAR_Overlay";
        private const string OldDataFolder = "160th_SOAR";

        private static string InstallDir()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Programs\TOPGUN");
        }

        private static string OldInstallDir()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Programs\" + OldInstallFolder);
        }

        private static string StartMenuLink()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), AppName + ".lnk");
        }

        private static string OldStartMenuLink()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), OldAppName + ".lnk");
        }

        private static string DesktopLink()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), AppName + ".lnk");
        }

        private static string OldDesktopLink()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), OldAppName + ".lnk");
        }

        private static bool Has(string[] args, string flag)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], flag, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        [STAThread]
        private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool silent = Has(args, "/S");
            try
            {
                if (Has(args, "/uninstall"))
                {
                    return Uninstall(silent);
                }

                bool desktop = !Has(args, "/NODESKTOP");
                // /S 무인 설치(자동 업데이트)에서는 창이 없으니, 지금 쓰고 있는
                // "Windows 시작할 때 자동 실행" 설정을 그대로 이어 갑니다.
                bool autorun = silent && HasAutorun();
                bool runNow = !Has(args, "/NORUN");
                if (!silent)
                {
                    using (SetupForm f = new SetupForm(AppName, Version, InstallDir()))
                    {
                        if (f.ShowDialog() != DialogResult.OK)
                        {
                            return 1;
                        }
                        desktop = f.Desktop;
                        autorun = f.Autorun;
                        runNow = f.RunNow;
                    }
                }
                Install(desktop, autorun);
                if (runNow)
                {
                    Process.Start(Path.Combine(InstallDir(), ExeName));
                }
                else if (!silent)
                {
                    MessageBox.Show("설치가 끝났습니다.\r\n시작 메뉴의 '" + AppName + "' 로 실행하세요.",
                        AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return 0;
            }
            catch (Exception ex)
            {
                if (!silent)
                {
                    MessageBox.Show("작업 중 오류가 발생했습니다.\r\n\r\n" + ex.Message,
                        AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 2;
            }
        }

        // "Windows 시작할 때 자동 실행" 이 지금 켜져 있는지 (예전 이름도 함께 확인)
        private static bool HasAutorun()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    return k != null && (k.GetValue(RunValue) != null || k.GetValue(OldRunValue) != null);
                }
            }
            catch
            {
                return false;
            }
        }

        // 실행 중인 오버레이를 닫습니다 (파일 교체 · 삭제를 위해).
        private static void CloseRunning()
        {
            KillAll(ProcName);
            KillAll(OldProcName);
        }

        private static void KillAll(string name)
        {
            Process[] ps = Process.GetProcessesByName(name);
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    ps[i].Kill();
                    ps[i].WaitForExit(3000);
                }
                catch
                {
                }
                finally
                {
                    ps[i].Dispose();
                }
            }
        }

        private static void Install(bool desktop, bool autorun)
        {
            string dir = InstallDir();
            string exe = Path.Combine(dir, ExeName);
            string unin = Path.Combine(dir, UninstName);

            CloseRunning();
            Directory.CreateDirectory(dir);
            MigrateSettings();

            // 1) 오버레이 본체 (리소스에서 꺼냄)
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.exe"))
            {
                if (s == null)
                {
                    throw new InvalidOperationException("설치 파일 안에 프로그램이 들어 있지 않습니다. 다시 빌드해 주세요.");
                }
                WriteWithRetry(exe, s);
            }

            // 2) 제거 프로그램 (이 설치 파일 자신)
            string self = Assembly.GetExecutingAssembly().Location;
            if (!string.Equals(Path.GetFullPath(self), Path.GetFullPath(unin), StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(self, unin, true);
            }

            // 3) 바로가기
            MakeLink(StartMenuLink(), exe, dir);
            if (desktop)
            {
                MakeLink(DesktopLink(), exe, dir);
            }

            // 4) "앱 및 기능" 제거 항목
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RegKey))
            {
                k.SetValue("DisplayName", AppName);
                k.SetValue("DisplayVersion", Version);
                k.SetValue("Publisher", "TOPGUN");
                k.SetValue("InstallLocation", dir);
                k.SetValue("DisplayIcon", exe);
                k.SetValue("UninstallString", "\"" + unin + "\" /uninstall");
                k.SetValue("QuietUninstallString", "\"" + unin + "\" /uninstall /S");
                k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                long kb = (new FileInfo(exe).Length + new FileInfo(unin).Length) / 1024;
                k.SetValue("EstimatedSize", (int)kb, RegistryValueKind.DWord);
            }

            // 5) Windows 시작 시 자동 실행 (선택)
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RunKey))
            {
                if (autorun)
                {
                    k.SetValue(RunValue, "\"" + exe + "\"");
                }
                else
                {
                    k.DeleteValue(RunValue, false);
                }
                k.DeleteValue(OldRunValue, false);
            }

            // 6) v1.4.0 : 예전 160th_SOAR 바로가기 · 제거 항목 · 설치 폴더 정리
            CleanLegacy();
        }

        // 예전 %APPDATA%\160th_SOAR\settings.ini 를 %APPDATA%\TOPGUN 으로 옮깁니다.
        //   (새 파일이 이미 있으면 건드리지 않습니다)
        private static void MigrateSettings()
        {
            try
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string oldDir = Path.Combine(appData, OldDataFolder);
                string newDir = Path.Combine(appData, DataFolder);
                if (!Directory.Exists(oldDir))
                {
                    return;
                }
                Directory.CreateDirectory(newDir);
                string oldIni = Path.Combine(oldDir, "settings.ini");
                string newIni = Path.Combine(newDir, "settings.ini");
                if (File.Exists(oldIni) && !File.Exists(newIni))
                {
                    File.Copy(oldIni, newIni, true);
                }
                try
                {
                    Directory.Delete(oldDir, true);
                }
                catch
                {
                }
            }
            catch
            {
            }
        }

        // 예전 160th_SOAR 흔적(바로가기 · 제거 항목 · 설치 폴더)을 정리합니다.
        private static void CleanLegacy()
        {
            TryDelete(OldStartMenuLink());
            TryDelete(OldDesktopLink());
            try
            {
                Registry.CurrentUser.DeleteSubKeyTree(OldRegKey, false);
            }
            catch
            {
            }
            string oldDir = OldInstallDir();
            if (!Directory.Exists(oldDir))
            {
                return;
            }
            try
            {
                Directory.Delete(oldDir, true);
            }
            catch
            {
                // 지워지지 않는 파일이 있으면 잠시 뒤 조용히 지웁니다.
                ScheduleRemoveDir(oldDir);
            }
        }

        private static void ScheduleRemoveDir(string dir)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe",
                    "/c ping -n 3 127.0.0.1 >nul & rmdir /s /q \"" + dir + "\"");
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.WorkingDirectory = Path.GetTempPath();
                Process.Start(psi);
            }
            catch
            {
            }
        }

        private static void WriteWithRetry(string path, Stream src)
        {
            Exception last = null;
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    src.Position = 0;
                    using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        src.CopyTo(fs);
                    }
                    return;
                }
                catch (IOException ex)
                {
                    last = ex;
                    Thread.Sleep(300);
                }
            }
            throw new IOException("프로그램 파일을 쓸 수 없습니다. 오버레이를 종료한 뒤 다시 시도해 주세요.", last);
        }

        // WScript.Shell 로 .lnk 바로가기를 만듭니다.
        private static void MakeLink(string linkPath, string target, string workDir)
        {
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                if (t == null)
                {
                    return;
                }
                object shell = Activator.CreateInstance(t);
                object link = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { linkPath });
                Type lt = link.GetType();
                lt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, link, new object[] { target });
                lt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, link, new object[] { workDir });
                lt.InvokeMember("Description", BindingFlags.SetProperty, null, link, new object[] { "헬기 HUD · 박격포/자주포 계산 오버레이" });
                lt.InvokeMember("IconLocation", BindingFlags.SetProperty, null, link, new object[] { target + ",0" });
                lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
            }
            catch
            {
                // 바로가기를 못 만들어도 설치 자체는 계속합니다.
            }
        }

        private static int Uninstall(bool silent)
        {
            if (!silent)
            {
                DialogResult r = MessageBox.Show(
                    AppName + " 를 이 컴퓨터에서 제거할까요?\r\n(저장된 HUD 설정도 함께 지워집니다)",
                    AppName + " 제거", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes)
                {
                    return 1;
                }
            }

            CloseRunning();
            string dir = InstallDir();
            string oldDir = OldInstallDir();

            TryDelete(StartMenuLink());
            TryDelete(DesktopLink());
            TryDelete(OldStartMenuLink());
            TryDelete(OldDesktopLink());
            try
            {
                Registry.CurrentUser.DeleteSubKeyTree(RegKey, false);
            }
            catch
            {
            }
            try
            {
                Registry.CurrentUser.DeleteSubKeyTree(OldRegKey, false);
            }
            catch
            {
            }
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (k != null)
                    {
                        k.DeleteValue(RunValue, false);
                        k.DeleteValue(OldRunValue, false);
                    }
                }
            }
            catch
            {
            }
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            TryDeleteDir(Path.Combine(appData, DataFolder));
            TryDeleteDir(Path.Combine(appData, OldDataFolder));
            TryDelete(Path.Combine(dir, ExeName));

            // 자기 자신(Uninstall.exe)은 실행 중에 지울 수 없어서, 끝난 뒤 폴더째 지우도록 맡깁니다.
            if (Directory.Exists(dir))
            {
                ScheduleRemoveDir(dir);
            }
            if (Directory.Exists(oldDir))
            {
                ScheduleRemoveDir(oldDir);
            }

            if (!silent)
            {
                MessageBox.Show("제거했습니다.", AppName + " 제거", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return 0;
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
            }
        }

        private static void TryDeleteDir(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, true);
                }
            }
            catch
            {
            }
        }
    }

    // 설치 옵션 창
    internal sealed class SetupForm : Form
    {
        private CheckBox cbDesktop;
        private CheckBox cbAutorun;
        private CheckBox cbRun;

        internal bool Desktop { get { return cbDesktop.Checked; } }
        internal bool Autorun { get { return cbAutorun.Checked; } }
        internal bool RunNow { get { return cbRun.Checked; } }

        internal SetupForm(string appName, string version, string dir)
        {
            Text = appName + " v" + version + " 설치";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Malgun Gothic", 9.5f);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(470, 318);
            try
            {
                Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
            }
            catch
            {
            }

            Label title = new Label();
            title.Text = appName + "  v" + version;
            title.Font = new Font("Malgun Gothic", 14f, FontStyle.Bold);
            title.SetBounds(20, 16, 430, 30);

            Label info = new Label();
            info.Text = "헬기 HUD(조준선) 와 박격포 · 자주포 계산 창을 게임 화면 위에 띄웁니다.\r\n\r\n"
                + "설치 위치 (관리자 권한 필요 없음)\r\n" + dir + "\r\n\r\n"
                + "이전 버전이 실행 중이면 닫고 새 버전으로 바꿉니다.";
            info.SetBounds(20, 54, 430, 118);

            cbDesktop = new CheckBox();
            cbDesktop.Text = "바탕화면에 바로가기 만들기";
            cbDesktop.Checked = true;
            cbDesktop.SetBounds(22, 176, 420, 24);

            cbAutorun = new CheckBox();
            cbAutorun.Text = "Windows 시작할 때 자동으로 실행";
            cbAutorun.Checked = false;
            cbAutorun.SetBounds(22, 202, 420, 24);

            cbRun = new CheckBox();
            cbRun.Text = "설치가 끝나면 바로 실행";
            cbRun.Checked = true;
            cbRun.SetBounds(22, 228, 420, 24);

            Button ok = new Button();
            ok.Text = "설치";
            ok.SetBounds(254, 270, 96, 32);
            ok.DialogResult = DialogResult.OK;

            Button cancel = new Button();
            cancel.Text = "취소";
            cancel.SetBounds(358, 270, 96, 32);
            cancel.DialogResult = DialogResult.Cancel;

            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { title, info, cbDesktop, cbAutorun, cbRun, ok, cancel });
        }
    }
}
