# =====================================================================
#  VFORGE 헬기 HUD  (워독스 헬기 조종용 투명 오버레이)
#  - Windows 10 / 11 기본 PowerShell 5.1 + .NET WinForms 만 사용합니다.
#  - 설치할 것 없음. 게임 파일 / 메모리 / 패킷 100% 비접촉.
#  - 만든 사람 : [160th_SOAR] 안전공식 / VFORGE
# =====================================================================

$ErrorActionPreference = 'Stop'

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$script:VForgeHudCode = @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace VForgeHeliHud
{
    internal static class Win32
    {
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        internal static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool DestroyIcon(IntPtr hIcon);

        internal const int WM_HOTKEY = 0x0312;
        internal const uint MOD_CONTROL = 0x0002;
        internal const uint MOD_SHIFT = 0x0004;
        internal const uint MOD_NOREPEAT = 0x4000;

        internal static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        internal const uint SWP_NOSIZE = 0x0001;
        internal const uint SWP_NOMOVE = 0x0002;
        internal const uint SWP_NOACTIVATE = 0x0010;

        internal const int WS_EX_LAYERED = 0x00080000;
        internal const int WS_EX_TRANSPARENT = 0x00000020;
        internal const int WS_EX_TOOLWINDOW = 0x00000080;
        internal const int WS_EX_NOACTIVATE = 0x08000000;
    }

    public class HudForm : Form
    {
        // =================================================================
        //  [단축키 변경] 아래 Virtual Key 값만 고치면 단축키가 바뀝니다.
        //   0x78 = F9, 0x79 = F10, 0x7A = F11, 0x7B = F12
        //  수정키는 WndProc 대신 TryHotkey 호출 줄에서 바꾸면 됩니다.
        // =================================================================
        private const uint VK_TOGGLE = 0x78;   // F9  표시 / 숨기기
        private const uint VK_COLOR  = 0x79;   // F10 색상 순환
        private const uint VK_MODE   = 0x7A;   // F11 모드 순환
        private const uint VK_QUIT   = 0x7B;   // Ctrl + Shift + F12 종료

        private const int ID_TOGGLE = 0x5001;
        private const int ID_COLOR  = 0x5002;
        private const int ID_MODE   = 0x5003;
        private const int ID_QUIT   = 0x5004;

        // 투명 처리용 키 색 (이 색으로 칠한 부분은 완전 투명 + 클릭 통과)
        private static readonly Color KeyColor = Color.FromArgb(255, 0, 255);

        private static readonly Color[] Colors = new Color[]
        {
            Color.FromArgb(0, 255, 170),     // 에메랄드 그린
            Color.FromArgb(255, 190, 48),    // 앰버 골드
            Color.FromArgb(64, 228, 255),    // 시안
            Color.FromArgb(240, 240, 240)    // 화이트
        };

        private static readonly string[] ColorNames = new string[]
        {
            "에메랄드 그린", "앰버 골드", "시안", "화이트"
        };

        // F11 모드 순환: 0 = 비행(FULL) / 1 = 공격헬기 사격(GUN) / 2 = 심플(DOT)
        private static readonly string[] ModeNames = new string[]
        {
            "비행", "사격", "심플"
        };

        // =================================================================
        //  [사격 모드 보정값] 1080p 화면 기준 픽셀입니다.
        //  미니건 실탄착 핍 : 중앙에서 우상단(1~2시) 45도 방향
        //  PIP_DX / PIP_DY 를 고치면 핍 위치가 바뀝니다.
        // =================================================================
        private const double PIP_DX = 16.0;    // 오른쪽으로 16px
        private const double PIP_DY = 16.0;    // 위로 16px  (대각 거리 약 22px)
        private const double DROP_STEP = 26.0; // 로켓 낙차 눈금 1칸 (26px)

        private bool hudVisible = true;
        private bool isLeaving = false;
        private int colorIndex = 0;
        private int mode = 0;
        private double sc = 1.0;

        private readonly List<int> hotkeyIds = new List<int>();
        private NotifyIcon tray = null;
        private ContextMenuStrip trayMenu = null;
        private ToolStripMenuItem miToggle = null;
        private ToolStripMenuItem miColor = null;
        private ToolStripMenuItem miMode = null;
        private ToolStripMenuItem miQuit = null;
        private System.Windows.Forms.Timer keepTimer = null;
        private IntPtr trayIconHandle = IntPtr.Zero;

        public HudForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.AutoScaleMode = AutoScaleMode.None;
            this.DoubleBuffered = true;
            this.BackColor = KeyColor;
            this.TransparencyKey = KeyColor;
            this.Text = "VFORGE Heli HUD";
            this.Name = "VForgeHeliHud";
            this.MinimizeBox = false;
            this.MaximizeBox = false;

            Rectangle b = Screen.PrimaryScreen.Bounds;
            this.Bounds = b;

            BuildTray();

            keepTimer = new System.Windows.Forms.Timer();
            keepTimer.Interval = 1500;
            keepTimer.Tick += new EventHandler(KeepTimer_Tick);
            keepTimer.Start();
        }

        // ---------------------------------------------------------------
        //  창 스타일 : 완전 투명 + 완전 클릭 통과 + 작업표시줄/Alt+Tab 제외
        // ---------------------------------------------------------------
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle = cp.ExStyle
                    | Win32.WS_EX_LAYERED
                    | Win32.WS_EX_TRANSPARENT
                    | Win32.WS_EX_TOOLWINDOW
                    | Win32.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        // ---------------------------------------------------------------
        //  트레이 아이콘
        // ---------------------------------------------------------------
        private void BuildTray()
        {
            trayMenu = new ContextMenuStrip();

            miToggle = new ToolStripMenuItem("HUD 표시/숨기기");
            miToggle.ShortcutKeyDisplayString = "F9";
            miToggle.Click += new EventHandler(OnToggleClick);

            miColor = new ToolStripMenuItem("색상 바꾸기");
            miColor.ShortcutKeyDisplayString = "F10";
            miColor.Click += new EventHandler(OnColorClick);

            miMode = new ToolStripMenuItem("모드 바꾸기");
            miMode.ShortcutKeyDisplayString = "F11";
            miMode.Click += new EventHandler(OnModeClick);

            miQuit = new ToolStripMenuItem("종료");
            miQuit.ShortcutKeyDisplayString = "Ctrl+Shift+F12";
            miQuit.Click += new EventHandler(OnQuitClick);

            trayMenu.Items.Add(miToggle);
            trayMenu.Items.Add(miColor);
            trayMenu.Items.Add(miMode);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(miQuit);
            trayMenu.Opening += new System.ComponentModel.CancelEventHandler(OnMenuOpening);

            tray = new NotifyIcon();
            tray.ContextMenuStrip = trayMenu;
            tray.Text = "VFORGE Heli HUD";
            try
            {
                tray.Icon = MakeTrayIcon();
            }
            catch
            {
                tray.Icon = SystemIcons.Application;
            }
            tray.DoubleClick += new EventHandler(OnToggleClick);
            tray.Visible = true;

            UpdateTrayText();

            try
            {
                tray.ShowBalloonTip(3500, "VFORGE 헬기 HUD 켜짐",
                    "F9 표시/숨기기 · F10 색상 · F11 모드 · Ctrl+Shift+F12 종료",
                    ToolTipIcon.Info);
            }
            catch
            {
            }
        }

        private Icon MakeTrayIcon()
        {
            Bitmap bmp = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (SolidBrush br = new SolidBrush(Color.FromArgb(255, 0, 255, 170)))
                using (Pen p = new Pen(Color.FromArgb(255, 0, 255, 170), 1f))
                {
                    g.FillRectangle(br, 7, 7, 2, 2);
                    g.DrawLine(p, 2, 8, 5, 8);
                    g.DrawLine(p, 10, 8, 13, 8);
                    g.DrawLine(p, 8, 2, 8, 5);
                    g.DrawLine(p, 8, 10, 8, 13);
                    g.DrawLine(p, 2, 4, 2, 12);
                    g.DrawLine(p, 13, 4, 13, 12);
                }
            }

            IntPtr h = bmp.GetHicon();
            trayIconHandle = h;
            Icon tmp = Icon.FromHandle(h);
            Icon result = (Icon)tmp.Clone();
            tmp.Dispose();
            bmp.Dispose();
            return result;
        }

        private void UpdateTrayText()
        {
            if (tray == null)
            {
                return;
            }

            string t = "VFORGE Heli HUD | " + (hudVisible ? "표시" : "숨김")
                + " | " + ColorNames[colorIndex] + " | " + ModeNames[mode];
            if (t.Length > 63)
            {
                t = t.Substring(0, 63);
            }
            tray.Text = t;

            if (miToggle != null)
            {
                miToggle.Text = hudVisible ? "HUD 숨기기" : "HUD 표시";
            }
            if (miColor != null)
            {
                miColor.Text = "색상 바꾸기  (지금: " + ColorNames[colorIndex] + ")";
            }
            if (miMode != null)
            {
                miMode.Text = "모드 바꾸기  (지금: " + ModeNames[mode] + ")";
            }
        }

        private void OnToggleClick(object sender, EventArgs e) { ToggleHud(); }
        private void OnColorClick(object sender, EventArgs e) { CycleColor(); }
        private void OnModeClick(object sender, EventArgs e) { CycleMode(); }
        private void OnQuitClick(object sender, EventArgs e) { RequestClose(); }

        private void OnMenuOpening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            UpdateTrayText();
        }

        private void ToggleHud()
        {
            hudVisible = !hudVisible;
            UpdateTrayText();
            Invalidate();
        }

        private void CycleColor()
        {
            colorIndex = (colorIndex + 1) % Colors.Length;
            UpdateTrayText();
            Invalidate();
        }

        private void CycleMode()
        {
            mode = (mode + 1) % ModeNames.Length;
            UpdateTrayText();
            Invalidate();
        }

        private void RequestClose()
        {
            isLeaving = true;
            try
            {
                this.BeginInvoke(new MethodInvoker(CloseNow));
            }
            catch
            {
                CloseNow();
            }
        }

        private void CloseNow()
        {
            this.Close();
        }

        // ---------------------------------------------------------------
        //  전역 단축키
        // ---------------------------------------------------------------
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RegisterAllHotkeys();
        }

        private void RegisterAllHotkeys()
        {
            if (hotkeyIds.Count > 0)
            {
                return;
            }

            TryHotkey(ID_TOGGLE, Win32.MOD_NOREPEAT, VK_TOGGLE);
            TryHotkey(ID_COLOR, Win32.MOD_NOREPEAT, VK_COLOR);
            TryHotkey(ID_MODE, Win32.MOD_NOREPEAT, VK_MODE);
            TryHotkey(ID_QUIT, Win32.MOD_CONTROL | Win32.MOD_SHIFT | Win32.MOD_NOREPEAT, VK_QUIT);
        }

        private void TryHotkey(int id, uint modifiers, uint virtualKey)
        {
            if (Win32.RegisterHotKey(this.Handle, id, modifiers, virtualKey))
            {
                hotkeyIds.Add(id);
            }
        }

        private void UnregisterAllHotkeys()
        {
            if (!this.IsHandleCreated)
            {
                return;
            }
            for (int i = 0; i < hotkeyIds.Count; i++)
            {
                Win32.UnregisterHotKey(this.Handle, hotkeyIds[i]);
            }
            hotkeyIds.Clear();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Win32.WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == ID_TOGGLE)
                {
                    ToggleHud();
                    return;
                }
                if (id == ID_COLOR)
                {
                    CycleColor();
                    return;
                }
                if (id == ID_MODE)
                {
                    CycleMode();
                    return;
                }
                if (id == ID_QUIT)
                {
                    RequestClose();
                    return;
                }
            }
            base.WndProc(ref m);
        }

        // ---------------------------------------------------------------
        //  화면 유지 (항상 최상위 + 해상도 바뀌면 자동으로 다시 맞춤)
        // ---------------------------------------------------------------
        private void KeepTimer_Tick(object sender, EventArgs e)
        {
            if (isLeaving || this.IsDisposed || !this.IsHandleCreated)
            {
                return;
            }

            Rectangle b = Screen.PrimaryScreen.Bounds;
            if (this.Bounds != b)
            {
                this.Bounds = b;
            }

            Win32.SetWindowPos(this.Handle, Win32.HWND_TOPMOST, 0, 0, 0, 0,
                Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
        }

        // ---------------------------------------------------------------
        //  그리기
        // ---------------------------------------------------------------
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.Clear(KeyColor);

            if (!hudVisible)
            {
                return;
            }

            Color c = Colors[colorIndex];
            Color edge = Shade(c, 0.20);
            Color dim = Shade(c, 0.55);

            int cw = this.ClientSize.Width;
            int chh = this.ClientSize.Height;
            if (cw < 200 || chh < 200)
            {
                return;
            }

            int cx = cw / 2;
            int cy = chh / 2;

            sc = chh / 1080.0;
            if (sc < 0.72)
            {
                sc = 0.72;
            }
            if (sc > 1.75)
            {
                sc = 1.75;
            }

            if (mode == 0)
            {
                // 1) 비행 / 착륙 : 인공수평선 + 피치 눈금 + 중앙 십자
                DrawPitchLadder(g, cx, cy, dim);
                DrawWings(g, cx, cy, c, edge);
                DrawCross(g, cx, cy, c, edge, false);
            }
            else if (mode == 1)
            {
                // 2) 공격헬기 사격 : 중앙 십자 + 미니건 실탄착 핍 + 로켓 낙차 눈금
                DrawGunMode(g, cx, cy, c, edge, dim);
            }
            else
            {
                // 3) 심플 : 중앙 점만
                DrawCross(g, cx, cy, c, edge, true);
            }
        }

        private int S(double value)
        {
            return (int)Math.Round(value * sc);
        }

        private static Color Shade(Color c, double k)
        {
            int r = (int)Math.Round(c.R * k);
            int g2 = (int)Math.Round(c.G * k);
            int b = (int)Math.Round(c.B * k);
            if (r < 0) { r = 0; }
            if (r > 255) { r = 255; }
            if (g2 < 0) { g2 = 0; }
            if (g2 > 255) { g2 = 255; }
            if (b < 0) { b = 0; }
            if (b > 255) { b = 255; }
            return Color.FromArgb(255, r, g2, b);
        }

        private static void HLine(Graphics g, int x1, int x2, int y, Color c)
        {
            int a = (x1 < x2) ? x1 : x2;
            int b = (x1 < x2) ? x2 : x1;
            if (b - a <= 0)
            {
                return;
            }
            using (SolidBrush br = new SolidBrush(c))
            {
                g.FillRectangle(br, a, y, b - a, 1);
            }
        }

        private static void VLine(Graphics g, int x, int y1, int y2, Color c)
        {
            int a = (y1 < y2) ? y1 : y2;
            int b = (y1 < y2) ? y2 : y1;
            if (b - a <= 0)
            {
                return;
            }
            using (SolidBrush br = new SolidBrush(c))
            {
                g.FillRectangle(br, x, a, 1, b - a);
            }
        }

        private static void HLineGlow(Graphics g, int x1, int x2, int y, Color c, Color edge)
        {
            HLine(g, x1, x2, y - 1, edge);
            HLine(g, x1, x2, y + 1, edge);
            HLine(g, x1, x2, y, c);
        }

        private static void VLineGlow(Graphics g, int x, int y1, int y2, Color c, Color edge)
        {
            VLine(g, x - 1, y1, y2, edge);
            VLine(g, x + 1, y1, y2, edge);
            VLine(g, x, y1, y2, c);
        }

        // 중앙 2px 점 + 짧은 십자 눈금
        private void DrawCross(Graphics g, int cx, int cy, Color c, Color edge, bool tiny)
        {
            int gap = tiny ? S(4) : S(7);
            int len = tiny ? S(9) : S(19);

            using (SolidBrush dot = new SolidBrush(c))
            {
                g.FillRectangle(dot, cx - 1, cy - 1, 2, 2);
            }

            if (tiny)
            {
                HLine(g, cx - len, cx - gap, cy, c);
                HLine(g, cx + gap, cx + len, cy, c);
                VLine(g, cx, cy - len, cy - gap, c);
                VLine(g, cx, cy + gap, cy + len, c);
            }
            else
            {
                HLineGlow(g, cx - len, cx - gap, cy, c, edge);
                HLineGlow(g, cx + gap, cx + len, cy, c, edge);
                VLineGlow(g, cx, cy - len, cy - gap, c, edge);
                VLineGlow(g, cx, cy + gap, cy + len, c, edge);
            }
        }

        // 좌우 수평 기준선(윙 바)
        private void DrawWings(Graphics g, int cx, int cy, Color c, Color edge)
        {
            int outer = S(150);
            int inner = S(34);
            int cap = S(6);

            HLineGlow(g, cx - outer, cx - inner, cy, c, edge);
            HLineGlow(g, cx + inner, cx + outer, cy, c, edge);

            VLineGlow(g, cx - outer, cy - cap, cy + cap + 1, c, edge);
            VLineGlow(g, cx + outer, cy - cap, cy + cap + 1, c, edge);

            VLine(g, cx - inner, cy - S(4), cy + S(4) + 1, c);
            VLine(g, cx + inner, cy - S(4), cy + S(4) + 1, c);
        }

        // ---------------------------------------------------------------
        //  공격헬기 사격 모드
        //   - 연한 수평선 (자세 확인용)
        //   - 중앙 십자 (기준점)
        //   - 우상단 미니건 실탄착 핍 (1~2시 방향)
        //   - 중앙 하단 로켓 낙차 눈금
        // ---------------------------------------------------------------
        private void DrawGunMode(Graphics g, int cx, int cy, Color c, Color edge, Color dim)
        {
            int half = S(300);
            int arm = S(19);
            Color far = Shade(c, 0.42);

            // 연한 수평선 (중앙 십자 바깥부터) + 끝 표시
            HLine(g, cx - half, cx - arm, cy, far);
            HLine(g, cx + arm, cx + half, cy, far);
            VLine(g, cx - half, cy - S(5), cy + S(5) + 1, dim);
            VLine(g, cx + half, cy - S(5), cy + S(5) + 1, dim);

            // 중앙 십자 (기준점)
            DrawCross(g, cx, cy, c, edge, false);

            // 우상단 미니건 실탄착 핍 + 하단 로켓 낙차 눈금
            DrawGunPip(g, cx + S(PIP_DX), cy - S(PIP_DY), c, edge);
            DrawDropScale(g, cx, cy, c, dim);
        }

        // 미니건 실탄착 핍 (작은 다이아몬드 + 중심점)
        private void DrawGunPip(Graphics g, int px, int py, Color c, Color edge)
        {
            int r = S(7);
            int s2 = S(11);

            // 핍을 찾기 쉽게 사방 짧은 틱
            HLine(g, px - s2, px - r - S(2), py, edge);
            HLine(g, px + r + S(2), px + s2, py, edge);
            VLine(g, px, py - s2, py - r - S(2), edge);
            VLine(g, px, py + r + S(2), py + s2, edge);

            using (Pen p = new Pen(c, 1f))
            {
                g.DrawLine(p, px, py - r, px + r, py);
                g.DrawLine(p, px + r, py, px, py + r);
                g.DrawLine(p, px, py + r, px - r, py);
                g.DrawLine(p, px - r, py, px, py - r);
            }

            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillRectangle(b, px - 1, py - 1, 2, 2);
            }
        }

        // 로켓 낙차 눈금 (중앙 아래로 1칸씩)
        private void DrawDropScale(Graphics g, int cx, int cy, Color c, Color dim)
        {
            int step = S(DROP_STEP);
            int yTop = cy + S(26);
            int yBot = yTop + (step * 4) + 1;

            VLine(g, cx, yTop, yBot, dim);

            for (int i = 1; i <= 4; i++)
            {
                int y = yTop + (step * i);
                bool major = (i % 2 == 0);
                int w = major ? S(12) : S(7);
                Color tickColor = major ? c : dim;

                HLine(g, cx - w, cx, y, tickColor);
                HLine(g, cx, cx + w, y, dim);
            }
        }

        // 5도 / 10도 피치 보조 눈금
        private void DrawPitchLadder(Graphics g, int cx, int cy, Color dim)
        {
            int step = S(46);
            int hook = S(5);

            for (int k = 1; k <= 2; k++)
            {
                int seg = (k == 1) ? S(58) : S(42);
                int gap = (k == 1) ? S(64) : S(72);

                int yUp = cy - (k * step);
                int yDown = cy + (k * step);

                HLine(g, cx - gap - seg, cx - gap, yUp, dim);
                HLine(g, cx + gap, cx + gap + seg, yUp, dim);
                HLine(g, cx - gap - seg, cx - gap, yDown, dim);
                HLine(g, cx + gap, cx + gap + seg, yDown, dim);

                VLine(g, cx - gap - seg, yUp, yUp + hook + 1, dim);
                VLine(g, cx + gap + seg, yUp, yUp + hook + 1, dim);
                VLine(g, cx - gap - seg, yDown - hook, yDown + 1, dim);
                VLine(g, cx + gap + seg, yDown - hook, yDown + 1, dim);
            }
        }

        // ---------------------------------------------------------------
        //  정리
        // ---------------------------------------------------------------
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isLeaving = true;

            if (keepTimer != null)
            {
                keepTimer.Stop();
                keepTimer.Dispose();
                keepTimer = null;
            }

            UnregisterAllHotkeys();

            if (tray != null)
            {
                tray.Visible = false;
                tray.Dispose();
                tray = null;
            }

            if (trayIconHandle != IntPtr.Zero)
            {
                Win32.DestroyIcon(trayIconHandle);
                trayIconHandle = IntPtr.Zero;
            }

            base.OnFormClosing(e);
        }
    }

    public static class HudLauncher
    {
        public static void Run()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(OnThreadException);

            try
            {
                Win32.SetProcessDPIAware();
            }
            catch
            {
            }

            HudForm form = new HudForm();
            Application.Run(form);
        }

        private static void OnThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            try
            {
                MessageBox.Show(
                    "HUD 실행 중 오류가 발생했습니다.\r\n\r\n" + e.Exception.Message,
                    "VFORGE 헬기 HUD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch
            {
            }
        }
    }
}
'@

