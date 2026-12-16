// =====================================================================
//  [160th_SOAR] 통합 인게임 오버레이  v1.3.0 (내부 빌드 2.9 기반)
//
//  v1.3.0 (2026-12-16)
//   · 모든 기체 프로필(리틀버드 로켓 · 하복)의 좌/우/위 조준선과 중심 링이
//     기체 기울기(roll)를 따라 제자리에서 회전합니다. (피치는 중심을 옮기지 않음)
//   · 로켓 · 기총 탄착 표시도 조준선 중심(ax, ay)을 축으로 roll 만큼 회전한 자리에 그립니다.
//     (RKT · MG · 30mm 라벨 글자는 읽기 쉽게 수평 유지 · roll = 0 이면 정자세)
//
//  v1.2.0 (2026-12-16)
//   · 리틀버드 미니건 X자 조준선도 기체 기울기(roll)를 따라 제자리에서 회전합니다.
//     (X 의 중심 = 기총 탄착점. Alt+4 기울기 연동이 꺼져 있거나 미인식이면 roll = 0 이라 정자세 유지)
//
//  v1.1.0 (2026-12-16)
//   · GitHub Releases 자동 업데이트 : 시작할 때 한 번 · 트레이 메뉴 [업데이트 확인] 에서
//     최신 태그(vX.Y.Z)를 조회하고, 새 버전이 있으면 설치 파일을 %TEMP% 에 받아
//     /S (무인) 로 설치한 뒤 스스로 다시 켭니다. 인터넷이 없으면 조용히 넘어갑니다.
//   · Ctrl+Alt+R 기울기 변화율 HUD : 다이얼만 0.1초 간격으로 읽어
//     각속도(°/s) · 각가속도(°/s²) · 피치 변화율을 숫자로 보여 줍니다. (기본 OFF)
//   · 배포 편의를 위해 프로그램 버전을 GitHub 태그와 맞춰 1.1.0 으로 표기합니다.
//     (안쪽 빌드 이력은 아래 v2.x 그대로입니다)
//
//  v2.0 (헬기 HUD 재작성)
//   · HUD 를 픽셀 단위 알파로 다시 그립니다 : 기울어진 선도 부드럽고,
//     모든 선에 어두운 테두리가 깔려 밝은 배경에서도 잘 보입니다.
//   · 모드 2 를 인게임 반사 조준기 모양(원형 레티클)으로 새로 만들었습니다.
//   · 기체 기울기 연동이 기본 ON · 약 30Hz · 모드 1/2 모두 적용됩니다.
//     (수평선 · 피치 사다리 · 롤 포인터 · 로켓 낙차 눈금이 기울기를 따라갑니다)
//   · Ctrl+Alt+방향키 영점 이동 · HUD 크기 80/100/120% · 설정 자동 저장
//   · 기울기 측정의 수평 근처 좌우 뒤집힘 버그 수정
//
//  - 창 1 : 헬기 조종 / 공격헬기 사격 HUD (클릭 통과 투명 창)
//  - 창 2 : L81 박격포 · SPH-2 자주포 MFD 계산 창 (반투명 · 드래그 이동)
//  - 트레이 아이콘 1개로 두 창을 함께 관리
//
//  v1.1 추가 (좌표 자동 입력 2종)
//   [1] 클립보드 자동 감지 : 인게임 좌표를 Ctrl+A → Ctrl+C 로 복사하면
//       MFD 가 즉시 읽어 포대 / 목표 / 착탄 칸에 자동 입력합니다.
//       (AddClipboardFormatListener + WM_CLIPBOARDUPDATE = 0x031D)
//   [2] 맵 2점 보정 + 커서 좌표 찍기 : [맵 보정](Alt+0) 으로 화면 픽셀과
//       게임 격자를 2점으로 맞춘 뒤, Alt+1 / Alt+2 / Alt+3 으로
//       마우스 커서 위치를 포대 / 목표 / 착탄에 바로 넣습니다.
//       (보정 전에는 Alt+1/2/3 이 클립보드 슬롯 선택 단축키로 동작)
//
//  v1.2 추가 (실험: 기체 기울기 연동 ON/OFF · 기본 OFF)
//   [3] Alt+4 로 켜면 화면 하단 인공수평선 다이얼(SPD 와 ALT 사이)만 작게 훑어서
//       수평선 막대의 롤(±45°) · 수직 오프셋(±35px)을 읽고, 모드 1 PFD 의
//       긴 수평선 · 윙 바 · 피치 사다리만 그 각도만큼 따라 기울입니다.
//       (롤 아크 · 중앙 십자 · LDG 착륙 박스는 화면 고정 · 110ms 간격 · EMA 0.35)
//       기본은 OFF 라서 v1.1 의 0렉 고정형 성능이 그대로 유지됩니다.
//
//  빌드 : Build_160th_SOAR_EXE.bat 을 한 번 실행
//         -> Windows 기본 내장 .NET Framework 4.x csc.exe 가
//            160th_SOAR_Overlay.exe 를 만듭니다. (설치 · 외부 라이브러리 없음)
//
//  [안전성] 이 프로그램은 게임 파일 · 메모리 · 패킷을 읽거나 쓰지 않습니다.
//  DLL 인젝션, 메모리 스캔, 키 후킹이 없고 화면 위에 뜨는
//  '계산기 + 보조선' 최상위 창일 뿐입니다. (클릭 · 시점 조작은 게임으로 통과)
//  다만 어떤 게임이든 외부 오버레이를 100% 보증할 수는 없으므로
//  클랜 규정과 게임 이용약관을 확인한 뒤 사용하세요.
//
//  v2.9 : X 조준선의 중심을 실제 탄착군 위치(기총 탄착점)로 이동 — 화면 중앙에는 작은 점만 남김
//  v2.8 : 리틀버드 미니건 프로필의 중앙 조준선을 X 로 (오른쪽 위 팔 빨간색 · 왼쪽 아래 팔 굵게)
//         하복 로켓 탄착 초기값을 조준기 정중앙으로 (커뮤니티 공략 반영)
//  v2.7 : 기체별 프로필 (리틀버드 미니건 / 리틀버드 로켓 / 하복) — 조준선 위치와 탄착 표시를 기체마다 저장
//         Alt+8 기체 전환 · Alt+9 조정 대상(조준선 전체 / 기총 탄착 / 로켓 탄착) · Ctrl+Alt+방향키 이동
//  v2.6 : 피치 튐 수정 — 삼각형 주변만 읽기(배경 밝기 제거) · 튄 값 버리기 · 적응형 스무딩 · 이동 폭 60%
//  v2.5 : 피치 · 기울기 약 60Hz 측정 (피치는 롤 인식과 분리 · 스무딩 축소)
//  v2.5 : 착륙 공 실시간화 — 고도 초당 30회 읽기 + 하강 속도로 숫자 사이를 이어 그림 (화면 갱신 약 60Hz)
//  v2.4 : 피치 연동(다이얼 양옆 삼각형) · 착륙 공(AGL 숫자를 읽어 지면까지 높이 표시)
//         Alt+6 피치 방향 반전 · Alt+7 착륙 공 켜기/끄기
//  v2.3 : 기울기 방향 기본값을 실제 게임 기준으로 뒤집음 · Alt+5 로 방향 반전
//  v2.2 : 기울기 인식 수정 — 로터 날개를 수평선으로 오인하던 문제.
//         다이얼 좌우의 짧은 선 두 개만 읽고, 수평선은 기체 기울기의 반대로 돌립니다.
//  v2.1 : 포병 창 상태 줄에 탄퍼짐(±m) 표시 — L81 50 MOA · SPH-2 10 MOA (시즌 3 커뮤니티 확인값)
//         시즌 3(0.3.0 · 0.31) 에서 L81 / SPH-2 탄도 변경은 확인되지 않아 탄도표는 그대로입니다.
//
//  탄도표 출처 : 커뮤니티 실측 탄도표 (wardogs-calculator, MIT)
//                L81 71쌍 · SPH-2 저각 59쌍 · SPH-2 고각 78쌍
// =====================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("160th_SOAR 오버레이")]
[assembly: AssemblyProduct("160th_SOAR Overlay")]
[assembly: AssemblyDescription("헬기 HUD · 박격포/자주포 계산 오버레이")]
[assembly: AssemblyCompany("160th_SOAR")]
[assembly: AssemblyVersion("1.3.0.0")]
[assembly: AssemblyFileVersion("1.3.0.0")]

namespace SoarOverlay
{
    // =================================================================
    //  1. Win32
    // =================================================================
    internal static class Win32
    {
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        internal static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        internal const int GWL_EXSTYLE = -20;
        internal const int WS_EX_TOPMOST = 0x00000008;

        // 실제로 TopMost 가 살아 있는지 확인 (매 주기 무조건 재고정하지 않기 위해)
        internal static bool IsTopMost(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero)
            {
                return false;
            }
            int ex;
            try
            {
                ex = (IntPtr.Size == 8)
                    ? (int)GetWindowLongPtr64(hWnd, GWL_EXSTYLE).ToInt64()
                    : GetWindowLong32(hWnd, GWL_EXSTYLE);
            }
            catch
            {
                return false;
            }
            return (ex & WS_EX_TOPMOST) != 0;
        }

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll")]
        internal static extern bool ReleaseCapture();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        internal static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        // --- v1.1 : 클립보드 감지 ---
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool AddClipboardFormatListener(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool RemoveClipboardFormatListener(IntPtr hWnd);

        internal const int WM_CLIPBOARDUPDATE = 0x031D;

        internal const int WM_HOTKEY = 0x0312;
        internal const int WM_NCLBUTTONDOWN = 0x00A1;
        internal const int HTCAPTION = 0x0002;

        internal const uint MOD_ALT = 0x0001;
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

        // --- v2.0 : 픽셀 단위 알파 HUD (UpdateLayeredWindow) ---
        [StructLayout(LayoutKind.Sequential)]
        internal struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct SIZE
        {
            public int CX;
            public int CY;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        internal struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct BITMAPINFOHEADER
        {
            public int biSize;
            public int biWidth;
            public int biHeight;
            public short biPlanes;
            public short biBitCount;
            public int biCompression;
            public int biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public int biClrUsed;
            public int biClrImportant;
        }

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
            IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        internal static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        internal static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll")]
        internal static extern bool DeleteDC(IntPtr hDC);

        [DllImport("gdi32.dll")]
        internal static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll")]
        internal static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll")]
        internal static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFOHEADER pbmi, uint usage,
            out IntPtr ppvBits, IntPtr hSection, uint offset);
    }

    // >>> TESTABLE:PURE
    // =================================================================
    //  2. 탄도표 (커뮤니티 실측값 · 선형 보간)
    // =================================================================
    internal sealed class ShellTable
    {
        internal readonly string Key;
        internal readonly string ShortName;
        internal readonly string ArcName;
        internal readonly int Min;
        internal readonly int Max;
        internal readonly int[] Dist;
        internal readonly int[] Mil;

        internal ShellTable(string key, string shortName, string arcName, int min, int max, int[] pairs)
        {
            Key = key;
            ShortName = shortName;
            ArcName = arcName;
            Min = min;
            Max = max;

            int n = pairs.Length / 2;
            Dist = new int[n];
            Mil = new int[n];
            for (int i = 0; i < n; i++)
            {
                Dist[i] = pairs[i * 2];
                Mil[i] = pairs[i * 2 + 1];
            }
        }

        internal int Count
        {
            get { return Dist.Length; }
        }
    }

    internal static class Ballistics
    {
        // 6400 mil 원 : 1도 = 17.7778 mil
        internal const double MilPerDeg = 6400.0 / 360.0;

        internal static readonly ShellTable T81 = new ShellTable(
            "l81", "L81", "고각 전용", 132, 684,
            new int[] {
                132,850, 140,840, 151,830, 163,820, 175,810, 187,800, 198,790, 208,780, 219,770, 229,760,
                239,750, 250,740, 260,730, 270,720, 280,710, 290,700, 300,690, 310,680, 319,670, 329,660,
                339,650, 348,640, 358,630, 367,620, 376,610, 385,600, 394,590, 403,580, 412,570, 420,560,
                429,550, 437,540, 446,530, 454,520, 462,510, 470,500, 478,490, 486,480, 494,470, 501,460,
                509,450, 516,440, 524,430, 531,420, 538,410, 545,400, 552,390, 559,380, 565,370, 572,360,
                578,350, 585,340, 591,330, 597,320, 603,310, 609,300, 615,290, 620,280, 626,270, 631,260,
                636,250, 641,240, 646,230, 651,220, 656,210, 661,200, 666,190, 670,180, 675,170, 680,160,
                684,150,
            });

        internal static readonly ShellTable TLow = new ShellTable(
            "low", "SPH-2 저각", "저각 Low Arc", 1181, 2629,
            new int[] {
                1181,20, 1232,30, 1283,40, 1334,50, 1384,60, 1433,70, 1482,80, 1529,90, 1576,100, 1622,110,
                1666,120, 1709,130, 1751,140, 1792,150, 1832,160, 1870,170, 1907,180, 1944,190, 1979,200, 2014,210,
                2046,220, 2079,230, 2110,240, 2139,250, 2168,260, 2196,270, 2223,280, 2249,290, 2273,300, 2296,310,
                2319,320, 2341,330, 2362,340, 2383,350, 2403,360, 2422,370, 2439,380, 2456,390, 2471,400, 2485,410,
                2499,420, 2513,430, 2526,440, 2538,450, 2550,460, 2561,470, 2570,480, 2579,490, 2586,500, 2593,510,
                2599,520, 2605,530, 2610,540, 2615,550, 2620,560, 2623,570, 2626,580, 2628,590, 2629,600,
            });

        internal static readonly ShellTable THigh = new ShellTable(
            "high", "SPH-2 고각", "고각 High Arc", 780, 2629,
            new int[] {
                780,1390, 825,1380, 869,1370, 913,1360, 956,1350, 999,1340, 1041,1330, 1083,1320, 1124,1310, 1165,1300,
                1205,1290, 1245,1280, 1285,1270, 1324,1260, 1363,1250, 1401,1240, 1438,1230, 1475,1220, 1512,1210, 1547,1200,
                1582,1190, 1616,1180, 1650,1170, 1684,1160, 1717,1150, 1750,1140, 1782,1130, 1813,1120, 1844,1110, 1875,1100,
                1905,1090, 1934,1080, 1963,1070, 1991,1060, 2019,1050, 2046,1040, 2072,1030, 2098,1020, 2123,1010, 2147,1000,
                2171,990, 2194,980, 2217,970, 2239,960, 2261,950, 2282,940, 2303,930, 2323,920, 2342,910, 2360,900,
                2378,890, 2395,880, 2412,870, 2429,860, 2444,850, 2460,840, 2474,830, 2488,820, 2501,810, 2513,800,
                2524,790, 2536,780, 2546,770, 2557,760, 2567,750, 2576,740, 2584,730, 2592,720, 2599,710, 2604,700,
                2609,690, 2613,680, 2617,670, 2621,660, 2624,650, 2626,640, 2628,630, 2629,620,
            });

        // 사거리(m) -> 고각(mil). 사거리 밖이면 NaN.
        internal static double Interp(ShellTable t, double d)
        {
            if (t == null)
            {
                return double.NaN;
            }
            if (double.IsNaN(d) || double.IsInfinity(d))
            {
                return double.NaN;
            }
            if (d < (double)t.Min || d > (double)t.Max)
            {
                return double.NaN;
            }

            int n = t.Dist.Length;
            if (n < 2)
            {
                return double.NaN;
            }

            int i = 0;
            while (i < n - 1 && d > (double)t.Dist[i + 1])
            {
                i++;
            }
            if (i > n - 2)
            {
                i = n - 2;
            }

            double d1 = (double)t.Dist[i];
            double m1 = (double)t.Mil[i];
            double d2 = (double)t.Dist[i + 1];
            double m2 = (double)t.Mil[i + 1];

            if (d == d1)
            {
                return m1;
            }
            if (d == d2)
            {
                return m2;
            }
            if (d2 == d1)
            {
                return m1;
            }
            return m1 + (d - d1) * (m2 - m1) / (d2 - d1);
        }

        // 탄퍼짐 (시즌 3 커뮤니티 확인값) : L81 50 MOA · SPH-2 10 MOA
        //   ±m = 거리 × tan(MOA/60°)  →  L81 200m ±2.9 / 685m ±10.0 · SPH-2 1000m ±2.9 / 2660m ±7.7
        internal const double MoaL81 = 50.0;
        internal const double MoaSph = 10.0;

        internal static double Spread(double dist, double moa)
        {
            return dist * Math.Tan(moa / 60.0 * Math.PI / 180.0);
        }

        internal static string SpreadText(double dist, double moa)
        {
            double s = Spread(dist, moa);
            string v = (s < 9.95)
                ? s.ToString("0.0", CultureInfo.InvariantCulture)
                : ((int)Math.Round(s)).ToString(CultureInfo.InvariantCulture);
            return "탄퍼짐 ±" + v + "m";
        }

        internal static double Norm360(double a)
        {
            a = a % 360.0;
            if (a < 0.0)
            {
                a += 360.0;
            }
            return a;
        }

        internal static double Norm180(double a)
        {
            return ((a + 180.0) % 360.0 + 360.0) % 360.0 - 180.0;
        }

        internal static string Pad3(double deg)
        {
            int v = (int)Math.Round(deg);
            v = ((v % 360) + 360) % 360;
            return v.ToString("000", CultureInfo.InvariantCulture);
        }

        internal static string Fmt0(double v)
        {
            return ((int)Math.Round(v)).ToString("#,0", CultureInfo.InvariantCulture);
        }

        internal static string Sgn(double v, int digits, string unit)
        {
            double r = Math.Round(v, digits);
            string body = (digits > 0)
                ? r.ToString("0." + new string('0', digits), CultureInfo.InvariantCulture)
                : ((int)Math.Round(v)).ToString(CultureInfo.InvariantCulture);
            string sign = (r > 0.0) ? "+" : "";
            return sign + body + unit;
        }
    }

    // =================================================================
    //  2-1. 좌표 파서 · 맵 2점 보정 계산 (순수 함수 · 단위 테스트 대상)
    //       창 / Win32 에 전혀 의존하지 않으므로 따로 떼어내 검증할 수 있습니다.
    // =================================================================
    internal static class CoordParser
    {
        // 인게임 채팅에 찍히는 좌표 문자열을 (x, y) 로 바꿉니다.
        //   "x95.26, y60.11"  / "x 95.26 y 60.11"  / "y59.68 x94.97"  → 라벨이 있으면 순서 무관
        //   "95.26, 60.11"                                          → 라벨 없는 두 실수 쌍
        //   숫자 하나만 복사한 경우는 false (오작동 방지)
        internal static bool TryParse(string raw, out double x, out double y)
        {
            x = 0.0;
            y = 0.0;
            if (raw == null)
            {
                return false;
            }
            string s = Normalize(raw);
            if (s.Length == 0)
            {
                return false;
            }

            bool hasX = false;
            bool hasY = false;
            double lx = 0.0;
            double ly = 0.0;
            string rest = StripLabels(s, ref hasX, ref lx, ref hasY, ref ly);
            List<double> nums = Numbers(rest);

            if (hasX && hasY)
            {
                x = lx;
                y = ly;
                return true;
            }
            if (hasX)
            {
                if (nums.Count != 1)
                {
                    return false;
                }
                x = lx;
                y = nums[0];
                return true;
            }
            if (hasY)
            {
                if (nums.Count != 1)
                {
                    return false;
                }
                y = ly;
                x = nums[0];
                return true;
            }
            if (nums.Count != 2)
            {
                return false;
            }
            x = nums[0];
            y = nums[1];
            return true;
        }

        // 전각 문자 · 유니코드 마이너스 · 여러 구분자를 일반 문자로 바꿉니다.
        private static string Normalize(string raw)
        {
            StringBuilder sb = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                if (c == '\uFF0C')
                {
                    c = ',';
                }
                else if (c == '\uFF0E' || c == '\u3002')
                {
                    c = '.';
                }
                else if (c == '\uFF1A')
                {
                    c = ':';
                }
                else if (c == '\uFF0D' || c == '\u2212' || c == '\u2013')
                {
                    c = '-';
                }
                else if (c == '\u3000' || c == '\u00A0' || c == '\r' || c == '\n' || c == '\t')
                {
                    c = ' ';
                }
                sb.Append(c);
            }
            return sb.ToString().Trim();
        }

        private static bool IsWordChar(char c)
        {
            if (c >= '0' && c <= '9')
            {
                return true;
            }
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
            {
                return true;
            }
            return false;
        }

        // 'x' / 'y' 라벨과 그 뒤 숫자를 찾아 공백으로 가린 나머지 문자열을 돌려줍니다.
        private static string StripLabels(string s, ref bool hasX, ref double xv, ref bool hasY, ref double yv)
        {
            char[] buf = s.ToCharArray();
            int i = 0;
            while (i < buf.Length)
            {
                char c = buf[i];
                char lower = (c >= 'A' && c <= 'Z') ? (char)(c + 32) : c;
                if (lower != 'x' && lower != 'y')
                {
                    i++;
                    continue;
                }
                // 단어 중간의 x/y (예: "taxi", "0x1F") 는 라벨로 보지 않습니다.
                if (i > 0 && IsWordChar(buf[i - 1]))
                {
                    i++;
                    continue;
                }

                int j = i + 1;
                while (j < buf.Length)
                {
                    char d = buf[j];
                    if (d == ' ' || d == ':' || d == '=' || d == '\'' || d == '"' || d == '(')
                    {
                        j++;
                        continue;
                    }
                    break;
                }

                double v;
                int end;
                if (!NumberAt(s, j, out v, out end))
                {
                    i++;
                    continue;
                }

                if (lower == 'x')
                {
                    hasX = true;
                    xv = v;
                }
                else
                {
                    hasY = true;
                    yv = v;
                }

                for (int k = i; k < end; k++)
                {
                    buf[k] = ' ';
                }
                i = end;
            }
            return new string(buf);
        }

