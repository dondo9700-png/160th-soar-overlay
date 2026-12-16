// VFORGE WARDOGS Optimizer v2.0 - GUI 본체
// Windows 설정만 변경한다. 게임 프로세스 / 게임 파일 / 패킷에는 접근하지 않는다.
// 빌드: build.ps1  (Windows 내장 csc.exe, C# 5 문법만 사용)
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("VFORGE WARDOGS Optimizer")]
[assembly: AssemblyProduct("VFORGE WARDOGS Optimizer")]
[assembly: AssemblyCompany("VFORGE")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.0")]

// ===================================================================
//  레지스트리 도우미 : 값을 바꾸기 전에 원래 값을 백업해 두고, 복구 때 그대로 되돌린다.
// ===================================================================
static class Reg
{
    const string BackupPath = @"SOFTWARE\VFORGE\WARDOGS Optimizer\Backup";

#if TEST
    // 검증용 빌드: 모든 쓰기를 HKCU\Software\VFORGE_TEST 아래로 돌린다.
    static RegistryKey Base(bool hklm) { return Registry.CurrentUser; }
    static string Map(bool hklm, string path) { return @"Software\VFORGE_TEST\" + (hklm ? "HKLM" : "HKCU") + "\\" + path; }
#else
    static RegistryKey Base(bool hklm) { return RegistryKey.OpenBaseKey(hklm ? RegistryHive.LocalMachine : RegistryHive.CurrentUser, RegistryView.Registry64); }
    static string Map(bool hklm, string path) { return path; }
#endif

    public static object Get(bool hklm, string path, string name)
    {
        using (RegistryKey k = Base(hklm).OpenSubKey(Map(hklm, path)))
            return k == null ? null : k.GetValue(name);
    }

    public static int GetInt(bool hklm, string path, string name, int missing)
    {
        object v = Get(hklm, path, name);
        return v is int ? (int)v : missing;
    }

    public static string[] SubKeys(bool hklm, string path)
    {
        using (RegistryKey k = Base(hklm).OpenSubKey(Map(hklm, path)))
            return k == null ? new string[0] : k.GetSubKeyNames();
    }

    static void Write(bool hklm, string path, string name, object value)
    {
        using (RegistryKey k = Base(hklm).CreateSubKey(Map(hklm, path)))
        {
            if (value == null) k.DeleteValue(name, false);
            else if (value is int) k.SetValue(name, (int)value, RegistryValueKind.DWord);
            else k.SetValue(name, value.ToString(), RegistryValueKind.String);
        }
    }

    static string Id(bool hklm, string path, string name) { return (hklm ? "HKLM" : "HKCU") + "\\" + path + "\\" + name; }

    // 값 설정 (처음 바꿀 때만 원래 값을 백업)
    public static void Set(bool hklm, string path, string name, object value)
    {
        object cur = Get(hklm, path, name);
        if (cur != null && cur.Equals(value)) return;           // 이미 목표 값 : 백업도 변경도 불필요
        string id = Id(hklm, path, name);
        if (Get(true, BackupPath, id) == null)
        {
            string enc = cur == null ? "-" : (cur is int ? "d:" + (int)cur : "s:" + cur);
            Write(true, BackupPath, id, enc);
        }
        Write(hklm, path, name, value);
    }

    // 복구 : 백업이 있으면 그 값으로, 없으면 fallback (null = 값 삭제) 으로
    public static void Restore(bool hklm, string path, string name, object fallback)
    {
        string id = Id(hklm, path, name);
        string b = Get(true, BackupPath, id) as string;
        object target = fallback;
        if (b != null)
        {
            if (b == "-") target = null;
            else if (b.StartsWith("d:")) target = int.Parse(b.Substring(2));
            else if (b.StartsWith("s:")) target = b.Substring(2);
            Write(true, BackupPath, id, null);
        }
        Write(hklm, path, name, target);
    }

    // 백업 저장소에 임의 메모 (전원 관리 옵션 GUID 등)
    public static string Note(string name) { return Get(true, BackupPath, name) as string; }
    public static void SetNote(string name, string value) { Write(true, BackupPath, name, value); }
}

// ===================================================================
//  전원 관리 (powrprof)
// ===================================================================
static class Power
{
    [DllImport("powrprof.dll")] static extern uint PowerGetActiveScheme(IntPtr root, out IntPtr guid);
    [DllImport("powrprof.dll")] static extern uint PowerSetActiveScheme(IntPtr root, ref Guid scheme);
    [DllImport("powrprof.dll")] static extern uint PowerReadACValueIndex(IntPtr root, ref Guid scheme, ref Guid sub, ref Guid setting, out uint value);
    [DllImport("powrprof.dll")] static extern uint PowerReadDCValueIndex(IntPtr root, ref Guid scheme, ref Guid sub, ref Guid setting, out uint value);
    [DllImport("powrprof.dll")] static extern uint PowerWriteACValueIndex(IntPtr root, ref Guid scheme, ref Guid sub, ref Guid setting, uint value);
    [DllImport("powrprof.dll")] static extern uint PowerWriteDCValueIndex(IntPtr root, ref Guid scheme, ref Guid sub, ref Guid setting, uint value);
    [DllImport("kernel32.dll")] static extern IntPtr LocalFree(IntPtr p);

    public static readonly Guid HighPerf = new Guid("8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
    public static readonly Guid Ultimate = new Guid("e9a42b02-d5df-448d-aa00-03f14749eb61");
    public static readonly Guid Balanced = new Guid("381b4222-f694-41f0-9685-ff5bb260df2e");
    static Guid UsbSub = new Guid("2a737441-1930-4402-8d77-b2bebba308a3");
    static Guid UsbSet = new Guid("48e6b7a6-50f5-4782-a5d4-53bb8f07e226");

    public static Guid Active()
    {
        IntPtr p;
        if (PowerGetActiveScheme(IntPtr.Zero, out p) != 0) return Guid.Empty;
        Guid g = (Guid)Marshal.PtrToStructure(p, typeof(Guid));
        LocalFree(p);
        return g;
    }

    public static bool SetActive(Guid g) { return PowerSetActiveScheme(IntPtr.Zero, ref g) == 0; }

    // ---- 고성능 전원 계획 ----
    public static int PlanState()
    {
        Guid a = Active();
        if (a == Guid.Empty) return -1;
        string mine = Reg.Note("PowerSchemeApplied");
        if (a == HighPerf || a == Ultimate) return 1;
        return (mine != null && a.ToString() == mine) ? 1 : 0;
    }

    public static void PlanApply()
    {
        if (PlanState() == 1) return;
        Guid prev = Active();
#if !TEST
        Guid target = HighPerf;
        if (!SetActive(target))
        {
            // 최신 노트북(모던 스탠바이)은 고성능 계획이 숨겨져 있다 : 복제해서 만든다.
            string o = Proc.Run("powercfg.exe", "-duplicatescheme " + HighPerf);
            Match m = Regex.Match(o ?? "", "[0-9a-fA-F]{8}(-[0-9a-fA-F]{4}){3}-[0-9a-fA-F]{12}");
            if (!m.Success) throw new Exception("이 PC에서는 고성능 전원 계획을 만들 수 없습니다.");
            target = new Guid(m.Value);
            if (!SetActive(target)) throw new Exception("고성능 전원 계획으로 전환하지 못했습니다.");
        }
        if (Reg.Note("PowerSchemePrev") == null) Reg.SetNote("PowerSchemePrev", prev.ToString());
        Reg.SetNote("PowerSchemeApplied", target.ToString());
#endif
    }

    public static void PlanRestore()
    {
#if !TEST
        string prev = Reg.Note("PowerSchemePrev");
        if (prev != null) SetActive(new Guid(prev));
        else if (Active() == HighPerf) SetActive(Balanced);
        Reg.SetNote("PowerSchemePrev", null);
        Reg.SetNote("PowerSchemeApplied", null);
#endif
    }

    // ---- USB 선택적 절전 ----
    public static int UsbState()
    {
        Guid s = Active(); uint ac, dc;
        if (s == Guid.Empty) return -1;
        if (PowerReadACValueIndex(IntPtr.Zero, ref s, ref UsbSub, ref UsbSet, out ac) != 0) return -1;
        if (PowerReadDCValueIndex(IntPtr.Zero, ref s, ref UsbSub, ref UsbSet, out dc) != 0) return -1;
        return (ac == 0 && dc == 0) ? 1 : 0;
    }

    public static void UsbWrite(uint v)
    {
#if !TEST
        Guid s = Active();
        uint r1 = PowerWriteACValueIndex(IntPtr.Zero, ref s, ref UsbSub, ref UsbSet, v);
        uint r2 = PowerWriteDCValueIndex(IntPtr.Zero, ref s, ref UsbSub, ref UsbSet, v);
        if (r1 != 0 || r2 != 0) throw new Exception("이 PC에서는 USB 절전 항목을 바꿀 수 없습니다.");
        SetActive(s);
#endif
    }
}

// ===================================================================
//  메모리 : 대기(Standby) 목록 비우기. 시스템 전체 캐시만 다루며 개별 프로세스는 건드리지 않는다.
// ===================================================================
static class Mem
{
    [StructLayout(LayoutKind.Sequential)]
    struct MEMORYSTATUSEX
    {
        public uint dwLength, dwMemoryLoad;
        public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile, ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual;
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct TOKPRIV { public int Count; public long Luid; public int Attr; }

    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX m);
    [DllImport("ntdll.dll")] static extern int NtQuerySystemInformation(int cls, IntPtr buf, int len, out int ret);
    [DllImport("ntdll.dll")] static extern int NtSetSystemInformation(int cls, ref int info, int len);
    [DllImport("advapi32.dll", SetLastError = true)] static extern bool OpenProcessToken(IntPtr h, int access, out IntPtr tok);
    [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)] static extern bool LookupPrivilegeValue(string sys, string name, out long luid);
    [DllImport("advapi32.dll", SetLastError = true)] static extern bool AdjustTokenPrivileges(IntPtr tok, bool disableAll, ref TOKPRIV st, int len, IntPtr prev, IntPtr retLen);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);

    const int SystemMemoryListInformation = 80;
    const int MemoryPurgeStandbyList = 4;
    static bool privDone;

    static void EnablePrivilege()
    {
        if (privDone) return;
        privDone = true;
        IntPtr tok;
        if (!OpenProcessToken(Process.GetCurrentProcess().Handle, 0x28, out tok)) return;
        TOKPRIV tp = new TOKPRIV(); tp.Count = 1; tp.Attr = 2;
        if (LookupPrivilegeValue(null, "SeProfileSingleProcessPrivilege", out tp.Luid))
            AdjustTokenPrivileges(tok, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero);
        CloseHandle(tok);
    }

    public static void Totals(out long total, out long avail)
    {
        MEMORYSTATUSEX m = new MEMORYSTATUSEX();
        m.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
        GlobalMemoryStatusEx(ref m);
        total = (long)m.ullTotalPhys; avail = (long)m.ullAvailPhys;
    }

    // free = 완전히 비어 있는 메모리, standby = 캐시로 잡혀 있는 메모리 (바이트)
    public static bool Lists(out long free, out long standby)
    {
        free = 0; standby = 0;
        EnablePrivilege();
        int n = 22 * IntPtr.Size, ret;
        IntPtr buf = Marshal.AllocHGlobal(n);
        try
        {
            if (NtQuerySystemInformation(SystemMemoryListInformation, buf, n, out ret) != 0) return false;
            long page = Environment.SystemPageSize;
            long zero = Marshal.ReadIntPtr(buf, 0).ToInt64();
            long fr = Marshal.ReadIntPtr(buf, IntPtr.Size).ToInt64();
            long sb = 0;
            for (int i = 0; i < 8; i++) sb += Marshal.ReadIntPtr(buf, (5 + i) * IntPtr.Size).ToInt64();
            free = (zero + fr) * page; standby = sb * page;
            return true;
        }
        finally { Marshal.FreeHGlobal(buf); }
    }

    public static bool PurgeStandby()
    {
        EnablePrivilege();
        int cmd = MemoryPurgeStandbyList;
        return NtSetSystemInformation(SystemMemoryListInformation, ref cmd, 4) == 0;
    }
}

static class Proc
{
    public static string Run(string exe, string args)
    {
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo(exe, args);
            psi.UseShellExecute = false; psi.CreateNoWindow = true; psi.RedirectStandardOutput = true;
            using (Process p = Process.Start(psi))
            {
                string o = p.StandardOutput.ReadToEnd();
                p.WaitForExit(15000);
                return o;
            }
        }
        catch { return null; }
    }
}