try {
    # --- 한 번만 실행되게 (두 번 켜면 트레이 아이콘이 두 개 생깁니다) ---
    $mutex = $null
    $holdsMutex = $false
    $alreadyRunning = $false

    try {
        $mutex = New-Object -TypeName System.Threading.Mutex -ArgumentList $false, 'Local\VFORGE_Heli_HUD_Single'
        try {
            if ($mutex.WaitOne(0)) {
                $holdsMutex = $true
            }
            else {
                $alreadyRunning = $true
            }
        }
        catch [System.Threading.AbandonedMutexException] {
            $holdsMutex = $true
        }
    }
    catch {
        $mutex = $null
    }

    if ($alreadyRunning) {
        [System.Windows.Forms.MessageBox]::Show(
            "VFORGE 헬기 HUD 가 이미 실행 중입니다.`r`n`r`n화면 오른쪽 아래 트레이의 초록 십자 아이콘을 확인하세요.",
            'VFORGE 헬기 HUD',
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Information) | Out-Null
        exit 0
    }

    # --- C# 코드 컴파일 (최초 1회, 1~2초) ---
    if (-not ('VForgeHeliHud.HudLauncher' -as [type])) {
        Add-Type -TypeDefinition $script:VForgeHudCode -Language CSharp -ReferencedAssemblies 'System.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll'
    }

    # --- 실행 (여기서 대기합니다. 종료하면 이 창도 끝) ---
    [VForgeHeliHud.HudLauncher]::Run()
}
catch {
    $detail = $_.Exception.Message
    try {
        $logPath = Join-Path $env:TEMP 'VFORGE_Heli_HUD_error.log'
        ($_ | Out-String) | Out-File -FilePath $logPath -Encoding UTF8
    }
    catch {
    }
    try {
        [System.Windows.Forms.MessageBox]::Show(
            "HUD 를 시작하지 못했습니다.`r`n`r`n$detail`r`n`r`n같은 폴더에 VFORGE_Heli_HUD.ps1 파일이 있는지 확인해 주세요.",
            'VFORGE 헬기 HUD',
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Error) | Out-Null
    }
    catch {
    }
    exit 1
}
finally {
    if ($holdsMutex -and $mutex -ne $null) {
        try { $mutex.ReleaseMutex() } catch { }
    }
    if ($mutex -ne $null) {
        try { $mutex.Dispose() } catch { }
    }
}