        // 문자열 s 의 pos 위치에서 실수 하나를 읽습니다.
        private static bool NumberAt(string s, int pos, out double value, out int end)
        {
            value = 0.0;
            end = pos;
            if (s == null || pos < 0 || pos >= s.Length)
            {
                return false;
            }

            int i = pos;
            int sign = 1;
            if (s[i] == '-' || s[i] == '+')
            {
                if (s[i] == '-')
                {
                    sign = -1;
                }
                i++;
            }

            StringBuilder sb = new StringBuilder();
            bool hasDot = false;
            int digits = 0;
            while (i < s.Length)
            {
                char c = s[i];
                if (c >= '0' && c <= '9')
                {
                    sb.Append(c);
                    i++;
                    digits++;
                    continue;
                }
                if (c == '.' && !hasDot)
                {
                    sb.Append(c);
                    hasDot = true;
                    i++;
                    continue;
                }
                if (c == ',' && !hasDot)
                {
                    // 쉼표는 '뒤에 숫자가 바로 이어질 때'만 소수점으로 봅니다.
                    if (i + 1 < s.Length && s[i + 1] >= '0' && s[i + 1] <= '9')
                    {
                        sb.Append('.');
                        hasDot = true;
                        i++;
                        continue;
                    }
                }
                break;
            }

            if (digits == 0)
            {
                return false;
            }

            double v;
            if (!double.TryParse(sb.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
            {
                return false;
            }
            value = (sign < 0) ? -v : v;
            end = i;
            return true;
        }

        // 남은 문자열에서 실수만 순서대로 뽑습니다.
        private static List<double> Numbers(string s)
        {
            List<double> list = new List<double>();
            if (s == null || s.Length == 0)
            {
                return list;
            }

            // 공백에 붙은 쉼표는 구분자로 처리합니다. ("95.26, 60.11")
            char[] buf = s.ToCharArray();
            for (int i = 0; i < buf.Length; i++)
            {
                if (buf[i] != ',')
                {
                    continue;
                }
                bool leftSpace = (i == 0) || buf[i - 1] == ' ';
                bool rightSpace = (i == buf.Length - 1) || buf[i + 1] == ' ';
                if (leftSpace || rightSpace)
                {
                    buf[i] = ' ';
                }
            }

            string t = new string(buf);
            int k = 0;
            while (k < t.Length)
            {
                if (!IsNumberStart(t, k))
                {
                    k++;
                    continue;
                }
                double v;
                int end;
                if (!NumberAt(t, k, out v, out end))
                {
                    k++;
                    continue;
                }
                list.Add(v);
                k = end;
            }
            return list;
        }

        private static bool IsNumberStart(string s, int i)
        {
            if (i < 0 || i >= s.Length)
            {
                return false;
            }
            char c = s[i];
            if (c >= '0' && c <= '9')
            {
                return true;
            }
            if (c == '.' && i + 1 < s.Length && s[i + 1] >= '0' && s[i + 1] <= '9')
            {
                return true;
            }
            if ((c == '-' || c == '+') && i + 1 < s.Length)
            {
                char d = s[i + 1];
                if (d >= '0' && d <= '9')
                {
                    return true;
                }
                if (d == '.' && i + 2 < s.Length && s[i + 2] >= '0' && s[i + 2] <= '9')
                {
                    return true;
                }
            }
            return false;
        }
    }

    // 화면 픽셀(px, py) 과 게임 격자(gx, gy) 를 2점으로 이어 주는 선형 보정.
    internal sealed class MapCalibration
    {
        internal bool Done;
        internal double Gx1;
        internal double Gy1;
        internal double Px1;
        internal double Py1;
        internal double Sx;
        internal double Sy;

        // 1점 · 2점을 받아 배율을 계산합니다. 두 점의 가로·세로 위치가 같으면 실패.
        internal bool Solve(double gx1, double gy1, double px1, double py1,
                            double gx2, double gy2, double px2, double py2)
        {
            double dx = px2 - px1;
            double dy = py2 - py1;
            if (Math.Abs(dx) < 0.5 || Math.Abs(dy) < 0.5)
            {
                return false;
            }

            double sx = (gx2 - gx1) / dx;
            double sy = (gy2 - gy1) / dy;
            if (!IsFinite(sx) || !IsFinite(sy))
            {
                return false;
            }
            if (Math.Abs(sx) < 1e-9 || Math.Abs(sy) < 1e-9)
            {
                return false;
            }

            Gx1 = gx1;
            Gy1 = gy1;
            Px1 = px1;
            Py1 = py1;
            Sx = sx;
            Sy = sy;
            Done = true;
            return true;
        }

        internal void Clear()
        {
            Done = false;
            Sx = 0.0;
            Sy = 0.0;
        }

        internal double GridX(double px)
        {
            return Gx1 + (px - Px1) * Sx;
        }

        internal double GridY(double py)
        {
            return Gy1 + (py - Py1) * Sy;
        }

        internal string ScaleText()
        {
            return "1px = " + Math.Abs(Sx).ToString("0.0000", CultureInfo.InvariantCulture)
                + " , " + Math.Abs(Sy).ToString("0.0000", CultureInfo.InvariantCulture) + " 칸";
        }

        private static bool IsFinite(double v)
        {
            return !double.IsNaN(v) && !double.IsInfinity(v);
        }
    }
    // 클립보드 자동 입력이 들어갈 칸
    internal enum CopySlot
    {
        Auto = 0,
        Gun = 1,
        Tgt = 2,
        Hit = 3
    }

    // 자동순환 슬롯 결정 (UI 없이 검증할 수 있게 순수 함수로 분리)
    internal static class SlotCycle
    {
        // 첫 번째 복사 → 포대, 두 번째 부터 → 목표
        internal static CopySlot Next(CopySlot slot, ref bool autoDone)
        {
            if (slot != CopySlot.Auto)
            {
                return slot;
            }
            CopySlot t = autoDone ? CopySlot.Tgt : CopySlot.Gun;
            autoDone = true;
            return t;
        }
    }

    // =================================================================
    //  3. 포병 계산식
    // =================================================================
    internal sealed class ArtySolution
    {
        internal double Dist;
        internal double Bearing;
        internal bool HasBearing;

        internal double MilL81 = double.NaN;
        internal double MilLow = double.NaN;
        internal double MilHigh = double.NaN;

        internal double AimX = double.NaN;
        internal double AimY = double.NaN;
        internal bool HasAim;

        internal double DB;
        internal double DDist;
    }

    internal static class ArtyMath
    {
        internal static bool IsNum(double v)
        {
            return !double.IsNaN(v) && !double.IsInfinity(v);
        }

        private static ArtySolution Build(double dist, double bearing, bool hasBearing, double aimX, double aimY, bool hasAim)
        {
            ArtySolution s = new ArtySolution();
            s.Dist = dist;
            s.Bearing = Ballistics.Norm360(bearing);
            s.HasBearing = hasBearing;
            s.AimX = aimX;
            s.AimY = aimY;
            s.HasAim = hasAim;
            s.MilL81 = Ballistics.Interp(Ballistics.T81, dist);
            s.MilLow = Ballistics.Interp(Ballistics.TLow, dist);
            s.MilHigh = Ballistics.Interp(Ballistics.THigh, dist);
            return s;
        }

        // 1 격자 = 100 m · 거리 = 100 * sqrt(dX^2 + dY^2) · 방위 = atan2(dX, dY)
        internal static ArtySolution FromGrid(double gunX, double gunY, double tgtX, double tgtY)
        {
            double dx = tgtX - gunX;
            double dy = tgtY - gunY;
            double grid = Math.Sqrt(dx * dx + dy * dy);
            double dist = grid * 100.0;
            double bearing = (grid == 0.0) ? 0.0 : (Math.Atan2(dx, dy) * 180.0 / Math.PI);
            return Build(dist, bearing, true, tgtX, tgtY, true);
        }

        internal static ArtySolution FromRange(double dist, double bearing, bool hasBearing)
        {
            return Build(dist, hasBearing ? bearing : 0.0, hasBearing, double.NaN, double.NaN, false);
        }

        // 다음 조준점 = 2 * 목표 - 착탄 (한 번의 착탄으로 오차 상쇄)
        internal static ArtySolution Mirror(ArtySolution baseSol, double gunX, double gunY, double tgtX, double tgtY, double hitX, double hitY)
        {
            double ax = 2.0 * tgtX - hitX;
            double ay = 2.0 * tgtY - hitY;
            ArtySolution s = FromGrid(gunX, gunY, ax, ay);
            if (baseSol != null)
            {
                s.DB = Ballistics.Norm180(s.Bearing - baseSol.Bearing);
                s.DDist = s.Dist - baseSol.Dist;
            }
            return s;
        }
    }

    // >>> TESTABLE:GYRO
    // =================================================================
    //  3-B. 화면 하단 인공수평선 다이얼 → 롤(Roll) · 피치(Pitch) 추정
    //       v1.2 [실험: 기체 기울기 연동] 의 계산 부분 (순수 함수)
    //   * GDI · 화면 캡처를 쓰지 않습니다. 픽셀 배열만 받아 계산합니다.
    //   * C# 5 (csc /langversion:5) 문법만 사용합니다.
    // =================================================================
    internal sealed class GyroAnalyzer
    {
        // 다이얼 영역 : 주 모니터 대비 비율 (1920×1080 이면 x 874~1047 · y 891~1021)
        internal const double RegionX0 = 0.455;
        internal const double RegionX1 = 0.545;
        internal const double RegionY0 = 0.825;
        internal const double RegionY1 = 0.945;

        // 다이얼 중심 : 영역 안 세로 비율(실측 0.415) · 분석 반경 · 세로 띠
        // v2.2 : 다이얼에서 기울기를 나타내는 것은 아이콘 좌우의 '짧은 선 두 개' 뿐입니다.
        //        (가운데 헬기 아이콘의 로터 날개는 계속 돌아가므로 읽으면 안 됩니다)
        //        짧은 선은 다이얼 중심을 축으로 도는 고리 구간(반지름 44~59px @1080p)에만 있습니다.
        internal const double CenterYRatio = 0.425;     // 다이얼 중심 (영역 높이 대비)
        internal const double HubYRatio = 0.349;        // 로터 축 위치 (영역 높이 대비)
        internal const double RingInner = 0.254;        // 고리 안쪽 반지름 (영역 폭 대비)
        internal const double RingOuter = 0.341;        // 고리 바깥 반지름 — 바로 밖은 좌우 아크
        internal const double HubRadius = 0.243;        // 로터 날개가 닿는 범위 (제외)
        internal const int MaxPoints = 350;             // 이보다 많으면 밝은 배경(눈·하늘)이 섞인 것
        internal const int MaxOffset = 4;               // 선이 중심에서 이보다 벗어나면 다른 물체

        internal const int BandT = 12;              // 수평선에서 ±12px 안쪽 점만 사용
        internal const double MaxRoll = 45.0;       // 롤 클램프 (±45°)
        internal const int MaxPitchPx = 35;         // 피치 오프셋 클램프 (±35px)
        internal const double Alpha = 0.40;         // EMA 저역통과 (v2.0 : 30Hz 측정 기준)
        internal const double RepaintRoll = 0.8;    // 이만큼 변해야 다시 그림 (도)
        internal const double RepaintPitch = 1.5;   // 이만큼 변해야 다시 그림 (px)
        internal const int MinPoints = 24;          // 표본이 이보다 적으면 실패
        internal const int MinInliers = 16;         // 선 위에 올라온 점 최소 개수
        internal const double LockWindow = 12.0;    // 잠긴 뒤 탐색 범위 (±도)
        internal const double MaxJump = 25.0;       // 한 프레임에 이보다 크게 튀면 무시 (도)

        private int[] dxs = new int[256];
        private int[] dys = new int[256];
        private double[] scores = new double[256];
        private int[] bins = new int[2 * BandT + 1];

        // 픽셀(ARGB) 배열에서 '좌우 짧은 선' 이 있을 수 있는 고리 구간의 흰색 점만 모읍니다.
        private int Gather(int[] argb, int w, int h)
        {
            double cx = w * 0.5;
            double cy = h * CenterYRatio;
            double hy = h * HubYRatio;
            double r0 = RingInner * w;
            double r1 = RingOuter * w;
            double rh = HubRadius * w;
            double r0s = r0 * r0;
            double r1s = r1 * r1;
            double rhs = rh * rh;
            double ymax = r1 * 0.75;            // 롤 ±45° 까지만
            int icx = (int)Math.Round(cx);
            int icy = (int)Math.Round(cy);
            int n = 0;

            for (int y = 0; y < h; y++)
            {
                double dy = y - cy;
                if (dy > ymax || dy < -ymax)
                {
                    continue;
                }
                double hdy = y - hy;
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    double dx = x - cx;
                    double d2 = dx * dx + dy * dy;
                    if (d2 < r0s || d2 > r1s)
                    {
                        continue;                       // 고리 밖 (안쪽 = 아이콘 · 바깥 = 아크)
                    }
                    if (dx * dx + hdy * hdy <= rhs)
                    {
                        continue;                       // 로터 날개가 닿는 범위
                    }
                    int p = argb[row + x];
                    int r = (p >> 16) & 0xFF;
                    int g = (p >> 8) & 0xFF;
                    int b = p & 0xFF;
                    int mx = r;
                    if (g > mx) { mx = g; }
                    if (b > mx) { mx = b; }
                    int mn = r;
                    if (g < mn) { mn = g; }
                    if (b < mn) { mn = b; }
                    if (mx - mn > 60)
                    {
                        continue;                       // 색이 있는 픽셀은 제외
                    }
                    if ((r * 299 + g * 587 + b * 114) / 1000 < 155)
                    {
                        continue;                       // 어두운 배경
                    }
                    if (n >= dxs.Length)
                    {
                        int cap = dxs.Length * 2;
                        int[] a1 = new int[cap];
                        int[] a2 = new int[cap];
                        Array.Copy(dxs, a1, n);
                        Array.Copy(dys, a2, n);
                        dxs = a1;
                        dys = a2;
                    }
                    dxs[n] = x - icx;
                    dys[n] = y - icy;
                    n++;
                }
            }
            return n;
        }

        // 주어진 각도에서 점들을 수선 방향(t)으로 투영해 히스토그램을 만들고
        // 몰려 있는 정도(제곱합)를 돌려줍니다. 수평선이 가장 촘촘히 모이는 각도가 롤입니다.
        private double Score(int n, double sin, double cos, out int peak, out int maxCnt)
        {
            for (int i = 0; i < bins.Length; i++)
            {
                bins[i] = 0;
            }
            for (int i = 0; i < n; i++)
            {
                double t = dxs[i] * sin + dys[i] * cos;
                int b = (int)Math.Round(t);
                if (b > BandT || b < -BandT)
                {
                    continue;
                }
                bins[b + BandT]++;
            }
            double s = 0.0;
            peak = 0;
            maxCnt = 0;
            for (int i = 0; i < bins.Length; i++)
            {
                int c = bins[i];
                s += (double)c * c;
                if (c > maxCnt)
                {
                    maxCnt = c;
                    peak = i - BandT;
                }
            }
            return s;
        }

        // [lo,hi] 범위에서 가장 곧은 선을 찾습니다.
        //   0.5° 간격 탐색 → 포물선 보간 → 선 위 점들로 최소자승 보정
        private bool Search(int n, double lo, double hi, out double angle, out int inliers, out double pitch)
        {
            angle = 0.0;
            inliers = 0;
            pitch = 0.0;
            int steps = (int)Math.Round((hi - lo) / 0.5) + 1;
            if (steps < 1 || steps > scores.Length)
            {
                return false;
            }

            int bestIdx = 0;
            double bestScore = -1.0;
            int pk;
            int mc;
            for (int i = 0; i < steps; i++)
            {
                double th = lo + i * 0.5;
                double rad = th * Math.PI / 180.0;
                double s = Score(n, Math.Sin(rad), Math.Cos(rad), out pk, out mc);
                scores[i] = s;
                if (s > bestScore)
                {
                    bestScore = s;
                    bestIdx = i;
                }
            }

            double bestTh = lo + bestIdx * 0.5;
            if (bestIdx > 0 && bestIdx < steps - 1)
            {
                double y0 = scores[bestIdx - 1];
                double y1 = scores[bestIdx];
                double y2 = scores[bestIdx + 1];
                double den = y0 - 2.0 * y1 + y2;
                if (den < -1e-9)
                {
                    double off = 0.5 * (y0 - y2) / den;
                    if (off > -1.0 && off < 1.0)
                    {
                        bestTh = lo + (bestIdx + off) * 0.5;
                    }
                }
            }

            double rad2 = bestTh * Math.PI / 180.0;
            double sn = Math.Sin(rad2);
            double cs = Math.Cos(rad2);
            Score(n, sn, cs, out pk, out mc);
            if (mc < MinInliers)
            {
                return false;
            }

            // 선 위에 올라온 점들만 남겨 각도를 한 번 더 다듬습니다.
            if (pk > MaxOffset || pk < -MaxOffset)
            {
                return false;                           // 중심을 지나지 않는 선 = 짧은 선이 아님
            }
            double sx = 0.0, sy = 0.0, sxx = 0.0, sxy = 0.0;
            int inl = 0;
            int inlL = 0;
            int inlR = 0;
            for (int i = 0; i < n; i++)
            {
                double t = dxs[i] * sn + dys[i] * cs;
                if (Math.Abs(t - pk) > 2.0)
                {
                    continue;
                }
                double x = dxs[i];
                double y = dys[i];
                sx += x; sy += y; sxx += x * x; sxy += x * y;
                inl++;
                if (x < 0.0) { inlL++; } else { inlR++; }
            }
            if (inl < MinInliers || inlL < 5 || inlR < 5)
            {
                return false;                           // 왼쪽 · 오른쪽 선이 둘 다 보여야 합니다
            }
            double dxx = inl * sxx - sx * sx;
            if (dxx > 1e-6)
            {
                double slope = (inl * sxy - sx * sy) / dxx;
                // v2.0 수정 : 화면 y 는 아래로 증가하므로 부호를 뒤집어야 탐색 각도와 같은 방향입니다.
                //            (예전에는 ±3° 안쪽에서 좌우가 뒤집혀 수평 근처에서 떨렸습니다)
                double fit = -Math.Atan(slope) * 180.0 / Math.PI;
                if (Math.Abs(fit - bestTh) <= 6.0)
                {
                    bestTh = fit;
                }
            }
            if (bestTh > MaxRoll) { bestTh = MaxRoll; }
            if (bestTh < -MaxRoll) { bestTh = -MaxRoll; }

            // 피치 : 같은 방향으로 놓인 막대(굵은 선 2개)의 평균 위치.
            //        한 줄만 골라 쓰면 프레임마다 튀어서, 강한 줄들을 모두 평균합니다.
            double wsum = 0.0, tsum = 0.0;
            int cut = mc / 2;
            for (int i = 0; i < bins.Length; i++)
            {
                int c = bins[i];
                if (c <= 0 || c < cut)
                {
                    continue;
                }
                tsum += (double)(i - BandT) * c;
                wsum += c;
            }

            angle = bestTh;
            inliers = inl;
            pitch = (wsum > 0.0) ? (tsum / wsum) : (double)pk;
            return true;
        }

        // v2.4 : 피치 = 다이얼 양옆 삼각형의 높이. 세로 눈금 한 칸을 10° 로 봅니다.
        internal const double TickRatio = 0.1318;   // 눈금 한 칸 = 영역 높이의 13.2% (17px @1080p)
        internal const double DegPerTick = 10.0;

        private static bool IsWhite(int p)
        {
            int r = (p >> 16) & 0xFF;
            int g = (p >> 8) & 0xFF;
            int b = p & 0xFF;
            int mx = Math.Max(r, Math.Max(g, b));
            int mn = Math.Min(r, Math.Min(g, b));
            return (mx - mn <= 60) && ((r * 299 + g * 587 + b * 114) / 1000 >= 155);
        }

        private static int Lum(int p)
        {
            return (((p >> 16) & 0xFF) * 299 + ((p >> 8) & 0xFF) * 587 + (p & 0xFF) * 114) / 1000;
        }

        // 대략 위치 c 주변 ±6px 창에서, 창 밖 배경 밝기를 뺀 가중 무게중심을 구합니다.
        private static double Refine(int[] argb, int w, int x0, int x1, int y0, int y1, double c, double k)
        {
            int half = (int)Math.Round(6.0 * k);
            int a = Math.Max(y0, (int)Math.Round(c) - half);
            int b = Math.Min(y1 - 1, (int)Math.Round(c) + half);

            // 배경 : 창 바로 위아래 4줄씩의 평균 밝기
            double bg = 0.0;
            int bn = 0;
            for (int y = Math.Max(y0, a - 4); y < a; y++)
            {
                for (int x = x0; x <= x1; x++) { bg += Lum(argb[y * w + x]); bn++; }
            }
            for (int y = b + 1; y <= Math.Min(y1 - 1, b + 4); y++)
            {
                for (int x = x0; x <= x1; x++) { bg += Lum(argb[y * w + x]); bn++; }
            }
            bg = (bn > 0) ? (bg / bn) : 120.0;
            double floor = bg + 30.0;

            double sw = 0.0, sy = 0.0;
            for (int y = a; y <= b; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    double wt = Lum(argb[y * w + x]) - floor;
                    if (wt > 0.0)
                    {
                        sw += wt;
                        sy += wt * y;
                    }
                }
            }
            return (sw > 0.0) ? (sy / sw) : c;
        }

        // 삼각형이 다이얼 중심에서 얼마나 아래(+)/위(-)에 있는지 (px). 양쪽이 다 보여야 true.
        internal bool MeasurePitch(int[] argb, int w, int h, out double dy)
        {
            dy = 0.0;
            if (argb == null || w < 40 || h < 30 || argb.Length < w * h)
            {
                return false;
            }
            int lx0 = (int)Math.Round(w * 0.012);
            int lx1 = (int)Math.Round(w * 0.052);
            int rx0 = (int)Math.Round(w * 0.957);
            int rx1 = Math.Min(w - 1, (int)Math.Round(w * 0.992));
            int y0 = (int)(h * 0.03);
            int y1 = (int)(h * 0.85);
            double k = w / 173.0;
            double minCnt = 6.0 * k * k;
            double maxCnt = 70.0 * k * k;

            // 1) 흰 점만으로 삼각형의 대략 위치를 찾습니다.
            double ls = 0.0, rs = 0.0;
            int lc = 0, rc = 0;
            for (int y = y0; y < y1; y++)
            {
                int row = y * w;
                for (int x = lx0; x <= lx1; x++)
                {
                    if (IsWhite(argb[row + x])) { ls += y; lc++; }
                }
                for (int x = rx0; x <= rx1; x++)
                {
                    if (IsWhite(argb[row + x])) { rs += y; rc++; }
                }
            }
            if (lc < minCnt || rc < minCnt || lc > maxCnt || rc > maxCnt)
            {
                return false;
            }
            // 2) 그 주변(±6px)만 다시 보고, 배경 밝기를 뺀 가중 무게중심으로 픽셀 사이 값을 구합니다.
            //    (v2.6 : 예전에는 띠 전체의 배경 밝기까지 섞여 값이 크게 튀었습니다)
            double ly = Refine(argb, w, lx0, lx1, y0, y1, ls / lc, k);
            double ry = Refine(argb, w, rx0, rx1, y0, y1, rs / rc, k);
            if (Math.Abs(ly - ry) > 3.0 * k)
            {
                return false;
            }
            dy = (ly + ry) * 0.5 + 0.5 - h * CenterYRatio;
            return true;
        }