// ===================================================================
//  최적화 항목
// ===================================================================
class Tweak
{
    public string Title, Desc, Group;
    public Func<int> State;      // 1 적용됨 / 0 미적용 / -1 지원 안 함
    public Action Apply, Restore;
}

static class Tweaks
{
    const string IfRoot = @"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces";
    const string SysProf = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile";
    const string Games = SysProf + @"\Tasks\Games";
    const string DoPol = @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization";
    const string DvrStore = @"System\GameConfigStore";
    const string DvrCap = @"SOFTWARE\Microsoft\Windows\CurrentVersion\GameDVR";
    const string GameBar = @"Software\Microsoft\GameBar";

    // IP 가 잡힌 네트워크 어댑터만
    static List<string> IpInterfaces()
    {
        List<string> r = new List<string>();
        foreach (string sub in Reg.SubKeys(true, IfRoot))
        {
            string p = IfRoot + "\\" + sub;
            string dhcp = Reg.Get(true, p, "DhcpIPAddress") as string;
            string[] st = Reg.Get(true, p, "IPAddress") as string[];
            bool has = (!string.IsNullOrEmpty(dhcp) && dhcp != "0.0.0.0")
                    || (st != null && st.Length > 0 && !string.IsNullOrEmpty(st[0]) && st[0] != "0.0.0.0");
            if (has) r.Add(p);
        }
        return r;
    }