        // 픽셀에서 롤(도) · 피치(px) 를 뽑습니다.
        //   prevRoll / locked : 직전 값이 있으면 그 주변만 탐색(연속성 유지)
        //   반환값 : 유효한 선을 찾았으면 true
        internal bool Analyze(int[] argb, int w, int h, double prevRoll, bool locked,
            out double roll, out double pitch, out int inliers)
        {
            roll = 0.0;
            pitch = 0.0;
            inliers = 0;
            if (argb == null || w < 40 || h < 30 || argb.Length < w * h)
            {
                return false;
            }

            int n = Gather(argb, w, h);
            if (n < MinPoints || n > MaxPoints)
            {
                return false;
            }

            double lo = -MaxRoll;
            double hi = MaxRoll;
            if (locked)
            {
                lo = prevRoll - LockWindow;
                hi = prevRoll + LockWindow;
                if (lo < -MaxRoll) { lo = -MaxRoll; }
                if (hi > MaxRoll) { hi = MaxRoll; }
            }

            double bestTh;
            int bestInl;
            double bestPitch;
            bool found = Search(n, lo, hi, out bestTh, out bestInl, out bestPitch);
            if (!found && locked)
            {
                // 창 안에서 못 찾았으면 이번 프레임만 전체 탐색
                found = Search(n, -MaxRoll, MaxRoll, out bestTh, out bestInl, out bestPitch);
            }
            if (!found)
            {
                return false;
            }
            // 직전 값에서 한 프레임에 25° 넘게 튀면 오인식으로 보고 버립니다 (화면은 직전 값 유지)
            if (locked && Math.Abs(bestTh - prevRoll) > MaxJump)
            {
                return false;
            }

            roll = bestTh;
            pitch = bestPitch;
            inliers = bestInl;
            return true;
        }
    }
    // =================================================================
    //  3-C. 고도(AGL) 숫자 읽기 (순수 함수)
    //    ALT 아래 "AGL  nn" 의 숫자 부분만 작게 떠서 읽습니다.
    //    글자를 세로줄 단위로 잘라 8x12 격자로 맞춘 뒤 견본과 비교합니다.
    //    견본 0~4 · 6~8 은 실제 게임 화면에서 뽑았고, 5 와 9 는 같은 글꼴 모양으로 만든 것입니다.
    // =================================================================
    internal static class AltReader
    {
        // 숫자 영역 : 주 모니터 대비 비율 (1920x1080 이면 x 1087~1132 · y 920~940)
        internal const double RegionX0 = 0.5661;
        internal const double RegionX1 = 0.5896;
        internal const double RegionY0 = 0.8519;
        internal const double RegionY1 = 0.8704;

        private const int GW = 8;
        private const int GH = 12;
        private const double MinScore = 0.60;

        private static readonly string[][] Raw = new string[][]
        {
            // 0
            new string[] { "00799830", "07200272", "73100137", "92000029", "92000029", "92000029", "92000029", "92000029", "92000029", "73100137", "07200272", "00799710" },
            // 1
            new string[] { "00299999", "99700799", "22200799", "00000799", "00000799", "00000799", "00000799", "00000799", "00000799", "00000799", "00000799", "00000799" },
            // 2
            new string[] { "99999200", "92009970", "21002770", "00000770", "00007870", "00009630", "00144100", "02490000", "27870000", "97500000", "92000000", "99999999" },
            // 3
            new string[] { "99999999", "00000799", "00007872", "00279420", "00299750", "00144884", "00000369", "00000029", "21000029", "94200249", "99700799", "07999970" },
            // 4
            new string[] { "00044000", "00794000", "00761000", "04840000", "06410250", "07200270", "44100270", "94222472", "77777787", "00000270", "00000270", "00000270" },
            // 5
            new string[] { "99999999", "99000000", "99000000", "99000000", "99099900", "99999990", "99400499", "00000049", "40000049", "94000049", "99900999", "09999990" },
            // 6
            new string[] { "07999970", "99700799", "94200249", "92000012", "92277750", "96444884", "96300369", "92000029", "92000029", "94200249", "99700799", "07999970" },
            // 7
            new string[] { "99999999", "00000029", "00000579", "00000772", "00000770", "00004870", "00009630", "00009200", "00127200", "00290000", "00290000", "07990000" },
            // 8
            new string[] { "07999970", "99700799", "94200249", "92000029", "26500579", "07844884", "48844444", "97500029", "92000029", "94200029", "99700029", "07999970" },
            // 9
            new string[] { "07999970", "99700799", "94200249", "92000029", "92000029", "96300369", "48844469", "05777229", "21000029", "94200249", "99700799", "07999970" },
        };

        private static double[][] tmpl;

        private static void Init()
        {
            if (tmpl != null)
            {
                return;
            }
            double[][] t = new double[10][];
            for (int d = 0; d < 10; d++)
            {
                t[d] = new double[GW * GH];
                for (int y = 0; y < GH; y++)
                {
                    for (int x = 0; x < GW; x++)
                    {
                        t[d][y * GW + x] = (Raw[d][y][x] - '0') / 9.0;
                    }
                }
            }
            tmpl = t;
        }

        private static double Corr(double[] a, double[] b)
        {
            double ma = 0.0, mb = 0.0;
            for (int i = 0; i < a.Length; i++) { ma += a[i]; mb += b[i]; }
            ma /= a.Length;
            mb /= a.Length;
            double num = 0.0, da = 0.0, db = 0.0;
            for (int i = 0; i < a.Length; i++)
            {
                double x = a[i] - ma;
                double y = b[i] - mb;
                num += x * y;
                da += x * x;
                db += y * y;
            }
            double den = Math.Sqrt(da * db);
            return (den > 1e-9) ? (num / den) : 0.0;
        }

        // 숫자를 읽으면 true. score = 가장 자신 없는 글자의 일치도 (0~1)
        internal static bool Read(int[] argb, int w, int h, out int value, out double score)
        {
            value = 0;
            score = 0.0;
            if (argb == null || w < 16 || h < 8 || argb.Length < w * h)
            {
                return false;
            }
            Init();

            // 1) 밝고 무채색인 점만 남깁니다 (글자는 주변보다 뚜렷하게 밝습니다)
            bool[] bw = new bool[w * h];
            int[] lum = new int[w * h];
            long tot = 0;
            for (int i = 0; i < w * h; i++)
            {
                int p = argb[i];
                int r = (p >> 16) & 0xFF;
                int g = (p >> 8) & 0xFF;
                int b = p & 0xFF;
                int l = (r * 299 + g * 587 + b * 114) / 1000;
                int mx = Math.Max(r, Math.Max(g, b));
                int mn = Math.Min(r, Math.Min(g, b));
                lum[i] = (mx - mn <= 70) ? l : 0;
                tot += l;
            }
            double thr = Math.Max((double)tot / (w * h) + 38.0, 120.0);
            for (int i = 0; i < w * h; i++)
            {
                bw[i] = lum[i] >= thr;
            }

            // 2) 세로줄 단위로 글자를 자릅니다
            int minH = (int)Math.Round(h * 0.33);
            int count = 0;
            int x0 = -1;
            for (int x = 0; x <= w; x++)
            {
                bool any = false;
                if (x < w)
                {
                    for (int y = 0; y < h; y++)
                    {
                        if (bw[y * w + x]) { any = true; break; }
                    }
                }
                if (any)
                {
                    if (x0 < 0) { x0 = x; }
                    continue;
                }
                if (x0 < 0)
                {
                    continue;
                }
                int gx0 = x0;
                int gw = x - x0;
                x0 = -1;

                int ya = h, yb = -1;
                for (int y = 0; y < h; y++)
                {
                    for (int xx = gx0; xx < gx0 + gw; xx++)
                    {
                        if (bw[y * w + xx])
                        {
                            if (y < ya) { ya = y; }
                            if (y > yb) { yb = y; }
                            break;
                        }
                    }
                }
                int gh = yb - ya + 1;
                if (gh < minH)
                {
                    continue;                   // 점 · 잡티
                }
                if (gh > h * 0.85 || gw > gh * 0.85)
                {
                    return false;               // 글자가 붙었거나 밝은 배경이 섞임
                }
                count++;
                if (count > 4)
                {
                    return false;
                }

                int digit;
                double sc;
                if (gw < gh * 0.42)
                {
                    digit = 1;                  // 폭이 좁으면 1
                    sc = 1.0;
                }
                else
                {
                    double[] cell = new double[GW * GH];
                    const int SS = 4;
                    for (int gy = 0; gy < GH; gy++)
                    {
                        for (int gx = 0; gx < GW; gx++)
                        {
                            int acc = 0;
                            for (int sy = 0; sy < SS; sy++)
                            {
                                for (int sx = 0; sx < SS; sx++)
                                {
                                    int px = gx0 + (int)((gx + (sx + 0.5) / SS) / GW * gw);
                                    int py = ya + (int)((gy + (sy + 0.5) / SS) / GH * gh);
                                    if (bw[py * w + px]) { acc++; }
                                }
                            }
                            cell[gy * GW + gx] = acc / (double)(SS * SS);
                        }
                    }
                    digit = -1;
                    sc = -1.0;
                    for (int d = 0; d < 10; d++)
                    {
                        if (d == 1) { continue; }
                        double c = Corr(cell, tmpl[d]);
                        if (c > sc) { sc = c; digit = d; }
                    }
                    if (digit < 0 || sc < MinScore)
                    {
                        return false;
                    }
                }
                value = value * 10 + digit;
                if (count == 1 || sc < score) { score = sc; }
            }
            return count > 0;
        }
    }

    // <<< TESTABLE:GYRO

    // <<< TESTABLE:PURE

    // =================================================================
    //  4. 픽셀 그리기 도우미 (HUD · MFD 공용)
    // =================================================================
    internal static class Pix
    {
        internal static int S(double v, double k)
        {
            int r = (int)Math.Round(v * k);
            if (r < 0)
            {
                r = 0;
            }
            return r;
        }

        internal static Color Shade(Color c, double k)
        {
            return Color.FromArgb(Clamp(c.R * k), Clamp(c.G * k), Clamp(c.B * k));
        }

        private static int Clamp(double v)
        {
            int r = (int)Math.Round(v);
            if (r < 0)
            {
                return 0;
            }
            if (r > 255)
            {
                return 255;
            }
            return r;
        }

        internal static void H(Graphics g, int x1, int x2, int y, Color c)
        {
            int a = Math.Min(x1, x2);
            int b = Math.Max(x1, x2);
            if (b - a <= 0)
            {
                return;
            }
            using (SolidBrush br = new SolidBrush(c))
            {
                g.FillRectangle(br, a, y, b - a, 1);
            }
        }

        internal static void V(Graphics g, int x, int y1, int y2, Color c)
        {
            int a = Math.Min(y1, y2);
            int b = Math.Max(y1, y2);
            if (b - a <= 0)
            {
                return;
            }
            using (SolidBrush br = new SolidBrush(c))
            {
                g.FillRectangle(br, x, a, 1, b - a);
            }
        }

        internal static void Box(Graphics g, int x, int y, int w, int h, Color c)
        {
            if (w <= 0 || h <= 0)
            {
                return;
            }
            using (SolidBrush br = new SolidBrush(c))
            {
                g.FillRectangle(br, x, y, w, h);
            }
        }

        internal static void GlowH(Graphics g, int x1, int x2, int y, Color c, Color edge)
        {
            H(g, x1, x2, y - 1, edge);
            H(g, x1, x2, y + 1, edge);
            H(g, x1, x2, y, c);
        }

        internal static void GlowV(Graphics g, int x, int y1, int y2, Color c, Color edge)
        {
            V(g, x - 1, y1, y2, edge);
            V(g, x + 1, y1, y2, edge);
            V(g, x, y1, y2, c);
        }

        internal static void Frame(Graphics g, int x, int y, int w, int h, Color c)
        {
            H(g, x, x + w, y, c);
            H(g, x, x + w, y + h - 1, c);
            V(g, x, y, y + h, c);
            V(g, x + w - 1, y, y + h, c);
        }

        internal static void Bracket(Graphics g, int x, int y, int w, int h, Color c)
        {
            int arm = 9;
            H(g, x, x + arm, y, c);
            V(g, x, y, y + arm, c);
            H(g, x + w - arm, x + w, y, c);
            V(g, x + w - 1, y, y + arm, c);
            H(g, x, x + arm, y + h - 1, c);
            V(g, x, y + h - arm, y + h, c);
            H(g, x + w - arm, x + w, y + h - 1, c);
            V(g, x + w - 1, y + h - arm, y + h, c);
        }

        // 대각 점선 (중심점 -> 미니건 핍 안내선)
        internal static void DotLine(Graphics g, int x1, int y1, int x2, int y2, Color c)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 4.0)
            {
                return;
            }
            int steps = (int)(len / 4.0);
            using (SolidBrush br = new SolidBrush(c))
            {
                for (int i = 1; i < steps; i++)
                {
                    if (i % 2 == 0)
                    {
                        continue;
                    }
                    int px = (int)Math.Round(x1 + dx * i / steps);
                    int py = (int)Math.Round(y1 + dy * i / steps);
                    g.FillRectangle(br, px, py, 2, 2);
                }
            }
        }

        // 1px 사선 (아크 눈금 · 사다리꼴 보조선용)
        internal static void Line(Graphics g, int x1, int y1, int x2, int y2, Color c)
        {
            int dx = Math.Abs(x2 - x1);
            int dy = Math.Abs(y2 - y1);
            int sx = (x1 < x2) ? 1 : -1;
            int sy = (y1 < y2) ? 1 : -1;
            int err = dx - dy;
            using (SolidBrush br = new SolidBrush(c))
            {
                int guard = 0;
                while (guard++ < 8192)
                {
                    g.FillRectangle(br, x1, y1, 1, 1);
                    if (x1 == x2 && y1 == y2)
                    {
                        break;
                    }
                    int e2 = err * 2;
                    if (e2 > -dy)
                    {
                        err -= dy;
                        x1 += sx;
                    }
                    if (e2 < dx)
                    {
                        err += dx;
                        y1 += sy;
                    }
                }
            }
        }

        internal static void Text(Graphics g, string text, int x, int y, float size, Color c, bool bold)
        {
            if (text == null || text.Length == 0)
            {
                return;
            }
            using (Font f = new Font("Malgun Gothic", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point))
            using (SolidBrush br = new SolidBrush(c))
            {
                TextRenderingHint old = g.TextRenderingHint;
                g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
                g.DrawString(text, f, br, x, y);
                g.TextRenderingHint = old;
            }
        }
    }

    // =================================================================
    //  4-B. 화면 캡처 → 기울기 측정 (v1.2 실험 기능의 실행 부분)
    //    · 주 모니터 하단 인공수평선 다이얼만 작게 떠서 GyroAnalyzer 에 넘깁니다.
    //    · 100~120ms 간격 · 비트맵 1장 재사용 · EMA 스무딩 (0렉 유지 목적)
    // =================================================================
    internal sealed class GyroProbe : IDisposable
    {
        private readonly GyroAnalyzer an = new GyroAnalyzer();
        private Bitmap bmp;
        private Rectangle rect;
        private int[] argb;
        private byte[] buf;
        private bool locked;
        private int lost;
        private double emaRoll;
        private double emaPitch;
        private bool baseSet;
        private int pitchOdd;

        internal bool Ready;         // 유효한 각도가 잡혀 있음 (화면에 기울여 그림)
        internal double RollDeg;     // 스무딩된 롤 (도)
        internal double PitchPx;     // 스무딩된 피치 (도 · 기수 올림 +)
        internal int Inliers;        // 이번 프레임에서 선 위에 올라온 점 수
        internal string State = "대기";

        // 다이얼 영역 (주 모니터 기준 · 해상도 비례)
        internal static Rectangle Region()
        {
            Rectangle s = Screen.PrimaryScreen.Bounds;
            int x = s.X + (int)Math.Round(s.Width * GyroAnalyzer.RegionX0);
            int y = s.Y + (int)Math.Round(s.Height * GyroAnalyzer.RegionY0);
            int w = (int)Math.Round(s.Width * (GyroAnalyzer.RegionX1 - GyroAnalyzer.RegionX0));
            int h = (int)Math.Round(s.Height * (GyroAnalyzer.RegionY1 - GyroAnalyzer.RegionY0));
            return new Rectangle(x, y, w, h);
        }

        // 연동을 끄거나 다시 켤 때 초기화
        internal void Reset()
        {
            locked = false;
            lost = 0;
            Ready = false;
            RollDeg = 0.0;
            PitchPx = 0.0;
            Inliers = 0;
            baseSet = false;
            State = "대기";
        }

        // 한 프레임 측정. 새 값이 나오면 true.
        //   avoid : 이 사각형(HUD 창)과 겹치면 우리 그림이 함께 찍히므로 건너뜁니다.
        internal bool Sample(Rectangle avoid)
        {
            Rectangle want = Region();
            if (want.Width < 40 || want.Height < 30)
            {
                State = "영역 없음";
                return Fail(false);
            }
            if (avoid.Width > 0 && avoid.Height > 0 && avoid.IntersectsWith(want))
            {
                State = "HUD 겹침";
                return Fail(true);
            }

            try
            {
                if (bmp == null || rect != want)
                {
                    if (bmp != null)
                    {
                        bmp.Dispose();
                    }
                    rect = want;
                    bmp = new Bitmap(want.Width, want.Height, PixelFormat.Format32bppArgb);
                    argb = new int[want.Width * want.Height];
                    buf = new byte[want.Width * want.Height * 4];
                }

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(want.X, want.Y, 0, 0, new Size(want.Width, want.Height), CopyPixelOperation.SourceCopy);
                }

                BitmapData bd = bmp.LockBits(new Rectangle(0, 0, want.Width, want.Height),
                    ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    if (bd.Stride == want.Width * 4)
                    {
                        Marshal.Copy(bd.Scan0, buf, 0, buf.Length);
                        Buffer.BlockCopy(buf, 0, argb, 0, buf.Length);
                    }
                    else
                    {
                        int rowBytes = want.Width * 4;
                        for (int y = 0; y < want.Height; y++)
                        {
                            IntPtr src = new IntPtr(bd.Scan0.ToInt64() + (long)y * bd.Stride);
                            Marshal.Copy(src, buf, y * rowBytes, rowBytes);
                        }
                        Buffer.BlockCopy(buf, 0, argb, 0, want.Width * want.Height * 4);
                    }
                }
                finally
                {
                    bmp.UnlockBits(bd);
                }
            }
            catch
            {
                State = "캡처 실패";
                return Fail(true);
            }

            // 피치(도) = 삼각형 높이. 삼각형이 중심보다 아래면 기수 내림(-)으로 봅니다.
            // v2.5 : 롤 인식과 따로 매번 읽고, 빠르게 따라가도록 스무딩을 줄였습니다.
            double triDy;
            if (an.MeasurePitch(argb, want.Width, want.Height, out triDy))
            {
                double deg = -triDy / (want.Height * GyroAnalyzer.TickRatio) * GyroAnalyzer.DegPerTick;
                if (!baseSet)
                {
                    emaPitch = deg;
                    baseSet = true;
                    pitchOdd = 0;
                }
                else
                {
                    // v2.6 : 한 번에 8° 넘게 튄 값은 3번 연속 나올 때만 믿습니다 (오인식 제거).
                    //        작은 흔들림은 강하게 누르고, 큰 움직임은 빠르게 따라갑니다.
                    double d = deg - emaPitch;
                    double ad = Math.Abs(d);
                    if (ad > 8.0 && pitchOdd < 3)
                    {
                        pitchOdd++;
                    }
                    else
                    {
                        pitchOdd = 0;
                        double al = 0.06 + ad / 8.0;
                        if (al > 0.5) { al = 0.5; }
                        emaPitch += al * d;
                    }
                }
                // 롤 인식이 잠깐 끊겨도 피치는 계속 갱신합니다
                double pp = emaPitch;
                if (pp > GyroAnalyzer.MaxPitchPx) { pp = GyroAnalyzer.MaxPitchPx; }
                if (pp < -GyroAnalyzer.MaxPitchPx) { pp = -GyroAnalyzer.MaxPitchPx; }
                PitchPx = pp;
            }

            double rawRoll;
            double rawPitch;
            int inl;
            if (!an.Analyze(argb, want.Width, want.Height, emaRoll, locked, out rawRoll, out rawPitch, out inl))
            {
                State = "신호 없음";
                return Fail(true);
            }

            lost = 0;
            Inliers = inl;
            if (!locked)
            {
                emaRoll = rawRoll;
                locked = true;
            }
            else
            {
                emaRoll += GyroAnalyzer.Alpha * (rawRoll - emaRoll);
            }


            double r = emaRoll;
            if (r > GyroAnalyzer.MaxRoll) { r = GyroAnalyzer.MaxRoll; }
            if (r < -GyroAnalyzer.MaxRoll) { r = -GyroAnalyzer.MaxRoll; }
            double p = emaPitch;
            if (p > GyroAnalyzer.MaxPitchPx) { p = GyroAnalyzer.MaxPitchPx; }
            if (p < -GyroAnalyzer.MaxPitchPx) { p = -GyroAnalyzer.MaxPitchPx; }

            RollDeg = r;
            PitchPx = p;
            Ready = true;
            State = "ON";
            return true;
        }

        // 한두 프레임 놓친 것으로 화면을 덜컥 되돌리지 않습니다.
        //   · 잠깐 놓치면(약 1초 = 8프레임) 직전 각도를 그대로 유지
        //   · 그보다 오래 못 잡으면 놓아서 수평 고정으로 돌아갑니다
        private bool Fail(bool countLost)
        {
            if (countLost)
            {
                lost++;
                if (lost > 60)      // 60Hz 기준 약 1초
                {
                    locked = false;
                    Ready = false;
                }
            }
            else
            {
                locked = false;
                Ready = false;
            }
            return false;
        }

        public void Dispose()
        {
            if (bmp != null)
            {
                bmp.Dispose();
                bmp = null;
            }
            argb = null;
            buf = null;
        }
    }

    // =================================================================
    //  4-B2. 화면 캡처 → 고도(AGL) 읽기
    //    숫자 영역(약 45x20px)만 초당 10번쯤 떠서 AltReader 에 넘깁니다.
    // =================================================================
    internal sealed class AltProbe : IDisposable
    {
        private Bitmap bmp;
        private Rectangle rect;
        private int[] argb;
        private byte[] buf;
        private int lastRaw = -1;
        private int lost;

        internal bool Valid;        // 고도 값이 잡혀 있음
        internal int Value;         // 지면 고도 (m)

        internal static Rectangle Region()
        {
            Rectangle s = Screen.PrimaryScreen.Bounds;
            int x = s.X + (int)Math.Round(s.Width * AltReader.RegionX0);
            int y = s.Y + (int)Math.Round(s.Height * AltReader.RegionY0);
            int w = (int)Math.Round(s.Width * (AltReader.RegionX1 - AltReader.RegionX0));
            int h = (int)Math.Round(s.Height * (AltReader.RegionY1 - AltReader.RegionY0));
            return new Rectangle(x, y, w, h);
        }

        internal void Reset()
        {
            Valid = false;
            lastRaw = -1;
            lost = 0;
        }

        internal void Sample()
        {
            Rectangle want = Region();
            int v = 0;
            double sc = 0.0;
            bool ok = false;
            try
            {
                if (want.Width >= 16 && want.Height >= 8)
                {
                    if (bmp == null || rect != want)
                    {
                        if (bmp != null) { bmp.Dispose(); }
                        rect = want;
                        bmp = new Bitmap(want.Width, want.Height, PixelFormat.Format32bppArgb);
                        argb = new int[want.Width * want.Height];
                        buf = new byte[want.Width * want.Height * 4];
                    }
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.CopyFromScreen(want.X, want.Y, 0, 0, new Size(want.Width, want.Height), CopyPixelOperation.SourceCopy);
                    }
                    BitmapData bd = bmp.LockBits(new Rectangle(0, 0, want.Width, want.Height),
                        ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                    try
                    {
                        int rowBytes = want.Width * 4;
                        for (int y = 0; y < want.Height; y++)
                        {
                            IntPtr src = new IntPtr(bd.Scan0.ToInt64() + (long)y * bd.Stride);
                            Marshal.Copy(src, buf, y * rowBytes, rowBytes);
                        }
                        Buffer.BlockCopy(buf, 0, argb, 0, want.Width * want.Height * 4);
                    }
                    finally
                    {
                        bmp.UnlockBits(bd);
                    }
                    ok = AltReader.Read(argb, want.Width, want.Height, out v, out sc);
                }
            }
            catch
            {
                ok = false;
            }

            if (!ok)
            {
                lost++;
                if (lost > 40)      // 약 1.3초 동안 못 읽으면 표시를 내립니다
                {
                    Valid = false;
                    lastRaw = -1;
                }
                return;
            }
            lost = 0;
            // 한 번 튄 값은 버립니다 : 같은 값이 두 번 연속이거나, 지금 값과 가까울 때만 받아들입니다.
            if (v == lastRaw || (Valid && Math.Abs(v - Value) <= 6))
            {
                Value = v;
                Valid = true;
            }
            lastRaw = v;
        }

        public void Dispose()
        {
            if (bmp != null)
            {
                bmp.Dispose();
                bmp = null;
            }
            argb = null;
            buf = null;
        }
    }

    // =================================================================
    //  4-B3. 화면 캡처 → 기울기 변화율 (각속도 · 각가속도)   v1.1.0 · Ctrl+Alt+R
    //    · 다이얼 영역만 0.1초(10Hz) 간격으로 떠서, 기울기가 얼마나 빨리
    //      변하는지(각속도 °/s · 각가속도 °/s²)와 피치 변화율만 계산합니다.
    //    · Alt+4 기울기 연동이 켜져 있으면 그때 60Hz 로 재고 있는 값을 그대로
    //      받아 씁니다. (같은 화면을 두 번 뜨지 않습니다)
    //    · 읽기만 합니다. 게임 쪽으로 나가는 값은 없습니다.
    // =================================================================
    internal sealed class MotionMeter : IDisposable
    {
        internal const double MaxRate = 300.0;          // 각속도 표시 한계 (°/s)
        internal const double MaxAcc = 1500.0;          // 각가속도 표시 한계 (°/s²)
        internal const double MaxPitchRate = 120.0;     // 피치 각속도 한계 (°/s)
        internal const double Interval = 0.1;           // 측정 간격 (초)

        private readonly GyroAnalyzer an = new GyroAnalyzer();
        private Bitmap bmp;
        private Rectangle rect;
        private int[] argb;
        private byte[] buf;
        private double emaRoll;
        private bool locked;
        private int lost;

        private bool hasBase;
        private double baseRoll;
        private double basePitch;
        private double baseTime;

        internal bool Ready;            // 최근 값이 살아 있음
        internal double Rate;           // 롤 각속도 (°/s)
        internal double Acc;            // 롤 각가속도 (°/s²)
        internal double PitchRate;      // 피치 각속도 (°/s)
        internal string State = "대기";

        internal void Reset()
        {
            Ready = false;
            Rate = 0.0;
            Acc = 0.0;
            PitchRate = 0.0;
            hasBase = false;
            locked = false;
            lost = 0;
            emaRoll = 0.0;
            State = "대기";
        }

        // 화면에서 직접 잽니다 (Alt+4 기울기 연동이 꺼져 있을 때).
        //   avoid : 이 사각형(HUD 창)과 겹치면 우리 그림이 함께 찍히므로 건너뜁니다.
        internal void Sample(double now, Rectangle avoid)
        {
            Rectangle want = GyroProbe.Region();
            if (want.Width < 40 || want.Height < 30)
            {
                State = "영역 없음";
                Damp();
                return;
            }
            if (avoid.Width > 0 && avoid.Height > 0 && avoid.IntersectsWith(want))
            {
                State = "HUD 겹침";
                Damp();
                return;
            }

            try
            {
                if (bmp == null || rect != want)
                {
                    if (bmp != null)
                    {
                        bmp.Dispose();
                    }
                    rect = want;
                    bmp = new Bitmap(want.Width, want.Height, PixelFormat.Format32bppArgb);
                    argb = new int[want.Width * want.Height];
                    buf = new byte[want.Width * want.Height * 4];
                }
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(want.X, want.Y, 0, 0, new Size(want.Width, want.Height), CopyPixelOperation.SourceCopy);
                }
                BitmapData bd = bmp.LockBits(new Rectangle(0, 0, want.Width, want.Height),
                    ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    int rowBytes = want.Width * 4;
                    for (int y = 0; y < want.Height; y++)
                    {
                        IntPtr src = new IntPtr(bd.Scan0.ToInt64() + (long)y * bd.Stride);
                        Marshal.Copy(src, buf, y * rowBytes, rowBytes);
                    }
                    Buffer.BlockCopy(buf, 0, argb, 0, want.Width * want.Height * 4);
                }
                finally
                {
                    bmp.UnlockBits(bd);
                }
            }
            catch
            {
                State = "캡처 실패";
                Damp();
                return;
            }

            // 피치(도) : 다이얼 양옆 삼각형의 높이. GyroProbe 와 같은 식입니다.
            double pitchDeg = 0.0;
            bool pitchOk = false;
            double triDy;
            if (an.MeasurePitch(argb, want.Width, want.Height, out triDy))
            {
                pitchDeg = -triDy / (want.Height * GyroAnalyzer.TickRatio) * GyroAnalyzer.DegPerTick;
                pitchOk = true;
            }

            double rawRoll;
            double rawPitchPx;
            int inl;
            if (!an.Analyze(argb, want.Width, want.Height, emaRoll, locked, out rawRoll, out rawPitchPx, out inl))
            {
                State = "신호 없음";
                Damp();
                return;
            }
            if (!locked)
            {
                emaRoll = rawRoll;
                locked = true;
            }
            else
            {
                emaRoll += GyroAnalyzer.Alpha * (rawRoll - emaRoll);
            }
            State = "ON";
            Feed(emaRoll, pitchDeg, now, true, pitchOk);
        }

        // 이미 재고 있는 기울기 값을 받아 변화율만 계산합니다 (Alt+4 가 켜져 있을 때).
        //   pitchValid : 이번 프레임에서 피치(삼각형)를 읽었는지. 못 읽었으면 피치 변화율만 건너뜁니다.
        internal void Feed(double roll, double pitchDeg, double now, bool valid, bool pitchValid)
        {
            if (!valid || double.IsNaN(roll) || double.IsNaN(pitchDeg))
            {
                Damp();
                return;
            }
            if (!hasBase)
            {
                baseRoll = roll;
                basePitch = pitchDeg;
                baseTime = now;
                hasBase = true;
                Ready = true;
                lost = 0;
                return;
            }
            double dt = now - baseTime;
            if (dt < 0.03)
            {
                return;
            }
            if (dt > 0.6)
            {
                // 한참 쉬었다 켠 경우 : 그 사이 변화는 버리고 지금 값부터 다시 잽니다.
                baseRoll = roll;
                basePitch = pitchDeg;
                baseTime = now;
                Rate = 0.0;
                Acc = 0.0;
                PitchRate = 0.0;
                Ready = true;
                lost = 0;
                return;
            }

            double rawRate = Clamp((roll - baseRoll) / dt, MaxRate);
            double newRate = Rate + 0.50 * (rawRate - Rate);
            double rawAcc = (newRate - Rate) / dt;
            double newAcc = Acc + 0.35 * (Clamp(rawAcc, MaxAcc) - Acc);
            double newPitch = PitchRate;
            if (pitchValid)
            {
                double rawPitch = Clamp((pitchDeg - basePitch) / dt, MaxPitchRate);
                newPitch = PitchRate + 0.35 * (rawPitch - PitchRate);
                basePitch = pitchDeg;
            }

            Rate = newRate;
            Acc = newAcc;
            PitchRate = newPitch;
            baseRoll = roll;
            baseTime = now;
            Ready = true;
            lost = 0;
        }

        // 한두 번 못 읽었다고 숫자를 0 으로 떨구지 않습니다.
        //   0.6초쯤 계속 못 읽으면 표시를 흐리게 바꾸고 값을 서서히 0 으로 줄입니다.
        private void Damp()
        {
            lost++;
            if (lost <= 6)
            {
                return;
            }
            Ready = false;
            hasBase = false;
            Rate *= 0.5;
            Acc *= 0.5;
            PitchRate *= 0.5;
            if (Math.Abs(Rate) < 0.2) { Rate = 0.0; }
            if (Math.Abs(Acc) < 1.0) { Acc = 0.0; }
            if (Math.Abs(PitchRate) < 0.2) { PitchRate = 0.0; }
        }

        private static double Clamp(double v, double lim)
        {
            if (v > lim) { return lim; }
            if (v < -lim) { return -lim; }
            return v;
        }

        public void Dispose()
        {
            if (bmp != null)
            {
                bmp.Dispose();
                bmp = null;
            }
            argb = null;
            buf = null;
        }
    }

    // =================================================================
    //  4-C. HUD 설정 저장 (%APPDATA%\160th_SOAR\settings.ini)
    //       색 · 모드 · 기울기 연동 · 영점(조준점 위치) · 크기를 기억합니다.
    // =================================================================
    internal sealed class HudSettings
    {
        internal int ColorIndex = 0;
        internal int Mode = 0;
        internal bool Gyro = true;
        internal bool Invert = false;
        internal bool PitchInvert = false;      // 피치(위아래) 방향 뒤집기
        internal bool Ball = true;              // 착륙 공 (AGL 연동)
        internal int BallMax = 60;              // 이 고도(m) 아래에서 공이 나타남
        // v2.7 : 기체별 프로필 — 조준선 위치(영점)와 탄착 표시 위치를 기체마다 따로 기억합니다.
        internal const int ProfileCount = 3;
        internal static readonly string[] ProfileNames = new string[]
        {
            "AH-6M 리틀버드 미니건", "AH-6R 리틀버드 로켓", "하복"
        };
        internal static readonly string[] PipLabels = new string[] { "MG", "MG", "30mm" };

        internal int Profile = 0;
        internal int[] POffX = new int[] { 0, 0, 0 };
        internal int[] POffY = new int[] { 0, 0, 0 };
        internal double[] PPipDx = new double[] { 8.0, 8.0, 0.0 };      // 기총 탄착 : 중심에서 오른쪽
        internal double[] PPipDy = new double[] { 15.0, 15.0, 0.0 };    // 기총 탄착 : 중심에서 위
        internal double[] PRktDx = new double[] { 0.0, 0.0, 0.0 };      // 로켓 탄착 : 중심에서 오른쪽
        internal double[] PRktDy = new double[] { 6.0, 6.0, 0.0 };      // 로켓 탄착 : 중심에서 아래 (하복은 정중앙)
        internal bool[] PShowPip = new bool[] { true, false, false };   // 기총 탄착 표시
        internal bool[] PShowRkt = new bool[] { false, true, true };    // 로켓 탄착 표시

        internal int OffX
        {
            get { return POffX[Profile]; }
            set { POffX[Profile] = value; }
        }

        internal int OffY
        {
            get { return POffY[Profile]; }
            set { POffY[Profile] = value; }
        }

        internal double PipDx
        {
            get { return PPipDx[Profile]; }
            set { PPipDx[Profile] = value; }
        }

        internal double PipDy
        {
            get { return PPipDy[Profile]; }
            set { PPipDy[Profile] = value; }
        }

        internal double RktDx
        {
            get { return PRktDx[Profile]; }
            set { PRktDx[Profile] = value; }
        }

        internal double RktDy
        {
            get { return PRktDy[Profile]; }
            set { PRktDy[Profile] = value; }
        }

        internal bool ShowPip
        {
            get { return PShowPip[Profile]; }
        }

        internal bool ShowRkt
        {
            get { return PShowRkt[Profile]; }
        }

        // 현재 프로필의 한 항목을 기본값으로 (0 = 조준선 위치 · 1 = 기총 탄착 · 2 = 로켓 탄착)
        internal void ResetTarget(int target)
        {
            if (target == 0)
            {
                OffX = 0;
                OffY = 0;
            }
            else if (target == 1)
            {
                PipDx = (Profile == 2) ? 0.0 : 8.0;
                PipDy = (Profile == 2) ? 0.0 : 15.0;
            }
            else
            {
                RktDx = 0.0;
                RktDy = (Profile == 2) ? 0.0 : 6.0;
            }
        }

        // 예전(v2.6 이하) 설정 파일의 값은 세 프로필 모두에 넣습니다.
        private void SetAll(string key, double v)
        {
            for (int i = 0; i < ProfileCount; i++)
            {
                SetProf(i, key, v);
            }
        }

        private void SetProf(int i, string key, double v)
        {
            if (i < 0 || i >= ProfileCount)
            {
                return;
            }
            if (key == "offx") { POffX[i] = (int)Math.Round(v); }
            else if (key == "offy") { POffY[i] = (int)Math.Round(v); }
            else if (key == "pipdx") { PPipDx[i] = v; }
            else if (key == "pipdy") { PPipDy[i] = v; }
            else if (key == "rktdx") { PRktDx[i] = v; }
            else if (key == "rktdy") { PRktDy[i] = v; }
            else if (key == "pip") { PShowPip[i] = (v != 0.0); }
            else if (key == "rkt") { PShowRkt[i] = (v != 0.0); }
        }

        private void ClampProfiles()
        {
            if (Profile < 0 || Profile >= ProfileCount) { Profile = 0; }
            for (int i = 0; i < ProfileCount; i++)
            {
                if (POffX[i] < -300) { POffX[i] = -300; }
                if (POffX[i] > 300) { POffX[i] = 300; }
                if (POffY[i] < -200) { POffY[i] = -200; }
                if (POffY[i] > 200) { POffY[i] = 200; }
                if (PPipDx[i] < -150.0) { PPipDx[i] = -150.0; }
                if (PPipDx[i] > 150.0) { PPipDx[i] = 150.0; }
                if (PPipDy[i] < -150.0) { PPipDy[i] = -150.0; }
                if (PPipDy[i] > 150.0) { PPipDy[i] = 150.0; }
                if (PRktDx[i] < -150.0) { PRktDx[i] = -150.0; }
                if (PRktDx[i] > 150.0) { PRktDx[i] = 150.0; }
                if (PRktDy[i] < -150.0) { PRktDy[i] = -150.0; }
                if (PRktDy[i] > 150.0) { PRktDy[i] = 150.0; }
            }
        }
        internal int ScalePct = 100;
        internal double PitchGain = 1.0;
        internal bool Rate = false;             // v1.1.0 : 기울기 변화율 HUD (Ctrl+Alt+R · 기본 OFF)

        // 사격 모드 탄착 보정 (1080p 픽셀 · 시즌 3 커뮤니티 자료 기준 기본값)
        internal double Fov = 90.0;         // 게임 가로 시야각 (탄퍼짐 원 크기 계산용)
        internal double Moa = 25.0;         // 시즌 3 : AH-6M 미니건 · AH-6R 70mm 로켓 모두 25 MOA
        internal double DropTop = 30.0;     // 거리 눈금 첫 칸 (중심에서 아래)
        internal double DropStep = 25.0;    // 거리 눈금 간격

        private static string FilePath()
        {
            string dir = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "160th_SOAR");
            return System.IO.Path.Combine(dir, "settings.ini");
        }

        internal static HudSettings Load()
        {
            HudSettings s = new HudSettings();
            try
            {
                string p = FilePath();
                if (!System.IO.File.Exists(p))
                {
                    return s;
                }
                string[] lines = System.IO.File.ReadAllLines(p, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    int eq = line.IndexOf('=');
                    if (eq <= 0)
                    {
                        continue;
                    }
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string val = line.Substring(eq + 1).Trim();
                    // p0_offx · p1_pipdx ... : 기체별 프로필 값
                    if (key.Length > 3 && key[0] == 'p' && key[1] >= '0' && key[1] <= '2' && key[2] == '_')
                    {
                        double pv;
                        if (double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out pv))
                        {
                            s.SetProf(key[1] - '0', key.Substring(3), pv);
                        }
                        continue;
                    }
                    int n;
                    double d;
                    bool isInt = int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out n);
                    if (key == "color" && isInt) { s.ColorIndex = n; }
                    else if (key == "mode" && isInt) { s.Mode = n; }
                    else if (key == "gyro" && isInt) { s.Gyro = (n != 0); }
                    else if (key == "invert" && isInt) { s.Invert = (n != 0); }
                    else if (key == "pitchinvert" && isInt) { s.PitchInvert = (n != 0); }
                    else if (key == "ball" && isInt) { s.Ball = (n != 0); }
                    else if (key == "ballmax" && isInt) { s.BallMax = n; }
                    else if (key == "profile" && isInt) { s.Profile = (n >= 0 && n < ProfileCount) ? n : 0; }
                    else if (key == "offx" && isInt) { s.SetAll("offx", n); }
                    else if (key == "offy" && isInt) { s.SetAll("offy", n); }
                    else if (key == "scale" && isInt) { s.ScalePct = n; }
                    else if (key == "rate" && isInt) { s.Rate = (n != 0); }
                    else if (double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                    {
                        if (key == "pitchgain") { s.PitchGain = d; }
                        else if (key == "fov") { s.Fov = d; }
                        else if (key == "moa") { s.Moa = d; }
                        else if (key == "pipdx") { s.SetAll("pipdx", d); }
                        else if (key == "pipdy") { s.SetAll("pipdy", d); }
                        else if (key == "rktdy") { s.SetAll("rktdy", d); }
                        else if (key == "droptop") { s.DropTop = d; }
                        else if (key == "dropstep") { s.DropStep = d; }
                    }
                }
            }
            catch
            {
            }
            s.Clamp();
            return s;
        }

        internal void Clamp()
        {
            if (ColorIndex < 0 || ColorIndex >= HudForm.Colors.Length) { ColorIndex = 0; }
            if (Mode < 0 || Mode >= HudForm.ModeNames.Length) { Mode = 0; }
            ClampProfiles();
            if (ScalePct != 80 && ScalePct != 100 && ScalePct != 120) { ScalePct = 100; }
            if (PitchGain < 0.0 || PitchGain > 10.0) { PitchGain = 1.0; }
            if (BallMax < 10 || BallMax > 500) { BallMax = 60; }
            if (Fov < 40.0 || Fov > 150.0) { Fov = 90.0; }
            if (Moa < 0.0 || Moa > 200.0) { Moa = 25.0; }
            if (DropTop < 0.0 || DropTop > 150.0) { DropTop = 30.0; }
            if (DropStep < 2.0 || DropStep > 80.0) { DropStep = 25.0; }
        }

        internal void Save()
        {
            try
            {
                string p = FilePath();
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(p));
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("; 160th_SOAR 오버레이 HUD 설정 (프로그램이 자동으로 저장합니다)");
                sb.AppendLine("color=" + ColorIndex.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("mode=" + Mode.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("gyro=" + (Gyro ? "1" : "0"));
                sb.AppendLine("invert=" + (Invert ? "1" : "0"));
                sb.AppendLine("pitchinvert=" + (PitchInvert ? "1" : "0"));
                sb.AppendLine("; ball : 착륙 공 표시 · ballmax : 이 고도(m) 아래에서 공이 나타남");
                sb.AppendLine("ball=" + (Ball ? "1" : "0"));
                sb.AppendLine("ballmax=" + BallMax.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("scale=" + ScalePct.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("; rate : 기울기 변화율 HUD 표시 (Ctrl+Alt+R · 0=꺼짐)");
                sb.AppendLine("rate=" + (Rate ? "1" : "0"));
                sb.AppendLine("; pitchgain : 수평선이 위아래로 움직이는 정도 (기본 1.0 · 0 이면 위아래로 안 움직임)");
                sb.AppendLine("pitchgain=" + PitchGain.ToString("0.00", CultureInfo.InvariantCulture));
                sb.AppendLine("; --- 사격 모드 탄착 보정 (1080p 픽셀 · 고친 뒤 프로그램을 다시 켜면 적용) ---");
                sb.AppendLine("; fov : 게임 가로 시야각 · moa : 탄퍼짐 (시즌 3 미니건/70mm 로켓 = 25)");
                sb.AppendLine("fov=" + Fov.ToString("0.#", CultureInfo.InvariantCulture));
                sb.AppendLine("moa=" + Moa.ToString("0.#", CultureInfo.InvariantCulture));
                sb.AppendLine("; --- 기체별 프로필 (Alt+8 로 전환 · Alt+9 로 조정 대상 선택 · Ctrl+Alt+방향키로 이동) ---");
                sb.AppendLine("; offx/offy : 조준선 위치 · pipdx/pipdy : 기총 탄착(오른쪽/위) · rktdx/rktdy : 로켓 탄착(오른쪽/아래)");
                sb.AppendLine("; pip / rkt : 기총 · 로켓 탄착 표시를 그릴지 (1 = 표시, 0 = 숨김)");
                sb.AppendLine("profile=" + Profile.ToString(CultureInfo.InvariantCulture));
                for (int i = 0; i < ProfileCount; i++)
                {
                    string pf = "p" + i.ToString(CultureInfo.InvariantCulture) + "_";
                    sb.AppendLine("; [" + i.ToString(CultureInfo.InvariantCulture) + "] " + ProfileNames[i]);
                    sb.AppendLine(pf + "offx=" + POffX[i].ToString(CultureInfo.InvariantCulture));
                    sb.AppendLine(pf + "offy=" + POffY[i].ToString(CultureInfo.InvariantCulture));
                    sb.AppendLine(pf + "pipdx=" + PPipDx[i].ToString("0.#", CultureInfo.InvariantCulture));
                    sb.AppendLine(pf + "pipdy=" + PPipDy[i].ToString("0.#", CultureInfo.InvariantCulture));
                    sb.AppendLine(pf + "rktdx=" + PRktDx[i].ToString("0.#", CultureInfo.InvariantCulture));
                    sb.AppendLine(pf + "rktdy=" + PRktDy[i].ToString("0.#", CultureInfo.InvariantCulture));
                    sb.AppendLine(pf + "pip=" + (PShowPip[i] ? "1" : "0"));
                    sb.AppendLine(pf + "rkt=" + (PShowRkt[i] ? "1" : "0"));
                }
                sb.AppendLine("; droptop / dropstep : 아래쪽 거리 눈금 2 · 4 · 6 (x100m) 첫 칸 위치와 간격");
                sb.AppendLine("droptop=" + DropTop.ToString("0.#", CultureInfo.InvariantCulture));
                sb.AppendLine("dropstep=" + DropStep.ToString("0.#", CultureInfo.InvariantCulture));
                System.IO.File.WriteAllText(p, sb.ToString(), Encoding.UTF8);
            }
            catch
            {
            }
        }
    }

    // =================================================================
    //  5. 창 1 : 헬기 조종 / 공격헬기 사격 HUD (클릭 통과 · 완전 투명)
    //     F9 표시/숨기기 · F10 색상 · F11 모드 · Alt+4 기울기 연동
    //     Ctrl+Alt+방향키 영점 이동 · Ctrl+Alt+Home 영점 초기화
    //
    //  v2.0 : 색상 키 방식 → 픽셀 단위 알파(UpdateLayeredWindow) 로 바꿨습니다.
    //         · 기울어진 선도 계단 없이 부드럽게 그려집니다.
    //         · 모든 선 아래에 얇은 어두운 테두리를 깔아 밝은 배경에서도 보입니다.
    //         · 값이 바뀔 때만 다시 그리므로 가만히 있을 때 비용은 0 입니다.
    // =================================================================
    internal sealed class HudForm : Form
    {
        // F10 색상 순환
        internal static readonly Color[] Colors = new Color[]
        {
            Color.FromArgb(0, 255, 170),     // 에메랄드 그린
            Color.FromArgb(190, 255, 90),    // 조준기 라임 (인게임 조준기 색)
            Color.FromArgb(255, 190, 48),    // 앰버 골드
            Color.FromArgb(64, 228, 255),    // 시안
            Color.FromArgb(255, 80, 80),     // 레드
            Color.FromArgb(240, 240, 240)    // 화이트
        };

        internal static readonly string[] ColorNames = new string[]
        {
            "에메랄드 그린", "조준기 라임", "앰버 골드", "시안", "레드", "화이트"
        };

        // F11 모드 순환
        internal static readonly string[] ModeNames = new string[]
        {
            "1) 비행·착륙 PFD", "2) 공격헬기 사격", "3) 심플 중앙점"
        };

        private const int DropCount = 3;        // 거리 눈금 2 · 4 · 6 (x100m)
        private double pxPerDeg = 16.76;        // 화면 중앙의 1° 당 픽셀 (1080p · 시야각 90° 기준)

        // 주 모니터 중앙의 작은 박스에만 그립니다 (1080p 기준 · 해상도에 비례)
        private const int BaseW = 820;
        private const int BaseH = 640;

        private const string HintText =
            "F8 포병 · F9 HUD · F10 색 · F11 모드 · Alt+4~7 연동 · Alt+8 기체 · Alt+9 조정대상 · Ctrl+Alt+R 변화율 · Ctrl+Alt+방향키 이동 · Ctrl+Shift+F12 종료";

        private readonly HudSettings cfg;
        private bool noSave;
        private bool hudVisible = true;
        private double scale = 1.0;     // 1080p = 1.0
        private System.Windows.Forms.Timer keepTimer;
        private System.Windows.Forms.Timer uiTimer;

        // 기체 기울기 연동 (화면 하단 인공수평선 다이얼을 읽습니다)
        private readonly GyroProbe gyro = new GyroProbe();
        private System.Windows.Forms.Timer gyroTimer;
        private bool gyroOn;
        private bool gyroTilt;
        private double gyroRoll;
        private double gyroPitch;
        private string gyroShown = "";

        // v2.4 : 착륙 공 (AGL 숫자를 읽어 지면까지 남은 높이를 공으로 표시)
        private readonly AltProbe alt = new AltProbe();
        private int tickNo;

        // v1.1.0 : Ctrl+Alt+R 기울기 변화율 (각속도 · 각가속도)
        private readonly MotionMeter rateM = new MotionMeter();
        private double rateT;
        private double rateDrawV;
        private double rateDrawA;
        private double rateDrawP;
        private bool rateDrawReady;
        private bool rateWas;
        private bool ballOn;
        private double ballAgl;
        private int ballShownAgl = -1;
        private int ballRead;               // 마지막으로 읽은 고도 (m)
        private double ballRate;            // 추정 상승/하강 속도 (m/s)
        private double ballT;               // 고도 숫자가 마지막으로 바뀐 시각 (초)
        private readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();

        // 잠깐 떴다 사라지는 안내
        private string toast = "";
        private int toastUntil;
        private bool toastOn;

        // 그리기 표면 (32bpp 알파 DIB)
        private IntPtr memDc = IntPtr.Zero;
        private IntPtr hDib = IntPtr.Zero;
        private IntPtr oldObj = IntPtr.Zero;
        private IntPtr bits = IntPtr.Zero;
        private Bitmap surface;
        private int surfW;
        private int surfH;

        // 그리는 동안만 쓰는 상태
        private Graphics G;
        private bool shadowPass;
        private readonly Dictionary<int, Font> fonts = new Dictionary<int, Font>();
        private StringFormat fmtCenter;

        internal HudForm()
        {
            cfg = HudSettings.Load();

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            Text = "160th_SOAR HUD";
            Name = "SoarHudForm";
            MinimizeBox = false;
            MaximizeBox = false;
            ControlBox = false;
            Bounds = HudRect();

            fmtCenter = new StringFormat();
            fmtCenter.Alignment = StringAlignment.Center;

            keepTimer = new System.Windows.Forms.Timer();
            keepTimer.Interval = 10000;
            keepTimer.Tick += new EventHandler(KeepTimer_Tick);
            keepTimer.Start();

            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 250;
            uiTimer.Tick += new EventHandler(UiTimer_Tick);

            // 기울기 연동 : 약 30Hz (다이얼 영역만 작게 읽으므로 가볍습니다)
            gyroTimer = new System.Windows.Forms.Timer();
            gyroTimer.Interval = 16;     // v2.5 : 약 60Hz (기울기 · 피치 매 틱, 고도는 두 틱에 한 번)
            gyroTimer.Tick += new EventHandler(GyroTimer_Tick);

            gyroOn = cfg.Gyro;
            gyroTimer.Start();      // v2.4 : 고도 읽기도 같은 타이머를 씁니다 (기울기 연동이 꺼져 있어도 돕니다)
            ShowToast(ModeNames[cfg.Mode], 9000);
        }

        // 주 모니터 정중앙 박스. 화면 하단 다이얼(기울기 측정 영역)과 겹치지 않게 높이를 제한합니다.
        private Rectangle HudRect()
        {
            Rectangle b = Screen.PrimaryScreen.Bounds;
            double s = b.Height / 1080.0;
            if (s < 0.6) { s = 0.6; }
            if (s > 3.0) { s = 3.0; }
            s = s * cfg.ScalePct / 100.0;
            scale = s;
            pxPerDeg = (b.Width / 2.0) / Math.Tan(cfg.Fov * Math.PI / 360.0) * Math.PI / 180.0;

            int w = (int)Math.Round(BaseW * s);
            int h = (int)Math.Round(BaseH * s);
            int maxH = (int)Math.Floor(b.Height * 0.64);
            if (h > maxH) { h = maxH; }
            if (w > b.Width) { w = b.Width; }
            return new Rectangle(b.X + (b.Width - w) / 2, b.Y + (b.Height - h) / 2, w, h);
        }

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

        // 켜져도 게임 포커스를 빼앗지 않습니다.
        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Render();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Render();
        }

        // ------------------------------------------------------------
        //  바깥(트레이 · 단축키)에서 쓰는 것들
        // ------------------------------------------------------------
        internal bool HudVisible
        {
            get { return hudVisible; }
        }

        internal string ColorName
        {
            get { return ColorNames[cfg.ColorIndex]; }
        }

        internal string ModeName
        {
            get { return ModeNames[cfg.Mode]; }
        }

        internal bool GyroOn
        {
            get { return gyroOn; }
        }

        internal bool PitchInvertOn
        {
            get { return cfg.PitchInvert; }
        }

        internal bool BallOn
        {
            get { return cfg.Ball; }
        }

        internal bool RateOn
        {
            get { return cfg.Rate; }
        }

        // v1.1.0 : Ctrl+Alt+R 기울기 변화율 HUD (기본 OFF)
        internal void ToggleRate()
        {
            cfg.Rate = !cfg.Rate;
            SaveCfg();
            rateM.Reset();
            rateT = 0.0;
            rateDrawV = 0.0;
            rateDrawA = 0.0;
            rateDrawP = 0.0;
            ShowToast(cfg.Rate ? "기울기 변화율 켜짐 (화면 오른쪽 위 · 0.1초 간격)" : "기울기 변화율 꺼짐", 2400);
            Render();
        }

        internal void TogglePitchInvert()
        {
            cfg.PitchInvert = !cfg.PitchInvert;
            SaveCfg();
            ShowToast(cfg.PitchInvert ? "피치 방향 : 반대로" : "피치 방향 : 기본", 2000);
            Render();
        }

        internal void ToggleBall()
        {
            cfg.Ball = !cfg.Ball;
            SaveCfg();
            ShowToast(cfg.Ball ? "착륙 공 켜짐 (모드 1 · AGL "
                + cfg.BallMax.ToString(CultureInfo.InvariantCulture) + "m 아래)" : "착륙 공 꺼짐", 2500);
            Render();
        }

        internal bool InvertOn
        {
            get { return cfg.Invert; }
        }

        internal string ScaleText
        {
            get { return cfg.ScalePct.ToString(CultureInfo.InvariantCulture) + "%"; }
        }

        internal string OffsetText
        {
            get
            {
                return "X " + cfg.OffX.ToString("+0;-0;0", CultureInfo.InvariantCulture)
                    + " · Y " + cfg.OffY.ToString("+0;-0;0", CultureInfo.InvariantCulture);
            }
        }

        private void SaveCfg()
        {
            if (!noSave)
            {
                cfg.Save();
            }
        }

        internal void Toggle()
        {
            hudVisible = !hudVisible;
            if (hudVisible)
            {
                ShowToast(ModeNames[cfg.Mode], 2500);
            }
            Render();
        }

        internal void CycleColor()
        {
            cfg.ColorIndex = (cfg.ColorIndex + 1) % Colors.Length;
            SaveCfg();
            ShowToast("색상 : " + ColorNames[cfg.ColorIndex], 2000);
            Render();
        }

        internal void CycleMode()
        {
            cfg.Mode = (cfg.Mode + 1) % ModeNames.Length;
            SaveCfg();
            ShowToast(ModeNames[cfg.Mode], 2500);
            Render();
        }

        internal void CycleScale()
        {
            cfg.ScalePct = (cfg.ScalePct == 80) ? 100 : ((cfg.ScalePct == 100) ? 120 : 80);
            SaveCfg();
            ShowToast("HUD 크기 : " + ScaleText, 2000);
            Rectangle want = HudRect();
            if (Bounds != want)
            {
                Bounds = want;      // OnSizeChanged 에서 다시 그립니다
            }
            else
            {
                Render();
            }
        }

        // ------------------------------------------------------------
        //  v2.7 기체별 프로필 · 탄착 보정
        //    Alt+8 : 기체 전환 (리틀버드 미니건 → 리틀버드 로켓 → 하복)
        //    Alt+9 : 방향키로 옮길 대상 선택 (조준선 전체 → 기총 탄착 → 로켓 탄착)
        //    Ctrl+Alt+방향키 : 선택한 대상을 1px 씩 이동 · Ctrl+Alt+Home : 그 대상만 초기화
        // ------------------------------------------------------------
        private static readonly string[] AdjustNames = new string[]
        {
            "조준선 전체", "기총 탄착점", "로켓 탄착점"
        };

        private int adjustTarget;       // 0 = 조준선 전체 · 1 = 기총 탄착 · 2 = 로켓 탄착

        internal string ProfileName
        {
            get { return HudSettings.ProfileNames[cfg.Profile]; }
        }

        internal string AdjustName
        {
            get { return AdjustNames[adjustTarget]; }
        }

        private string TargetText()
        {
            if (adjustTarget == 1)
            {
                return "기총 탄착  오른쪽 " + cfg.PipDx.ToString("+0;-0;0", CultureInfo.InvariantCulture)
                    + " · 위 " + cfg.PipDy.ToString("+0;-0;0", CultureInfo.InvariantCulture);
            }
            if (adjustTarget == 2)
            {
                return "로켓 탄착  오른쪽 " + cfg.RktDx.ToString("+0;-0;0", CultureInfo.InvariantCulture)
                    + " · 아래 " + cfg.RktDy.ToString("+0;-0;0", CultureInfo.InvariantCulture);
            }
            return "조준선  " + OffsetText;
        }

        internal void CycleProfile()
        {
            cfg.Profile = (cfg.Profile + 1) % HudSettings.ProfileCount;
            // 이 기체에 없는 표시를 조정 대상으로 잡고 있으면 조준선 전체로 되돌립니다.
            if ((adjustTarget == 1 && !cfg.ShowPip) || (adjustTarget == 2 && !cfg.ShowRkt))
            {
                adjustTarget = 0;
            }
            SaveCfg();
            ShowToast("기체 : " + ProfileName, 2500);
            Render();
        }

        internal void CycleAdjust()
        {
            for (int i = 0; i < 3; i++)
            {
                adjustTarget = (adjustTarget + 1) % 3;
                if (adjustTarget == 0 || (adjustTarget == 1 && cfg.ShowPip) || (adjustTarget == 2 && cfg.ShowRkt))
                {
                    break;
                }
            }
            ShowToast("조정 대상 : " + AdjustName + "  (Ctrl+Alt+방향키)", 3000);
            Render();
        }

        // 선택한 대상을 실제 탄착점에 맞게 1px 씩 옮깁니다.
        internal void Nudge(int dx, int dy)
        {
            if (adjustTarget == 1)
            {
                cfg.PipDx += dx;
                cfg.PipDy -= dy;        // 위쪽이 +
            }
            else if (adjustTarget == 2)
            {
                cfg.RktDx += dx;
                cfg.RktDy += dy;        // 아래쪽이 +
            }
            else
            {
                cfg.OffX += dx;
                cfg.OffY += dy;
            }
            cfg.Clamp();
            SaveCfg();
            ShowToast(TargetText(), 2000);
            Render();
        }

        internal void ResetOffset()
        {
            cfg.ResetTarget(adjustTarget);
            SaveCfg();
            ShowToast(AdjustName + " 초기화 (" + ProfileName + ")", 2000);
            Render();
        }

        internal void ToggleInvert()
        {
            cfg.Invert = !cfg.Invert;
            SaveCfg();
            ShowToast(cfg.Invert ? "기울기 방향 : 반대로" : "기울기 방향 : 기본", 2000);
            Render();
        }

        internal string GyroStateText()
        {
            if (!gyroOn)
            {
                return "꺼짐 (고정형)";
            }
            if (!gyroTilt)
            {
                return "켜짐 · " + gyro.State;
            }
            return "켜짐 · " + gyroRoll.ToString("0.0", CultureInfo.InvariantCulture) + "°";
        }

        internal void ToggleGyro()
        {
            gyroOn = !gyroOn;
            cfg.Gyro = gyroOn;
            SaveCfg();
            gyro.Reset();
            gyroTilt = false;
            gyroRoll = 0.0;
            gyroPitch = 0.0;
            ShowToast(gyroOn ? "기울기 연동 켜짐" : "기울기 연동 꺼짐 (고정형)", 2000);
            Render();
        }

        private void ShowToast(string text, int ms)
        {
            toast = text;
            toastUntil = Environment.TickCount + ms;
            toastOn = true;
            if (uiTimer != null)
            {
                uiTimer.Start();
            }
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            if (!toastOn)
            {
                uiTimer.Stop();
                return;
            }
            if (Environment.TickCount - toastUntil >= 0)
            {
                toastOn = false;
                uiTimer.Stop();
                Render();
            }
        }

        // 약 30Hz 로 다이얼(기울기)과 고도 숫자만 훑어 봅니다. 값이 변했을 때만 다시 그립니다.
        private void GyroTimer_Tick(object sender, EventArgs e)
        {
            if (!hudVisible || cfg.Mode == 2)
            {
                // 심플 중앙점에는 기울일 것이 없습니다. 돌아오면 처음부터 다시 잡습니다.
                if (gyroTilt || ballOn)
                {
                    gyroTilt = false;
                    gyroRoll = 0.0;
                    gyroPitch = 0.0;
                    ballOn = false;
                    Render();
                }
                gyro.Reset();
                alt.Reset();
                return;
            }

            bool dirty = false;

            tickNo++;

            // v1.1.0 : 기울기 변화율 — 0.1초에 한 번만 계산합니다.
            //          Alt+4 가 켜져 있으면 그때 재고 있는 값을 그대로 받아 씁니다.
            if (cfg.Rate)
            {
                double rt = clock.Elapsed.TotalSeconds;
                if (rt - rateT >= MotionMeter.Interval)
                {
                    rateT = rt;
                    if (gyroOn && gyroTilt)
                    {
                        rateM.Feed(gyro.RollDeg, gyro.PitchPx, rt, true, true);
                    }
                    else
                    {
                        rateM.Sample(rt, Bounds);
                    }
                    if (Math.Abs(rateM.Rate - rateDrawV) >= 0.1
                        || Math.Abs(rateM.Acc - rateDrawA) >= 0.5
                        || Math.Abs(rateM.PitchRate - rateDrawP) >= 0.1
                        || rateM.Ready != rateDrawReady)
                    {
                        dirty = true;
                    }
                }
            }
            else if (rateWas)
            {
                rateM.Reset();
                rateDrawV = 0.0;
                rateDrawA = 0.0;
                rateDrawP = 0.0;
                dirty = true;
            }

            if (gyroOn)      // v2.5 : 기울기 · 피치는 매 틱(약 60Hz) 읽습니다
            {
                gyro.Sample(Bounds);
                bool live = gyro.Ready;
                if (live != gyroTilt)
                {
                    gyroTilt = live;
                    gyroRoll = gyro.RollDeg;
                    gyroPitch = gyro.PitchPx;
                    dirty = true;
                }
                else if (!live)
                {
                    if (gyroShown != gyro.State)
                    {
                        dirty = true;
                    }
                }
                else if (Math.Abs(gyro.RollDeg - gyroRoll) >= 0.15
                    || Math.Abs(gyro.PitchPx - gyroPitch) >= 0.15)
                {
                    gyroRoll = gyro.RollDeg;
                    gyroPitch = gyro.PitchPx;
                    dirty = true;
                }
            }

            // 고도 : 초당 약 30번 읽습니다. 게임 숫자는 1m 단위로만 바뀌므로,
            //        숫자가 바뀌는 간격으로 하강 속도를 구해 그 사이를 이어서 그립니다 (공이 끊기지 않고 내려옴).
            if (cfg.Ball && cfg.Mode == 0)
            {
                if ((tickNo & 1) == 1)
                {
                    alt.Sample();
                }
                double now = clock.Elapsed.TotalSeconds;
                if (alt.Valid != ballOn)
                {
                    ballOn = alt.Valid;
                    ballRead = alt.Value;
                    ballAgl = alt.Value;
                    ballRate = 0.0;
                    ballT = now;
                    dirty = true;
                }
                else if (ballOn)
                {
                    if (alt.Value != ballRead)
                    {
                        double dt = now - ballT;
                        if (dt > 0.02 && dt < 1.5)
                        {
                            double r = (alt.Value - ballRead) / dt;
                            if (r > 40.0) { r = 40.0; }
                            if (r < -40.0) { r = -40.0; }
                            ballRate = (ballRate == 0.0) ? r : (ballRate + 0.5 * (r - ballRate));
                        }
                        else
                        {
                            ballRate = 0.0;
                        }
                        ballRead = alt.Value;
                        ballT = now;
                        dirty = true;       // 숫자 표시는 즉시 갱신
                    }
                    else if (now - ballT > 0.7)
                    {
                        ballRate = 0.0;     // 숫자가 멈췄으면 공도 멈춥니다
                    }

                    double lead = ballRate * (now - ballT);
                    if (lead > 0.9) { lead = 0.9; }
                    if (lead < -0.9) { lead = -0.9; }
                    double target = ballRead + lead;
                    if (target < 0.0) { target = 0.0; }
                    double diff = target - ballAgl;
                    if (Math.Abs(diff) > 0.01)
                    {
                        bool wasIn = ballAgl <= cfg.BallMax + 0.5;
                        ballAgl += 0.55 * diff;
                        if (wasIn || ballAgl <= cfg.BallMax + 0.5)
                        {
                            dirty = true;
                        }
                    }
                }
            }
            else if (ballOn)
            {
                ballOn = false;
                alt.Reset();
                dirty = true;
            }

            if (dirty)
            {
                Render();
            }
        }

        // 해상도·모니터 구성이 바뀌었을 때만 창을 다시 맞추고,
        // TopMost 가 '실제로 풀렸을 때만' 다시 올립니다.
        private void KeepTimer_Tick(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            Rectangle want = HudRect();
            if (Bounds != want)
            {
                Bounds = want;
            }

            if (!Win32.IsTopMost(Handle))
            {
                Win32.SetWindowPos(Handle, Win32.HWND_TOPMOST, 0, 0, 0, 0,
                    Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
            }
        }

        // ------------------------------------------------------------
        //  그리기 표면
        // ------------------------------------------------------------
        private bool EnsureSurface(int w, int h)
        {
            if (w < 8 || h < 8)
            {
                return false;
            }
            if (surface != null && surfW == w && surfH == h)
            {
                return true;
            }
            FreeSurface();

            Win32.BITMAPINFOHEADER bi = new Win32.BITMAPINFOHEADER();
            bi.biSize = 40;
            bi.biWidth = w;
            bi.biHeight = -h;       // 위에서 아래로
            bi.biPlanes = 1;
            bi.biBitCount = 32;
            bi.biCompression = 0;

            IntPtr screen = Win32.GetDC(IntPtr.Zero);
            try
            {
                memDc = Win32.CreateCompatibleDC(screen);
                hDib = Win32.CreateDIBSection(screen, ref bi, 0, out bits, IntPtr.Zero, 0);
            }
            finally
            {
                Win32.ReleaseDC(IntPtr.Zero, screen);
            }
            if (memDc == IntPtr.Zero || hDib == IntPtr.Zero || bits == IntPtr.Zero)
            {
                FreeSurface();
                return false;
            }
            oldObj = Win32.SelectObject(memDc, hDib);
            surface = new Bitmap(w, h, w * 4, PixelFormat.Format32bppPArgb, bits);
            surfW = w;
            surfH = h;
            return true;
        }

        private void FreeSurface()
        {
            if (surface != null)
            {
                surface.Dispose();
                surface = null;
            }
            if (memDc != IntPtr.Zero)
            {
                if (oldObj != IntPtr.Zero)
                {
                    Win32.SelectObject(memDc, oldObj);
                    oldObj = IntPtr.Zero;
                }
                Win32.DeleteDC(memDc);
                memDc = IntPtr.Zero;
            }
            if (hDib != IntPtr.Zero)
            {
                Win32.DeleteObject(hDib);
                hDib = IntPtr.Zero;
            }
            bits = IntPtr.Zero;
            surfW = 0;
            surfH = 0;
        }

        // 표면에 그리고 창에 올립니다.
        private void Render()
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }
            Rectangle b = Bounds;
            if (!EnsureSurface(b.Width, b.Height))
            {
                return;
            }
            PaintSurface();

            Win32.POINT dst = new Win32.POINT();
            dst.X = b.X;
            dst.Y = b.Y;
            Win32.SIZE sz = new Win32.SIZE();
            sz.CX = surfW;
            sz.CY = surfH;
            Win32.POINT src = new Win32.POINT();
            Win32.BLENDFUNCTION bf = new Win32.BLENDFUNCTION();
            bf.BlendOp = 0;                 // AC_SRC_OVER
            bf.BlendFlags = 0;
            bf.SourceConstantAlpha = 255;
            bf.AlphaFormat = 1;             // AC_SRC_ALPHA

            IntPtr screen = Win32.GetDC(IntPtr.Zero);
            try
            {
                Win32.UpdateLayeredWindow(Handle, screen, ref dst, ref sz, memDc, ref src, 0, ref bf, 2);
            }
            finally
            {
                Win32.ReleaseDC(IntPtr.Zero, screen);
            }
        }

        private void PaintSurface()
        {
            using (Graphics g = Graphics.FromImage(surface))
            {
                g.Clear(Color.Transparent);
                gyroShown = gyro.State;
                if (!hudVisible)
                {
                    return;
                }
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                G = g;
                try
                {
                    shadowPass = true;      // 1) 어두운 테두리
                    Scene();
                    shadowPass = false;     // 2) 본 색
                    Scene();
                }
                finally
                {
                    G = null;
                }
                rateWas = cfg.Rate && cfg.Mode != 2;
            }
        }

        // 확인용 : 화면 대신 PNG 로 저장합니다 (--shot). 왼쪽은 어두운 배경, 오른쪽은 밝은 배경.
        internal void SaveShot(string path, int mode, double roll, double pitch, double agl, int profile, int adjust)
        {
            noSave = true;
            if (profile >= 0 && profile < HudSettings.ProfileCount)
            {
                cfg.Profile = profile;
            }
            if (adjust >= 0 && adjust <= 2)
            {
                adjustTarget = adjust;
            }
            if (agl >= 0.0)
            {
                ballOn = true;
                ballRead = (int)Math.Round(agl);
                ballAgl = agl;
            }
            if (mode >= 0 && mode < ModeNames.Length)
            {
                cfg.Mode = mode;
            }
            gyroOn = true;
            gyroTilt = true;
            gyroRoll = roll;
            gyroPitch = pitch;
            toastOn = true;
            toast = ModeNames[cfg.Mode];
            Rectangle r = HudRect();
            if (!EnsureSurface(r.Width, r.Height))
            {
                return;
            }
            PaintSurface();
            using (Bitmap o = new Bitmap(surfW, surfH, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(o))
                {
                    using (SolidBrush a = new SolidBrush(Color.FromArgb(52, 60, 48)))
                    using (SolidBrush b2 = new SolidBrush(Color.FromArgb(205, 196, 172)))
                    {
                        g.FillRectangle(a, 0, 0, surfW / 2, surfH);
                        g.FillRectangle(b2, surfW / 2, 0, surfW - surfW / 2, surfH);
                    }
                    g.DrawImage(surface, 0, 0, surfW, surfH);
                }
                o.Save(path, ImageFormat.Png);
            }
        }

        // ------------------------------------------------------------
        //  그리기 도우미 (테두리 패스 / 본색 패스 공용)
        // ------------------------------------------------------------
        private static Color A(Color c, double f)
        {
            int a = (int)Math.Round(255.0 * f);
            if (a < 0) { a = 0; }
            if (a > 255) { a = 255; }
            return Color.FromArgb(a, c.R, c.G, c.B);
        }

        private static Color ShadowOf(Color c)
        {
            return Color.FromArgb(c.A * 135 / 255, 0, 0, 0);
        }

        private void Ln(float x1, float y1, float x2, float y2, Color c, float w)
        {
            if (shadowPass)
            {
                using (Pen p = new Pen(ShadowOf(c), w + 2.0f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    G.DrawLine(p, x1, y1, x2, y2);
                }
                return;
            }
            using (Pen p = new Pen(c, w))
            {
                G.DrawLine(p, x1, y1, x2, y2);
            }
        }

        private void Dash(float x1, float y1, float x2, float y2, Color c, float w, float on, float off)
        {
            float dx = x2 - x1;
            float dy = y2 - y1;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 1.0f || on + off < 1.0f)
            {
                return;
            }
            float ux = dx / len;
            float uy = dy / len;
            for (float t = 0.0f; t < len; t += on + off)
            {
                float e = Math.Min(t + on, len);
                Ln(x1 + ux * t, y1 + uy * t, x1 + ux * e, y1 + uy * e, c, w);
            }
        }

        // 각도 : 3시 방향이 0°, 시계 방향으로 증가 (6시 = 90°, 12시 = 270°)
        private void Arc(float cx, float cy, float r, float start, float sweep, Color c, float w)
        {
            if (r < 1.0f)
            {
                return;
            }
            using (Pen p = new Pen(shadowPass ? ShadowOf(c) : c, shadowPass ? w + 2.0f : w))
            {
                G.DrawArc(p, cx - r, cy - r, r * 2.0f, r * 2.0f, start, sweep);
            }
        }

        private void DotArc(float cx, float cy, float r, float start, float sweep, Color c, float w, float step, float on)
        {
            for (float a = start; a < start + sweep - 0.01f; a += step)
            {
                Arc(cx, cy, r, a, Math.Min(on, start + sweep - a), c, w);
            }
        }

        private void Disc(float cx, float cy, float r, Color c)
        {
            float rr = shadowPass ? r + 1.0f : r;
            using (SolidBrush br = new SolidBrush(shadowPass ? ShadowOf(c) : c))
            {
                G.FillEllipse(br, cx - rr, cy - rr, rr * 2.0f, rr * 2.0f);
            }
        }

        private void Tri(float x1, float y1, float x2, float y2, float x3, float y3, Color c)
        {
            PointF[] pts = new PointF[] { new PointF(x1, y1), new PointF(x2, y2), new PointF(x3, y3) };
            if (shadowPass)
            {
                using (Pen p = new Pen(ShadowOf(c), 2.0f))
                {
                    p.LineJoin = LineJoin.Round;
                    G.DrawPolygon(p, pts);
                }
                return;
            }
            using (SolidBrush br = new SolidBrush(c))
            {
                G.FillPolygon(br, pts);
            }
        }

        private Font FontOf(float px, bool bold)
        {
            int key = (int)Math.Round(px * 4.0f) * 2 + (bold ? 1 : 0);
            Font f;
            if (!fonts.TryGetValue(key, out f))
            {
                f = new Font("Malgun Gothic", px, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
                fonts[key] = f;
            }
            return f;
        }

        private void Txt(string s, float x, float y, float px, Color c, bool bold, bool center)
        {
            if (s == null || s.Length == 0)
            {
                return;
            }
            if (px < 9.0f)
            {
                px = 9.0f;
            }
            Font f = FontOf(px, bold);
            if (shadowPass)
            {
                using (SolidBrush br = new SolidBrush(Color.FromArgb(c.A * 150 / 255, 0, 0, 0)))
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float ox = (i == 0) ? -1f : ((i == 1) ? 1f : 0f);
                        float oy = (i == 2) ? -1f : ((i == 3) ? 1f : 0f);
                        if (center) { G.DrawString(s, f, br, x + ox, y + oy, fmtCenter); }
                        else { G.DrawString(s, f, br, x + ox, y + oy); }
                    }
                }
                return;
            }
            using (SolidBrush br = new SolidBrush(c))
            {
                if (center) { G.DrawString(s, f, br, x, y, fmtCenter); }
                else { G.DrawString(s, f, br, x, y); }
            }
        }

        // 기체 기울기만큼 돌린 좌표계를 엽니다 (조준점 ax,ay 를 축으로 회전 · 피치만큼 위아래 이동)
        private GraphicsState BeginWorld(float ax, float ay, float roll, float pitch)
        {
            GraphicsState st = G.Save();
            G.TranslateTransform(ax, ay);
            G.RotateTransform(-roll);
            G.TranslateTransform(-ax, -ay + pitch);
            return st;
        }

        // ------------------------------------------------------------
        //  장면
        // ------------------------------------------------------------
        private void Scene()
        {
            Color c = Colors[cfg.ColorIndex];
            float s = (float)scale;
            float ax = surfW / 2.0f + cfg.OffX * s;
            float ay = surfH / 2.0f + cfg.OffY * s;

            bool tilt = gyroOn && gyroTilt;
            float roll = 0.0f;
            float pitch = 0.0f;
            if (tilt)
            {
                // 다이얼의 짧은 선은 뒤에서 본 '기체' 의 기울기입니다 (왼쪽 뱅크 = 왼쪽이 내려감).
                // 조종석에서 보는 실제 수평선은 그 반대로 기울므로 부호를 뒤집습니다.
                // v2.3 : 실제 게임에서 확인한 방향으로 기본값을 맞췄습니다 (Alt+5 로 언제든 뒤집기).
                roll = (float)(cfg.Invert ? -gyroRoll : gyroRoll);
                // 피치(도 · 기수 올림 +) : 기수를 들면 수평선은 아래로 내려갑니다.
                // PFD 사다리는 5° 가 46u(= 38.6px @1080p) 이므로 1° = 7.73px.
                pitch = (float)((cfg.PitchInvert ? -gyroPitch : gyroPitch) * 7.728 * 0.6 * s * cfg.PitchGain);     // v2.6 : 이동 폭 60%
            }

            if (cfg.Mode == 0)
            {
                ScenePilot(ax, ay, s, c, roll, pitch);
            }
            else if (cfg.Mode == 1)
            {
                SceneGun(ax, ay, s, c, roll, pitch);
            }
            else
            {
                SceneSimple(ax, ay, s, c);
            }

            if (cfg.Mode != 2)
            {
                DrawGyroTag(s, c, tilt, roll);
                if (cfg.Rate)
                {
                    DrawRateTag(s, c);
                }
            }
            if (cfg.Mode == 1)
            {
                // 지금 적용 중인 기체 프로필 (조정 중이면 대상도 함께)
                string pn = ProfileName;
                if (adjustTarget != 0)
                {
                    pn = pn + "  ·  조정: " + AdjustName;
                }
                Txt(pn, surfW / 2.0f - 205.0f * s + 7.0f * s, surfH / 2.0f - 232.0f * s + 17.0f * s,
                    11.5f * s, A(c, 0.85), false, false);
            }
            if (toastOn)
            {
                Txt(toast, surfW / 2.0f, 6.0f * s, 15.0f * s, A(c, 0.95), true, true);
                Txt(HintText, surfW / 2.0f, surfH - 22.0f * s, 11.0f * s, A(c, 0.70), false, true);
            }
        }

        // 좌측 상단 : 기울기 연동 상태
        private void DrawGyroTag(float s, Color c, bool tilt, float roll)
        {
            if (!gyroOn)
            {
                return;
            }
            float x = surfW / 2.0f - 205.0f * s;
            float y = surfH / 2.0f - 232.0f * s;
            Color col = tilt ? A(c, 0.90) : A(c, 0.45);
            Disc(x, y + 8.0f * s, 2.5f * s, col);
            string t;
            if (tilt)
            {
                float a = Math.Abs(roll);
                string side = (a < 0.5f) ? "" : ((roll > 0.0f) ? "R " : "L ");
                double pd = cfg.PitchInvert ? -gyroPitch : gyroPitch;
                t = "GYRO " + side + a.ToString("0", CultureInfo.InvariantCulture) + "°  P "
                    + pd.ToString("+0;-0;0", CultureInfo.InvariantCulture) + "°";
            }
            else
            {
                t = "GYRO " + gyroShown;
            }
            Txt(t, x + 7.0f * s, y, 11.5f * s, col, false, false);
        }

        // 우측 상단 : 기울기 변화율 (각속도 · 각가속도 · 피치 변화율)
        //   Ctrl+Alt+R 로 켭니다. 다이얼을 읽어 계산한 값이고, 게임에는 아무것도 보내지 않습니다.
        private void DrawRateTag(float s, Color c)
        {
            float x = surfW / 2.0f + 110.0f * s;
            float y = surfH / 2.0f - 232.0f * s;
            float fs = 11.5f * s;
            float lh = 14.0f * s;
            Color col = rateM.Ready ? A(c, 0.88) : A(c, 0.42);
            Color dim = rateM.Ready ? A(c, 0.62) : A(c, 0.35);

            string v = rateM.Ready ? Fmt1(rateM.Rate) : " -- ";
            string a = rateM.Ready ? Fmt1(rateM.Acc) : " -- ";
            string p = rateM.Ready ? Fmt1(rateM.PitchRate) : " -- ";
            Txt("ROT " + v + " \u00B0/s", x, y, fs, col, false, false);
            Txt("ACC " + a + " \u00B0/s\u00B2", x, y + lh, fs, dim, false, false);
            Txt("PIT " + p + " \u00B0/s", x, y + lh * 2.0f, fs, dim, false, false);

            // 각속도 막대 : 가운데가 0, 좌우 ±60°/s
            float bx = x + 2.0f * s;
            float by = y + lh * 3.0f - 3.0f * s;
            float bw = 96.0f * s;
            float mid = bx + bw * 0.5f;
            float tw = Math.Max(1.0f, 1.1f * s);
            Ln(bx, by, bx + bw, by, A(c, 0.35), tw);
            Ln(mid, by - 3.0f * s, mid, by + 3.0f * s, A(c, 0.55), tw);
            if (rateM.Ready)
            {
                double r = rateM.Rate;
                if (r > 60.0) { r = 60.0; }
                if (r < -60.0) { r = -60.0; }
                Disc(mid + (float)(r / 60.0) * (bw * 0.5f), by, 2.2f * s, col);
            }

            rateDrawV = rateM.Rate;
            rateDrawA = rateM.Acc;
            rateDrawP = rateM.PitchRate;
            rateDrawReady = rateM.Ready;
        }

        // +12.3 / -45.6 / 0.0
        private static string Fmt1(double v)
        {
            if (Math.Abs(v) < 0.05) { v = 0.0; }
            return v.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture);
        }

        // ------------------------------------------------------------
        //  모드 1 : PFD 스타일 비행 · 착륙 가이드
        //    - 수평선 · 윙 바 · 피치 사다리 · 롤 포인터 : 기체 기울기를 따라 움직임
        //    - 롤 아크 · 중앙 십자 · LDG 착륙 박스 : 화면(기체) 고정
        // ------------------------------------------------------------
        private void ScenePilot(float ax, float ay, float s, Color c, float roll, float pitch)
        {
            float u = 0.84f * s;                 // v1.2 와 같은 크기
            float lw = Math.Max(1.6f, 1.9f * s);  // 굵은 선
            float tw = Math.Max(1.1f, 1.2f * s);  // 가는 선
            Color mid = A(c, 0.75);
            Color dim = A(c, 0.60);
            Color faint = A(c, 0.38);

            float halfWing = 150.0f * u;
            float inner = 34.0f * u;
            float cap = 6.0f * u;
            float spanL = Math.Min(Math.Max(220.0f * u, surfW * 0.32f), surfW / 2.0f - 8.0f * u);
            float r = 150.0f * u;

            // --- 기체 기울기를 따라 움직이는 부분 ---
            GraphicsState st = BeginWorld(ax, ay, roll, pitch);

            Ln(ax - spanL, ay, ax - halfWing - 18.0f * u, ay, faint, tw);
            Ln(ax + halfWing + 18.0f * u, ay, ax + spanL, ay, faint, tw);
            Ln(ax - halfWing, ay, ax - inner, ay, c, lw);
            Ln(ax + inner, ay, ax + halfWing, ay, c, lw);
            Ln(ax - halfWing, ay - cap, ax - halfWing, ay + cap, c, lw);
            Ln(ax + halfWing, ay - cap, ax + halfWing, ay + cap, c, lw);
            Ln(ax - inner, ay - 4.0f * u, ax - inner, ay + 4.0f * u, mid, tw);
            Ln(ax + inner, ay - 4.0f * u, ax + inner, ay + 4.0f * u, mid, tw);

            // 피치 사다리 ±5 / ±10 / ±15
            float gap = 64.0f * u;
            float tick = 5.0f * u;
            for (int i = 1; i <= 3; i++)
            {
                float step = 46.0f * i * u;
                float seg = (52.0f - 6.0f * (i - 1)) * u;
                float yUp = ay - step;
                float yDn = ay + step;

                Ln(ax - gap - seg, yUp, ax - gap, yUp, dim, tw);
                Ln(ax + gap, yUp, ax + gap + seg, yUp, dim, tw);
                Ln(ax - gap - seg, yUp, ax - gap - seg, yUp + tick, dim, tw);
                Ln(ax + gap + seg, yUp, ax + gap + seg, yUp + tick, dim, tw);

                // 아래쪽(기수 내림)은 점선으로 구분
                Dash(ax - gap - seg, yDn, ax - gap, yDn, dim, tw, 6.0f * u, 4.0f * u);
                Dash(ax + gap, yDn, ax + gap + seg, yDn, dim, tw, 6.0f * u, 4.0f * u);
                Ln(ax - gap - seg, yDn - tick, ax - gap - seg, yDn, dim, tw);
                Ln(ax + gap + seg, yDn - tick, ax + gap + seg, yDn, dim, tw);

                string num = (i * 5).ToString(CultureInfo.InvariantCulture);
                float fs = 11.0f * s;
                float lx = ax - gap - seg - 13.0f * u;
                float rx = ax + gap + seg + 13.0f * u;
                Txt(num, lx, yUp - 7.5f * s, fs, dim, false, true);
                Txt(num, rx, yUp - 7.5f * s, fs, dim, false, true);
                Txt(num, lx, yDn - 7.5f * s, fs, dim, false, true);
                Txt(num, rx, yDn - 7.5f * s, fs, dim, false, true);
            }
            G.Restore(st);

            // 롤 포인터 (아크 안쪽 · 기울기만 따라감 = 현재 뱅크 각을 가리킴)
            st = BeginWorld(ax, ay, roll, 0.0f);
            Tri(ax, ay - r + 3.0f * u, ax - 6.0f * u, ay - r + 13.0f * u, ax + 6.0f * u, ay - r + 13.0f * u, c);
            G.Restore(st);

            // --- 화면 고정 : 롤 아크 0 / ±15 / ±30 / ±45 ---
            Arc(ax, ay, r, 220.0f, 100.0f, A(c, 0.55), tw);
            int[] marks = new int[] { -45, -30, -15, 0, 15, 30, 45 };
            for (int i = 0; i < marks.Length; i++)
            {
                double rad = marks[i] * Math.PI / 180.0;
                float sin = (float)Math.Sin(rad);
                float cos = (float)Math.Cos(rad);
                float len = (marks[i] == 0) ? 10.0f * u : 6.0f * u;
                Ln(ax + r * sin, ay - r * cos, ax + (r + len) * sin, ay - (r + len) * cos,
                    (marks[i] == 0) ? mid : dim, tw);
            }
            Tri(ax, ay - r - 18.0f * u, ax - 6.0f * u, ay - r - 11.0f * u, ax + 6.0f * u, ay - r - 11.0f * u, mid);

            // --- 화면 고정 : 착륙 정렬 가이드 ---
            float top = ay + 152.0f * u;
            float bot = ay + 268.0f * u;
            float topHalf = 88.0f * u;
            float botHalf = 38.0f * u;
            float arm = 16.0f * u;
            Dash(ax, ay + 26.0f * u, ax, bot, faint, tw, 4.0f * u, 4.0f * u);
            Ln(ax - topHalf, top, ax - botHalf, bot, faint, tw);
            Ln(ax + topHalf, top, ax + botHalf, bot, faint, tw);
            Ln(ax - botHalf, bot, ax + botHalf, bot, faint, tw);
            Ln(ax - botHalf, bot, ax - botHalf + arm, bot, mid, lw);
            Ln(ax - botHalf, bot - arm, ax - botHalf, bot, mid, lw);
            Ln(ax + botHalf - arm, bot, ax + botHalf, bot, mid, lw);
            Ln(ax + botHalf, bot - arm, ax + botHalf, bot, mid, lw);
            Ln(ax - topHalf, top, ax - topHalf + arm, top, mid, lw);
            Ln(ax - topHalf, top, ax - topHalf, top + arm, mid, lw);
            Ln(ax + topHalf - arm, top, ax + topHalf, top, mid, lw);
            Ln(ax + topHalf, top, ax + topHalf, top + arm, mid, lw);
            Txt("LDG", ax, bot + 4.0f * u, 11.5f * s, A(c, 0.80), true, true);

            // --- 착륙 공 : AGL 이 줄수록 공이 바닥선(지면)으로 내려옵니다 ---
            //     눈금은 낮은 고도일수록 넓게(제곱근) 잡아 접지 직전이 잘 보이게 했습니다.
            ballShownAgl = ballOn ? ballRead : -1;      // 숫자는 게임에서 읽은 값 그대로
            if (cfg.Ball && ballOn && ballAgl <= cfg.BallMax + 0.5)
            {
                float maxA = cfg.BallMax;
                float aglNow = (float)Math.Max(0.0, Math.Min(ballAgl, maxA));
                float span = bot - top;
                float rb = 7.5f * u;
                float by = bot - rb - (float)Math.Sqrt(aglNow / maxA) * span;

                int[] bmarks = new int[] { 5, 10, 30 };
                for (int i = 0; i < bmarks.Length; i++)
                {
                    if (bmarks[i] >= maxA) { continue; }
                    float my = bot - rb - (float)Math.Sqrt(bmarks[i] / maxA) * span;    // 공의 중심 기준
                    Ln(ax + 11.0f * u, my, ax + 19.0f * u, my, dim, tw);
                    Txt(bmarks[i].ToString(CultureInfo.InvariantCulture), ax + 22.0f * u, my - 7.5f * s, 10.5f * s, dim, false, false);
                }

                if (aglNow <= 10.0f)
                {
                    Disc(ax, by, rb, c);                                        // 10m 아래 : 꽉 찬 공
                    Ln(ax - botHalf, bot, ax + botHalf, bot, c, lw);           // 지면선 강조
                }
                else
                {
                    Arc(ax, by, rb, 0.0f, 360.0f, c, lw);                       // 그 위 : 빈 공
                }
                Txt(ballShownAgl.ToString(CultureInfo.InvariantCulture) + "m", ax - rb - 22.0f * u, by - 8.5f * s,
                    12.5f * s, c, true, true);
            }

            // --- 화면 고정 : 중앙 십자 (기수 방향) ---
            float cg = 7.0f * u;
            float cl = 19.0f * u;
            Ln(ax - cl, ay, ax - cg, ay, c, lw);
            Ln(ax + cg, ay, ax + cl, ay, c, lw);
            Ln(ax, ay - cl, ax, ay - cg, c, lw);
            Ln(ax, ay + cg, ax, ay + cl, c, lw);
            Disc(ax, ay, 1.6f * s, c);
        }

        // ------------------------------------------------------------
        //  모드 2 : 공격헬기 사격 (인게임 반사 조준기 모양 · 시즌 3 탄착 기준)
        //    - 화면(기체) 고정 : 원형 레티클 · 중심 링 · 좌/우/위 조준선
        //                        MG 원(미니건 원거리 탄착) · 로켓 점 · 근접 표시
        //    - 기울기 연동     : 수평선(롤+피치) · 거리 눈금(항상 중력 방향을 향함)
        //
        //  시즌 3 (0.3.0) 커뮤니티 자료 요약
        //    · AH-6M 미니건 : 25 MOA · 유효 800m · 두 줄기가 약 30m 에서 교차
        //        30m 안쪽 = 중심 아래 / 30m 근처 = 정중앙 / 그 너머 = 오른쪽 위
        //    · AH-6R 70mm 로켓 : 25 MOA(예전 6) · 1,430m/s → 낙차는 거의 없음
        //        75~100m = 정중앙 / 원거리 = 중심 바로 아래 / 근접 = 좌우로 갈라짐
        //    MG 원 · 로켓 점의 크기는 25 MOA 탄퍼짐(시야각 fov 기준)과 같게 그립니다.
        // ------------------------------------------------------------
        private void SceneGun(float ax, float ay, float s, Color c, float roll, float pitch)
        {
            float lw = Math.Max(1.7f, 2.0f * s);
            float tw = Math.Max(1.1f, 1.25f * s);
            Color mid = A(c, 0.78);
            Color dim = A(c, 0.55);

            float R = 58.0f * s;        // 바깥 링
            float ri = 12.0f * s;       // 중심 링
            float reach = 86.0f * s;    // 좌우 조준선 끝

            // 25 MOA 탄퍼짐의 화면상 반지름 (실제 픽셀 · HUD 크기 설정과 무관)
            float moaR = (float)(cfg.Moa / 60.0 * 0.5 * pxPerDeg);
            if (moaR < 2.5f) { moaR = 2.5f; }
            if (moaR > 40.0f) { moaR = 40.0f; }

            // --- 기울기 연동 : 수평선 ---
            GraphicsState st = BeginWorld(ax, ay, roll, pitch);
            float h0 = 104.0f * s;
            float h1 = 270.0f * s;
            Ln(ax - h1, ay, ax - h0, ay, dim, tw);
            Ln(ax + h0, ay, ax + h1, ay, dim, tw);
            Ln(ax - h1, ay - 5.0f * s, ax - h1, ay + 5.0f * s, dim, tw);
            Ln(ax + h1, ay - 5.0f * s, ax + h1, ay + 5.0f * s, dim, tw);
            Ln(ax - h0, ay, ax - h0, ay + 5.0f * s, dim, tw);
            Ln(ax + h0, ay, ax + h0, ay + 5.0f * s, dim, tw);
            G.Restore(st);

            // --- 기울기 연동 : 거리 눈금 2 · 4 · 6 (x100m) — 조준점에서 중력 방향으로 늘어짐 ---
            st = BeginWorld(ax, ay, roll, 0.0f);
            float yTop = ay + (float)cfg.DropTop * s;
            float step = (float)cfg.DropStep * s;
            float yBot = yTop + step * (DropCount - 1);
            Dash(ax, ay + ri + 4.0f * s, ax, yBot + 10.0f * s, mid, tw, 5.0f * s, 4.0f * s);
            for (int i = 0; i < DropCount; i++)
            {
                float y = yTop + step * i;
                float w = (9.0f - 1.5f * i) * s;
                Ln(ax - w, y, ax + w, y, c, tw);
                Txt(((i + 1) * 2).ToString(CultureInfo.InvariantCulture), ax + w + 4.0f * s, y - 7.5f * s,
                    10.5f * s, dim, false, false);
            }
            G.Restore(st);

            // --- 화면 고정 : 원형 레티클 ---
            // 아래쪽 좌우는 실선, 위쪽 좌우는 점선 (3시 · 6시 · 9시 · 12시는 비움)
            Arc(ax, ay, R, 10.0f, 58.0f, c, lw);        // 우하
            Arc(ax, ay, R, 112.0f, 58.0f, c, lw);       // 좌하
            DotArc(ax, ay, R, 190.0f, 70.0f, c, lw, 7.0f, 2.6f);    // 좌상
            DotArc(ax, ay, R, 280.0f, 70.0f, c, lw, 7.0f, 2.6f);    // 우상

            float xcx = ax + (float)cfg.PipDx * s;
            float xcy = ay - (float)cfg.PipDy * s;
            if (cfg.Profile == 0)
            {
                // v2.8 리틀버드 미니건 : 중앙 X 조준선
                //   오른쪽 위 팔 = 빨간색 (원거리 탄착 방향) · 왼쪽 아래 팔 = 굵게
                // v2.9 : X 의 중심 = 실제 탄착군 위치 (Alt+9 기총 탄착점 → Ctrl+Alt+방향키로 이동)
                // v1.2.0 : X 중심을 축으로 기체 기울기(roll)만큼 제자리 회전
                //          (피치는 X 무게중심을 옮기지 않도록 0 으로 둡니다 · roll = 0 이면 정자세)
                GraphicsState xst = BeginWorld(xcx, xcy, roll, 0.0f);
                DrawX(xcx, xcy, 5.0f * s, 46.0f * s, s, c, lw);
                G.Restore(xst);
            }
            else
            {
                // v1.3.0 : 조준선 중심(ax, ay)을 축으로 기체 기울기(roll)만큼 회전
                //          (피치는 조준선 중심을 옮기지 않도록 0 유지 · roll = 0 이면 정자세)
                GraphicsState gst = BeginWorld(ax, ay, roll, 0.0f);

                // 좌 / 우 / 위 조준선
                Ln(ax - reach, ay, ax - ri, ay, c, lw);
                Ln(ax + ri, ay, ax + reach, ay, c, lw);
                Ln(ax, ay - 76.0f * s, ax, ay - ri, c, lw);

                // 중심 링 + 중심점 (로켓은 조준기 정중앙)
                Arc(ax, ay, ri, 0.0f, 360.0f, c, lw);
                G.Restore(gst);
            }
            Disc(ax, ay, 2.0f * s, c);

            // --- 탄착 표시 (기체 프로필마다 위치 · 표시 여부가 다릅니다) ---
            Color hot = A(c, 0.95);

            // v1.3.0 : 기체 동체 기준 탄착 오프셋을 조준선 중심(ax, ay)으로 roll 만큼 회전
            //          BeginWorld(ax, ay, roll, 0) 과 같은 방향 : (dx, dy) → (dx·cos + dy·sin, dy·cos − dx·sin)
            double rad = roll * Math.PI / 180.0;
            float rcs = (float)Math.Cos(rad);
            float rsn = (float)Math.Sin(rad);

            // 로켓 탄착 : 작은 원(25 MOA) + 점
            if (cfg.ShowRkt)
            {
                float rdx = (float)cfg.RktDx * s;
                float rdy = (float)cfg.RktDy * s;
                float rx = ax + rdx * rcs + rdy * rsn;
                float ry = ay + rdy * rcs - rdx * rsn;
                Arc(rx, ry, moaR, 0.0f, 360.0f, c, tw);
                Disc(rx, ry, 1.2f * s, c);
                Ln(rx - moaR * 0.75f - 2.0f * s, ry + moaR * 0.75f + 2.0f * s, rx - 22.0f * s, ry + 22.0f * s, A(c, 0.40), tw);
                Txt("RKT", rx - 46.0f * s, ry + 20.0f * s, 10.5f * s, dim, false, false);
                if (adjustTarget == 2)
                {
                    DotArc(rx, ry, moaR + 7.0f * s, 0.0f, 360.0f, hot, tw, 30.0f, 16.0f);
                }
            }

            // 기총 탄착 : 원 크기 = 25 MOA 탄퍼짐
            if (cfg.ShowPip)
            {
                float px;
                float py;
                if (cfg.Profile == 0)
                {
                    // 리틀버드 미니건 : X 중심(xcx, xcy)과 25 MOA 원을 일치 유지
                    px = xcx;
                    py = xcy;
                }
                else
                {
                    float pdx = (float)cfg.PipDx * s;
                    float pdy = -(float)cfg.PipDy * s;
                    px = ax + pdx * rcs + pdy * rsn;
                    py = ay + pdy * rcs - pdx * rsn;
                }
                Arc(px, py, moaR, 0.0f, 360.0f, c, tw);
                if (cfg.Profile != 0)       // 리틀버드 미니건은 X 자체가 탄착 표시
                {
                    Ln(px + moaR * 0.75f + 2.0f * s, py - moaR * 0.75f - 2.0f * s, px + 24.0f * s, py - 24.0f * s, A(c, 0.40), tw);
                    Txt(HudSettings.PipLabels[cfg.Profile], px + 25.0f * s, py - 34.0f * s, 10.5f * s, dim, false, false);
                }
                if (adjustTarget == 1)
                {
                    float hr = (cfg.Profile == 0) ? 52.0f * s : (moaR + 7.0f * s);
                    DotArc(px, py, hr, 0.0f, 360.0f, hot, tw, 30.0f, 16.0f);
                }
            }

            // 리틀버드 미니건 : 근접(30m 안쪽)은 중심 아래 좌우 두 줄기
            // 조준선 전체를 옮기는 중이면 바깥에 점선 테두리
            if (adjustTarget == 0 && toastOn && toast.StartsWith("조준선", StringComparison.Ordinal))
            {
                DotArc(ax, ay, R + 10.0f * s, 0.0f, 360.0f, A(c, 0.50), tw, 20.0f, 8.0f);
            }
        }

        // ------------------------------------------------------------
        //  모드 3 : 심플 중앙점
        // ------------------------------------------------------------
        // X 조준선 : 중심에서 g0 만큼 띄우고 g1 까지 대각선 네 팔.
        private void DrawX(float ax, float ay, float g0, float g1, float s, Color c, float lw)
        {
            const float K = 0.70711f;
            float a = g0 * K;
            float b = g1 * K;
            Color red = Color.FromArgb(c.A, 255, 48, 48);
            Ln(ax - a, ay - a, ax - b, ay - b, c, lw);                  // 왼쪽 위
            Ln(ax + a, ay + a, ax + b, ay + b, c, lw);                  // 오른쪽 아래
            Ln(ax + a, ay - a, ax + b, ay - b, red, lw);                // 오른쪽 위 : 빨간색
            Ln(ax - a, ay + a, ax - b, ay + b, c, lw * 1.9f);           // 왼쪽 아래 : 굵게
        }

        private void SceneSimple(float ax, float ay, float s, Color c)
        {
            float lw = Math.Max(1.5f, 1.7f * s);
            float g0 = 4.0f * s;
            float g1 = 10.0f * s;
            if (cfg.Profile == 0)
            {
                float sx = ax + (float)cfg.PipDx * s;
                float sy = ay - (float)cfg.PipDy * s;
                DrawX(sx, sy, 4.0f * s, 16.0f * s, s, c, lw);
                Disc(sx, sy, 1.5f * s, c);
                return;
            }
            Ln(ax - g1, ay, ax - g0, ay, c, lw);
            Ln(ax + g0, ay, ax + g1, ay, c, lw);
            Ln(ax, ay - g1, ax, ay - g0, c, lw);
            Ln(ax, ay + g0, ax, ay + g1, c, lw);
            Disc(ax, ay, 1.5f * s, c);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (keepTimer != null)
            {
                keepTimer.Stop();
                keepTimer.Dispose();
                keepTimer = null;
            }
            if (uiTimer != null)
            {
                uiTimer.Stop();
                uiTimer.Dispose();
                uiTimer = null;
            }
            if (gyroTimer != null)
            {
                gyroTimer.Stop();
                gyroTimer.Dispose();
                gyroTimer = null;
            }
            gyro.Dispose();
            alt.Dispose();
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Font f in fonts.Values)
                {
                    f.Dispose();
                }
                fonts.Clear();
                if (fmtCenter != null)
                {
                    fmtCenter.Dispose();
                    fmtCenter = null;
                }
            }
            FreeSurface();
            base.Dispose(disposing);
        }
    }

    // =================================================================
    //  6. 창 2 : L81 박격포 · SPH-2 자주포 MFD 창
    //     F8 표시/숨기기 · 헤더 드래그 이동 · 투명도 75/90/100
    // =================================================================
    internal sealed class ArtyForm : Form
    {
        private const int FormW = 348;
        private const int HeaderH = 30;
        private const int RowW = 324;
        private const int Gap = 6;

        private static readonly Color ColBg = Color.FromArgb(7, 18, 15);
        private static readonly Color ColHead = Color.FromArgb(13, 32, 27);
        private static readonly Color ColField = Color.FromArgb(5, 17, 14);
        private static readonly Color ColLine = Color.FromArgb(34, 66, 57);
        private static readonly Color ColInk = Color.FromArgb(226, 246, 239);
        private static readonly Color ColDim = Color.FromArgb(126, 162, 151);
        private static readonly Color ColAccent = Color.FromArgb(255, 193, 77);
        private static readonly Color ColWarn = Color.FromArgb(255, 138, 92);
        private static readonly Color ColOk = Color.FromArgb(62, 224, 166);

        private static readonly int[] OpacitySteps = new int[] { 75, 90, 100 };

        private bool sph;
        private bool gridMode = true;
        private int opacityIndex = 1;
        private bool folded;

        private Panel header;
        private Label title;
        private Button btnOp0;
        private Button btnOp1;
        private Button btnOp2;
        private Button btnFold;

        private FlowLayoutPanel body;
        private Panel rowCompact;
        private Panel rowWeapon;
        private Panel rowMode;
        private Panel rowSlot;
        private Panel rowCal;
        private Panel rowCalA;
        private Panel rowCalB;
        private Panel rowGun;
        private Panel rowTgt;
        private Panel rowHit;
        private Panel rowDist;
        private Panel rowBear;
        private Panel rowResult;
        private Panel rowWarn;
        private Panel rowMirror;
        private Panel rowFoot;

        private Button btnL81;
        private Button btnSph2;
        private Button btnGrid;
        private Button btnDist;
        private Button btnReset;

        private Button btnSlotGun;
        private Button btnSlotTgt;
        private Button btnSlotHit;
        private Button btnSlotAuto;
        private Button btnCal;
        private Button btnCalClear;
        private Button btnClip;
        private Label lblCal;
        private Label lblPix1;
        private Label lblPix2;
        private TextBox txCal1X;
        private TextBox txCal1Y;
        private TextBox txCal2X;
        private TextBox txCal2Y;

        private TextBox txGunX;
        private TextBox txGunY;
        private TextBox txTgtX;
        private TextBox txTgtY;
        private TextBox txHitX;
        private TextBox txHitY;
        private TextBox txDist;
        private TextBox txBear;

        private Label valBear;
        private Label valBearMil;
        private Label valRange;
        private Label valRangeKm;
        private Label valElev;
        private Label lblWarn;
        private Label lblMirror1;
        private Label lblMirror2;
        private Label lblCompact;

        // --- v1.1 : 좌표 자동 입력 상태 ---
        private CopySlot slot = CopySlot.Auto;
        private bool autoGunDone;
        private readonly MapCalibration cal = new MapCalibration();
        private bool calMode;
        private bool calP1Set;
        private bool calP2Set;
        private Point calP1;
        private Point calP2;
        private bool clipOn = true;
        private bool clipHooked;
        private string noteText = "";
        private System.Windows.Forms.Timer noteTimer;

        internal ArtyForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            BackColor = ColBg;
            ForeColor = ColInk;
            Text = "160th_SOAR 포병 MFD";
            Name = "SoarArtyForm";
            MinimizeBox = false;
            MaximizeBox = false;
            ControlBox = false;
            Opacity = OpacitySteps[opacityIndex] / 100.0;

            BuildUi();
            ApplyWeapon();
            ApplyMode();
            ApplyOpacity();
            ApplySlot();
            ApplyCalUi();
            ApplyDefaults();
            Relayout();
            Recalc();
            PlaceDefault();
        }

        // 켜져도 게임 포커스를 빼앗지 않습니다. (보일 때만 클릭해서 입력)
        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        internal bool IsShown
        {
            get { return Visible; }
        }

        internal void ToggleVisible()
        {
            if (Visible)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        internal void PlaceDefault()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int x = wa.Right - Width - 24;
            int y = wa.Top + 80;
            if (x < wa.Left)
            {
                x = wa.Left + 8;
            }
            if (y + Height > wa.Bottom)
            {
                y = Math.Max(wa.Top + 8, wa.Bottom - Height - 8);
            }
            Location = new Point(x, y);
        }

        // ------------------------------------------------------------
        //  UI 구성
        // ------------------------------------------------------------
        private void BuildUi()
        {
            SuspendLayout();

            header = new Panel();
            header.Location = new Point(0, 0);
            header.Size = new Size(FormW, HeaderH);
            header.BackColor = ColHead;
            header.Paint += new PaintEventHandler(Header_Paint);
            header.MouseDown += new MouseEventHandler(DragStart);
            Controls.Add(header);

            title = new Label();
            title.AutoSize = false;
            title.Location = new Point(12, 7);
            title.Size = new Size(150, 18);
            title.Font = new Font("Consolas", 8.5f, FontStyle.Bold);
            title.ForeColor = ColAccent;
            title.Text = "160th_SOAR";
            title.MouseDown += new MouseEventHandler(DragStart);
            header.Controls.Add(title);

            btnOp0 = MakeHeaderButton("75", 170, 5, 30, 20);
            btnOp1 = MakeHeaderButton("90", 202, 5, 30, 20);
            btnOp2 = MakeHeaderButton("100", 234, 5, 34, 20);
            btnFold = MakeHeaderButton("접기", 272, 5, 66, 20);

            btnOp0.Click += new EventHandler(OnOpacity0);
            btnOp1.Click += new EventHandler(OnOpacity1);
            btnOp2.Click += new EventHandler(OnOpacity2);
            btnFold.Click += new EventHandler(OnFold);

            body = new FlowLayoutPanel();
            body.Location = new Point(12, HeaderH + 6);
            body.Size = new Size(RowW, 10);
            body.FlowDirection = FlowDirection.TopDown;
            body.WrapContents = false;
            body.AutoScroll = false;
            body.BackColor = ColBg;
            body.Padding = new Padding(0);
            Controls.Add(body);

            // rowCompact --------------------------------------------------
            rowCompact = MakeRow(24);
            lblCompact = new Label();
            lblCompact.AutoSize = false;
            lblCompact.Location = new Point(0, 2);
            lblCompact.Size = new Size(RowW, 20);
            lblCompact.Font = new Font("Consolas", 11f, FontStyle.Bold);
            lblCompact.ForeColor = ColAccent;
            lblCompact.Text = "";
            rowCompact.Controls.Add(lblCompact);
            rowCompact.MouseDown += new MouseEventHandler(DragStart);
            lblCompact.MouseDown += new MouseEventHandler(DragStart);
            body.Controls.Add(rowCompact);

            // rowWeapon ---------------------------------------------------
            rowWeapon = MakeRow(26);
            btnL81 = MakeSegButton("L81 박격포", 0, 0, 158, 26, 9.5f);
            btnSph2 = MakeSegButton("SPH-2 자주포", 166, 0, 158, 26, 9.5f);
            btnL81.Click += new EventHandler(OnWeaponL81);
            btnSph2.Click += new EventHandler(OnWeaponSph2);
            rowWeapon.Controls.Add(btnL81);
            rowWeapon.Controls.Add(btnSph2);
            body.Controls.Add(rowWeapon);

            // rowMode -----------------------------------------------------
            rowMode = MakeRow(24);
            btnGrid = MakeSegButton("격자", 0, 0, 74, 24, 9f);
            btnDist = MakeSegButton("거리", 78, 0, 74, 24, 9f);
            btnReset = MakeSegButton("값 초기화", 214, 0, 110, 24, 9f);
            btnGrid.Click += new EventHandler(OnModeGrid);
            btnDist.Click += new EventHandler(OnModeDist);
            btnReset.Click += new EventHandler(OnReset);
            rowMode.Controls.Add(btnGrid);
            rowMode.Controls.Add(btnDist);
            rowMode.Controls.Add(btnReset);
            body.Controls.Add(rowMode);

            // rowSlot (v1.1 · 클립보드 자동 입력 슬롯) ------------------
            rowSlot = MakeRow(24);
            btnSlotGun = MakeSegButton("포대 GUN", 0, 0, 74, 24, 8.5f);
            btnSlotTgt = MakeSegButton("목표 TGT", 78, 0, 74, 24, 8.5f);
            btnSlotHit = MakeSegButton("착탄 HIT", 156, 0, 74, 24, 8.5f);
            btnSlotAuto = MakeSegButton("자동순환", 234, 0, 90, 24, 8.5f);
            btnSlotGun.Click += new EventHandler(OnSlotGun);
            btnSlotTgt.Click += new EventHandler(OnSlotTgt);
            btnSlotHit.Click += new EventHandler(OnSlotHit);
            btnSlotAuto.Click += new EventHandler(OnSlotAuto);
            rowSlot.Controls.Add(btnSlotGun);
            rowSlot.Controls.Add(btnSlotTgt);
            rowSlot.Controls.Add(btnSlotHit);
            rowSlot.Controls.Add(btnSlotAuto);
            body.Controls.Add(rowSlot);

            // rowCal (v1.1 · 맵 2점 보정) ------------------------------
            rowCal = MakeRow(24);
            btnCal = MakeSegButton("맵 보정", 0, 0, 74, 24, 8.5f);
            btnCalClear = MakeSegButton("해제", 78, 0, 46, 24, 8.5f);
            btnClip = MakeSegButton("클립 ON", 128, 0, 62, 24, 7.5f);
            lblCal = new Label();
            lblCal.AutoSize = false;
            lblCal.Location = new Point(196, 4);
            lblCal.Size = new Size(128, 18);
            lblCal.Font = new Font("Malgun Gothic", 7.5f, FontStyle.Bold);
            lblCal.ForeColor = ColDim;
            lblCal.Text = "보정 전";
            btnCal.Click += new EventHandler(OnCalToggle);
            btnCalClear.Click += new EventHandler(OnCalClear);
            btnClip.Click += new EventHandler(OnClipToggle);
            rowCal.Controls.Add(btnCal);
            rowCal.Controls.Add(btnCalClear);
            rowCal.Controls.Add(btnClip);
            rowCal.Controls.Add(lblCal);
            body.Controls.Add(rowCal);

            // rowCalA / rowCalB (보정 모드에서만) -------------------------
            rowCalA = MakeRow(26);
            rowCalA.Controls.Add(MakeTiny("\u2460", 0, 6));
            rowCalA.Controls.Add(MakeTiny("X", 18, 6));
            txCal1X = MakeNumBox(34, 1, 58);
            rowCalA.Controls.Add(txCal1X);
            rowCalA.Controls.Add(MakeTiny("Y", 96, 6));
            txCal1Y = MakeNumBox(112, 1, 58);
            rowCalA.Controls.Add(txCal1Y);
            lblPix1 = MakeSmall("Alt+1 로 찍기", 176, 4, 148, 18);
            lblPix1.Font = new Font("Malgun Gothic", 7.5f);
            rowCalA.Controls.Add(lblPix1);
            body.Controls.Add(rowCalA);

            rowCalB = MakeRow(26);
            rowCalB.Controls.Add(MakeTiny("\u2461", 0, 6));
            rowCalB.Controls.Add(MakeTiny("X", 18, 6));
            txCal2X = MakeNumBox(34, 1, 58);
            rowCalB.Controls.Add(txCal2X);
            rowCalB.Controls.Add(MakeTiny("Y", 96, 6));
            txCal2Y = MakeNumBox(112, 1, 58);
            rowCalB.Controls.Add(txCal2Y);
            lblPix2 = MakeSmall("Alt+2 로 찍기", 176, 4, 148, 18);
            lblPix2.Font = new Font("Malgun Gothic", 7.5f);
            rowCalB.Controls.Add(lblPix2);
            body.Controls.Add(rowCalB);

            // rowGun ------------------------------------------------------
            rowGun = MakeRow(28);
            rowGun.Controls.Add(MakeCap("포대 GUN", 0, 5, 80));
            rowGun.Controls.Add(MakeTiny("X", 82, 7));
            txGunX = MakeNumBox(96, 1, 100);
            rowGun.Controls.Add(txGunX);
            rowGun.Controls.Add(MakeTiny("Y", 200, 7));
            txGunY = MakeNumBox(214, 1, 110);
            rowGun.Controls.Add(txGunY);
            body.Controls.Add(rowGun);

            // rowTgt ------------------------------------------------------
            rowTgt = MakeRow(28);
            rowTgt.Controls.Add(MakeCap("목표 TGT", 0, 5, 80));
            rowTgt.Controls.Add(MakeTiny("X", 82, 7));
            txTgtX = MakeNumBox(96, 1, 100);
            rowTgt.Controls.Add(txTgtX);
            rowTgt.Controls.Add(MakeTiny("Y", 200, 7));
            txTgtY = MakeNumBox(214, 1, 110);
            rowTgt.Controls.Add(txTgtY);
            body.Controls.Add(rowTgt);

            // rowHit ------------------------------------------------------
            rowHit = MakeRow(28);
            rowHit.Controls.Add(MakeCap("착탄(선택)", 0, 5, 80));
            rowHit.Controls.Add(MakeTiny("X", 82, 7));
            txHitX = MakeNumBox(96, 1, 100);
            rowHit.Controls.Add(txHitX);
            rowHit.Controls.Add(MakeTiny("Y", 200, 7));
            txHitY = MakeNumBox(214, 1, 110);
            rowHit.Controls.Add(txHitY);
            body.Controls.Add(rowHit);

            // rowDist -----------------------------------------------------
            rowDist = MakeRow(28);
            rowDist.Controls.Add(MakeCap("거리(m)", 0, 5, 58));
            txDist = MakeNumBox(60, 1, 100);
            rowDist.Controls.Add(txDist);
            rowDist.Controls.Add(MakeCap("방위(°)", 168, 5, 52));
            txBear = MakeNumBox(222, 1, 102);
            rowDist.Controls.Add(txBear);
            body.Controls.Add(rowDist);

            // rowBear -----------------------------------------------------
            rowBear = MakeRow(16);
            Label note = new Label();
            note.AutoSize = false;
            note.Location = new Point(0, 0);
            note.Size = new Size(RowW, 16);
            note.Font = new Font("Malgun Gothic", 7.5f);
            note.ForeColor = ColDim;
            note.Text = "방위는 선택 입력 · 비우면 방위를 표시하지 않습니다";
            rowBear.Controls.Add(note);
            body.Controls.Add(rowBear);

            // rowResult ---------------------------------------------------
            rowResult = MakeRow(156);
            rowResult.Paint += new PaintEventHandler(Result_Paint);
            rowResult.MouseDown += new MouseEventHandler(DragStart);

            rowResult.Controls.Add(MakeCap("BEARING · 방위각", 10, 4, 220));
            valBear = MakeBig("—", 10, 16, 150, 30, 20f, ColAccent);
            rowResult.Controls.Add(valBear);
            valBearMil = MakeSmall("— mil", 164, 28, 150, 18);
            rowResult.Controls.Add(valBearMil);

            rowResult.Controls.Add(MakeCap("RANGE · 거리", 10, 54, 220));
            valRange = MakeBig("—", 10, 66, 150, 30, 20f, ColInk);
            rowResult.Controls.Add(valRange);
            valRangeKm = MakeSmall("— km", 164, 78, 150, 18);
            rowResult.Controls.Add(valRangeKm);

            rowResult.Controls.Add(MakeCap("ELEV · 고각", 10, 106, 220));
            valElev = MakeBig("—", 10, 120, 304, 28, 15f, ColAccent);
            rowResult.Controls.Add(valElev);
            body.Controls.Add(rowResult);

            // rowWarn -----------------------------------------------------
            rowWarn = MakeRow(20);
            lblWarn = new Label();
            lblWarn.AutoSize = false;
            lblWarn.Location = new Point(0, 0);
            lblWarn.Size = new Size(RowW, 20);
            lblWarn.Font = new Font("Malgun Gothic", 8.5f, FontStyle.Bold);
            lblWarn.ForeColor = ColDim;
            lblWarn.Text = "";
            rowWarn.Controls.Add(lblWarn);
            body.Controls.Add(rowWarn);

            // rowMirror ---------------------------------------------------
            rowMirror = MakeRow(36);
            lblMirror1 = new Label();
            lblMirror1.AutoSize = false;
            lblMirror1.Location = new Point(0, 0);
            lblMirror1.Size = new Size(RowW, 17);
            lblMirror1.Font = new Font("Malgun Gothic", 8.5f, FontStyle.Bold);
            lblMirror1.ForeColor = ColAccent;
            lblMirror1.Text = "";
            lblMirror2 = new Label();
            lblMirror2.AutoSize = false;
            lblMirror2.Location = new Point(0, 17);
            lblMirror2.Size = new Size(RowW, 17);
            lblMirror2.Font = new Font("Consolas", 8.5f);
            lblMirror2.ForeColor = ColDim;
            lblMirror2.Text = "";
            rowMirror.Controls.Add(lblMirror1);
            rowMirror.Controls.Add(lblMirror2);
            body.Controls.Add(rowMirror);

            // rowFoot -----------------------------------------------------
            rowFoot = MakeRow(16);
            Label foot = new Label();
            foot.AutoSize = false;
            foot.Location = new Point(0, 0);
            foot.Size = new Size(RowW, 16);
            foot.Font = new Font("Malgun Gothic", 7.5f);
            foot.ForeColor = ColDim;
            foot.Text = "헤더를 끌어 이동 · F8 접기/표시 · 파일 없이 계산만 합니다";
            rowFoot.Controls.Add(foot);
            body.Controls.Add(rowFoot);

            // v1.1 : 상태 줄 안내 문구를 잠시만 보여 주는 타이머
            noteTimer = new System.Windows.Forms.Timer();
            noteTimer.Interval = 3500;
            noteTimer.Tick += new EventHandler(NoteTimer_Tick);

            ResumeLayout(false);
        }

        private Panel MakeRow(int h)
        {
            Panel p = new Panel();
            p.Size = new Size(RowW, h);
            p.Margin = new Padding(0, 0, 0, Gap);
            p.BackColor = ColBg;
            return p;
        }

        private Label MakeCap(string text, int x, int y, int w)
        {
            Label l = new Label();
            l.AutoSize = false;
            l.Location = new Point(x, y);
            l.Size = new Size(w, 16);
            l.Font = new Font("Malgun Gothic", 8f, FontStyle.Bold);
            l.ForeColor = ColDim;
            l.Text = text;
            l.MouseDown += new MouseEventHandler(DragStart);
            return l;
        }

        private Label MakeTiny(string text, int x, int y)
        {
            Label l = new Label();
            l.AutoSize = false;
            l.Location = new Point(x, y);
            l.Size = new Size(14, 16);
            l.Font = new Font("Consolas", 8f);
            l.ForeColor = ColDim;
            l.Text = text;
            return l;
        }

        private Label MakeSmall(string text, int x, int y, int w, int h)
        {
            Label l = new Label();
            l.AutoSize = false;
            l.Location = new Point(x, y);
            l.Size = new Size(w, h);
            l.Font = new Font("Consolas", 9.5f);
            l.ForeColor = ColDim;
            l.Text = text;
            l.MouseDown += new MouseEventHandler(DragStart);
            return l;
        }

        private Label MakeBig(string text, int x, int y, int w, int h, float size, Color c)
        {
            Label l = new Label();
            l.AutoSize = false;
            l.Location = new Point(x, y);
            l.Size = new Size(w, h);
            l.Font = new Font("Consolas", size, FontStyle.Bold);
            l.ForeColor = c;
            l.Text = text;
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.MouseDown += new MouseEventHandler(DragStart);
            return l;
        }

        private TextBox MakeNumBox(int x, int y, int w)
        {
            TextBox t = new TextBox();
            t.BorderStyle = BorderStyle.FixedSingle;
            t.Location = new Point(x, y);
            t.Size = new Size(w, 24);
            t.BackColor = ColField;
            t.ForeColor = ColInk;
            t.Font = new Font("Consolas", 11.5f, FontStyle.Bold);
            t.TextAlign = HorizontalAlignment.Right;
            t.ShortcutsEnabled = true;
            t.TextChanged += new EventHandler(OnAnyInput);
            return t;
        }

        private Button MakeSegButton(string text, int x, int y, int w, int h, float size)
        {
            Button b = new Button();
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = ColLine;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.Font = new Font("Malgun Gothic", size, FontStyle.Bold);
            b.BackColor = ColField;
            b.ForeColor = ColDim;
            b.Text = text;
            b.TabStop = false;
            return b;
        }

        private Button MakeHeaderButton(string text, int x, int y, int w, int h)
        {
            Button b = new Button();
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = ColLine;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.Font = new Font("Malgun Gothic", 7.5f, FontStyle.Bold);
            b.BackColor = ColHead;
            b.ForeColor = ColDim;
            b.Text = text;
            b.TabStop = false;
            header.Controls.Add(b);
            return b;
        }

        // ------------------------------------------------------------
        //  그리기
        // ------------------------------------------------------------
        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            Pix.Box(g, 0, 0, 3, HeaderH, ColAccent);
            Pix.H(g, 0, FormW, HeaderH - 1, ColLine);
        }

        private void Result_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            Pix.Frame(g, 0, 0, rowResult.Width, rowResult.Height, ColLine);
            Pix.Bracket(g, 0, 0, rowResult.Width, rowResult.Height, Pix.Shade(ColAccent, 0.55));
            Pix.H(g, 52, rowResult.Width - 52, 52, Pix.Shade(ColLine, 1.1));
            Pix.H(g, 52, rowResult.Width - 52, 102, Pix.Shade(ColLine, 1.1));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            Pix.Frame(g, 0, 0, Width, Height, ColLine);
        }

        // ------------------------------------------------------------
        //  드래그 이동
        // ------------------------------------------------------------
        private void DragStart(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            Win32.ReleaseCapture();
            Win32.SendMessage(Handle, Win32.WM_NCLBUTTONDOWN, (IntPtr)Win32.HTCAPTION, IntPtr.Zero);
        }

        // ------------------------------------------------------------
        //  상태 처리
        // ------------------------------------------------------------
        private void OnAnyInput(object sender, EventArgs e)
        {
            Recalc();
        }

        private void OnWeaponL81(object sender, EventArgs e)
        {
            sph = false;
            ApplyWeapon();
            Recalc();
        }

        private void OnWeaponSph2(object sender, EventArgs e)
        {
            sph = true;
            ApplyWeapon();
            Recalc();
        }

        private void OnModeGrid(object sender, EventArgs e)
        {
            gridMode = true;
            ApplyMode();
            Relayout();
            Recalc();
        }

        private void OnModeDist(object sender, EventArgs e)
        {
            gridMode = false;
            ApplyMode();
            Relayout();
            Recalc();
        }

        private void OnReset(object sender, EventArgs e)
        {
            ApplyDefaults();
            Recalc();
        }

        // ------------------------------------------------------------
        //  v1.1 : 클립보드 자동 입력 슬롯
        // ------------------------------------------------------------
        private void OnSlotGun(object sender, EventArgs e)
        {
            slot = CopySlot.Gun;
            ApplySlot();
            Note("클립보드 입력 대상: 포대(GUN)");
        }

        private void OnSlotTgt(object sender, EventArgs e)
        {
            slot = CopySlot.Tgt;
            ApplySlot();
            Note("클립보드 입력 대상: 목표(TGT)");
        }

        private void OnSlotHit(object sender, EventArgs e)
        {
            slot = CopySlot.Hit;
            ApplySlot();
            Note("클립보드 입력 대상: 착탄(HIT)");
        }

        private void OnSlotAuto(object sender, EventArgs e)
        {
            slot = CopySlot.Auto;
            autoGunDone = false;
            ApplySlot();
            Note("자동순환: 첫 복사 → 포대, 두 번째부터 → 목표 갱신");
        }

        // ------------------------------------------------------------
        //  v1.1 : 맵 2점 보정 · 클립보드 켜기/끄기
        // ------------------------------------------------------------
        private void OnCalToggle(object sender, EventArgs e)
        {
            ToggleCalMode();
        }

        private void ToggleCalMode()
        {
            calMode = !calMode;
            calP1Set = false;
            calP2Set = false;
            lblPix1.Text = "Alt+1 로 찍기";
            lblPix2.Text = "Alt+2 로 찍기";
            ApplyCalUi();
            Relayout();
            if (calMode)
            {
                Note("보정: \u2460\u2461 격자 X·Y 를 적고, 게임 맵 격자점에서 Alt+1 → Alt+2");
            }
            else
            {
                Note("맵 보정 취소");
            }
        }

        private void OnCalClear(object sender, EventArgs e)
        {
            cal.Clear();
            calMode = false;
            calP1Set = false;
            calP2Set = false;
            lblPix1.Text = "Alt+1 로 찍기";
            lblPix2.Text = "Alt+2 로 찍기";
            ApplyCalUi();
            Relayout();
            Note("맵 보정을 지웠습니다 · Alt+1/2/3 은 클립보드 슬롯 선택으로 동작합니다");
        }

        private void OnClipToggle(object sender, EventArgs e)
        {
            clipOn = !clipOn;
            ApplyCalUi();
            Note(clipOn ? "클립보드 자동 입력 켜짐" : "클립보드 자동 입력 꺼짐");
        }

        private void ApplySlot()
        {
            if (btnSlotGun == null)
            {
                return;
            }
            StyleSegment(btnSlotGun, slot == CopySlot.Gun);
            StyleSegment(btnSlotTgt, slot == CopySlot.Tgt);
            StyleSegment(btnSlotHit, slot == CopySlot.Hit);
            StyleSegment(btnSlotAuto, slot == CopySlot.Auto);
        }

        private void ApplyCalUi()
        {
            if (btnCal == null)
            {
                return;
            }
            StyleSegment(btnCal, calMode);
            StyleSegment(btnClip, clipOn);
            btnClip.Text = clipOn ? "클립 ON" : "클립 OFF";

            if (calMode)
            {
                lblCal.Text = calP1Set ? "보정 중 · Alt+2" : "보정 중 · Alt+1";
                lblCal.ForeColor = ColAccent;
            }
            else if (cal.Done)
            {
                lblCal.Text = "보정 완료";
                lblCal.ForeColor = ColOk;
            }
            else
            {
                lblCal.Text = "보정 전";
                lblCal.ForeColor = ColDim;
            }

            if (calP1Set)
            {
                lblPix1.Text = "px " + calP1.X + ", " + calP1.Y;
            }
            if (calP2Set)
            {
                lblPix2.Text = "px " + calP2.X + ", " + calP2.Y;
            }
        }

        // ------------------------------------------------------------
        //  v1.1 : 전역 단축키 Alt+0 ~ Alt+3
        // ------------------------------------------------------------
        internal void OnAltKey(int digit)
        {
            if (digit == 0)
            {
                ToggleCalMode();
                return;
            }

            if (calMode)
            {
                if (digit == 1)
                {
                    CaptureCalPoint(1);
                }
                else if (digit == 2)
                {
                    CaptureCalPoint(2);
                }
                else
                {
                    Note("보정 중에는 Alt+1 · Alt+2 로 두 점을 찍으세요");
                }
                return;
            }

            if (cal.Done)
            {
                Point p = Cursor.Position;
                if (Bounds.Contains(p))
                {
                    Note("MFD 창 위입니다 · 게임 화면의 목표 지점에서 다시 누르세요");
                    return;
                }
                double gx = cal.GridX((double)p.X);
                double gy = cal.GridY((double)p.Y);
                if (digit == 1)
                {
                    WriteSlot(CopySlot.Gun, gx, gy, "커서");
                }
                else if (digit == 2)
                {
                    WriteSlot(CopySlot.Tgt, gx, gy, "커서");
                }
                else
                {
                    WriteSlot(CopySlot.Hit, gx, gy, "커서");
                }
                return;
            }

            // 보정 전에는 Alt+1/2/3 이 클립보드 슬롯 선택 단축키입니다.
            if (digit == 1)
            {
                slot = CopySlot.Gun;
            }
            else if (digit == 2)
            {
                slot = CopySlot.Tgt;
            }
            else
            {
                slot = CopySlot.Hit;
            }
            autoGunDone = false;
            ApplySlot();
            Note("먼저 [맵 보정]을 하거나, 맵 휠클릭 후 Ctrl+A, Ctrl+C를 누르세요");
        }

        private void CaptureCalPoint(int which)
        {
            Point p = Cursor.Position;
            if (Bounds.Contains(p))
            {
                Note("MFD 창 위입니다 · 게임 화면의 격자점으로 옮긴 뒤 다시 찍으세요");
                return;
            }

            if (which == 1)
            {
                calP1 = p;
                calP1Set = true;
            }
            else
            {
                calP2 = p;
                calP2Set = true;
            }
            ApplyCalUi();

            if (!calP1Set || !calP2Set)
            {
                Note(which == 1 ? "\u2460 찍음 · 이제 \u2461 지점에서 Alt+2" : "\u2461 찍음 · 이제 \u2460 지점에서 Alt+1");
                return;
            }

            double gx1 = Num(txCal1X);
            double gy1 = Num(txCal1Y);
            double gx2 = Num(txCal2X);
            double gy2 = Num(txCal2Y);
            if (!ArtyMath.IsNum(gx1) || !ArtyMath.IsNum(gy1) || !ArtyMath.IsNum(gx2) || !ArtyMath.IsNum(gy2))
            {
                Note("\u2460\u2461 격자 X·Y 를 먼저 입력하세요");
                return;
            }

            if (cal.Solve(gx1, gy1, (double)calP1.X, (double)calP1.Y, gx2, gy2, (double)calP2.X, (double)calP2.Y))
            {
                calMode = false;
                ApplyCalUi();
                Relayout();
                Note("맵 보정 완료 · " + cal.ScaleText() + " · Alt+1/2/3 으로 커서 좌표 입력");
            }
            else
            {
                Note("두 점의 화면 가로·세로 위치가 모두 달라야 합니다");
            }
        }

        // ------------------------------------------------------------
        //  v1.1 : 클립보드 감지 (WM_CLIPBOARDUPDATE)
        // ------------------------------------------------------------
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            HookClipboard();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            UnhookClipboard();
            base.OnHandleDestroyed(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 반드시 해제해야 합니다. (안 하면 다른 앱이 클립보드를 쓸 때
            //  이미 죽은 창으로 메시지가 갑니다)
            UnhookClipboard();
            if (noteTimer != null)
            {
                noteTimer.Stop();
            }
            base.OnFormClosing(e);
        }

        private void HookClipboard()
        {
            if (clipHooked || !IsHandleCreated)
            {
                return;
            }
            try
            {
                if (Win32.AddClipboardFormatListener(Handle))
                {
                    clipHooked = true;
                }
            }
            catch
            {
            }
        }

        private void UnhookClipboard()
        {
            if (!clipHooked)
            {
                return;
            }
            try
            {
                if (IsHandleCreated)
                {
                    Win32.RemoveClipboardFormatListener(Handle);
                }
            }
            catch
            {
            }
            clipHooked = false;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Win32.WM_CLIPBOARDUPDATE)
            {
                if (clipOn)
                {
                    OnClipboardChanged();
                }
                return;
            }
            base.WndProc(ref m);
        }

        private void OnClipboardChanged()
        {
            string text;
            try
            {
                if (!Clipboard.ContainsText())
                {
                    return;
                }
                text = Clipboard.GetText();
            }
            catch
            {
                return;
            }

            double gx;
            double gy;
            if (!CoordParser.TryParse(text, out gx, out gy))
            {
                return;
            }
            ApplyIncoming(gx, gy, "클립보드");
        }

        // 자동순환이면 첫 번째 → 포대, 두 번째 부터 → 목표
        private void ApplyIncoming(double gx, double gy, string source)
        {
            CopySlot target = SlotCycle.Next(slot, ref autoGunDone);
            WriteSlot(target, gx, gy, source);
        }

        private void WriteSlot(CopySlot target, double gx, double gy, string source)
        {
            if (!gridMode)
            {
                gridMode = true;
                ApplyMode();
                Relayout();
            }

            string fx = gx.ToString("0.00", CultureInfo.InvariantCulture);
            string fy = gy.ToString("0.00", CultureInfo.InvariantCulture);
            string name;
            if (target == CopySlot.Gun)
            {
                name = "포대";
                txGunX.Text = fx;
                txGunY.Text = fy;
            }
            else if (target == CopySlot.Hit)
            {
                name = "착탄";
                txHitX.Text = fx;
                txHitY.Text = fy;
            }
            else
            {
                name = "목표";
                txTgtX.Text = fx;
                txTgtY.Text = fy;
            }
            Note(source + " 입력: " + name + " (" + fx + ", " + fy + ")");
        }

        // ------------------------------------------------------------
        //  v1.1 : 상태 줄 잠시 안내
        // ------------------------------------------------------------
        private void Note(string text)
        {
            noteText = (text == null) ? "" : text;
            if (noteTimer != null)
            {
                noteTimer.Stop();
                noteTimer.Start();
            }
            ApplyNote();
        }

        private void ApplyNote()
        {
            if (lblWarn == null || noteText.Length == 0)
            {
                return;
            }
            lblWarn.Text = noteText;
            lblWarn.ForeColor = ColOk;
        }

        private void NoteTimer_Tick(object sender, EventArgs e)
        {
            noteTimer.Stop();
            noteText = "";
            Recalc();
        }

        // 안내 문구가 떠 있는 동안에는 사거리 경고로 덮어쓰지 않습니다.
        private void SetWarn(string text, Color c)
        {
            if (noteText.Length > 0)
            {
                return;
            }
            lblWarn.Text = text;
            lblWarn.ForeColor = c;
        }

        // 처음 켰을 때 · 값 초기화 버튼을 눌렀을 때의 예시값
        private void ApplyDefaults()
        {
            txGunX.Text = "78.27";
            txGunY.Text = "65.95";
            txTgtX.Text = "80.52";
            txTgtY.Text = "69.85";
            txHitX.Text = "";
            txHitY.Text = "";
            txDist.Text = "450";
            txBear.Text = "30";

            // 맵 보정 기준점 예시값 (실제 맵에서 찍은 격자 숫자로 바꿔 넣으세요)
            if (txCal1X != null)
            {
                txCal1X.Text = "70";
                txCal1Y.Text = "70";
                txCal2X.Text = "110";
                txCal2Y.Text = "110";
            }
        }

        private void OnOpacity0(object sender, EventArgs e)
        {
            opacityIndex = 0;
            ApplyOpacity();
        }

        private void OnOpacity1(object sender, EventArgs e)
        {
            opacityIndex = 1;
            ApplyOpacity();
        }

        private void OnOpacity2(object sender, EventArgs e)
        {
            opacityIndex = 2;
            ApplyOpacity();
        }

        private void OnFold(object sender, EventArgs e)
        {
            folded = !folded;
            Relayout();
            Recalc();
        }

        private void ApplyOpacity()
        {
            Opacity = OpacitySteps[opacityIndex] / 100.0;
            StyleHeaderButton(btnOp0, opacityIndex == 0);
            StyleHeaderButton(btnOp1, opacityIndex == 1);
            StyleHeaderButton(btnOp2, opacityIndex == 2);
        }

        private void ApplyWeapon()
        {
            StyleSegment(btnL81, !sph);
            StyleSegment(btnSph2, sph);
            title.Text = sph ? "160th_SOAR · SPH-2" : "160th_SOAR · L81";
        }

        private void ApplyMode()
        {
            StyleSegment(btnGrid, gridMode);
            StyleSegment(btnDist, !gridMode);
        }

        private void StyleSegment(Button b, bool on)
        {
            if (on)
            {
                b.BackColor = ColAccent;
                b.ForeColor = Color.FromArgb(22, 32, 12);
                b.FlatAppearance.BorderColor = ColAccent;
            }
            else
            {
                b.BackColor = ColField;
                b.ForeColor = ColDim;
                b.FlatAppearance.BorderColor = ColLine;
            }
        }

        private void StyleHeaderButton(Button b, bool on)
        {
            if (on)
            {
                b.BackColor = ColAccent;
                b.ForeColor = Color.FromArgb(22, 32, 12);
                b.FlatAppearance.BorderColor = ColAccent;
            }
            else
            {
                b.BackColor = ColHead;
                b.ForeColor = ColDim;
                b.FlatAppearance.BorderColor = ColLine;
            }
        }

        private void Relayout()
        {
            if (body == null)
            {
                return;
            }

            bool showCompact = folded;
            bool showExp = !folded;
            bool showGrid = !folded && gridMode;
            bool showDist = !folded && !gridMode;
            bool showCalPts = showGrid && calMode;

            rowCompact.Visible = showCompact;
            rowWeapon.Visible = showExp;
            rowMode.Visible = showExp;
            rowSlot.Visible = showGrid;
            rowCal.Visible = showGrid;
            rowCalA.Visible = showCalPts;
            rowCalB.Visible = showCalPts;

            rowGun.Visible = showGrid;
            rowTgt.Visible = showGrid;
            rowHit.Visible = showGrid;
            rowDist.Visible = showDist;
            rowBear.Visible = showDist;

            rowResult.Visible = showExp;
            rowWarn.Visible = showExp;
            rowMirror.Visible = showGrid;
            rowFoot.Visible = showExp;

            // WinForms에서는 Form.Show() 전까지 ctl.Visible getter가 false를 반환하므로 논리 플래그로 높이를 계산합니다.
            int need = 0;
            if (showCompact) need += rowCompact.Height + rowCompact.Margin.Top + rowCompact.Margin.Bottom;
            if (showExp)     need += rowWeapon.Height + rowWeapon.Margin.Top + rowWeapon.Margin.Bottom;
            if (showExp)     need += rowMode.Height + rowMode.Margin.Top + rowMode.Margin.Bottom;
            if (showGrid)    need += rowSlot.Height + rowSlot.Margin.Top + rowSlot.Margin.Bottom;
            if (showGrid)    need += rowCal.Height + rowCal.Margin.Top + rowCal.Margin.Bottom;
            if (showCalPts)  need += rowCalA.Height + rowCalA.Margin.Top + rowCalA.Margin.Bottom;
            if (showCalPts)  need += rowCalB.Height + rowCalB.Margin.Top + rowCalB.Margin.Bottom;
            if (showGrid)    need += rowGun.Height + rowGun.Margin.Top + rowGun.Margin.Bottom;
            if (showGrid)    need += rowTgt.Height + rowTgt.Margin.Top + rowTgt.Margin.Bottom;
            if (showGrid)    need += rowHit.Height + rowHit.Margin.Top + rowHit.Margin.Bottom;
            if (showDist)    need += rowDist.Height + rowDist.Margin.Top + rowDist.Margin.Bottom;
            if (showDist)    need += rowBear.Height + rowBear.Margin.Top + rowBear.Margin.Bottom;
            if (showExp)     need += rowResult.Height + rowResult.Margin.Top + rowResult.Margin.Bottom;
            if (showExp)     need += rowWarn.Height + rowWarn.Margin.Top + rowWarn.Margin.Bottom;
            if (showGrid)    need += rowMirror.Height + rowMirror.Margin.Top + rowMirror.Margin.Bottom;
            if (showExp)     need += rowFoot.Height + rowFoot.Margin.Top + rowFoot.Margin.Bottom;

            body.Size = new Size(RowW, need);
            Size = new Size(FormW, HeaderH + 6 + need + 6);

            // 보정 모드로 줄이 늘어나면 화면 밖으로 나가지 않게 위로 당겨 줍니다.
            if (Visible && IsHandleCreated)
            {
                Rectangle wa = Screen.FromHandle(Handle).WorkingArea;
                int ny = Top;
                if (Top + Height > wa.Bottom)
                {
                    ny = wa.Bottom - Height;
                }
                if (ny < wa.Top)
                {
                    ny = wa.Top;
                }
                if (ny != Top)
                {
                    Top = ny;
                }
            }

            btnFold.Text = folded ? "펼치기" : "접기";
            body.PerformLayout();
            PerformLayout();
            Invalidate();
        }

        // ------------------------------------------------------------
        //  계산
        // ------------------------------------------------------------
        private static double Num(TextBox box)
        {
            if (box == null)
            {
                return double.NaN;
            }
            string raw = (box.Text == null) ? "" : box.Text.Trim();
            raw = raw.Replace(" ", "");
            if (raw.Length == 0)
            {
                return double.NaN;
            }
            if (raw.IndexOf(',') >= 0 && raw.IndexOf('.') < 0)
            {
                raw = raw.Replace(',', '.');
            }

            double v;
            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
            {
                return v;
            }
            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.CurrentCulture, out v))
            {
                return v;
            }
            return double.NaN;
        }

        private ArtySolution ReadSolution()
        {
            if (gridMode)
            {
                double gx = Num(txGunX);
                double gy = Num(txGunY);
                double tx = Num(txTgtX);
                double ty = Num(txTgtY);
                if (ArtyMath.IsNum(gx) && ArtyMath.IsNum(gy) && ArtyMath.IsNum(tx) && ArtyMath.IsNum(ty))
                {
                    return ArtyMath.FromGrid(gx, gy, tx, ty);
                }
                return null;
            }

            double d = Num(txDist);
            if (!ArtyMath.IsNum(d) || d < 0.0)
            {
                return null;
            }
            double b = Num(txBear);
            bool hasB = ArtyMath.IsNum(b);
            return ArtyMath.FromRange(d, hasB ? b : 0.0, hasB);
        }

        private ArtySolution ReadMirror(ArtySolution baseSol)
        {
            if (baseSol == null || !gridMode)
            {
                return null;
            }
            double gx = Num(txGunX);
            double gy = Num(txGunY);
            double tx = Num(txTgtX);
            double ty = Num(txTgtY);
            double ix = Num(txHitX);
            double iy = Num(txHitY);
            if (!ArtyMath.IsNum(gx) || !ArtyMath.IsNum(gy) || !ArtyMath.IsNum(tx) || !ArtyMath.IsNum(ty))
            {
                return null;
            }
            if (!ArtyMath.IsNum(ix) || !ArtyMath.IsNum(iy))
            {
                return null;
            }
            return ArtyMath.Mirror(baseSol, gx, gy, tx, ty, ix, iy);
        }

        private void Recalc()
        {
            if (body == null)
            {
                return;
            }

            ArtySolution sol = ReadSolution();
            ArtySolution mir = ReadMirror(sol);

            if (folded)
            {
                lblCompact.Text = CompactText(sol);
                return;
            }

            if (sol == null)
            {
                valBear.Text = "—";
                valBearMil.Text = "— mil";
                valRange.Text = "—";
                valRangeKm.Text = "— km";
                valElev.Text = sph ? "저 — · 고 —" : "— mil";
                SetWarn(gridMode ? "포대·목표 좌표를 입력하세요" : "거리(m)를 입력하세요", ColDim);
                lblMirror1.Text = "";
                lblMirror2.Text = "";
                lblCompact.Text = "—  입력 대기";
                return;
            }

            if (sol.HasBearing)
            {
                valBear.Text = Ballistics.Pad3(sol.Bearing) + "°";
                valBearMil.Text = Ballistics.Fmt0(sol.Bearing * Ballistics.MilPerDeg) + " mil";
            }
            else
            {
                valBear.Text = "—";
                valBearMil.Text = "— mil";
            }

            valRange.Text = Ballistics.Fmt0(sol.Dist) + " m";
            valRangeKm.Text = (sol.Dist / 1000.0).ToString("0.00", CultureInfo.InvariantCulture) + " km";
            valElev.Text = ElevText(sol);

            SetWarn(WarnText(sol), WarnColor(sol));

            if (mir == null)
            {
                lblMirror1.Text = gridMode ? "착탄 좌표를 넣으면 다음 조준점을 계산합니다" : "";
                lblMirror2.Text = "";
            }
            else
            {
                lblMirror1.Text = "보정 → " + mir.AimX.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", " + mir.AimY.ToString("0.00", CultureInfo.InvariantCulture)
                    + "  (" + Ballistics.Pad3(mir.Bearing) + "° · " + Ballistics.Fmt0(mir.Dist) + " m)";
                lblMirror2.Text = "Δ방위 " + Ballistics.Sgn(mir.DB, 1, "°") + " · Δ거리 " + Ballistics.Sgn(mir.DDist, 0, " m")
                    + " · " + MirrorMilText(mir);
            }

            lblCompact.Text = CompactText(sol);
        }

        private string ElevText(ArtySolution s)
        {
            if (sph)
            {
                string lo = ArtyMath.IsNum(s.MilLow) ? Ballistics.Fmt0(s.MilLow) : "—";
                string hi = ArtyMath.IsNum(s.MilHigh) ? Ballistics.Fmt0(s.MilHigh) : "—";
                return "저 " + lo + " · 고 " + hi + " mil";
            }
            return ArtyMath.IsNum(s.MilL81) ? Ballistics.Fmt0(s.MilL81) + " mil" : "사거리 밖";
        }

        private string MirrorMilText(ArtySolution mir)
        {
            if (sph)
            {
                string lo = ArtyMath.IsNum(mir.MilLow) ? Ballistics.Fmt0(mir.MilLow) : "—";
                string hi = ArtyMath.IsNum(mir.MilHigh) ? Ballistics.Fmt0(mir.MilHigh) : "—";
                return "저 " + lo + " / 고 " + hi;
            }
            return ArtyMath.IsNum(mir.MilL81) ? Ballistics.Fmt0(mir.MilL81) + " mil" : "사거리 밖";
        }

        private string CompactText(ArtySolution s)
        {
            if (s == null)
            {
                return "—  입력 대기";
            }
            string bear = s.HasBearing ? Ballistics.Pad3(s.Bearing) + "°" : "—";
            string mil;
            if (sph)
            {
                string lo = ArtyMath.IsNum(s.MilLow) ? Ballistics.Fmt0(s.MilLow) : "—";
                string hi = ArtyMath.IsNum(s.MilHigh) ? Ballistics.Fmt0(s.MilHigh) : "—";
                mil = "저" + lo + "·고" + hi;
            }
            else
            {
                mil = ArtyMath.IsNum(s.MilL81) ? Ballistics.Fmt0(s.MilL81) : "—";
            }
            return bear + " · " + Ballistics.Fmt0(s.Dist) + "m · " + mil;
        }

        private string WarnText(ArtySolution s)
        {
            if (s.Dist == 0.0)
            {
                return "거리 0 m · 포대와 목표가 같은 지점";
            }
            if (sph)
            {
                if (s.Dist > (double)Ballistics.THigh.Max)
                {
                    return "사거리 초과 · 최대 " + Ballistics.Fmt0(Ballistics.THigh.Max) + " m";
                }
                if (s.Dist < (double)Ballistics.THigh.Min)
                {
                    return "사거리 미달 · 최소 " + Ballistics.Fmt0(Ballistics.THigh.Min) + " m";
                }
                if (s.Dist < (double)Ballistics.TLow.Min)
                {
                    return "고각만 가능(저각 " + Ballistics.Fmt0(Ballistics.TLow.Min) + "m~) · "
                        + Ballistics.SpreadText(s.Dist, Ballistics.MoaSph);
                }
                return "저·고각 사거리 안 · " + Ballistics.SpreadText(s.Dist, Ballistics.MoaSph);
            }

            if (s.Dist > (double)Ballistics.T81.Max)
            {
                return "사거리 초과 · 최대 " + Ballistics.Fmt0(Ballistics.T81.Max) + " m";
            }
            if (s.Dist < (double)Ballistics.T81.Min)
            {
                return "사거리 미달 · 최소 " + Ballistics.Fmt0(Ballistics.T81.Min) + " m";
            }
            return "사거리 안 · " + Ballistics.SpreadText(s.Dist, Ballistics.MoaL81);
        }

        private Color WarnColor(ArtySolution s)
        {
            string w = WarnText(s);
            if (w.IndexOf("사거리 안", StringComparison.Ordinal) >= 0)
            {
                return ColOk;
            }
            if (w.IndexOf("고각만", StringComparison.Ordinal) >= 0)
            {
                return ColAccent;
            }
            return ColWarn;
        }
    }

    // =================================================================
    //  7. 전역 단축키 메시지 창
    // =================================================================
    internal sealed class HotkeyWindow : NativeWindow, IDisposable
    {
        internal const int IdArty = 0x5001;
        internal const int IdHud = 0x5002;
        internal const int IdColor = 0x5003;
        internal const int IdMode = 0x5004;
        internal const int IdQuit = 0x5005;

        // v1.1 : 좌표 자동 입력
        internal const int IdCal = 0x5010;
        internal const int IdAlt1 = 0x5011;
        internal const int IdAlt2 = 0x5012;
        internal const int IdAlt3 = 0x5013;

        // v1.2 : 실험용 기체 기울기 연동
        internal const int IdGyro = 0x5014;
        internal const int IdInvert = 0x5015;      // v2.3 : Alt+5 기울기 방향 뒤집기
        internal const int IdPitchInv = 0x5016;    // v2.4 : Alt+6 피치 방향 뒤집기
        internal const int IdBall = 0x5017;        // v2.4 : Alt+7 착륙 공
        internal const int IdProfile = 0x5018;     // v2.7 : Alt+8 기체 프로필 전환
        internal const int IdAdjust = 0x5019;      // v2.7 : Alt+9 조정 대상 선택
        internal const int IdRate = 0x501A;        // v1.1.0 : Ctrl+Alt+R 기울기 변화율 HUD

        // v2.0 : 영점(조준점 위치) 이동
        internal const int IdNudgeL = 0x5020;
        internal const int IdNudgeU = 0x5021;
        internal const int IdNudgeR = 0x5022;
        internal const int IdNudgeD = 0x5023;
        internal const int IdNudgeReset = 0x5024;

        private const uint VkHome = 0x24;
        private const uint VkLeft = 0x25;
        private const uint VkUp = 0x26;
        private const uint VkRight = 0x27;
        private const uint VkDown = 0x28;

        private const uint VkF8 = 0x77;
        private const uint VkF9 = 0x78;
        private const uint VkF10 = 0x79;
        private const uint VkF11 = 0x7A;
        private const uint VkF12 = 0x7B;
        private const uint Vk0 = 0x30;
        private const uint Vk1 = 0x31;
        private const uint Vk2 = 0x32;
        private const uint Vk3 = 0x33;
        private const uint Vk4 = 0x34;
        private const uint Vk5 = 0x35;
        private const uint Vk6 = 0x36;
        private const uint Vk7 = 0x37;
        private const uint Vk8 = 0x38;
        private const uint Vk9 = 0x39;
        private const uint VkR = 0x52;

        internal event Action<int> HotkeyPressed;

        private readonly List<int> registered = new List<int>();
        private bool disposed;

        internal HotkeyWindow()
        {
            CreateHandle(new CreateParams());
        }

        // 등록에 실패한 단축키 이름을 돌려줍니다. (다른 프로그램이 선점한 경우)
        internal List<string> RegisterAll()
        {
            List<string> failed = new List<string>();
            if (!Register(IdArty, Win32.MOD_NOREPEAT, VkF8))
            {
                failed.Add("F8");
            }
            if (!Register(IdHud, Win32.MOD_NOREPEAT, VkF9))
            {
                failed.Add("F9");
            }
            if (!Register(IdColor, Win32.MOD_NOREPEAT, VkF10))
            {
                failed.Add("F10");
            }
            if (!Register(IdMode, Win32.MOD_NOREPEAT, VkF11))
            {
                failed.Add("F11");
            }
            if (!Register(IdQuit, Win32.MOD_CONTROL | Win32.MOD_SHIFT | Win32.MOD_NOREPEAT, VkF12))
            {
                failed.Add("Ctrl+Shift+F12");
            }

            // v1.1 : Alt+0 (맵 보정) · Alt+1/2/3 (슬롯 선택 또는 커서 좌표)
            if (!Register(IdCal, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk0))
            {
                failed.Add("Alt+0");
            }
            if (!Register(IdAlt1, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk1))
            {
                failed.Add("Alt+1");
            }
            if (!Register(IdAlt2, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk2))
            {
                failed.Add("Alt+2");
            }
            if (!Register(IdAlt3, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk3))
            {
                failed.Add("Alt+3");
            }
            // v1.2 : Alt+4 기울기 연동 (실험)
            if (!Register(IdGyro, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk4))
            {
                failed.Add("Alt+4");
            }
            if (!Register(IdInvert, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk5))
            {
                failed.Add("Alt+5");
            }
            if (!Register(IdPitchInv, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk6))
            {
                failed.Add("Alt+6");
            }
            if (!Register(IdBall, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk7))
            {
                failed.Add("Alt+7");
            }
            if (!Register(IdProfile, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk8))
            {
                failed.Add("Alt+8");
            }
            if (!Register(IdAdjust, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk9))
            {
                failed.Add("Alt+9");
            }
            // v1.1.0 : Ctrl+Alt+R 기울기 변화율 HUD (숫자 키는 Alt+0~9 가 모두 찼습니다)
            if (!Register(IdRate, Win32.MOD_CONTROL | Win32.MOD_ALT | Win32.MOD_NOREPEAT, VkR))
            {
                failed.Add("Ctrl+Alt+R");
            }

            // v2.0 : Ctrl+Alt+방향키 영점 이동 (누르고 있으면 계속 이동) · Ctrl+Alt+Home 초기화
            uint ca = Win32.MOD_CONTROL | Win32.MOD_ALT;
            bool okNudge = Register(IdNudgeL, ca, VkLeft);
            okNudge = Register(IdNudgeU, ca, VkUp) && okNudge;
            okNudge = Register(IdNudgeR, ca, VkRight) && okNudge;
            okNudge = Register(IdNudgeD, ca, VkDown) && okNudge;
            if (!okNudge)
            {
                failed.Add("Ctrl+Alt+방향키");
            }
            if (!Register(IdNudgeReset, ca | Win32.MOD_NOREPEAT, VkHome))
            {
                failed.Add("Ctrl+Alt+Home");
            }
            return failed;
        }

        private bool Register(int id, uint mods, uint vk)
        {
            if (Win32.RegisterHotKey(Handle, id, mods, vk))
            {
                registered.Add(id);
                return true;
            }
            return false;
        }

        internal void UnregisterAll()
        {
            if (disposed || Handle == IntPtr.Zero)
            {
                return;
            }
            for (int i = 0; i < registered.Count; i++)
            {
                Win32.UnregisterHotKey(Handle, registered[i]);
            }
            registered.Clear();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Win32.WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                Action<int> handler = HotkeyPressed;
                if (handler != null)
                {
                    handler(id);
                }
                return;
            }
            base.WndProc(ref m);
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }
            disposed = true;
            UnregisterAll();
            if (Handle != IntPtr.Zero)
            {
                DestroyHandle();
            }
        }
    }

    // =================================================================
    //  7-B. GitHub Releases 자동 업데이트   (v1.1.0)
    //    · releases/latest 를 한 번 조회해서 태그(vX.Y.Z)가 지금 버전보다 높으면
    //      설치 파일(160th_SOAR_Overlay_Setup.exe) 주소를 돌려줍니다.
    //    · 인터넷이 없거나 GitHub 가 응답하지 않으면 false 를 돌려주고,
    //      오버레이는 평소처럼 그대로 동작합니다.
    //    · 게임 파일 · 메모리 · 패킷은 건드리지 않습니다. 설치 파일만 받습니다.
    // =================================================================
    internal sealed class UpdateInfo
    {
        internal string Tag;
        internal string Url;
        internal Version Version;
    }

    internal static class Updater
    {
        internal const string AssetName = "160th_SOAR_Overlay_Setup.exe";
        internal const string LatestUrl = "https://api.github.com/repos/dondo9700-png/160th-soar-overlay/releases/latest";

        private const string Agent = "160th_SOAR_Overlay";

        // 지금 프로그램 버전 (1.1.0.0 -> 1.1.0)
        internal static Version Current()
        {
            Version v = null;
            try
            {
                v = Assembly.GetExecutingAssembly().GetName().Version;
            }
            catch
            {
            }
            if (v == null)
            {
                v = new Version(1, 1, 0, 0);
            }
            return new Version(v.Major, v.Minor, (v.Build < 0) ? 0 : v.Build);
        }

        // .NET Framework 4.0 은 기본이 SSL3/TLS1.0 이라 GitHub 와 연결되지 않습니다.
        private static void UseTls12()
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            }
            catch
            {
            }
        }

        internal static bool TryGetLatest(out UpdateInfo info, out string error)
        {
            info = null;
            error = "";
            try
            {
                UseTls12();
                string json = GetText(LatestUrl, 8000);
                if (json == null || json.Length == 0)
                {
                    error = "응답이 비어 있습니다";
                    return false;
                }
                string tag = FindStringValue(json, "tag_name");
                if (tag == null)
                {
                    error = "릴리스 정보를 읽지 못했습니다";
                    return false;
                }
                Version v = ParseTag(tag);
                if (v == null)
                {
                    error = "태그가 vX.Y.Z 모양이 아닙니다 (" + tag + ")";
                    return false;
                }
                string url = FindAssetUrl(json);
                if (url == null)
                {
                    error = AssetName + " 가 릴리스에 없습니다";
                    return false;
                }
                UpdateInfo u = new UpdateInfo();
                u.Tag = tag;
                u.Url = url;
                u.Version = v;
                info = u;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // v1.1.0 -> 1.1.0 (v 를 떼고 숫자 세 개만)
        internal static Version ParseTag(string tag)
        {
            if (tag == null)
            {
                return null;
            }
            string t = tag.Trim();
            if (t.Length > 0 && (t[0] == 'v' || t[0] == 'V'))
            {
                t = t.Substring(1);
            }
            string[] parts = t.Split('.');
            if (parts.Length < 2 || parts.Length > 3)
            {
                return null;
            }
            int[] num = new int[3];
            for (int i = 0; i < parts.Length; i++)
            {
                int k;
                if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out k))
                {
                    return null;
                }
                if (k < 0)
                {
                    return null;
                }
                num[i] = k;
            }
            return new Version(num[0], num[1], num[2]);
        }

        private static string GetText(string url, int timeoutMs)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.UserAgent = Agent + "/" + Current().ToString(3);
            req.Accept = "application/vnd.github+json";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.KeepAlive = false;
            req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            using (HttpWebResponse res = (HttpWebResponse)req.GetResponse())
            {
                using (Stream st = res.GetResponseStream())
                {
                    if (st == null)
                    {
                        return null;
                    }
                    using (StreamReader sr = new StreamReader(st, Encoding.UTF8))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
        }

        // 설치 파일을 %TEMP% 에 받습니다.
        internal static bool Download(string url, string dest, out string error)
        {
            error = "";
            try
            {
                UseTls12();
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "GET";
                req.UserAgent = Agent + "/" + Current().ToString(3);
                req.Timeout = 20000;
                req.ReadWriteTimeout = 20000;
                req.KeepAlive = false;
                using (HttpWebResponse res = (HttpWebResponse)req.GetResponse())
                {
                    using (Stream st = res.GetResponseStream())
                    {
                        if (st == null)
                        {
                            error = "응답이 비어 있습니다";
                            return false;
                        }
                        using (FileStream fs = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            byte[] b = new byte[81920];
                            while (true)
                            {
                                int n = st.Read(b, 0, b.Length);
                                if (n <= 0)
                                {
                                    break;
                                }
                                fs.Write(b, 0, n);
                            }
                        }
                    }
                }
                FileInfo fi = new FileInfo(dest);
                if (fi.Length < 20000)
                {
                    // 설치 파일이 이보다 작을 수는 없습니다 (중간에 끊긴 다운로드 방지)
                    error = "내려받은 파일이 너무 작습니다 (" + fi.Length + " 바이트)";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // 설치 파일을 /S (무인) 로 실행합니다.
        //   설치 프로그램이 실행 중인 오버레이를 닫고 파일을 바꾸기 때문에,
        //   우리 프로세스가 끝난 뒤에 뜨도록 cmd 로 2초쯤 늦춰 띄웁니다.
        internal static bool StartInstaller(string setupPath, out string error)
        {
            error = "";
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe",
                    "/c ping -n 3 127.0.0.1 >nul & \"" + setupPath + "\" /S");
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.WorkingDirectory = Path.GetTempPath();
                Process.Start(psi);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // ---- 아주 작은 JSON 읽기 (외부 라이브러리 없이) ----
        private static string FindStringValue(string json, string key)
        {
            string pat = "\"" + key + "\"";
            int i = json.IndexOf(pat, StringComparison.Ordinal);
            if (i < 0)
            {
                return null;
            }
            i = json.IndexOf(':', i + pat.Length);
            if (i < 0)
            {
                return null;
            }
            return ReadStringValue(json, i + 1);
        }

        // 설치 파일 이름을 찾고, 그 항목의 browser_download_url 을 씁니다.
        private static string FindAssetUrl(string json)
        {
            int at = json.IndexOf(AssetName, StringComparison.Ordinal);
            if (at < 0)
            {
                return null;
            }
            int u = json.IndexOf("browser_download_url", at, StringComparison.Ordinal);
            if (u < 0)
            {
                return null;
            }
            u = json.IndexOf(':', u);
            if (u < 0)
            {
                return null;
            }
            return ReadStringValue(json, u + 1);
        }

        private static string ReadStringValue(string json, int from)
        {
            int i = from;
            while (i < json.Length && (json[i] == ' ' || json[i] == '\t' || json[i] == '\r' || json[i] == '\n'))
            {
                i++;
            }
            if (i >= json.Length || json[i] != '"')
            {
                return null;
            }
            i++;
            StringBuilder sb = new StringBuilder();
            while (i < json.Length)
            {
                char ch = json[i];
                if (ch == '\\')
                {
                    if (i + 1 >= json.Length)
                    {
                        break;
                    }
                    char e = json[i + 1];
                    if (e == 'u' && i + 5 < json.Length)
                    {
                        int code;
                        if (int.TryParse(json.Substring(i + 2, 4), NumberStyles.HexNumber,
                            CultureInfo.InvariantCulture, out code))
                        {
                            sb.Append((char)code);
                            i += 6;
                            continue;
                        }
                    }
                    if (e == 'n') { sb.Append('\n'); }
                    else if (e == 't') { sb.Append('\t'); }
                    else if (e == 'r') { sb.Append('\r'); }
                    else { sb.Append(e); }
                    i += 2;
                    continue;
                }
                if (ch == '"')
                {
                    break;
                }
                sb.Append(ch);
                i++;
            }
            return sb.ToString();
        }
    }

    // =================================================================
    //  8. 트레이 아이콘 + 두 창 관리
    // =================================================================
    internal sealed class HostContext : ApplicationContext
    {
        private HudForm hud;
        private ArtyForm arty;
        private HotkeyWindow hotkeys;
        private NotifyIcon tray;
        private ContextMenuStrip menu;
        private ToolStripMenuItem miHud;
        private ToolStripMenuItem miColor;
        private ToolStripMenuItem miMode;
        private ToolStripMenuItem miGyro;
        private ToolStripMenuItem miInvert;
        private ToolStripMenuItem miPitchInv;
        private ToolStripMenuItem miBall;
        private ToolStripMenuItem miProfile;
        private ToolStripMenuItem miAdjust;
        private ToolStripMenuItem miRate;
        private ToolStripMenuItem miUpdate;
        private ToolStripMenuItem miScale;
        private ToolStripMenuItem miZero;
        private ToolStripMenuItem miArty;
        private ToolStripMenuItem miQuit;
        private IntPtr iconHandle = IntPtr.Zero;
        private System.Windows.Forms.Timer keepTimer;
        private bool exiting;

        // v1.1.0 : 자동 업데이트
        private SynchronizationContext ui;
        private bool updateChecking;
        private string pendingTag;
        private string pendingUrl;

        internal HostContext()
        {
            hud = new HudForm();
            arty = new ArtyForm();

            BuildMenu();
            BuildTray();

            hotkeys = new HotkeyWindow();
            hotkeys.HotkeyPressed += new Action<int>(OnHotkey);
            List<string> failed = hotkeys.RegisterAll();

            hud.Show();
            arty.Show();
            UpdateMenuText();

            // 항상 최상위 유지 : HUD -> 포병 순서로 다시 올려 두 창의 순서를 고정합니다.
            keepTimer = new System.Windows.Forms.Timer();
            keepTimer.Interval = 10000;   // v1.1 : 2초 → 10초 (10초에 한 번 '확인'만)
            keepTimer.Tick += new EventHandler(KeepTick);
            keepTimer.Start();

            if (failed.Count > 0)
            {
                string names = "";
                for (int i = 0; i < failed.Count; i++)
                {
                    if (i > 0)
                    {
                        names += ", ";
                    }
                    names += failed[i];
                }
                Balloon("단축키 일부를 다른 프로그램이 쓰고 있습니다: " + names
                    + "\n트레이 아이콘 우클릭 메뉴로도 모두 조작할 수 있습니다.", ToolTipIcon.Warning);
            }
            else
            {
                Balloon("F8 포병 창 · F9 헬기 HUD · F10 색 · F11 모드\n"
                    + "Alt+0 맵 보정 · Alt+1/2/3 좌표 찍기(보정 전엔 슬롯 선택)\n"
                    + "Alt+8 기체 프로필 · Alt+9 조정 대상\n"
                    + "Ctrl+Alt+R 기울기 변화율 · Ctrl+Alt+방향키 이동\n"
                    + "Ctrl+Shift+F12 종료", ToolTipIcon.Info);
            }

            // v1.1.0 : 새 버전이 있는지 한 번만 조용히 확인합니다 (게임 방해 없이).
            ui = SynchronizationContext.Current;      // 폼을 만든 뒤라 UI 컨텍스트가 잡혀 있습니다
            CheckUpdate(false);
        }

        // v1.1 성능 : 매 주기 무조건 SetWindowPos 를 부르지 않습니다.
        //   - 실제로 TopMost 가 풀린 창만 다시 올립니다.
        //   - F8 / F9 토글 · 트레이 메뉴에서도 한 번만 호출됩니다.
        private void KeepTick(object sender, EventArgs e)
        {
            EnsureTopMost();
        }

        private void EnsureTopMost()
        {
            if (exiting)
            {
                return;
            }
            if (hud != null && hud.IsHandleCreated && !hud.IsDisposed && !Win32.IsTopMost(hud.Handle))
            {
                Win32.SetWindowPos(hud.Handle, Win32.HWND_TOPMOST, 0, 0, 0, 0,
                    Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
            }
            if (arty != null && arty.IsHandleCreated && arty.Visible && !arty.IsDisposed && !Win32.IsTopMost(arty.Handle))
            {
                Win32.SetWindowPos(arty.Handle, Win32.HWND_TOPMOST, 0, 0, 0, 0,
                    Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
            }
        }

        private void BuildMenu()
        {
            menu = new ContextMenuStrip();

            miHud = new ToolStripMenuItem("헬기 HUD 표시/숨기기");
            miHud.ShortcutKeyDisplayString = "F9";
            miHud.Click += new EventHandler(MenuHud);

            miColor = new ToolStripMenuItem("HUD 색상 바꾸기");
            miColor.ShortcutKeyDisplayString = "F10";
            miColor.Click += new EventHandler(MenuColor);

            miMode = new ToolStripMenuItem("HUD 모드 바꾸기");
            miMode.ShortcutKeyDisplayString = "F11";
            miMode.Click += new EventHandler(MenuMode);

            miGyro = new ToolStripMenuItem("기체 기울기 연동");
            miGyro.ShortcutKeyDisplayString = "Alt+4";
            miGyro.Click += new EventHandler(MenuGyro);

            miInvert = new ToolStripMenuItem("기울기 방향 반대로 (선이 반대로 기울 때 체크)");
            miInvert.ShortcutKeyDisplayString = "Alt+5";
            miInvert.Click += delegate(object sender, EventArgs e)
            {
                hud.ToggleInvert();
                UpdateMenuText();
            };

            miPitchInv = new ToolStripMenuItem("피치(위아래) 방향 반대로");
            miPitchInv.ShortcutKeyDisplayString = "Alt+6";
            miPitchInv.Click += delegate(object sender, EventArgs e)
            {
                hud.TogglePitchInvert();
                UpdateMenuText();
            };

            miBall = new ToolStripMenuItem("착륙 공 (고도 AGL 연동)");
            miBall.ShortcutKeyDisplayString = "Alt+7";
            miBall.Click += delegate(object sender, EventArgs e)
            {
                hud.ToggleBall();
                UpdateMenuText();
            };

            miProfile = new ToolStripMenuItem("기체 프로필");
            miProfile.ShortcutKeyDisplayString = "Alt+8";
            miProfile.Click += delegate(object sender, EventArgs e)
            {
                hud.CycleProfile();
                UpdateMenuText();
            };

            miAdjust = new ToolStripMenuItem("조정 대상");
            miAdjust.ShortcutKeyDisplayString = "Alt+9";
            miAdjust.Click += delegate(object sender, EventArgs e)
            {
                hud.CycleAdjust();
                UpdateMenuText();
            };

            miRate = new ToolStripMenuItem("기울기 변화율 HUD (각속도 · 각가속도)");
            miRate.ShortcutKeyDisplayString = "Ctrl+Alt+R";
            miRate.Click += delegate(object sender, EventArgs e)
            {
                hud.ToggleRate();
                UpdateMenuText();
            };

            miScale = new ToolStripMenuItem("HUD 크기");
            miScale.Click += delegate(object sender, EventArgs e)
            {
                hud.CycleScale();
                UpdateMenuText();
            };

            miZero = new ToolStripMenuItem("영점 초기화");
            miZero.ShortcutKeyDisplayString = "Ctrl+Alt+Home";
            miZero.Click += delegate(object sender, EventArgs e)
            {
                hud.ResetOffset();
                UpdateMenuText();
            };

            miArty = new ToolStripMenuItem("포병 MFD 창 표시/숨기기");
            miArty.ShortcutKeyDisplayString = "F8";
            miArty.Click += new EventHandler(MenuArty);

            miUpdate = new ToolStripMenuItem("업데이트 확인");
            miUpdate.Click += delegate(object sender, EventArgs e)
            {
                CheckUpdate(true);
            };

            miQuit = new ToolStripMenuItem("종료");
            miQuit.ShortcutKeyDisplayString = "Ctrl+Shift+F12";
            miQuit.Click += new EventHandler(MenuQuit);

            menu.Items.Add(miArty);
            menu.Items.Add(miHud);
            menu.Items.Add(miColor);
            menu.Items.Add(miMode);
            menu.Items.Add(miProfile);
            menu.Items.Add(miAdjust);
            menu.Items.Add(miScale);
            menu.Items.Add(miZero);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miGyro);
            menu.Items.Add(miInvert);
            menu.Items.Add(miPitchInv);
            menu.Items.Add(miBall);
            menu.Items.Add(miRate);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miUpdate);
            menu.Items.Add(miQuit);
            menu.Opening += new System.ComponentModel.CancelEventHandler(MenuOpening);
        }

        private void BuildTray()
        {
            tray = new NotifyIcon();
            tray.ContextMenuStrip = menu;
            tray.Text = "160th_SOAR 오버레이";
            try
            {
                tray.Icon = MakeIcon();
            }
            catch
            {
                tray.Icon = SystemIcons.Application;
            }
            tray.DoubleClick += new EventHandler(MenuArty);
            tray.BalloonTipClicked += new EventHandler(BalloonClicked);
            tray.Visible = true;
        }

        private Icon MakeIcon()
        {
            Bitmap bmp = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.None;
                Color c = Color.FromArgb(255, 193, 77);
                using (SolidBrush br = new SolidBrush(c))
                using (Pen p = new Pen(c, 1f))
                {
                    g.FillRectangle(br, 7, 7, 2, 2);
                    g.DrawLine(p, 2, 8, 6, 8);
                    g.DrawLine(p, 10, 8, 14, 8);
                    g.DrawLine(p, 8, 2, 8, 6);
                    g.DrawLine(p, 8, 10, 8, 14);
                    g.DrawLine(p, 1, 5, 1, 11);
                    g.DrawLine(p, 14, 5, 14, 11);
                }
            }

            IntPtr h = bmp.GetHicon();
            iconHandle = h;
            Icon tmp = Icon.FromHandle(h);
            Icon result = (Icon)tmp.Clone();
            tmp.Dispose();
            bmp.Dispose();
            return result;
        }

        private void Balloon(string text, ToolTipIcon icon)
        {
            try
            {
                tray.ShowBalloonTip(4000, "160th_SOAR 오버레이", text, icon);
            }
            catch
            {
            }
        }

        // ------------------------------------------------------------
        //  메뉴 / 단축키
        // ------------------------------------------------------------
        private void MenuOpening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            UpdateMenuText();
        }

        private void UpdateMenuText()
        {
            if (miHud == null)
            {
                return;
            }
            miHud.Text = hud.HudVisible ? "헬기 HUD 숨기기" : "헬기 HUD 표시";
            miColor.Text = "HUD 색상  (지금: " + hud.ColorName + ")";
            miMode.Text = "HUD 모드  (지금: " + hud.ModeName + ")";
            miGyro.Checked = hud.GyroOn;
            miGyro.Text = "기체 기울기 연동  (" + hud.GyroStateText() + ")";
            miInvert.Checked = hud.InvertOn;
            miPitchInv.Checked = hud.PitchInvertOn;
            miBall.Checked = hud.BallOn;
            miRate.Checked = hud.RateOn;
            if (miUpdate != null)
            {
                if (pendingTag != null)
                {
                    miUpdate.Text = "업데이트 확인   ※ 새 버전 " + pendingTag + " 있음";
                }
                else
                {
                    miUpdate.Text = "업데이트 확인  (지금 v" + Updater.Current().ToString(3) + ")";
                }
            }
            miScale.Text = "HUD 크기  (지금: " + hud.ScaleText + ")";
            miProfile.Text = "기체 프로필  (지금: " + hud.ProfileName + ")";
            miAdjust.Text = "조정 대상  (지금: " + hud.AdjustName + " · Ctrl+Alt+방향키로 이동)";
            miZero.Text = "선택한 조정 대상 초기화";
            miArty.Text = arty.IsShown ? "포병 MFD 창 숨기기" : "포병 MFD 창 표시";
            if (tray != null)
            {
                string t = "160th_SOAR | HUD " + (hud.HudVisible ? "켜짐" : "꺼짐")
                    + " | " + hud.ModeName;
                if (t.Length > 63)
                {
                    t = t.Substring(0, 63);
                }
                tray.Text = t;
            }
        }

        private void MenuHud(object sender, EventArgs e)
        {
            hud.Toggle();
            EnsureTopMost();
            UpdateMenuText();
        }

        private void MenuColor(object sender, EventArgs e)
        {
            hud.CycleColor();
            UpdateMenuText();
        }

        private void MenuMode(object sender, EventArgs e)
        {
            hud.CycleMode();
            UpdateMenuText();
        }

        private void MenuGyro(object sender, EventArgs e)
        {
            hud.ToggleGyro();
            UpdateMenuText();
        }

        private void MenuArty(object sender, EventArgs e)
        {
            arty.ToggleVisible();
            EnsureTopMost();
            UpdateMenuText();
        }

        private void MenuQuit(object sender, EventArgs e)
        {
            QuitSoon();
        }

        private void OnHotkey(int id)
        {
            if (id == HotkeyWindow.IdHud)
            {
                hud.Toggle();
            }
            else if (id == HotkeyWindow.IdColor)
            {
                hud.CycleColor();
            }
            else if (id == HotkeyWindow.IdMode)
            {
                hud.CycleMode();
            }
            else if (id == HotkeyWindow.IdArty)
            {
                arty.ToggleVisible();
            }
            else if (id == HotkeyWindow.IdCal)
            {
                arty.OnAltKey(0);
            }
            else if (id == HotkeyWindow.IdAlt1)
            {
                arty.OnAltKey(1);
            }
            else if (id == HotkeyWindow.IdAlt2)
            {
                arty.OnAltKey(2);
            }
            else if (id == HotkeyWindow.IdAlt3)
            {
                arty.OnAltKey(3);
            }
            else if (id == HotkeyWindow.IdGyro)
            {
                hud.ToggleGyro();
            }
            else if (id == HotkeyWindow.IdInvert)
            {
                hud.ToggleInvert();
            }
            else if (id == HotkeyWindow.IdPitchInv)
            {
                hud.TogglePitchInvert();
            }
            else if (id == HotkeyWindow.IdBall)
            {
                hud.ToggleBall();
            }
            else if (id == HotkeyWindow.IdProfile)
            {
                hud.CycleProfile();
            }
            else if (id == HotkeyWindow.IdAdjust)
            {
                hud.CycleAdjust();
            }
            else if (id == HotkeyWindow.IdRate)
            {
                hud.ToggleRate();
            }
            else if (id == HotkeyWindow.IdNudgeL)
            {
                hud.Nudge(-1, 0);
                return;
            }
            else if (id == HotkeyWindow.IdNudgeR)
            {
                hud.Nudge(1, 0);
                return;
            }
            else if (id == HotkeyWindow.IdNudgeU)
            {
                hud.Nudge(0, -1);
                return;
            }
            else if (id == HotkeyWindow.IdNudgeD)
            {
                hud.Nudge(0, 1);
                return;
            }
            else if (id == HotkeyWindow.IdNudgeReset)
            {
                hud.ResetOffset();
            }
            else if (id == HotkeyWindow.IdQuit)
            {
                QuitSoon();
                return;
            }
            else if (id == HotkeyWindow.IdHud || id == HotkeyWindow.IdArty)
            {
                EnsureTopMost();
            }
            UpdateMenuText();
        }

        // ------------------------------------------------------------
        //  자동 업데이트 (v1.1.0)
        // ------------------------------------------------------------
        private void PostToUi(SendOrPostCallback cb)
        {
            try
            {
                if (ui != null)
                {
                    ui.Post(cb, null);
                    return;
                }
            }
            catch
            {
            }
            try
            {
                if (hud != null && hud.IsHandleCreated && !hud.IsDisposed)
                {
                    hud.BeginInvoke(cb, new object[] { null });
                }
            }
            catch
            {
            }
        }

        // manual : 트레이 메뉴에서 직접 부른 경우. (자동은 시작할 때 한 번)
        private void CheckUpdate(bool manual)
        {
            if (updateChecking)
            {
                return;
            }
            updateChecking = true;
            ThreadPool.QueueUserWorkItem(delegate(object state)
            {
                UpdateWorker(manual);
            });
        }

        private void UpdateWorker(bool manual)
        {
            if (!manual)
            {
                // 게임이 막 뜬 참에 창을 띄우지 않도록 잠깐 기다렸다가 조용히 확인합니다.
                Thread.Sleep(9000);
            }

            UpdateInfo info = null;
            string error = "";
            bool ok = false;
            try
            {
                ok = Updater.TryGetLatest(out info, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            if (!ok)
            {
                PostToUi(delegate(object state)
                {
                    updateChecking = false;
                    if (manual)
                    {
                        Balloon("업데이트를 확인하지 못했습니다.\r\n(" + error + ")", ToolTipIcon.Warning);
                    }
                });
                return;
            }

            Version now = Updater.Current();
            string tag = (info != null) ? info.Tag : "";
            string url = (info != null) ? info.Url : "";
            bool newer = (info != null && info.Version != null && info.Version.CompareTo(now) > 0);
            string cur = now.ToString(3);

            if (!newer)
            {
                PostToUi(delegate(object state)
                {
                    updateChecking = false;
                    pendingTag = null;
                    pendingUrl = null;
                    UpdateMenuText();
                    if (manual)
                    {
                        Balloon("지금이 최신 버전입니다 (v" + cur + ").", ToolTipIcon.Info);
                    }
                });
                return;
            }

            PostToUi(delegate(object state)
            {
                updateChecking = false;
                pendingTag = tag;
                pendingUrl = url;
                UpdateMenuText();
                Balloon("새 버전 " + tag + " 가 있습니다.\r\n이 풍선을 누르거나 트레이 [업데이트 확인] 으로 설치하세요.", ToolTipIcon.Info);
                if (manual)
                {
                    AskUpdate(tag, url);
                }
            });
        }

        // 트레이 풍선을 눌렀을 때
        private void BalloonClicked(object sender, EventArgs e)
        {
            if (pendingTag != null && pendingUrl != null)
            {
                AskUpdate(pendingTag, pendingUrl);
            }
        }

        // 확인창은 따로 띄웁니다 (HUD 타이머가 멈추지 않게).
        private void AskUpdate(string tag, string url)
        {
            string cur = Updater.Current().ToString(3);
            Thread th = new Thread(delegate()
            {
                DialogResult r = DialogResult.No;
                try
                {
                    using (Form owner = new Form())
                    {
                        owner.TopMost = true;
                        owner.ShowInTaskbar = false;
                        owner.FormBorderStyle = FormBorderStyle.None;
                        owner.StartPosition = FormStartPosition.Manual;
                        owner.Size = new Size(1, 1);
                        owner.Location = new Point(-4000, -4000);
                        owner.Show();
                        r = MessageBox.Show(owner,
                            "새 버전 " + tag + " 가 있습니다. 지금 업데이트할까요?\r\n\r\n"
                            + "지금 버전 : v" + cur + "\r\n"
                            + "\u00B7 내려받아 조용히 설치하고 오버레이를 다시 켭니다. (게임은 잠깐 껐다 켜 주세요)\r\n"
                            + "\u00B7 나중에 하려면 [아니오] 를 누르세요.",
                            "160th_SOAR 오버레이 업데이트",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    }
                }
                catch
                {
                }
                if (r != DialogResult.Yes)
                {
                    return;
                }
                PostToUi(delegate(object state)
                {
                    Balloon("새 버전 " + tag + " 를 내려받는 중입니다\u2026", ToolTipIcon.Info);
                });
                InstallWorker(tag, url);
            });
            th.IsBackground = true;
            th.SetApartmentState(ApartmentState.STA);
            th.Start();
        }

        private void InstallWorker(string tag, string url)
        {
            string path = Path.Combine(Path.GetTempPath(), "160th_SOAR_Setup_" + tag + ".exe");
            string error = "";
            bool ok = false;
            try
            {
                ok = Updater.Download(url, path, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            if (!ok)
            {
                string note = "업데이트를 내려받지 못했습니다.\r\n(" + error + ")";
                PostToUi(delegate(object state)
                {
                    Balloon(note + "\r\n트레이 [업데이트 확인] 으로 다시 해 주세요.", ToolTipIcon.Warning);
                });
                return;
            }

            string serr = "";
            bool started = false;
            try
            {
                started = Updater.StartInstaller(path, out serr);
            }
            catch (Exception ex)
            {
                serr = ex.Message;
            }
            if (!started)
            {
                string note = "설치 파일을 실행하지 못했습니다. (" + serr + ")";
                PostToUi(delegate(object state)
                {
                    Balloon(note, ToolTipIcon.Warning);
                });
                return;
            }
            PostToUi(delegate(object state)
            {
                Balloon("새 버전을 설치합니다. 잠시 뒤 오버레이가 다시 켜집니다.", ToolTipIcon.Info);
                QuitSoon();
            });
        }

        // ------------------------------------------------------------
        //  종료
        // ------------------------------------------------------------
        private void QuitSoon()
        {
            if (exiting)
            {
                return;
            }
            exiting = true;

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 40;
            t.Tick += delegate(object sender, EventArgs e)
            {
                t.Stop();
                t.Dispose();
                DoQuit();
            };
            t.Start();
        }

        private void DoQuit()
        {
            Cleanup();
            ExitThread();
        }

        private void Cleanup()
        {
            if (keepTimer != null)
            {
                keepTimer.Stop();
                keepTimer.Dispose();
                keepTimer = null;
            }
            if (hotkeys != null)
            {
                hotkeys.Dispose();
                hotkeys = null;
            }
            if (tray != null)
            {
                tray.Visible = false;
                tray.Dispose();
                tray = null;
            }
            if (menu != null)
            {
                menu.Dispose();
                menu = null;
            }
            if (iconHandle != IntPtr.Zero)
            {
                Win32.DestroyIcon(iconHandle);
                iconHandle = IntPtr.Zero;
            }
            if (hud != null)
            {
                hud.Close();
                hud.Dispose();
                hud = null;
            }
            if (arty != null)
            {
                arty.Close();
                arty.Dispose();
                arty = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Cleanup();
            }
            base.Dispose(disposing);
        }
    }

    // =================================================================
    //  9. 시작점
    // =================================================================
    internal static class Program
    {
        [STAThread]
        internal static void Main(string[] args)
        {
            // 확인용 : --shot <png> [모드 0~2] [롤] [피치]  → 화면에 띄우지 않고 그림만 저장
            if (args != null && args.Length >= 2 && args[0] == "--shot")
            {
                try
                {
                    Win32.SetProcessDPIAware();
                }
                catch
                {
                }
                int sm = 0;
                double sr = 0.0;
                double sp = 0.0;
                if (args.Length > 2) { int.TryParse(args[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out sm); }
                if (args.Length > 3) { double.TryParse(args[3], NumberStyles.Float, CultureInfo.InvariantCulture, out sr); }
                double sa = -1.0;
                if (args.Length > 4) { double.TryParse(args[4], NumberStyles.Float, CultureInfo.InvariantCulture, out sp); }
                if (args.Length > 5) { double.TryParse(args[5], NumberStyles.Float, CultureInfo.InvariantCulture, out sa); }
                int spf = -1;
                int sad = -1;
                if (args.Length > 6) { int.TryParse(args[6], NumberStyles.Integer, CultureInfo.InvariantCulture, out spf); }
                if (args.Length > 7) { int.TryParse(args[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out sad); }
                using (HudForm shot = new HudForm())
                {
                    shot.SaveShot(args[1], sm, sr, sp, sa, spf, sad);
                }
                return;
            }

            // 확인용 : --gyrotest <다이얼 영역 png> <결과 txt>
            if (args != null && args.Length >= 3 && args[0] == "--gyrotest")
            {
                string res;
                try
                {
                    using (Bitmap tb = new Bitmap(args[1]))
                    {
                        int tw = tb.Width;
                        int th = tb.Height;
                        int[] px = new int[tw * th];
                        for (int y = 0; y < th; y++)
                        {
                            for (int x = 0; x < tw; x++)
                            {
                                px[y * tw + x] = tb.GetPixel(x, y).ToArgb();
                            }
                        }
                        double tr;
                        double tp;
                        int ti;
                        GyroAnalyzer ga = new GyroAnalyzer();
                        bool ok = ga.Analyze(px, tw, th, 0.0, false, out tr, out tp, out ti);
                        double td;
                        bool pok = ga.MeasurePitch(px, tw, th, out td);
                        int av;
                        double asc;
                        bool aok = AltReader.Read(px, tw, th, out av, out asc);
                        res = "roll " + (ok ? "OK " : "FAIL ") + tr.ToString("0.00", CultureInfo.InvariantCulture)
                            + " | pitch " + (pok ? "OK" : "FAIL") + " dy=" + td.ToString("0.00", CultureInfo.InvariantCulture)
                            + " | number " + (aok ? "OK" : "FAIL") + " value=" + av.ToString(CultureInfo.InvariantCulture)
                            + " score=" + asc.ToString("0.00", CultureInfo.InvariantCulture);
                    }
                }
                catch (Exception ex)
                {
                    res = "ERROR " + ex.Message;
                }
                System.IO.File.WriteAllText(args[2], res);
                return;
            }

            bool createdNew = false;
            Mutex mutex = null;
            try
            {
                mutex = new Mutex(true, "Local\\160th_SOAR_Overlay_Single", out createdNew);
            }
            catch
            {
                createdNew = true;
            }

            if (!createdNew)
            {
                MessageBox.Show(
                    "160th_SOAR 오버레이가 이미 실행 중입니다.\r\n\r\n"
                    + "화면 오른쪽 아래 트레이의 십자 아이콘을 확인하세요.",
                    "160th_SOAR 오버레이",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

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

            try
            {
                HostContext ctx = new HostContext();
                Application.Run(ctx);
                ctx.Dispose();
            }
            catch (Exception ex)
            {
                ShowFatal(ex);
            }
            finally
            {
                if (mutex != null)
                {
                    try
                    {
                        mutex.ReleaseMutex();
                    }
                    catch
                    {
                    }
                    try
                    {
                        mutex.Dispose();
                    }
                    catch
                    {
                    }
                }
            }
        }

        private static void OnThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            ShowFatal(e.Exception);
        }

        private static void ShowFatal(Exception ex)
        {
            try
            {
                MessageBox.Show(
                    "오버레이 실행 중 오류가 발생했습니다.\r\n\r\n" + ex.Message,
                    "160th_SOAR 오버레이",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch
            {
            }
        }
    }
}