    public static List<Tweak> All()
    {
        List<Tweak> l = new List<Tweak>();
        Tweak t;

        // ---- 시스템 (전원 계획을 USB 보다 먼저 : USB 설정은 '현재 계획'에 기록된다) ----
        t = new Tweak(); t.Group = "시스템";
        t.Title = "고성능 전원 계획";
        t.Desc = "CPU 절전으로 인한 프레임 드랍 방지 (노트북은 배터리 소모 증가)";
        t.State = Power.PlanState; t.Apply = Power.PlanApply; t.Restore = Power.PlanRestore;
        l.Add(t);

        t = new Tweak(); t.Group = "시스템";
        t.Title = "USB 선택적 절전 해제";
        t.Desc = "마우스 · 키보드 · 헤드셋이 순간적으로 끊기는 현상 방지";
        t.State = Power.UsbState;
        t.Apply = delegate { Power.UsbWrite(0); };
        t.Restore = delegate { if (Power.UsbState() != -1) Power.UsbWrite(1); };
        l.Add(t);

        t = new Tweak(); t.Group = "시스템";
        t.Title = "게임 우선순위 스케줄링";
        t.Desc = "Windows 멀티미디어 스케줄러가 게임에 CPU · GPU 를 우선 배정";
        t.State = delegate
        {
            return Reg.GetInt(true, SysProf, "SystemResponsiveness", 20) == 10
                && Reg.GetInt(true, Games, "GPU Priority", 0) == 8
                && Reg.GetInt(true, Games, "Priority", 0) == 6
                && (Reg.Get(true, Games, "Scheduling Category") as string) == "High"
                && (Reg.Get(true, Games, "SFIO Priority") as string) == "High" ? 1 : 0;
        };
        t.Apply = delegate
        {
            Reg.Set(true, SysProf, "SystemResponsiveness", 10);
            Reg.Set(true, Games, "GPU Priority", 8);
            Reg.Set(true, Games, "Priority", 6);
            Reg.Set(true, Games, "Scheduling Category", "High");
            Reg.Set(true, Games, "SFIO Priority", "High");
        };
        t.Restore = delegate
        {
            Reg.Restore(true, SysProf, "SystemResponsiveness", 20);
            Reg.Restore(true, Games, "GPU Priority", 8);
            Reg.Restore(true, Games, "Priority", 2);
            Reg.Restore(true, Games, "Scheduling Category", "Medium");
            Reg.Restore(true, Games, "SFIO Priority", "Normal");
        };
        l.Add(t);

        t = new Tweak(); t.Group = "시스템";
        t.Title = "게임 모드 켜기 + 백그라운드 녹화 끄기";
        t.Desc = "Xbox Game DVR 의 상시 녹화가 잡아먹는 CPU · GPU · 디스크 확보";
        t.State = delegate
        {
            return Reg.GetInt(false, DvrStore, "GameDVR_Enabled", 1) == 0
                && Reg.GetInt(false, DvrCap, "AppCaptureEnabled", 1) == 0
                && Reg.GetInt(false, GameBar, "AutoGameModeEnabled", 1) == 1 ? 1 : 0;
        };
        t.Apply = delegate
        {
            Reg.Set(false, DvrStore, "GameDVR_Enabled", 0);
            Reg.Set(false, DvrCap, "AppCaptureEnabled", 0);
            Reg.Set(false, GameBar, "AutoGameModeEnabled", 1);
        };
        t.Restore = delegate
        {
            Reg.Restore(false, DvrStore, "GameDVR_Enabled", 1);
            Reg.Restore(false, DvrCap, "AppCaptureEnabled", null);
            Reg.Restore(false, GameBar, "AutoGameModeEnabled", null);
        };
        l.Add(t);

        // ---- 네트워크 ----
        t = new Tweak(); t.Group = "네트워크";
        t.Title = "Nagle 알고리즘 해제";
        t.Desc = "작은 패킷을 모았다 보내는 지연 제거 (TCP 구간의 반응 속도 개선)";
        t.State = delegate
        {
            List<string> ifs = IpInterfaces();
            if (ifs.Count == 0) return 0;
            foreach (string p in ifs)
                if (Reg.GetInt(true, p, "TcpAckFrequency", 0) != 1 || Reg.GetInt(true, p, "TCPNoDelay", 0) != 1) return 0;
            return 1;
        };
        t.Apply = delegate
        {
            List<string> ifs = IpInterfaces();
            if (ifs.Count == 0) throw new Exception("IP 가 잡힌 네트워크 어댑터가 없습니다. 인터넷 연결을 확인해 주세요.");
            foreach (string p in ifs)
            {
                Reg.Set(true, p, "TcpAckFrequency", 1);
                Reg.Set(true, p, "TCPNoDelay", 1);
                Reg.Set(true, p, "TcpDelAckTicks", 0);
            }
        };
        t.Restore = delegate
        {
            // 연결이 끊긴 어댑터에 남은 값까지 지우도록 모든 인터페이스를 돈다.
            foreach (string sub in Reg.SubKeys(true, IfRoot))
            {
                string p = IfRoot + "\\" + sub;
                foreach (string n in new string[] { "TcpAckFrequency", "TCPNoDelay", "TcpDelAckTicks" })
                    if (Reg.Get(true, p, n) != null) Reg.Restore(true, p, n, null);
            }
        };
        l.Add(t);

        t = new Tweak(); t.Group = "네트워크";
        t.Title = "네트워크 스로틀링 해제";
        t.Desc = "Windows 가 멀티미디어 재생 중 걸어 두는 패킷 처리량 제한 제거";
        t.State = delegate { return Reg.GetInt(true, SysProf, "NetworkThrottlingIndex", 10) == -1 ? 1 : 0; };
        t.Apply = delegate { Reg.Set(true, SysProf, "NetworkThrottlingIndex", -1); };   // 0xFFFFFFFF
        t.Restore = delegate { Reg.Restore(true, SysProf, "NetworkThrottlingIndex", 10); };
        l.Add(t);

        t = new Tweak(); t.Group = "네트워크";
        t.Title = "Windows 업데이트 P2P 전송 끄기";
        t.Desc = "내 PC가 다른 PC로 업데이트를 업로드하며 생기는 핑 튐 방지";
        t.State = delegate { return Reg.GetInt(true, DoPol, "DODownloadMode", -99) == 0 ? 1 : 0; };
        t.Apply = delegate { Reg.Set(true, DoPol, "DODownloadMode", 0); };
        t.Restore = delegate { Reg.Restore(true, DoPol, "DODownloadMode", null); };
        l.Add(t);

        return l;
    }

    public static void FlushDns() { Proc.Run("ipconfig.exe", "/flushdns"); }

    public static void RestoreAll(List<Tweak> all, Action<string> log)
    {
        for (int i = all.Count - 1; i >= 0; i--)
        {
            try { all[i].Restore(); if (log != null) log("복구  " + all[i].Title); }
            catch (Exception ex) { if (log != null) log("실패  " + all[i].Title + " : " + ex.Message); }
        }
        FlushDns();
    }
}

// ===================================================================
//  화면
// ===================================================================
static class Ui
{
    public static readonly Color Bg = Color.FromArgb(18, 20, 26);
    public static readonly Color Card = Color.FromArgb(28, 32, 41);
    public static readonly Color Line = Color.FromArgb(44, 50, 62);
    public static readonly Color Text = Color.FromArgb(232, 236, 242);
    public static readonly Color Dim = Color.FromArgb(142, 152, 168);
    public static readonly Color Accent = Color.FromArgb(255, 138, 30);
    public static readonly Color Good = Color.FromArgb(74, 208, 122);
    public static readonly Color Cache = Color.FromArgb(70, 120, 200);

    public static Button Btn(string text, bool primary)
    {
        Button b = new Button();
        b.Text = text;
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = primary ? 0 : 1;
        b.FlatAppearance.BorderColor = Line;
        b.BackColor = primary ? Accent : Card;
        b.ForeColor = primary ? Color.FromArgb(20, 20, 20) : Text;
        b.Font = new Font("Malgun Gothic", 9.5f, primary ? FontStyle.Bold : FontStyle.Regular);
        b.Cursor = Cursors.Hand;
        return b;
    }

    public static Label Lbl(string text, Color c, float size, bool bold)
    {
        Label l = new Label();
        l.Text = text; l.ForeColor = c; l.BackColor = Color.Transparent;
        l.Font = new Font("Malgun Gothic", size, bold ? FontStyle.Bold : FontStyle.Regular);
        return l;
    }
}

// 메모리 사용량 막대 : 사용 중 / 대기(캐시) / 여유
class MemBar : Control
{
    public double Used, Standby;
    public MemBar() { DoubleBuffered = true; }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Ui.Line);
        int w = Width, h = Height;
        int u = (int)(w * Math.Max(0, Math.Min(1, Used)));
        int s = (int)(w * Math.Max(0, Math.Min(1, Standby)));
        using (Brush b = new SolidBrush(Ui.Accent)) g.FillRectangle(b, 0, 0, u, h);
        using (Brush b = new SolidBrush(Ui.Cache)) g.FillRectangle(b, u, 0, Math.Min(s, w - u), h);
    }
}

class MainForm : Form
{
    List<Tweak> tweaks = Tweaks.All();
    List<CheckBox> checks = new List<CheckBox>();
    List<Label> states = new List<Label>();
    Label memText, summary;
    MemBar bar;
    CheckBox chkAuto;
    TextBox logBox;
    Timer timer;
    DateTime lastAuto = DateTime.MinValue;

    const int W = 760;

    public MainForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96f, 96f);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "VFORGE WARDOGS Optimizer";
        Font = new Font("Malgun Gothic", 9f);
        BackColor = Ui.Bg; ForeColor = Ui.Text;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        // ---- 머리글 ----
        Label title = Ui.Lbl("VFORGE WARDOGS OPTIMIZER", Ui.Text, 15f, true);
        title.SetBounds(20, 14, 420, 30);
        Label ver = Ui.Lbl("v2.0   Windows 설정만 변경 · 게임 파일 / 메모리 / 패킷은 건드리지 않습니다", Ui.Dim, 9f, false);
        ver.SetBounds(22, 44, 560, 20);
        summary = Ui.Lbl("", Ui.Accent, 11f, true);
        summary.TextAlign = ContentAlignment.MiddleRight;
        summary.SetBounds(W - 220, 18, 200, 28);
        Controls.Add(title); Controls.Add(ver); Controls.Add(summary);

        // ---- 최적화 항목 ----
        int y = 76;
        string group = null;
        for (int i = 0; i < tweaks.Count; i++)
        {
            Tweak t = tweaks[i];
            if (t.Group != group)
            {
                group = t.Group;
                Label gl = Ui.Lbl(group, Ui.Accent, 9f, true);
                gl.SetBounds(22, y, 200, 18);
                Controls.Add(gl);
                y += 22;
            }
            Panel row = new Panel();
            row.BackColor = Ui.Card;
            row.SetBounds(20, y, W - 40, 46);

            CheckBox cb = new CheckBox();
            cb.Checked = true; cb.FlatStyle = FlatStyle.Flat; cb.Cursor = Cursors.Hand;
            cb.SetBounds(14, 13, 20, 20);
            Label tl = Ui.Lbl(t.Title, Ui.Text, 10f, true);
            tl.SetBounds(42, 4, 540, 20);
            Label dl = Ui.Lbl(t.Desc, Ui.Dim, 8.5f, false);
            dl.SetBounds(43, 24, 560, 18);
            Label st = Ui.Lbl("", Ui.Dim, 9f, true);
            st.TextAlign = ContentAlignment.MiddleRight;
            st.SetBounds(W - 40 - 116, 13, 104, 20);
            // 행 어디를 눌러도 체크가 바뀌게
            EventHandler toggle = delegate { cb.Checked = !cb.Checked; };
            row.Click += toggle; tl.Click += toggle; dl.Click += toggle; st.Click += toggle;

            row.Controls.Add(cb); row.Controls.Add(tl); row.Controls.Add(dl); row.Controls.Add(st);
            Controls.Add(row);
            checks.Add(cb); states.Add(st);
            y += 50;
        }

        // ---- 메모리 ----
        y += 4;
        Label ml = Ui.Lbl("메모리", Ui.Accent, 9f, true);
        ml.SetBounds(22, y, 200, 18);
        Controls.Add(ml);
        y += 22;
        Panel mem = new Panel();
        mem.BackColor = Ui.Card;
        mem.SetBounds(20, y, W - 40, 84);
        memText = Ui.Lbl("", Ui.Text, 9.5f, false);
        memText.SetBounds(14, 8, 520, 20);
        bar = new MemBar();
        bar.SetBounds(14, 32, 520, 10);
        Label legend = Ui.Lbl("■ 사용 중   ■ 대기(캐시)   □ 여유", Ui.Dim, 8.5f, false);
        legend.SetBounds(14, 46, 300, 18);
        chkAuto = new CheckBox();
        chkAuto.Text = "자동 정리 : 여유 메모리가 1GB 아래로 떨어지면 캐시 비우기 (프로그램을 켜 둔 동안)";
        chkAuto.ForeColor = Ui.Dim; chkAuto.FlatStyle = FlatStyle.Flat; chkAuto.Cursor = Cursors.Hand;
        chkAuto.SetBounds(14, 62, 560, 20);
        Button bMem = Ui.Btn("메모리 정리", false);
        bMem.SetBounds(W - 40 - 14 - 150, 10, 150, 30);
        bMem.Click += delegate { Purge(false); };
        Button bDns = Ui.Btn("DNS 캐시 초기화", false);
        bDns.SetBounds(W - 40 - 14 - 150, 46, 150, 30);
        bDns.Click += delegate { Tweaks.FlushDns(); Log("DNS 캐시를 초기화했습니다."); };
        mem.Controls.Add(memText); mem.Controls.Add(bar); mem.Controls.Add(legend); mem.Controls.Add(chkAuto);
        mem.Controls.Add(bMem); mem.Controls.Add(bDns);
        Controls.Add(mem);
        y += 84 + 12;

        // ---- 실행 버튼 ----
        Button bApply = Ui.Btn("선택 항목 최적화 적용", true);
        bApply.SetBounds(20, y, 300, 40);
        bApply.Click += OnApply;
        Button bRestore = Ui.Btn("전체 원상복구", false);
        bRestore.SetBounds(330, y, 200, 40);
        bRestore.Click += OnRestore;
        Button bRefresh = Ui.Btn("상태 새로고침", false);
        bRefresh.SetBounds(540, y, W - 20 - 540, 40);
        bRefresh.Click += delegate { RefreshStates(); Log("상태를 다시 확인했습니다."); };
        Controls.Add(bApply); Controls.Add(bRestore); Controls.Add(bRefresh);
        y += 40 + 12;

        // ---- 기록 ----
        logBox = new TextBox();
        logBox.Multiline = true; logBox.ReadOnly = true; logBox.ScrollBars = ScrollBars.Vertical;
        logBox.BackColor = Color.FromArgb(12, 14, 18); logBox.ForeColor = Ui.Dim;
        logBox.BorderStyle = BorderStyle.FixedSingle; logBox.TabStop = false;
        logBox.Font = new Font("Malgun Gothic", 8.5f);
        logBox.SetBounds(20, y, W - 40, 78);
        Controls.Add(logBox);
        y += 78 + 16;

        ClientSize = new Size(W, y);
        ResumeLayout(false);
        PerformAutoScale();

        Log("준비 완료. 적용할 항목을 고르고 [선택 항목 최적화 적용] 을 누르세요.");
        RefreshStates();
        UpdateMem();
        timer = new Timer();
        timer.Interval = 2000;
        timer.Tick += delegate { UpdateMem(); };
        timer.Start();
    }

    void Log(string s)
    {
        logBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + s + "\r\n");
    }

    void RefreshStates()
    {
        int on = 0, total = 0;
        for (int i = 0; i < tweaks.Count; i++)
        {
            int s;
            try { s = tweaks[i].State(); } catch { s = -1; }
            Label l = states[i];
            if (s == 1) { l.Text = "● 적용됨"; l.ForeColor = Ui.Good; on++; total++; }
            else if (s == 0) { l.Text = "○ 미적용"; l.ForeColor = Ui.Dim; total++; }
            else { l.Text = "지원 안 함"; l.ForeColor = Ui.Line; checks[i].Checked = false; checks[i].Enabled = false; }
        }
        summary.Text = "적용 " + on + " / " + total;
        summary.ForeColor = on == total ? Ui.Good : Ui.Accent;
    }

    static string Gb(long bytes) { return (bytes / 1073741824.0).ToString("0.0") + " GB"; }

    void UpdateMem()
    {
        long total, avail, free, standby;
        Mem.Totals(out total, out avail);
        if (total <= 0) return;
        if (Mem.Lists(out free, out standby))
        {
            long used = total - free - standby;
            memText.Text = "전체 " + Gb(total) + "     사용 중 " + Gb(used) + "     대기(캐시) " + Gb(standby) + "     여유 " + Gb(free);
            bar.Used = (double)used / total; bar.Standby = (double)standby / total;
            if (chkAuto.Checked && free < 1024L * 1048576 && standby > 1024L * 1048576
                && (DateTime.Now - lastAuto).TotalSeconds > 30)
            {
                lastAuto = DateTime.Now;
                Purge(true);
            }
        }
        else
        {
            memText.Text = "전체 " + Gb(total) + "     사용 중 " + Gb(total - avail) + "     사용 가능 " + Gb(avail);
            bar.Used = (double)(total - avail) / total; bar.Standby = 0;
        }
        bar.Invalidate();
    }

    void Purge(bool auto)
    {
        long f1, s1, f2, s2;
        bool q = Mem.Lists(out f1, out s1);
        if (!Mem.PurgeStandby())
        {
            Log("메모리 정리에 실패했습니다. 관리자 권한으로 실행했는지 확인해 주세요.");
            return;
        }
        if (q && Mem.Lists(out f2, out s2))
            Log((auto ? "자동 " : "") + "메모리 정리 : 캐시 " + Gb(s1) + " → " + Gb(s2) + ",  여유 " + Gb(f1) + " → " + Gb(f2));
        else
            Log("메모리 캐시를 비웠습니다.");
        UpdateMem();
    }

    void OnApply(object sender, EventArgs e)
    {
        int done = 0, fail = 0;
        Cursor = Cursors.WaitCursor;
        for (int i = 0; i < tweaks.Count; i++)
        {
            if (!checks[i].Checked || !checks[i].Enabled) continue;
            try { tweaks[i].Apply(); Log("적용  " + tweaks[i].Title); done++; }
            catch (Exception ex) { Log("실패  " + tweaks[i].Title + " : " + ex.Message); fail++; }
        }
        Tweaks.FlushDns();
        Cursor = Cursors.Default;
        RefreshStates();
        if (done == 0 && fail == 0) { Log("선택된 항목이 없습니다."); return; }
        Log("완료 : " + done + "개 적용" + (fail > 0 ? ", " + fail + "개 실패" : "") + ".  네트워크 · 스케줄링 항목은 PC를 재시작하면 확실히 반영됩니다.");
    }

    void OnRestore(object sender, EventArgs e)
    {
        if (MessageBox.Show(this, "이 프로그램이 바꾼 Windows 설정을 모두 원래대로 되돌립니다.\n계속할까요?",
            Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        Cursor = Cursors.WaitCursor;
        Tweaks.RestoreAll(tweaks, Log);
        Cursor = Cursors.Default;
        RefreshStates();
        Log("원상복구 완료.  PC를 한 번 재시작해 주세요.");
    }

    // 검증용 : 화면을 PNG 로 저장
    public void Shot(string path)
    {
        Show();
        Application.DoEvents();
        using (Bitmap b = new Bitmap(Width, Height))
        {
            DrawToBitmap(b, new Rectangle(0, 0, Width, Height));
            b.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        string a = args.Length > 0 ? args[0].ToLowerInvariant() : "";
        if (a == "/restore" || a == "/apply")
        {
            // 무인 모드 (제거 프로그램 / 일괄 배포용)
            try
            {
                List<Tweak> all = Tweaks.All();
                if (a == "/restore") Tweaks.RestoreAll(all, null);
                else
                {
                    foreach (Tweak t in all) { try { if (t.State() != -1) t.Apply(); } catch { } }
                    Tweaks.FlushDns();
                }
                return 0;
            }
            catch { return 1; }
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        MainForm f = new MainForm();
        if (a == "/shot" && args.Length > 1) { f.Shot(args[1]); return 0; }
        Application.Run(f);
        return 0;
    }
}
