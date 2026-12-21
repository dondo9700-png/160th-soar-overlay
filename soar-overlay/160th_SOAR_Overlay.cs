// =====================================================================
//  [TOPG] TOPGUN 통합 인게임 오버레이  v1.4.0 (내부 빌드 2.9 기반)
//
//  v1.4.0 (2026-12-21)
//   · 클랜명을 160th_SOAR → TOPGUN([TOPG])으로 바꿨습니다.
//     (창 제목 · 트레이 · 포병 MFD · 설치 폴더 · 시작 메뉴 · 문서)
//     GitHub 저장소 주소와 자동 업데이트 파일 이름은 기존 그대로라
//     v1.3.0 이하를 쓰는 클랜원도 자동 업데이트로 넘어옵니다.
//   · 시작 런처 : 헬기 HUD만 · 포병 MFD만 · 둘 다 중 골라 켭니다.
//     고르지 않은 기능(창 · 타이머 · 클립보드 감시 · 단축키)은 만들지 않아
//     메모리와 CPU 를 쓰지 않습니다.
//   · TOPGUN · ELITE PILOTS 클랜 마크 : 런처 첫 화면 · 앱 아이콘 ·
//     트레이 아이콘 · 포병 MFD 헤더에 넣었습니다.
//   · 바로 실행 인자 : --heli (헬기 HUD만) · --arty (포병 MFD만) · --both (둘 다)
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
//  빌드 : Build_TOPGUN_Overlay.bat 을 한 번 실행
//         -> Windows 기본 내장 .NET Framework 4.x csc.exe 가
//            TOPGUN_Overlay.exe 를 만듭니다. (설치 · 외부 라이브러리 없음)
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

[assembly: AssemblyTitle("TOPGUN 오버레이")]
[assembly: AssemblyProduct("TOPGUN Overlay")]
[assembly: AssemblyDescription("헬기 HUD · 박격포/자주포 계산 오버레이 · TOPGUN ELITE PILOTS")]
[assembly: AssemblyCompany("TOPGUN")]
[assembly: AssemblyVersion("1.4.0.0")]
[assembly: AssemblyFileVersion("1.4.0.0")]

namespace TopgunOverlay
{
    // =================================================================
    //  0. TOPGUN 클랜 마크 (v1.4.0)
    //    · 런처 첫 화면 · 앱 아이콘 · 트레이 · 포병 MFD 헤더에 쓰는 마크입니다.
    //    · 실행 파일 하나로 돌아가도록 256x256 PNG 를 소스 안에 base64 로 품었습니다.
    //      (원본 : installer/topgun_emblem.png · 크기 약 18KB)
    //    · release.yml 의 csc 명령을 바꾸지 않아도 되도록 리소스 대신 상수로 넣습니다.
    // =================================================================
    internal static class TopgunArt
    {
        internal const string ClanName = "TOPGUN";
        internal const string ClanTag = "[TOPG]";
        internal const string Title = "TOPGUN · [TOPG] ELITE PILOTS";

        private const string EmblemB64 =
            "iVBORw0KGgoAAAANSUhEUgAAAQAAAAEACAYAAABccqhmAAEAAElEQVR42uy9d3xdV5X2/937nNvVuyxL7r3bsR33kji9dwihJISh" +
            "E4bOMMAM7zAM0ygzDAQCJCSQhFTSm2MnseNeJVkusnrvt7dz9u+P2869UhgIToD3/YlP4iBL955zz95rr/Ws53mW4E/9EoDi/8mv" +
            "3Fs/Rx+FAGTyTwADUCL1LwSoxLtIKYoAmzLVYgWaFCwzFSXJy1hu0yi2aSgzjjAVczSN/DwPKhhERGKJl7Lr4HFDNAqGgYpEEQb4" +
            "XE5OBsMolbiOEQGHNCkESg0bcBgwlOIYEJNSjCqVuCwhVPqXAKFAS96HAsz/d1fLu7sW/5jf+/+//rxfqc0ukhvETD0aIUAlNnux" +
            "EGKGQE1GscjpYJFSlEWjzHM6sNl0Sp0Oia5plJcVkudxUFPu5uSpFtxuF8tXLqayJA8ZGeBXDx9i1arJLFu2mEDYRmfbGV7d0ciG" +
            "DbOYOXsh8WiQ0ycbeW1PB7NnluHJLyUcjtLf18vwWBibTSduCkZ9EeKGGIoZxAJhdQIYBI4n/+kE0SylGFFKpe7Ber8yuV5V5n7/" +
            "/w36h/z8uT5v9XP1gkKI3Af9f120PIdvLwEhwFCWDZ+8qhIhWIRSy5VisVNngW4Ts1CqqKLERV1NAQHvMC6XjQsvWIvbXYSI9aq7" +
            "f7WL9141z7z5hgs5MyCZVhoWX/zSj5gys4obr7+AmlJNnjmyi1/G4cYrFjBnwfn0DRk8PdQOKLZuWkppxUxm1wqefqqfI4fbzb//" +
            "7GZs+bMRKspv7ntAHTjSzRc+fwMBVSEdjPHbh54qPdQ0ypqV06q6B6J093pvNGIRRrwhRn1qNBRXp4EG4JiAQwhxHBhWYJJZK4JE" +
            "lvCOZQjvxvMWmcTsnHypP/L7bzsA/LEf0Fvd6Nve/H/i03k7v/5n2PzpUy+56Y3UdQgh6kCtEEptdDlZhmKRJimprihgxcIqBnp7" +
            "6en3cdtN69W0mYvN5Ysd6gtf+qmoqMjn+svPk109Ubq6wmLUp5hRW6wJJIah09Y+yJDXZHFxMV09PnQzwvY3T2NKKCqu4mxniNHR" +
            "IMca2iivcCA0F6eau8m3SV549SRTJrulJ6+SswNxZHSQvUf6mTalgvKKasJDgtoSG4NDPrVsfhn//a3Lzd0NOrrNqUTolLjrq4/I" +
            "VYtqimbOnray4VTXytb2PnoHggRCajhmchw4LOA1JcRBKUS7qVTcsqi08dnQO7OZzuVXovx56yDwl3o06upt3Og53aTqL//hvs3I" +
            "LwEpwFSWxSykzEeZqwRc4rCLTUZcLSgtcrjnz65itL+LqqpiPviBK03TcJkXb5zE17/xE2EnKleet1AEjSIt5BumeyDMtOkV9A2E" +
            "GBqN0NY+gqmguKiIrsE4o74QscERQhGIxHRONQ8yqUinpd1HcaEDu93Gm4e78I4N4x0bZcbMOroHTUZGA3T2xmk8E+CWK2cx4lN0" +
            "dw0x0NNMz0CcrVvqONsVxDTi7Gg8wYmzEfHN6+bhCxVobd1DrFtq54U3WzENk+uv2aSmTJ9rfrxkTN19zxPc/+QZ+cHr5pUM++yb" +
            "mk53bOobGLvL6zeCI0HVAOwU8LyCfYBvgsD5BweDP6UWVucgCPy1Zaf6u/Em6i/gRt/JyJ9zW5plwZpKCARMloJtylRXCNNcNbVa" +
            "n1xZ6mBwMMQN1yxk1eqNRkVpsfrPf/4PUV3rkUuXzJB793TJkVEfgVAMJSTeoCIc8zEkxxgci6PZbLR3D9PeHaBvyEdpAUyqqWH7" +
            "8WFMI8hwWw+BKAQjClvAj6SQlnYvc2eWE4oruvp9eIe6CYdNZs6YxJg/QlmRTvPpDoa9sGjxdM52BRgeCVJ//AwFeYLS8nIO1Pcx" +
            "tVrj9X1ncLolq5bNYPfRfka8PgLeCI8/f5y6KaU4PUWir29Ac0cHeXFnG6uXlHL7+y5S/lCBOdJ3TH3128+Itcuq3bVTq1a+vKNt" +
            "5dnO0c+bpuqMGewLR9XTCPES0KmUMnOCgfFWS+dPWVPqnT0M/mIPNP3PtnH+hEj4dj7oc12j5db0yes1gHjym5Ol5Aah1BaXgy1O" +
            "h8yfNrmAzesXs2bdGnO0u8H8l399RqxaXiurKku1oNdLNG4QiSlGvEFGxvyg3EQjBjZdo6ffhzcQw1ETw+uD4mI3wVCMWCyOz+uj" +
            "utSGJ8+D19tHTYWdw91eTCEx0cl3axiRGEF/lCULqhjzCyLhKH19gxgISktLaemLsXRmCY/v6aWiQqO8tIhT9SGCQT9d3f1MnVaG" +
            "052PcySITUDDyQFWLa2lyONk5/7TLF1QycEjzZzpCHHxhfPYe7SDC9dUsH3PSYaGY9z1qaUM+d1CGAHt+VeO4wvE+cLHNqlps2aZ" +
            "y5ePKi3aKX/xq1cmn+0KTI7Eua57wPBFTF6VUrxqKh4BOskEg1RnIQszUOfgQapzdxi8ayf8n/Ka73gAEG/z4ahznGq9A5tfAJqA" +
            "uAIjedJXotRlTru42q6rLVXl7oJ1K+eyftUkfvSTZ41lc4q55drVYjRSKAc6dRlXIHAwPBpleHCUkYCiIGQwNDhIR88QgWg5PUNh" +
            "XG4HgyNRCvJs+L1jCAUFHifBQBSnXRIOBynMdxI1JMMjAWrK7HT1jGG3OwlGBW6noLV9CG8AZsysoXfIIBYL09zaT77bRcTUiUTj" +
            "CBHjeH0Ha5ZNImro9A6MMTzQQU9/nPXravEHDMpLnPR0tRGKGFy5ZR71zaOMjEWYMbmA7z9xkuqqPIrKazDjMQo8cR55upHFi4up" +
            "mTKN1/e2M6UyzK49LVy+bR6LF8wRj20f0nTdTpFu0tIRMNetrlY337iZV1/ryW883XzV0Yb2q8a85j/4QryqJE+aSjyrlOrLWcPG" +
            "udhX6i/g4HunXvOtgoR8N274LyHVP4f9TplGrQXxZP/9Ihvq5y5dHZ1SZft5oZOrr9o6peD+/7k9fsuNlxtXXrJC1VR6tFDI0EZ9" +
            "puzt7WdkNEDUgKERH939Qxw41kVHX5SSkjx0qWEqQSAQYtQbIRLXiUbj6LqGPxDDaQeBncHRCJFolO4+L3n5+Rhxg2gsRkmRB7cd" +
            "5s2exKSqImoq3Og2wXkrynC5HLjtMRbOLmT+9FLWragjzxmjrDBOyD/C1MnlbFk7h0DETlmxi4BvjOJiB/Pm1BIMKYoKHBw4cJJp" +
            "k52sWFjHS3t7qCjLo6Ojh6ON3UydWkMgGGfVskmcOtlNT2eIa686n+azMaSIcXDfMUwUH/3AeupPjXKqZZSKwgj3PXoQb9iQV1y0" +
            "UjONcu3aK85Tl22oNuymGb/95lkFt1079+qp5fafe2zqqNMufy6luEgIoSUzLpV8JpK/8i/xDq1n9ZdQArwr7Zi3uOFz8L6aBdBD" +
            "CFGplLrN4xS3VRVri2dOq2TTuoUsW1hjfOaLv6C0yClryj364cYBivN0DASRSBSfL8iJU/3k2cBmgxFfjHzdREqFroPDBsMjQcJR" +
            "k5GRUfz+CNU1Trz+CNNmVBEMaxQXacycMwdDjmBisHT+VOwOnUPHzuA0R3nl1YNMqilheCxM55kmjh8IoNs0DMPB337zWVxODYdd" +
            "Q6Fo7fazY08npgJN06ipLOTh3zURijbhzsvHaXdQU1VMY1MnmpZHH07mzaxmUnUJIekgFDHZvKKCna/uxRQ6xeWT0G2SaZNd/Mt9" +
            "+1myMJ85s6bxxEu9FDmHePm101x28Xxm1ZXyjz9uwOnxcOpEE3sOdHLNpXNQWhEdPWMQj4kf33tAmzmziM9+dKs61V1t3nhNN0cP" +
            "7678xUONH+odUR/yhjkm4FcKfgX0WUuyZFbwDq81gUL9WfbJuXrXtxUA3m49rd6FgHCOAUdhQaENEmn+Yl2qT2Kqq+pq3ZUFToNi" +
            "t1Df+PLVhsNZo7m0Ea24UMPrixALG7R19jOtppTSQg8DQ376h8aIREzKC1247IAhiMfixOIJIMFmtxGMKUKRKIV5gtpqD7OmFTFv" +
            "tgsj0Iddxlg0t4JHHn8D71iI021eghETfzDCTx9uwFQQiZrY7DakJjHiBmgasZhCGSZSkygVRUiBEInbS/xpolSMw6f8aLpECoVh" +
            "9KFJDZsOL+3rw+2QuF06ZcVu7Fo/j718BpvNzvBAFy5dsXnNbGornFRX5uHzDjEwGOTjn9hM94CJrsU4dKiJkZDgQzesZPfhPjr6" +
            "I2xe6eSZJ45QU+1mzerFvPJmB4sXlPHiy4fw+WN8+/aVnGkVoqW7X7v0fJ1Db8ZUvsM0brljjdbRH1v84o76f/UGYp+PRM3fxQz+" +
            "K8FOVEZymUr1J3ILft/aOZebX7yNbPlc7J+3FQDOVT39bpUG6u1vfCO18VFsE0p9obxIbp1el6+tXLGQ91y7LP7wQy/LZ146KQf7" +
            "+vSI0plUEaOqzE3QH8QXiDMyMoZhVFFUkEdn7yjxeJS4aSKFTAAIhsDrj6OUoLLUhdvlZEZdAb2dA+w72Ebt1Brqm3o4cLybrl4f" +
            "Q2MxNF3DF+wjZggUAkwTTdfRNAcIhc2VAMyVEGi2xCnlcIBQCqVMFKnNn/hTiMRDNVHoup7OozRbgtwVVwppdxJSiqBf0TsaxDQN" +
            "UApNS/yuyy7RNMhznqGyxEVtTSGVdRUcOdaPMw8qC+1s7/XxoRsXM2t6NT/7/jGqK92cOXGGww1DfPwjGxgalVSUeQiN9fDsC6e4" +
            "7eZF5JVM4d7Hm7nxojpe2n6CXz56UtxwxTz98os3EsNmrp6rmd+7Z1+lP6rd6fXHbw+E2W7Cvyp4SWWyAI23GQj+gtfoObk2/d2K" +
            "NO/Ge5yj69QsZB27FLxPKHWH283aRbNKGOkfZuXiOuOW67ZJp8PQq6pKGPVBR/cgozEnNs1FZVk+7T1ehLDj8TgZ9kUxpM6Y30Da" +
            "HITDIew2J06XDbvNpLzSJOKPcf7qaTQ19fHKrgfp7vXT1h0iYoDQNITUkVJDCBsYEmHTcegJApZSCikFQsisxSFIcPMT+ztF0JfJ" +
            "7ye+lwgAiQ0vVILRaZqmJdNTSAEChRQCUyhsmkRpEikEyMR7xkxFOGIQjEoGfFGOt/aiCYWxo4PifDvTaovwuFwIBc9sP4HHHmPB" +
            "dA8/+J9TzJtbSllZNYeagpy30MVv7j9CRaWHG67dyoPPnaWyXEeLj/Hduw8xeXIe5y1fQGd/nOpSr2xoaJeGqanLV+nm9FmztN2N" +
            "ctux46e3DY7Fdwcj6h5Tcb9SKmoJBAbv4tdE2fK5ogW/ayXAXws6+ie+RoqOaiCEHaXe57Lx2cpiuXD1ills2bBMnb+sxPzop38i" +
            "OzqHtf7+ITweO3WTizFMGB72EbVFGRgTuD0OAqEIRiyCJiXhOEjdTk9/FI0I02qceNyKjRvns/21M3T3H6a7P4QvBIaSGEqAEAi7" +
            "G5uZ2aRCSlAJsY0UAhMFyU2bOtEh+fPJU1xZcBEhSP6cSjPXAJSpUtEikfpImbWAReJf6W9ITUsyPyUipVmQJkLo6Z9VSsM0EuXH" +
            "cFAweGIUu6bYU3+MsscamV7joa+ritrJZSyaW8agF2ZPL6Kp/ihNp8f4z+9cQ2Ozl+7BIO+7tJZf3vcqI94wF29ZwWvHvKxa3EvD" +
            "oTPs2NPD+YuLxKaVpZpryja17sIyc8ezv5b3PXlq7cCoWjsa5LMC/lPB/UCUjPbiXQkE1s3/dtL8t7uu/9Cgof+5Tvy/oK/UajeS" +
            "936LUurvKor0hTMmOdBVxLj91o3CZi+STpeu1U4uo39gmPbuXpTwMHdKGYV5MDYaIq/SoH8whNvtom8wCoaf8lI33kCQJfOqOH1m" +
            "hJ2vNeD3hTjbNkjvcIwhv4FhSjRdQ0qJlALNspGVTO09kXwoAk2TyY2tECJ1sqvkYZwREqazgJznmsgULNxVkX1kpZU6ySghpEwU" +
            "1EKgqURZYKZAsPQKTwQCIUV68UghUSIZkHQNU4GSNvqDgr5TUfY3t1Dk0TncNERlaSdL51cTDvj54K3LWbp4Ot/+6VGWLSjl+JEz" +
            "7NrfxsbVMxH2EhwODRHq4ue/OcC82aX8n69ezkt7gkT9ceEd2KMdO9ZKVTHm9ZcuUCc7xcJde0/d4w3EPhs11D8ZJg/mPPd3TYyk" +
            "zvHmPRfvpf0Ft9ve6fcWpHvIQgkhtjlt4scVxbYvbjx/esWXPnONMbu2gNffOKNNmlwspGbD5SnAOzxAfWM7FTXVRGN2Zta62LWn" +
            "nuIiN6WlpQyMRHHICCebR7ji0vkIZbDr9Xp2H2rjZNsouw5109TqZzioEY5rSE1H1zWEFMgkqpw4VWVi48nUKSvSN6jrGlIkQEOF" +
            "wjRNYgbE4onNbbfr6VM+dQylt2mq9pc5p30qi1AqmQwIS0YA8ViMcNQgFlPEjUTs0DSBJiWGaWZ+3/osRPI+kgtSJv9aymQ2I2wE" +
            "IzASMGjt9rLveA99Q2GkpnP8RDflJS5WzC3i/offJL/AwcLFCwlGNZbMsHH/g2/SMxTh3795Nd1DHl476sOMjfDiC2/Q3BXgqs01" +
            "Yv2Wi+WyVRvN5fM85nDXyaqxoLghElPrEPQCzcnL0s/1eSfewXbe733Pt/Fi+rk+9d9NllPu3/0R760JgaEUcYdNW2jEjb8r8HCL" +
            "xyFYvqjc/Mev38DAkE0zIxHCcWhs6sTQipFOH7NmTSb8+AFGR/w48ooQEirK8zjbMcaGdU6UijK7dhKj3hB3feNZOvt9jHhjhKIC" +
            "hIZuc6U3FikALpmwZza/BaTL7CaEEBhxA++YNxG7pY7NbqMgL4+SknwK8+0MD3tp6RhGKQOP24ZpYAH6SKbnKl3vq+T3hEqUE9bP" +
            "UAqJUnH8vjB5hcUsmlVFvtuGaZp093lp7RwiForiydMTWYG1XEllGTmbPxWEEvepEFKBEtjtDgSKPi8883oXdq2d0nwbu/aWMq2q" +
            "gMnVZZRUFzPLbbBr5352H/Xxb19djd2Rx9PPdzO11kHTkXoOnRhj07J8ZsxZznCkGEe0W2qjB0Fp5rRKk/yCgm1HT/u3jfrNBxX8" +
            "E1B/rvEB9WfYL+ptvpj+v12IeIc29rn4gN7GNVnSfVFh0/lUgUf74vTaUvtdH99m7nxxtzp4pE0bGhyif9AJupPyMgc93YPMmB1n" +
            "dGSEqVWFRJVgcGiEPEoJRjyct7SGxlP9aDLC2VMt3PdAC+39YSJxkLqOrrvQbeOjVnqzpPemyGx2y02ayQ2kTBPNZuMDVy9n/owi" +
            "JlXlUVlsp6Y8j4qKAtwuHa9vjP1H2vm77+6mvnkUj8eZDCtJGDwJ8KW2phAys02TG9NUZqIMUCam5uIjH9rEnTfUMWuSRr7bjRI2" +
            "+kfCNJwd4cHfneCXvz2KzS6QUqZLglT5YaazDguokHXuyUQZk7xGXYIQGnGl6BqJ076nm0KPnWlVoyxf4GXB7FJOnh3jo7fN4dIL" +
            "5/If93VSVu7EN9DF3v1nWDk/j0VLFrP/rE6dv4EqeYrndvYQigl5+YZiVm+6wjjTpcRDDz15S2Pz6HWBiPhu3OSHSqn+d7Ms+FMO" +
            "3HNZomt/6Bv+udJ8ce7eLJ3u65q8Jc+uHnNqXH7D5Uu0z33yBmP69Omad2RAvrC9hfkLqhgeNQiEBWbES09XLzNmTcUfMJk13c3v" +
            "njmMbtNZed4cdDOIYUY50TTEfY/Ws69xkNGQBE1H12xIaU2HRQags4Bq6bM+heKnam9IAH2o9I/HTcl9/7yFa6+uYvEMDzPmFVNe" +
            "5sQpFUpFKcqPM2dWPlduns5jL7YyGohj0+TvDZkpYDCVHST9h4jENb71xav4zucWMak4iNOjGBnyEw5HqKjKY/rsEq7aMpnqYjtP" +
            "vdKKbtMTvXFFhiKTur/ctmPy7wUKhLRkDskAoRL3rOk6caXR7zWoPzPE4RP9uBw682eVMRJwMBKwocKDvPDiPiZVubni4vNpGS5B" +
            "x0+52cBTL7fRNii4ZE0Ri1duxHBMkeWOThEbOWt0DUmbUzc3BkLqVqBbJcxMUmXB/xNGJdpf64X/EUEpBUuZwGxd8qvKYvHlK7bN" +
            "yzf9w/FFc8vE8vPmy6ZTPbjcMXbubKKqKp+SkkLGfHEKXIpjDW2UVJbj9QmWLiykalIeRR47Az39/Ow3B3jihRbO9pvEhBOh2ZBC" +
            "Jk7DFKgmMwtcCpm18dMnYnIPJjaQstxPOl1A1zSCIYNNa2cxZ1oxo2OCb//nXr53915+cO9+/vtXh7DZnCycVkJJVQl+f4yXX2vB" +
            "7XIQN83kRsyu+U1lJsG81Bks0DVJwB/mws0L+OFXl2HGIvjC8Ll/2MnnvvMGP32onmdeOUN5oZOplU5Wnj8Ff8Bgx+4OXE4d01SW" +
            "NmSmPZkCEq0uQYnPxBIcBZgW6DzR+kz+jKYRDCsGvVH2Hulj78FWChwxBvv7CYVj3HrLZs4OFaOMMPNLB3j+9XYOnAmzblEB0+cs" +
            "oCtQglP1sm/Hy7y0Pyyn1Uj1vmtmG0UlVYV9AyM3GKZabZjsBwYsGeP/1Xi4PFdgxp/76y2ekp6g7wqbrsmv5TvFvmVzyy790ieu" +
            "NP7hK7eo+XNL9CPHToux0SHqT3ZjSg/zZ+XRdrYLu8NkeDSA3eNh2Kvo7Bxi/txSurpH8QeiPLv9DD95+DhtfRGEw4Wm68mNqzJ9" +
            "9eTCzQDt2SCZlDIXgLeclpl7Ekm/vcQPaAyMGuh2Jw6bxsPPNvDUK2c43DhC/ckhvv3jenxhFwoni+ZWAnFMZYLKBvyFEMnXT1yf" +
            "srQUQWFzevjI9bOwKR+6XfLFf97Bjx44Ss9AlM7+CC/v6uD6jz7JifYgaE5uuWIeJUX2JBCZk/aT2eyJ61Dp0sdUmUyBJKCpSZId" +
            "EZkOnqnMSEqBiU5cOugeNfjtS6fYcXAAh8uN1xfGZTe5ZVsBDad7OXImwPypTqZOn06rtwQVG+H0kb08uy9MYYHJpZuqxZS5G/Q7" +
            "Pni1+vR75xp1JVzq0MU+CV8TQtiSh4b+lwp6n4tsWX+nAYp3Soar/rDAFhdSrNaV+n6JR622SbjushXGkiVzte6+CPMXzOSB37xJ" +
            "S1snhimIxh3Mnz+FV15rYn04wOioSWWJzuUXz8YfNNi9+yA797QyOBxFOt04XHkoM56pylKItwBNJpD9FOCmUBhmNlCmkid9avNl" +
            "AJdMk17ktvNMg45eH8QiuJ1xFs4q4Wx7mLw8O8PDBkK3EzdMlDKQQiW7ASr9KopkFFDKwmVXSazBREpJLK6YPLmMlQuLUcqkvrGT" +
            "Xz3eQFFxOUqZhMIRnLpGLBbjvZ96kuJCJx2dI0SiJlLqgLSY/mXARZHzBFUafEzyEqTERBDyh7E77dhtGonYpdKfVwJnSHxP122Y" +
            "ms5oyOT1ei8nzr7GyiU15NtncqQ5yKxaJytXzKMvVkOhK0Sst4kX9vRSVqJzyZoqDM9yAmE7YydeEx3Np7WyYruxcLaz8HCT/1st" +
            "/cYVwGeAvb8PG/hLSg+UOscB4M91Ueeg1o8nc/9vClP93cWb6/T3XLUo/q/fe0ZrqD+tzZk3gzF/jOrJdZjmm7S19FFVPZOh4QC1" +
            "U2to+00DPT39XLhxCe3t7QSjijcP99Hc5UO32dHdeek2utD0rJtVUiCUSTBsYMSTdb0RB6JI3YbLqSf3tyXJTwUCy+mo0ps/A/mY" +
            "SoGKc7Z9CDMURjoVlWUeNGcBk6dWsGSJmzuun4VHDyOlnb2H2pO8AS2RlqsUn8BMUQoyRJ5USg5Eo3GqK/IoK3EjtAh7DnYSDsXJ" +
            "y5OEIoppUycjMOnuHaHh5CgQASQuTx6S7OCFtRWplOW+ReY+hSAYDLF08Qx+8JXN/PqZel54vYW+wSBIE6kkSpnJUiLDWlQopJAI" +
            "PVHJDoUMnni1jTcO9zJnSj7rFtRgL5mJ2xci3FvP82/2UFJs49pNNYyIBQwNaqjgHna9cYimDti2pkDbtvV81RecbPz0/udWHzne" +
            "8UbEEP8UN9Q3c9fW/y1f+v9F95LW5yPELIdN/rDYw8WXX7iUm2/YaKxbWqg/9cxeWtu6aOnop6XDx8ZVU5hSm09T/VkumzWPpuZR" +
            "Vi0u4IItk9GIs3//AX77zCl6h6PY7A6cLk/CkyJ5emJF8VWiXx4IhlGmjcWLprF19STmzcjHMCIcbejm6e3NdPUGKSjMwzDMDPJv" +
            "MZRL998tGzK1oRLEHEV71yCRWBxNwV0fWsUdtzqorvRQlm/Dbo+CjPPqK6f5r3sP4HA6icczvqMpT41MF0CkCT/pQGOYeNwChz0B" +
            "ZrZ2jiKEgVJxghHBp29fywcur6DxVC+DYwa9fX4ONPTy898eBU1HKIGJae1lvEWKmvgcpVAoU+O6S+ayfm0R67ds5BN/G+BH99dT" +
            "WJRHLGYghMQ0TYRQaJokbigEmuWyE01Up8uNN2Ry5JSX3gE/UydFWD6viD31w3jcGpetm8IgcwjEHEzxnOHI3mPUt5lsXuZh49qF" +
            "RF1LRakrpt+4Kd8Y65d657D4RiBsnB83xaeUUqc5h/4DfwmdBv3dfLN3GMswgbgQ4iaHpn40ucQsLXLL+EVbFmu+IFp/v48ta+fw" +
            "7R/sovlMO9JRzNBokDlz6nhlRwObg2PMmFJCdYVk4fxqHnqyidNtAQxpw+FwZk41oWe1zFLJuW4T+AMRZkyt40sfXsFVW8qpqMsH" +
            "twvicfDOpKd3KX/3b/v5xeNnKChwJoKAaWadigqVEO1Ym7tpTEBg0zWGRmP4o4JCaTKrzoPw2DECIQZHvLR3+3jyxRP8588PEYkJ" +
            "XG5bQrgjcp6QIsMxSAec5D1KQTAQIh6LojtslJbkoZRAmQm2oYqHcdi8rFxsA8MDhZNZ+KaHnzywHz3JE0jdSyptR2QynUxNLxAS" +
            "YjGTyppqbr50JkbEYKBzlN+9fBpNE8Ri8cTJLyR5eW5GxgLEI0GcLkeaoUia0JgoPKQmiZuCtkGTroFumjuHmVZlZ9vSQkTJfMaG" +
            "XVTJ0+zcWc+pboPL1xYwa/YsDnXXMlvvZqT5VZ54vl2LGVJdtdZttAxoF+86Mvqmgo8DD+esub82XOydCQB/xs2fSst0XYp/1VB3" +
            "3XjVUq7YNM34x39+XN/+2jE2b1nH4ZNe1q6ZS8EvdtPe2sns+SW0do4xqXYygcgpzMgYk8rt/N23XuJA4zB2hwvp8IBpJIksSTQ7" +
            "3cZLFbkKqUEobLJ+7Xnc863zmTk1BvEYR/a30XDWy6SKQtYvK6WixMXPf3AFSj7HLx85QUGhK8GqszBlVNbJbwHukgi5zabh9RuM" +
            "+ARlJW6aTvbxuW+/St9wgJ7+EIMjEWKxOHaHC6dLxzBMpMwAfhlALps9oiytOofDRnPrMEPDPqodeWxeOx278zCBUBy3TfH3332K" +
            "7/3ERnWlm5/8n8uYvcjByVYvhqkhNY24EU02NrPvKdn0SxUACCHQpSAQNXjP5hnMnCwQuuK5nc109vrIyy/ANBOMQ18IvvO1bcyu" +
            "dfHf9x7g1TebiceNdIkkyG4hKswESxEX3SMKbzDC8GiYOfNOsnhOJW++doyjrVGu3lDA7LmzaBqcjEMfoquhnmdf66K5V3DFGqe4" +
            "7PL1uihaaDz66AulL75y/KEhv1gTMcwvoBJr7q+9JPhrLwH05Kk/q8AtflHiYd2H3neBsWn9GllaGNVmzizmyKETTJ81g0Awyppl" +
            "S1hzXh2HjncxZ16E7r4Y58+v5O+/eDEP/e4Iew9tZyxix+Z0o0SiVs5q3SWXW1IeTIr/HglHqJpcx4++uZGZ0wy8ozG+/M9v8ItH" +
            "GwgnR/B8+kNr+PevriEeNvn3r13Izr1tdPXHsNm05KlPllW+VWuuUoCdmUDH/YEYvYMhZk93YJomL7zehqk0dLsdu8ONyy0xDCOD" +
            "J6hUWy5HFSAyr20NBA6HRm+Pl4dfaOWzdy5g4exSvvf1i/jG9/YxMDAIwMiYhj2vkAJPIjvqHQgnA6KZSclFGm/MAI8pYVHymuKG" +
            "id3p5OZLaxGmHyMsuPexxoSwCImmCcLhKLU1lVy7qYya2XnMqlvH8itOEreQp3N5DSlNgkaCM+2PCk50G7T0naK/p5uY4eDqTQUs" +
            "WjiH+oEaCu1eHP5jPLm7jz6v5PJ1BZy/eim2ovlouqltXShV2wlpHu8Qd8V85kolxIcsJcG7FgTOJagu/ooDQCr3jkshbrLr6n8q" +
            "im0lBVo8ft6Sat3r9+LzG2xYv5B7f/k6vV1d2D0ltPeGuOiC5Tz3chvhwBDrVy7m0WcP8MruswyOxdHteUhdWWp8sk/71NuqjBmE" +
            "JgXRmOTGy+ezoC6IGbXxnf9+k//59RFcbg95+S5Qih/84jDz59byNzdPoaTUxp23LOKr/7oLp7MAwzAxVUJum5HipDABmdzACShd" +
            "0wTBcJiuXi9mTKOsxMaMKcW090Vx2G3E4wbxuJG49hTLL83OUxkpcPI+0l0IS4FuGAqXW+cff7iPlYvLWb9xOh+7dR5bzqvgzWO9" +
            "BCIwqaKUFXM9lOTF0DSDnt4xUkxaYSE5WVtlCpG1gqUQBANhVp5Xx/rFBSgpOHysjzcP9+LJz0+TgaKRGFddOIOacjADBr967DCj" +
            "o2GKiguJRmPZjRMFKok/KIvXgZSghEYEjf2nopTlKSoK7XgGCyl2R4n1HuHhN3oxpOC926rxlM/maE8Ji5ztRLqO8PALZ0T3qNS2" +
            "nOeKdwzIdfvrx/YoycdMk4dTfIF3YzZO6vXPlWDor5EIlO4wCcE37YL/uvHy+a6vfmKd8cRzjbrP72PZ0im8tr+L2smTaGo8yagv" +
            "SEl5Jf5ghA3nVxMK+/G4NF7Yfpznd7fhDUp0uzP9CYsUM80SBISU456ASNJYTenkMx86j/l1OsODPj7zT68SiiX89w1Doek6pjI4" +
            "2Rbk5ktn4rYp3G4n9z5WD2gZBpywpugyjZIrlQLsEgEnHIizfs0M1qypIi/PwZMvnOFMaxCnU09r+VMBAGsb0cJPyIhHLH4AaV5A" +
            "AmgLheM8/lIL1aVuZk0roLrOwbIVhaxaWcW8eSUUFWnowI4dZ/iPew7gDZjpNl36PSxZjPU9EtdhEomYfP4jq9i4qhJhd/EvP97L" +
            "7kMDePIcmCaYpoFmd/KdL6xnSrWNoC/Ip//hVcYCAt2W6G6IrGZppt1pzXhS3Y4E+Ungj8Dpdj89nV3UFo2yt2GEsaDihq2Tya9c" +
            "RF+ggKr8MXpP7eep1zoZCWqsWerkqss2yssuu9SIhMc8XZ0DN8aVEKbJq+86cegcERD+2jKAhGBDiHynLr5XXihvv/naNcaWTavl" +
            "8oVObdP6aby5t50LLxwmEg7hC+Qxe84Mdu5tpHbqKP0OO5GwD7vHxb2PNDE4FkXT80CYiTrcKmRJrqUUkUeZKn1yCpHpTafSWoeW" +
            "OHWi0Wiy308StU6eqE4HrR2jHGzycsm6SqZOLqGuJp/mjjAelw1T5fZMlaV1lqmfFQIhTY6dGKSpoZS2zgGCwUgiEJlmEuVPli1K" +
            "pclJZvJeUqrilElINtgok601ME2F3a7hDxq8/7Mv8W9372Xt4lJqJ+VTXOTBMKC1a5R9R7t540APCBsetwtTWXkOGWajNe1Pncqx" +
            "mKKovJhLNkwG4WBoIMATL53G4bQTi8bRpEYgAlvWz2Tl3CIQEV58vZWm5mHyC4sw4maaTJTCZjIkI5FVEihlIsjoHpQCU3PQ0h/l" +
            "Ny8PMLlC58r11bgql9IbcFOb30vziWPsODxCYYGNKze4mDp3JXreAvr7h7VKT0BNLhXmUEB+o3/MqI0Z4i6U8vEHiIreruW9yCWH" +
            "nQPAXv9r2/xCiBKJer7AqVbWleqxqy6Za+sZjtDUJrj15o28sfNeTja1MWvGbNrahliyZBovvNZALOyltKiSWz7yGMdbvNjsDnTd" +
            "gWmq5MYQ49pTSkD2cEuRFq6kygBNk8SCEZrbBuB8F+XlxSyaU0b7qz04HYnXTyH50WiMM+1eWFuGXRoUuCXKMBDCkYbHVA4dOAs1" +
            "BwwT3G4bv336EA8+tptQOIqQEpfblZDlpoE36ymRoPxYqYDWXDUFaaTeN9XAM02Frgns+TbqT/s41tg3AfBtJy+/INE+NFPkIsvG" +
            "T2MYWdYkSCkJRwyWTi2gtsINIs4LO07R3uUjvyAfw1BIaWKaJjdeOg+nOyEf/vXTp0i5GpmplqyFWJV7bym5sxAyHZykSGQI0hQo" +
            "3cZYSBJsjxHwD7I60srSmU7qDzew41iA6nIb12wsJ+aYy8muQlq6D3Jo35u0d4fEoul52pRJ7tjDO0Zu7+iPLTLhEmBYgKZ+TxAY" +
            "542Zde1/WND4k+YXTMCY+wPAh3NHenwbr2VLbv6VUqk986YXrPzsnRvjo2NR2yOP76K4wOR3LzVSXFbNyvMm8fL2oxS5FIGQic1p" +
            "54ufupCgd5Qf/OQ5TnQEcDpdSKlliCk5pJx0vzyHs26FH1KnSkJlEGfPkV6U1LC583n/NUsAA02zJVN5UCqOMuJ4HDpKxfB7A/T0" +
            "B9D0hAWXMs1ksMm8r5ms/c1UJpAC2VLtNZuLvIIC3G5PBp8QApFkIWYtmpT2IEc3mlEdCgsrUaU3CwhMU+FxaRQUFlBQWEx+QSEF" +
            "hcUUFpWQl+9CJTOeFM6QOmGzi2KRphmngpppmji0GNIMggpx8HgPIHHY7dhsegJcrS5i2/klKEzaOkPs2NuN0+nGMEyLTEJa2rQ5" +
            "fENrEMqRJEtNS9Oxo6bOmR6DZ15pYPvuJo63KaZP9rDt/Gn49cWMRoro6jjNM8/uoGcwxuYVBVy2tpBV69bYvvK5m+IrFpSv9NjF" +
            "HiHEyuTmt/0hIFZuwHq3u2x/cAA4l+jGH/laOokZ9KtcNl7YeF71rK99/mbjyis26MuW1rJj50kGhoYYGQtw4EgbV1y2ipMtEY4c" +
            "O8O8edW4C1wcPt7N9v199Ps0dJszjRorZUGmszaKRZmHGLeo0m1sFHHTxO4Q7NzTTseQJB6NcM2ls7lkUx2jIwFMBdFoBJ/Xx/Kl" +
            "M7hw9SSEzcXehmG6+4O4HPYMOUflsuhUutWYOlVT/0OBMg2MuImpEsN2TdNMAolY0n8LDdciSrIeN6n62AJuJF5HJjaWaZrEDUU8" +
            "bhI3TEwzgd7HYvEEgEmG559bnKb4/KQNRhKBUymFrgtOtw4x6jcxTRuXXzAdu9PFiC9OOBIlEolz69XLmFIWQ6D43UtNDA5FcLrs" +
            "FkwhwzfI2KJZMRWRoUIryzUlMRYpE0FAEwLNZscbsbG/ySAUMVk5r5SYYxbDQcHJxoMcOXwcp8PBLVsL2LCinEjhIsibytzpJfpV" +
            "G6uM8kIxy21XLwghVgGx3Azbuoz+1HkZ50qn85cOAupAXEpxe76LXxd7ZOED/32zUV5ZrbV2R5laU8DrO49TUuxk4eI57D3QyqUX" +
            "Tmf3via6e0dYNreQn/1yF8+/3kpcujGVsDjdJLaGlCItSJEiu27E4oqTDg5pUo5Ku93YdMnwSASny81FF0wi7A9y6eaptHeP0DsY" +
            "oqiomCsuWsG/f3EFs6Y5CQUUt3/pafoGw9gdjkznzNLUSqxdmSkBLBThZOQilfGnVX4i4zFgPeNTiz21aqQQ/2tGJtL3nQ1OpnCE" +
            "LIA0Xd9nNAep67IgkEhlwR0QOOw6Q8MRSsrz2Lh1PlMq8jh/STneoIbQXVx/+XK+cvtM7DJM3FB8/BvbGfKa6JpIZijWs1FYFNbW" +
            "gsMS7JPGptGoga7LLEm2VbYcikm8AZPTbV6K8nVazrZzoqmdGXV53LKlgPyyGuqH5zEScJBHN4d37+TJl89ITSpj8qQi9+BQ+Ja4" +
            "og84yF+4tFh7qwj1TvQv/0ggUwfiuibudNnUzxbNKnUEfAGzvMSpbV03ledfbwNph/gohw6fZuOG+XT0RDAxee8NS+nqHOYHP9tH" +
            "S38Eze5OaAKTzrmpBa9pkmAgjNvjQpkmccNAanL8dacXVAIDUGQ0/ImNJbHbNd440MH06nxWrKjAJaJcf8kMbrh0EX9zywo+eON0" +
            "KiZr9Pd4+cDf/o5X93QkpvkYZvYCFlYPQMs2thh1pot2kSgJRMriSyQAPCklQiZswFMbMcXGM02BYZrpoJOqzpUSSTBNJaw+k/6E" +
            "gpTjsEj/mdU1SAJ61uwlsxmTAU1YyEw5gdTusPPq7g4mFdlZvqyKGTPd3LS5lpsum8PVGwtx2mI4ywv5/t0H+dUTjeTleZLSZmGN" +
            "fhYwMDerE5auA0SicWqqSxkaCSEw0WSmHZoKvBKFoSS+sKKjow8p4iydXcCNm4sZFnM5PTaNAnsIW+g0O984xr76YQrynGy78Dx5" +
            "8w0Xm7Fo1Nna1ne1qUS3Uhz4Sw4C72gG8CcEFB2I223yzqpCefcVFy01/vEr13Kq4aR8+Y02brpiPv2DAQ43jTJnRiVv7juJFDHW" +
            "rlmMd8zHiy/X88BTpwgrO5puH3eqSU1D0yR+X5yli6fy6/+4kMUzHTz/Wju6zZEBZZSV8jvOOzOdglqTuidePE08FGfujGLyCgso" +
            "rS6mwKPo7hnk14808KEvPM/eI73kFxRgGJlSQqZP9/HlkpRplC6NcEuh0LRMx8JIoupRQxCJQTRsEI0YxKIGMSSmkhgmuOxg1xMB" +
            "y+XU0aRC1zUcNg0pFeGwgWEqYqYkElZEoybRGETjipiROb21pCehlJmsIAM6pIIHWWZ1CiyZTNJ4JEGD5NFnG6ivb6PYKSkrdVNa" +
            "6kKg8Pvj/OiXR/i7/9iN3eECJS0ZmqXVqUxLCSNyfBATPorBYIT582p55d4rqSp1snN/H4aZYAxasyYhM23gmKkz7I1QWaxTXD6b" +
            "3tgsKl09xEcb2LGng1MdEWZMLeeSS85n2bIVGEoTy6aGTd9Ir9kzGLs6Zv5lB4G/RLm/DsRtunanx2be/YGbVxnXXL1RIuzCP9jK" +
            "57/0AB9433l8+H0b+cr3jzJrajG7Xt/L2eZuvnjXpfzmd8d49Y12sLuS+1dmzG+FxGaTRKMGBk4+8t5V/P3Hl1BVA2Od/ay84TFa" +
            "e+M47TpxI57Z4EKgMNMbMN3ntiDqplJoMlEvh4JRaqoLWL6wmCKPRt9wkKMnBukbCCJ1J3kuB3EzY5plVQeKJMEhq0ZPr+nEKR2L" +
            "mcTjGY2tbhMU5tkoL9Ipy9coL9KoLNIpKbBTXKhRXqCR507w6ovyHNh0HSMeJ6+smphhMtLdQb5HwxQwMCaIxyAeN/CFFIOjsYR7" +
            "8VicQW+cQV+cEb/JaMAkHDEhboJQaDYNmy7QtJSXIGlOQjodt+55kVuCKAL+AABzZxQwc0ohQgiOnRikrduH0+lBanqiVMNKXSZN" +
            "lErPP0BkE5+kwIzH0Rx5PH33VWxe4QKp8eizHdz2pZfRNJn2KbC+TgqUNc040WiUWZM93HLhFEaGe9hV78XEzowZU5g1eyZK2Jk5" +
            "SVIiz7D/4Gn2NBqqfzRq9g0b2kiQjyj4qQBdQfwvyXVb/CVufk2KO8sL5N1uaRhXXLJAvv+DV4gjxweYPbOYRx96kp1vtPDovR/l" +
            "8KkwT+9sZeWCfAb7e7nvoaN0DkbRHK60Ak5YHHmkUPj9YSon1fBvX93ErZfWIFw6hw+0c8eXnuHYyWGcbk8iLVYp4+tUADGzEZxU" +
            "T920njyJXrOuSSIxk0goRoIlKrA57bgctgRoZines0C6dJaSKFeUmQAZozGFGUu8j92pM6ncwZwaG3NrdObXOqktd5Dn0dE0k5hh" +
            "Muw38QVNhn0J++6uwSiGAn8oRntvFKlJfL4g11y6jLw8D/c//CZFhYlWZGWJAwHkuTRqSm24HJLifI08l05RgQ0pDILBGCM+g97R" +
            "OGe6IrT2mZztjdM1EMXrN0CZSB3sWoK5aJFNJLIdiyZAWXqWui5RShCMxDCjUUCh2+24nAmBUcpLIRM0RDbPgCRxSGpJ6XTi+7oE" +
            "X8DkP755KZ/9wGx8I37cLkHD6RFW3/Awus1hwYBUpiwTAmUa6Q5NPB5j1iRJSZ7EkVfE/Hlz8RSUEIvFmFo4gMdsY9exYY6cFkCM" +
            "zcvzlOapMe95/Iw25ot+xISf8i5Sh99VNeA5uKgErx/u1JW6++O3X2CM9ffLB357RKxbOxdfUOPZl7q5YOt5PLf9LP/1y518+VOX" +
            "E4v7GR0Z5P5H6ukeBc3hwjQsabMQSC2hdvP7Q6xaOY8ffWM9K+bpxGOjPPDbM3zmn3Yy5jNwe1zJlFBLdAHMxB8KCxdAZNpZWTlm" +
            "MvUVQhA3TWy6wF7gQOBItMPMBIqeAcGSbT1L7Z8qA6IxiEYTi9DplsybamPRVA+LZriYM9lOWZENKRQjY3HaBw1ePB6ioSXA2Q4/" +
            "PcNRguG4JdtMjfqyJTaUg4Rph5Cs6A/Sf7STQ60CgUE8HiEW7rM+jqzH4/FolBfqVJfamFKVx5wpLtYvK+aWcgduW4whb4zTHSaH" +
            "moIcOBWguSuA3x8HoaPbNRy2lEOSyGRXSW+CxAZLYDB5LhvC7Uh0C5IbX2WdVxkwVFnaiirJ4jRVRrOh6xpeX5TbbjqfT79vMbFw" +
            "iKihk+/Mo7O/h3A4gke3AYKYYRKLm7gdiXIpxQpNOrJis9lpGxIEQnEunptHWXk+ZtzHguJOWlp7eWh/iLGAYukMyfIFU5gyf5Wo" +
            "nnWeLCx/2vjRPTvvHvQLYnHzXQsC76oa8E+8qBTaf2eRR7v79lvWGhvXLZOmocTxhhYe+u1rfOBD13LsRD99Xskl2xbyP/ce4/rL" +
            "FhD09vMP/76b0ZAOUksw9lKAWZLQF40YGDj41IfX8o2PL6S0IkJ4OIojv4BYzGTMZ1JcUkQkEsFq0qWsCh2RKQeEyrjdps43IS20" +
            "XZHonacWt5Xma5WuaDLlyweRmEk8EkfadSaV2Fg2x8n6xQXMneygrMiGNwBNbQGeeH2Uo80BTncGCIdTk7Ft2N0uyovdzJ47ibpq" +
            "J3n55bjyKqgui6GEg8EhSWnBGBhhOvrdTJpUxrKpYwz0OZk+byFtXWGqynVKSxQj3gLQijAjJxkJeAhHTMxILy2dEbq6+zl0JsCb" +
            "xwfSAFu+R2PaJAdzpzhYPMPN1RsK+cDlZYx445zuDLH/ZJD9p8K0docx42BzCJyOBFMxwZhMh0RQIpm9ZVSYZtIMxGoonJIWp4Km" +
            "Ms1kR8dKeYZQKMacebV852/PR7MZNJ0eYP/RPj744bW0dfsAMwEGh6JUlBVQV13MnoOtuN1aeoailBLTTGgMlIJ+v8ZjL7Vw+foo" +
            "W5eYvLZ3lJ1HI9jsisvWFFBXNxW/nEZUq6Dn5OvCGGqS5UW6EY4Zd3tNgWmqn5IsB97Jw/UPyQDEX0raL6W406mpu9ctrzAevffT" +
            "cte+fhGXTjqbG/nJz57mttu2UlhRy6H6dtYtr6H9bCttnYP86rFTGNKRoLFaxmSlVHyxeJyqyjL+6YsXcOsVNeAM8vwzp5heN4mZ" +
            "00qRLp0773qCnz3cQEFhXvqUzm4lMa7VZFoEQ1YXX2XJDFKnfYpsYqY8A0kUwtFYAriTmkZdlYMNi1xcsCKf6TU2/CE41R5mf2OA" +
            "PQ1emjsDSYapncKiPKbWljJ5UhElxXnkeVw4nTaMeJD+oTBmZJTBMZ3BsRjh4DCRiInXH0WZMcLhCOFwhIsvWMgHrp5DKBDilYOD" +
            "/PqRfbg9HjweDzabDU0o8lwKT34FRSUuqovjCHsZxUV27HYbKEXAF6J/MEBrRz8tbf0MDQ2nP6e6ScWsWZTP+QsKWTrTgabDqfYQ" +
            "bxzxs+t4gLPdUQxDYbMp7Hqq05ISW5lZ4h7LcIQ0ASsVWJVpZgVn0hZkCV+FGA5++6PruXp9IaYyuPT2x7npkgXc8Ynz+MIXnuPf" +
            "frqP4uIiRn0m//Oty3jvlbV87tu7uPfRowmlpkXJmKJ2K2ViGCYu3WDNIhcBn0GxJ8yKJRXYChYTiBXg1kcwfGc40dTBkWaTIo9S" +
            "FeVuc8eRoOYN8RHegXLg7WALf24qsA2ICfhAgYu7l88pMXo7+uVTz+4VF23byPfueYPJlQUsWlzLgw+/wTf/4U4K8xzYnA4cbg/3" +
            "P74bU3cmNmZqnp51lp0AwzApLc7jxkvqwPTy7X95nb/7zwNctGkhT//kImKjfv71S6vZfbCDptYgbrcjwRfIwPBZBJl0epluOWFx" +
            "9M0NrSKZ5ieVfMnTPhA2wDCoKLOxdUUJl68rZUqFzqgvyoGmMD97apjdxwYxzRigUVFZypbNdUytm0x5WSkYMQYHfbT3DLL/cAuD" +
            "g2OM+fzEolb3QAVWc82kfkHXEi46m9fNpiDfTtgbYf3K2fz6kX1IKfD6AiilMEwT0xQoYyjJPky6/Asdh8NBYYGDshIn1VXFLF5U" +
            "y7o1s3C78vD6YrR19NHY1MVDL/Tx0Aud6LrOktketq4o5vqtxXzkmkpauyM8v3eUF/eN0jsQAS0xelxKEyOuMq1X64AEK7Mw3Xq0" +
            "dGJUhnatS4HPG+Guj67jynVFYIvynz/az4uvt/CtuzZCJEpnrx+h2fEGTO68bTV33jwH6TbYtqaEex6KY7cnZyCmwGSZ+W9dF4QN" +
            "yd6GKKtna2zdMJfO6HycSqPE3sqJhpO8eXwEzaaxdkk+S5bMEnVzV8pJ25uM3zzy2t2+sIqaSt2b2gPnYtO/3RmCf84WpCGlWKmj" +
            "dtxw2Xzn37x/K9/9t1/JgD/CfT/7FDv3D7C3vo/JZXYeuO8pli6fxcc/cRX/8+NneejJBoTTnWTsZRp1CpVFYtEk+HxR3nPtPMzw" +
            "GA8914zH4yYQUHz9M+v5h0/OwYjHOdgwxNb3PwPSgdSSCLbKjNdKpZWmyqDE1hJAYWk9WXrRCQWfJBo3CIcMdF1w3rw8rlpXxMq5" +
            "ToSU7GsM8+TrQ+ytH0pQiO0FLFtUw+wZpVRVVYJp0tnTT0vbMB0dgwwM+zFikcR9Sw1N19D15EbHMtcvzbrLtLekgIA/wBtPf4bB" +
            "7g7a2/xsvmgdyy/8Fna7Yxz1OWF1lmnXpU7CuJFoMaISB5jU7JSV5jOlroqZMyqZVleGLuP09o5wvLGbw/UdhEN+AFYsrODqDaWs" +
            "nOtAIDnQ6OP5fT4ONAUJh+PYHRK7LZl2i+TINAsIm7g1lS73cs2OhISAP8za1fN46kcXU1Iq2He4m403PUhJWSm7H34PU2uL2Hbb" +
            "b3j59Q5Wnjebp/57K5WVUN84yPqbHyYUldh0zRL/xTixlqlMTEOhixgr5pVzwYY5REdaOdbYyamuGJWlbtYun0Tl1JlMmTYfTbeh" +
            "+RvMe3+znZcPR8NjAWOzUmo/f4apxX/uAKCJhKrvvDyHePHijdOLv/3N95qtLaPy2LFmfnLPM1ywcRrf/MqNfOenRykuLaH9VBOj" +
            "g2148kt44uVW4poridYmNpm0tHJICj5SG1YKCARjYEJegR1lKpRhYAgPz95zCVuWFyCcbv7r5wf51D/soqjEQzQSyxmeKdJGlFbx" +
            "RpbKLUuEqhIb3xREggaFBYLNy/K49YJipla5OHw6zOOv9fHK/hFiholmT0wYWrxoCqXFHkZHQjScaOXkmQH6B8ZAGYBE1zV0m54U" +
            "uSQ2gcotU9JmHGKcMCYWNykrdnPmzS/x5JOv09oyzBe+/B5mr/k/tHeP4bAl62hyhSkqrYQk/Rln2IrKVMTicWLRaHItC0qKC5g1" +
            "o4r582spK3UTDJo0NnWz71ArAd8woLFlZRk3bS1j8Yw8OvujPPLqEC8dGGXUa2BzaDjtCVzAyLIZMy2+CVaLscTmj8cNCgoLeeK/" +
            "LmftihK8wTibbnmI401jLF5Yzc77b8am6ay89qec7TV54Z7rWL/URsAf5ILbHmPv8VHy890ZL0XIGnWWtn5GJejYpolGnNWzNeJx" +
            "RShqsmpJNZU10wiZRSBMZlaF0YKd7D/SQn2bafaNRGX3ECP+KBeR4AmckyDwxxqG/DlKAJnY/BTnOXm4xGUW93f2GrHQqBaJeBkM" +
            "CqbPquG57S1ctO0E779+AXc/eIpt25bwwvN+Hnm+jbh0Jk7Y5LjshP02aU9+a0qUWq/5HnsanFMKNJuNeCTEXf98kO2/uIi8eJRP" +
            "vH8ZO/e088gLZ8nPzyNumBaEX2XNuEtr9c0Eey5JMUow5wRE44Jg0KS63M7NV5RwyfqEYu6VfQG+cncPzR3DgGDh/DrWrZlDaVkV" +
            "bW0d7Nl7muaWAYKBQGLD23VcLnuy3s3Idw3DIHt2oCUhFNmmJemKRShikSirl8/HXVVONAaRSBS9yMGyhXW0tB5G2h0oZVjUhMKi" +
            "GVBZRBtTZU/Z1jSJ7naluyT+YIy9B86y98AZHE4HU+sqWLZ0Jn/7yWUEg6O8sesYrx5o59X9w9RV53PjhaXccXUVd15ZxlO7R3h0" +
            "xyjdgwZ2u8JhIy2KkknZsiDHS1EkriEQMPjorUtYu6EcAmHu+uaLHKnvx11QSHGBg3yPSXf3EM3tI3zhExewfokLJHz9hwfYe2yI" +
            "wqJCotF4jnYlFWwSZAaZlIYrkXAtAsn+M3Gml8N1l8xHL57FsE9QqvdSoPVw4tgwh0/6GRkzqSkz5GVb5hjbD4aLt7/Z9rApWIFi" +
            "RJ0Dn8E/VrKjCfHuZxxCCLdSvLJoZvGCT96+xXj+5UbtVHM3N1+3mv1Hu6iqrsLv6+HgkTZuuHo10+uK+O3ju7n/dydRuj3dA07J" +
            "eIWQCaovmQm6KofnnrLcTl2FMsFuE3S0D9E9aHLdBRXEI0G2rKvl4WdPMzgSweGwZcwzyVG1WTUCSqSn5cbjJqFgnMpSOx+9poi/" +
            "e18lVaV2Hn5llG/e3c2Ogz3EsHHh1sVcd/V6qqsKOXq8ld89s5+Dh07TP+BHSoHDYcdm19OsOWUmffQtZLc0I1jI7I/YMnorzR4U" +
            "CbZhLBbh9vesY92WpRzf34h31Mumi5bQ0TzISzsbsDtsWVlFprQSWdOKVM7E4qzkWGUcjmx2HbvDDkrQPzBGfX0ze/Y3EQyGWb5s" +
            "GhdfsJCKymLOto/x8u52Hn11kFBUcOX6Iu64rIDKYo2Wnij9QzEQCRZj1gdALv1XoNt0Tp3uZk6Nh937O/jmD/dQXJyPzxtkxeIq" +
            "brp2GocOdtLSK/jBV87D4dZ59uWzfPpbOynIL0hnlpmhrExAw86UmYmDKHGq+UMGuiapqS6gWjtLb0cTT+8apL45QHWZk43nVbNh" +
            "02omz9kiFy+eYfS0nS7pGwxtjSseSGIB52RHWh7Nu0sF/gP4/aZA/LSq2HnZJ++8KL5q1VLdLg2efKqeubOL2bh+ISdOD1JWXsQb" +
            "bzbjsCk6e/r595/uQ7M7k712aWHkZU6+RFpsUcNZGHVWxZsiM4zC4ZQcPNpDWVkR684rx+1ycP7yGh557hRxQyJyxupZF32aaKIl" +
            "etuBgEFxvuSj11bzjTsqKC+x8f1HhvjHe5o5enqUurpqbrl+LevOn8PoSIDnXjrC9h3H6ewaRUqJ0+FIiFRIpOEJCXDOLEGLO5Ai" +
            "Y+9lJSQLRZbnPxaBkGmafPFT25g+rYqTx84Q8gdYu24xKhrj/scOJoxJctx8rLKaDKtSZPPswYKNyOxwoRIBw2bTcDgcCAEdHYMc" +
            "PHyaxlO9lJYWcOm25SxeNJWhYT8793fw0EujDPoFF6308IGLiqgosdHUHmZkNI7UBDZNpKVHKV/D9PhxAcNjEX77zEmee70N3e4C" +
            "AdFIiIvWT+GSbbWcbQ5z4YaZzJxdRFeXn+s+9jjhsJaUZ6v08hEiO/1PEbWUpSuUpoUng0Bbt49CeujrG+DFAyHKinS2nV/DgkWL" +
            "8IlaHPnV5MlRxNhBGYuMxLv6jdpwnMmGoZ54RynDE5z276YaMCHu0bVveuzqMz/57k2xVctn2hrODDFv3nQCo508/dwhbrh2JaEI" +
            "nG33sXp5OUODI/z3L4+CzZ1+GAmXW2GJ/Nntv9QJKJBZs+4nIiMIKbHp8MaRIbZtnMukmaU01Pfw1CtnCEXImniboumKdE2dsLX2" +
            "BxQ2G9y8rYh//pupVBQ7+J/H+vnG3e2cbh9j8cKp3HLjRubOmcSBwy088dQ+Gk60EY6YuFwObHYdTJU0uLAq6Sz3Y+lJpn1wk6Qa" +
            "McHf50ZiKQXRaJwptUV8+eObyHfYONF4llAwyOrVS8lzKB5/vp6+AT92u56VSorcUz4t683WJaGyLb+V9dKT6GgKzLPZdex2B6FQ" +
            "lNOnu9iz7xSGabBl0wLWrl5M3IBXd7fx2+39dA7C1etKuO2ichxOONUZxRtUOBwyPdY8nSmphFGIw64jpB0lbBnNf1Rx85VzWb2o" +
            "kpICB7VViXLl/Xc9wf6jg+TlOYml636FVdSUUlpaLI3SIG+WjDvZzuwcMFAotq6ZzHnLl6A8MxgKuChx+SgwWug+c4hnd7Rx6JSS" +
            "RR4jFosZy4MRIRRsPxdB4A9NI7R3CQ1MIf435DvN/67MJzapTLdde+UGTjT3crC+lYXzprPnwCmOHm/h/besJxbzo9tC/OT+RiLK" +
            "ntHfWdkgyfQ/1+02lRZbufpZkn9reaBA0zW83iAnzvpobevnI19+jkhMw+Gwp40urOVEQiEH4YgiElVctKqA735iEivne7j7yRG+" +
            "/pNmmtpGWLxwGu+5eQuTJ5ez841Gnnz6AJ2dg9jsNhwOR+Z0VEnQLiWSsVpaWTZ3RiZsLUWS9lAWPU62aonkPUoi4SiXXbCA265d" +
            "gWkYNJ5oxecNcP7qJTjtJgePd3Kkvh27w57Fqc8WPVnLiuzSKOsPiXWkgSVTy3yZZiJrszvsaJqkvX2AfftPM+oNsW7NItatnolS" +
            "Jq/v7+Dh7QOEDI3bLq3gvRcU4w0Y1J8JYZgKhz1pXKLSpmnpfZpqf0pNIxaXfPb25cyc5iYwOkZBkZ1v/efr3P3gUQoLCxJ1v8jO" +
            "mrJ0zSqb1JXqAgmLyCl1hzEzkRFOneSmsHwm8ViYWlczkZFW9hzuYnd9kGAEplaZXLZxkja5dlKs4eTg1phJgxDUJ/fMOycZEJYA" +
            "cK7FCbmHD6Acdn26XZhPXbJlvnNKpUs++dxJUVlpZ/OaGTy7vYkogqm1FTz+RD3VZYLJNfn87TdfIWzYkVLLHq+dM3I6G6yxjqIm" +
            "u1bPChwZfzzTNLHbNdq7Rtn+WitOlxObzYYyE0KSrI2kJV474DeYUm3nO38zidsvLeOZ3T4++70WjpwcYOH8Wt53y2YqK0t48ZWj" +
            "PP/iQfoHfXjcDnSbltn4gnE4QlZf27Lps4KZVfueDnjCUpVY+PIqw4qLxaJ84o4trFwyFVScYw1nGR0NsG7dQoRSjHpDPPl8PXab" +
            "PauCymI7Z/oMWYpIkfr/SmAddmTpimZDFGSmK6WYgKnA2Ns7wv4D9fT1j7FxwwI2rFmIPxjl1T2tPLrTh8elc8cVZayc4+R0R5ju" +
            "PgObTSbFWCrLFjxVksjk342O+di4vIrKKYW89NJpPvL17bjc+RnQUyQzRyFyZpuJdDcgC4BMB16R9bkrBRFD0NblY3qxjyKtjxd2" +
            "t/PaUT/hKKya72LN8nLmLlpG6dS1LF+5SoZ8/Zw5O7AtZojfChjhXTAZfadLAJEk5Aqh1LNrVk6b+ZmP3mBWVdfKY41NvPRqA1dd" +
            "NJtZMybzxv4WamvLmFJjIxSDH96zl5GgQmp6sr5LWl0JS50pshdiehiFhS2W+W6ql515mMpil40CmyZxOu3JND8JLlpaCromCIUV" +
            "pin44OWlfONDlQx5TT77X1387rUOiooLuf19m5g7ZxIv7Wjk2ef3MTIawON2oukyS6Ay7qC2qAwhd5imsNSkVgwikxJYzTCsv536" +
            "nbhhYLNLvvH5Kygp8qDbJMeOnWV4eIwNGxYSiShcLju//O1+YnE1zjQkO3PC8hzEhEzJcYYgYOmWZN+99fkppZJYgZPhkQD79p9k" +
            "eCTExRcuZ+V5s+noGOLF3e28uM/L8vkevvDeChwOyYGmEKGomc4GrErBVDtYl4rjTT08s6OFGZMLuOv/7GJozMBus2V2mcqe2I5g" +
            "fDZkRWKTWYeUMvvGk88mFBO09/jo7A8xNKZYs0Bn2/nllE6aS298GsJZSbEzQmzkuNCNbrO9J+oOhtX5UUP94n/D8f4aHIF0wLDb" +
            "tP+wCfOG265fFV+yZJo+5osRM0xaWtupb+jgIx/cRjAY40znMBtWTeW3Tx/lbFcEqdnGGUhk+/ipnNIg+blL69Cu8Q8FkZvSW0Ay" +
            "SxaRApikTHwv4DeZPdXJ9z87mTXz8viPB/v5j1+3MjQW46YbtnDBlmXs2X+Khx7dTV//GO48N7rUEsAapqVuVxYLLbJ2ivVUtdqB" +
            "T0hNtqbXigl2XAbECocjzJ9dyZc+cRHRWBSHy0l9/VlGR8bYsGkJwUCU8pJ8nn7pOJ3do9mbYqJFJyzXKCYGDDMOysnNn8QFsACV" +
            "iuzfT40KV6aJrkscDgd9/aPs2dtIPGZyxeUrmTSpnAOH23nhzUF6RnXuvKqYS1cWcLItREdPDJtDRwKGmeGEpEotl9tN31CE+x9r" +
            "ZCxgJsq8rKxJZm3mrMzFojHIwgeSOmclyNY6i8QRHolL4nGDm7dVs3DhfLoiMxgMF1BgD5NvttPfup8Xdp5mz7GAdOjxuGmYdf6I" +
            "KDAVz1nxAPEOZOjaO5xdGMAN5YXaf8ysccT3vXlSnzu3DN0m6e33U1Rg5/Spdrp6B/nw+9ZimHHuue81dh3uQ7M5kzS07M2Ntb5P" +
            "zYOz9L1FjgNMLk0sJSKxnrxZPnmpn0lyDDSZqPOjcbjjqgr+8W8mcfR0gLu+18HR04OsWDqLD3/wIgYGfNz3wMu0tPYlNr6uYRqW" +
            "tqPVj1tYKMI503KTYED2xlcqp60jfl+T1bIJE0FD0yTRSIhrL1vKtZcvIuAP43K7aWg4i2/My7r1iwkEQuQXeTje2Mu+w83YHPb0" +
            "4lfjxnxO2HUc//7C2iHIPKesLCGLypsbTBJLQLdJ7HYH7R0D7Dt4hrq6Km66bhOmqXjp9WYe2THKlElOPn9LJcX5kj2NYSJxE4ct" +
            "5R6QROuTfBGnw47N7kDTZaLMAwutmKyBqVY7tqyJxmR7QpDdC0lnajIJCoYiBsGQSVnNbGwiRH78NGO9zRxt6GDX8TADo4qqIsWW" +
            "NZVy9qyaeH3T0NqIQQP84XiAeLczgN/zhsm6X5vh0tRTm9dOc/zwX26VO3ceF2+80cRFFy4lEjPR9TyisSAvvHKGWdOKeH1vM795" +
            "+iR2hyvju5+uYy0PxIIDWFO1lPlD5tQRmazf2hlUAqv/lpXZlxB8yKSLjMDnj1NVaud7n5nMZWsK+adfdPOj37ZhCo3b338Bc2ZN" +
            "5oGHdrJn33FsNgd2hy3pz58gjShLS83ats5a7ZbNkylpxLiBHrkVqVITbMSchZiw4BZEYyaf/cgWFs4qJxyM4nI7OHHiLD5fgLXr" +
            "lhIKhHE5NXz+KI88fQybLacTQHb3E6sJkBrvkKQmWB/pjEZmxnyrnCxtwjWV1FnYHTak1Dhx4iynTnewefMizls+jaP17by8p5+z" +
            "vYKPXTeJy1blsb/JT+9AHJdLT3cHhIXORM4o9qxSbBzom12rCOvnazUfzRlSZhUoKaHRPxxARgZxmf0893oHR5uDGEIwf5qbZQvK" +
            "OP/8RUyds4HFy1aK0dFh1XSq/yJTiEeA4XcKD3hHMoBk5qOcdu3hpXNK5n/w1q3m5Mk1cs3KWp5+7gBtLZ1csm0h7X1+IqaTuhoX" +
            "wyNe7v7NcXSbPRlpZXqzK0yLl5/IaXeJrEWSVuVlnfQiQw/OeQ1rCye1IKSWeC+fz2TTikLu/lId3qDiw99u5WDjACuXT+P2D2yh" +
            "6WQn9z2wg2Aohis5FMM6ummiWQNZtaXIZvJZOkxZVgO5G1+8BeEjKyW1nMLxuElxkYdvfu5S3A6NuGHgcuo0NDTj94VYs34p0VAE" +
            "TQicbhv3PXqYSNhIaACs76fGv6fVjVfltiInGA+ezd+wBpDc6USWe7JofRQKp9OJPxBm794G3C47H7ptK4ahePXNZp7aE2bFXDef" +
            "vK6SIZ/J0dMh7DaBlMm5BVKMG4qaPrHJPPtcdZcVaE24sFnNYTMRzupLYM3ClGliojM0FmYsYOCw66xZlM+a5VMoq5mNV0zD0Cso" +
            "zhN4B9qEw+gx27q87kBILTBMfvWHBADxFxIAdMDQNfkNHeP26y9bEr9g83L94PFOaiaVMWd6AT//9REC3iE2rJmNbrezYG4xP7n3" +
            "AGHlyDCrLIy7lFOLtKRkWaRnixw3lx4rrEw5ZVogbTNngyVn/WmCuCGIxhR/c20ZX3l/NQ+8MMyXf9iKLxDlwx+6iFkzq7nn3p0c" +
            "PdaGJ8+NpmmYhmktB7P749bWmfVJKTGey56LvCsLNpAFRmUzH7NsvS1Hq5SJ4ZrLl9bxqTs2E43EUErhdEiOHjvD2FiYdRuWEg1H" +
            "MExFeWkeL+xooqV9ELs9gwNkgZA5J2aGnCTemp46LlBlg5vjmo5WjM36u8mgo2kSu8PJmTM9HD7azMUXrmLx4rns2tPIM6/3EFcO" +
            "vn57HZUlOjsOeTEMhd0uc0RFKsuzUGQmpKQ/QinG4y7jhsVaAVAhxvkWpD8/wFAasZjBlRsqmL1gBQOROgIxO6WOAHl00tdymJ1v" +
            "HOdQ46jUNBWPxsyZoahQCl79Q/gBfyyz91wHAJms+5flu8V9deWCM2c6terKYmF3OHjs+WNcfMESSook9z1YT6E7yo3XLOBr336B" +
            "lt4omqaT7emeUNJlkCKLDZSl6y9FSgiU88HnRIJMtCerTk69l64LAiFFnlPyb5+sYuNSD1/67y4eebmburpyPvnRy2g+2899D+wk" +
            "Fk+QeOKGma0CFOPb8ILsk0+N49BlNrkih+UqrN/P9N6zMgwrGzBVHkmBJhPioWg4yE1XreDSixYSCkQQgNOhc+TYWYZHg2zcuJBI" +
            "OA4K3AUeTp/tZ9fe0zgd9gznYIJzRllal4rxp3sWzjLheWVpJaqU3JdxnI2JSqAUQOtw2AlFDHa/2UBpaTG33rSezs4+Xt3byaGz" +
            "Jp+8vpxtS228cijIiN/A7dSzpjBb4MpsgDJX+2DVHVgYqGm1JJb1pnIwGUvbWSCIxBWj3gC1k2sotntxRU8w2NPC0YZ29jV46Rk2" +
            "KclXXLauQJSWFpkNZ/wbDHga6H47pYB4lwJAsuWHTRM8tXhOSc1P//VmtefgGfnC9gbmz65B2mwcbejljvdfSNDXS9yM8+rOs+w4" +
            "0Itmd1g2gpgQekr58EOOJNdixiGEyEKprSyHTDZgZQwmN78GPr/J9Bo7P/9KHbqUfOS7rTQ2D3PB5qVcdfl5PPToLvbsbcDt8SSs" +
            "wgwzI0TOzvaxEvjIMRHN1O8izbIXYoKHJTK8e+vCBItTsUi0oDQp0uSaWNQkFlPEYgnPTtOAr3xmK7OmFBONJsQ7TqeDw8eaGRry" +
            "smXTQsJhIzHj0G4jEIzymycOEjM1YlFFPK4wkiPUpLTag1uygzRbbgLMJSvQyd97dGX9vLKURTmUY6tfgyYlDoedpqZmOjoGuPWW" +
            "DeR7PGx/o4lHd/rZtrqAOy8vY19jkM6+GC5HYkBomuORFV2EJcDmBl5yAGM1LjiNb58macopMFslvjPkNdCjvUT93Tz35iBN7SGE" +
            "hFlT8lk8t5QN6xYwZ9kFYtGyNaq1tUPv6B5bpRC/mGj8yp/SHdDOIQMwxfb7Ukm+duvHb780vnLFUn3bxjqefvkoJ0+1s3bZFLwh" +
            "k/qmIT736fW0dQ3zs4dOoHRnwmvC4tmPAik1y+QXLNp7sjZeGrhJ9plV2sBi/FSfDEaQebi6Bj6vyaaV+fz4czUcPh3hE//RweiY" +
            "n4/deSV1daX85w+fZnDQj9vjToJ8ll1u8SAQOb1xYW2ZZaX5mZRRJal8iZkDOaw7a18jGWK1ZF5qmAnb7ljyH1DkuSVVVXnMnJLP" +
            "/OluplTZqZ1UyCfv3II9SYYxTYVdlzSeHsQbhI2rphCKmEkfRUVhgZPtrzUxuUwys85BSbETT54DZZqEIwbhUJxYLBEYpEyUTVJO" +
            "3N/P4gookWkNWurkiQPGBADnRH+pMlHW4XQyOOTnzX2n2bJxMeevnMdru47x+I4xptfm8Y0PVXC6M8KJs2GcLpnGibKwJUX6ecBb" +
            "zPETGUJWVl6ixpc9qAT+kNUZMRNzB0a8cbz+GKWFDtYvK2bViumUVs8kqE1BuispLXSgooPSrgbiJ5pHa8JRFTYVr6W6AuJPOPnP" +
            "dQaQnI8uZ0q479MfWKHffusW7aU97cLlcHHFptk8+LuDtHf3s2TuFMbCip6eLr7zg114IzIj4pHSsrEtoJ3I/qCFGN9mQkwwwis9" +
            "CovsFlxy1Ugh0KTA5zW4bGM+//6xGh58cYxv/LQdmy74289cT3d3Pz/7xUtouh27XccwjEzrygrFZ3HBc2iwWens+FpNqPEZjxVY" +
            "k5K0310kktjs8TgUeDSm1bpYvKCQ8xYXct7CYubNymNydREuh0Y8HOJsxxjTplZw+3vXEw4lnHbjhkCXkkOnTdzFtSyZoROJaQm1" +
            "YNygtDSf5189zenmPgrzbVRVuJg2tZCFc92sWlzO3Fkeqso1nA6NcNjEH4gTixrEjUQZpckcCrH12EqXNtmZrMricogsfINcwFCK" +
            "LAwl9cEqM0EiEkLw5t4GqqrKueaarTQ2nuG5XQOYws637qihZzjKkaZQgjQksrkZQmTjKsICKmNZS8JiV5QAFkVWRpC4vfEZgrAY" +
            "xcSVhi7h0o0zqJ6yhKF4JSHDRr7uxxbt4mzTIV56+SCNJweEqUwzGmdVJM457QqcywBgOu3ywUKHOd9uBNUFG2ZKu03jvx/Yw6LZ" +
            "k7lsyxx+/uA+unsGed+NS/jxvW/SeHYs4S9nJWAI60POnkIjkjPdrEWWyrFBVJb2jLSywbJy8tTJL/B647znkiK+fns13/1VPz95" +
            "opWaSSX8ze1beW1XPS+8dAi3x5Nmk6VrOgvJRlgb4da6XY0vDdQErS6rqs/aa05tpHDYJBY1sNsk02pdnLekgFXLPCye46Eoz47P" +
            "H6e5LciREz4ONvg5XD/EiVMjNHcGGfGGue6K5VywcQ7hUByFIG5A3FA8+doY0+fMZUqpn5ihI5Mjtzz5eTS3DPLki/V0DUHT2QDH" +
            "m0Y53uTjTKuPkbEIHpdk6hQ3SxfmsXxxKTUVLqQQeP0xgsE4cSMxuETT5Ph2opi41ZfbYcA6fiwnQ1DpQD4+Q1CA0+nieP1pjLjJ" +
            "zTduoaOjm5ff7KB9QPL3H6hEaordR4PYHTIhwiJbZDWRdiFbh0IWGS3rUBIiSxilVE7b13KPgYjB4EiYGXWllNr6iHubOXu6hWMN" +
            "nRw6McaoH6rLbGLT+ZOVL6S5uvpD80D86h0NAOKPLyMMIbgp3yW+9KkPLDWOHG/Tnn2piQ/euhHdJvndq6e4YNNiFs0p4cTJFk6e" +
            "7GXXoQGElmn5pT+0rA83q3GexchKTcQhTTLJajZbInGK0quyADIpBV6vyfsuLeBLt1bztZ/08ej2LubOmcoH338pDz/6OkePteDJ" +
            "y08PuEin8ypTiFjxhvSBJXNGZ+WUwcLahMpSmZGuFSNRk1gkMcNu7iwP61cVsWpJPhWldgaGDY6dCLLnsJ9jTX7aukIMe+PETYWu" +
            "JXwO7LbECR2LGXz6zgtYMLuSQDCadNcRdPV62dVko6x2DpWOLnQp0uQnt1PQ1+/lkWeOkeexY9MTFl1SQihiMjAco6U9TMPJII2n" +
            "gvQOhMhzCRbOzWPlsmKmTSlCAF5vnGAwhmGCzSbHbXxl6R6IiTonE7Q8c1uNuczo1N+YpsLhctLS0k3z2U4+/MGL8PnC7NhzlhPt" +
            "Jn/3/ko8LsFrh4LY7QKhiSRjkxyMKPNMs0RlSmVjUBNMQs6wVDOHgkjNmkhesIlkaCRAoT7I0OAArx/op2coSp7HzowppZy3rJYL" +
            "Ljif+cs3yPKKUuPw4ZMzAxF14o8hCL2TGUDK4KMYxTOrFle7P/fJa1g4r1K89PJRDh05zec+dgnBiMmTL5/g8ouWMndGEfc8eJRA" +
            "3J7288uq1a2Aj0yN6LJ2XbNTaJHFyU6ZN1pos0qMW0RSSkJhwcdvLOXD15TzxR/18MLubtavXcaFF27gRz9+hK7uYTx5ubZQ1iM8" +
            "c03j0n6rmHycnERlnTCpVFcmM55wyCAeN6mb5GDTuhLWriygpFDnZHOIXQfGOHDMS0dXiEBYoengsEts9sQwktTHoCz8WkNBS9sw" +
            "11+6EJsmCEfiKMPkQEM/A7GplFTUkkcvHnsYIQR2XRIJR/jol39LT78XKbWML79SaEKg2wR2u8RuTwTeMa/B2bYARxq8NJ0NYBiK" +
            "OTMKWL2ilKmT7URjJgNDEWJRhW5Lyrnfoq2YmyYJsqOCEGpc/8QKuma9kqlwOB2MjQU4dKSZW2+5CMOI88b+sxxqFnz1tjKqynRe" +
            "ORDErpNNz7aUL9Y2blZmYqV1YxWjYRlbljO5WIwfamIKHa8vRmGeRkVFEXNnVzF7zjTKa6YiHCXk5ZcTDQ2jRdvo6h6lbyi2KW6q" +
            "nwPhd70EyCnLNMBEiK/NqvNc8pVPXWF2DOjapMlTOG9pJU8/s5cjR1u44z2baOkeo6tvhPvvf5NjZwPoNlsSNpWJYZSWWW8Zjz+V" +
            "BbyIJLMvSzab1vhYOgg5dF9rG0fTBD6f4uM3FvP+i0q46/s9vH6wl0suWsj5q+fwwx89QTAUwel0YhqGhfKpLMh9hqBoJfcIkfN+" +
            "aTAye1EpYQ1GAsNUhMMJEG7pQg9b1xYxfUo+nb0Rtr8+wsGjPvoGEx6FDkdivJmmpdRuSWBU5R6JicXpsOm0tPUwOBzguksXMzQc" +
            "xDTivLx3iLK687DbXUhjhGLHKEroVFYU8YX/8xRPPH8Up8ud0zKzoPMqM9VH0wR2u4bNLonFobs3ROOpMZqavTgdgpVLC1iywIXd" +
            "bqN/ME4oGENIgc0mM2DsRHwJlaO5IXuTCpFdOijGT1oC0G06oXCMPXvrueHazdgdLnbvP8nrDYovvqecSaWSl/b6E5mAkBmzD5ls" +
            "deZ0mIQYP2U6PYsi3X2SyWBloRZbJkpbacdSCiJxgdNmY/X587HnVaO0fOIxhW94gMZjBzly8Ch7DnSKaCRmxk0zPxARhlK88qdm" +
            "AX9KBiABUwhm2TVx/6wah/j47Vuk21Ms9h5rBWwsX1zJrx46yLETLdzxnkXsfrOB3zx7GpvDaWlmiQmKQotIR4qsthcTqtCwZBJY" +
            "GISZBSNEQs3n8xrcfFER77+0lLu+38W+Y31cfvE8Vq+q41/+7fmkV70t4wGPyHLByerVM3FNnw1speJBptcvlEDTBKYJ4ZCByylY" +
            "u7qYzWsK0HXYc8jP63tH6egKJVpzjoRTjbV7kZ1GT9xWE0mNvMPhZN+hVmbNqGbxvDq6+728dtxk/rJ1BIJBlBmnSO9nUlUZj79w" +
            "jC//01O43O6MszA5HgpZpP1EBE4YcSSIMzabht2uYRiKts4Ih4/7GRyOM2dGARvXVFNWamNgKIx3LI6mSzSZZLeobM0WOcE1Z5r3" +
            "+C5ijibf2rfXtITL8Jt76rl423qKCvLZd+gEuxvh8+8pxekU7DoSwuEQlsnDFpzBAvqmZ06qbGGUFWNKxYPMVGkrJ0Jkj4JLHhjD" +
            "oyE0Irjt0N16ltMnT3G8sY32Xj9uB8yus7FpdZUoKS1TjaeHz4+bPAQM/il4wJ8aABSIHy+bU7i4UIuYj/7uiLzm8nn4/SFefv00" +
            "NTV1LF1QyJPPHccfiPLUy82MhQSa1NJ1v7CcWoIctlx2vy4LZJuYcWap/5VKPyApJTZdMuaDWy7K40vvreZrP+1n1+EeLr5wPsuX" +
            "Teaf/3UnQtMSIp5xM+gyJ7/KUe3BeEprLmJsXZGpdlkoGMfpkGxYU8CW9aX4/CYvvTbM0foAgbCJy5k46a0U2Mw1jA86KewgC0G3" +
            "TMhVCvYf6eSiTQvpH/RR313AwiVL6e0fxDAUNfmD9PYPc8dd9xMKx7LlrSqHamwRNWSdyOntkkmN7XaJ3SEZ85o0nhzjZPMYleUO" +
            "Nq4porxMp6c3it8fT9qaW+pvy4bKqv0nYEtmzJvfIhonf0BqCaB5/4FjbNm0hsLCfPYfPkFDG3z5vSWAyZ76MC5n5gDBSl/OIjCJ" +
            "cdSk3DI2s4ZU1mvkegym1kzMgIDfT9A3zODwCB6XSV1VHsvmlbNs0WQWL19GxbQNYs78JWbDiZO2nv5AFfDbdBfuXQwAGmBKITbr" +
            "Un33jvdtMt5302btiaf28sgzB7n+knnkeTzs2N/B1Gm1vP/mBew/3Mn+xtGExDchzcr0jnOoX9alntWeSQ67sI6ZZoJ2UZpxJxLn" +
            "l65JxrwGV2wo4Ou3V/CNXwzz/BtdXHrJepYvn813//15NJuGJrQ00p8SDanxVYSF0KEsWEU2LpH1+0lVmJSCUNhECti4poStG4sY" +
            "GjZ4fvsIjSd9mErgcMrkOCzLnIscNt04AY4YnzuRU1/b7RqDg15KCp1I3YbPtoiaSRV0dfVhYKOuYJD7H97Ojjebcblc40Zs5Wr2" +
            "s3QHlpbleKAvdQInriEWMzlzNsDxJj9lpXa2biyltNhOZ3eIUNDAZteyOihZNb+YQB+hLNjARCgiuQStBNh54NBxtm5eQ0mhi9f2" +
            "nqK+VfC120oIRhUHGsM4HSKd/o9zOxLjYUqVZYemssxEUps/XSq8ZdqmiBmSkjydWy6uZc6caRRUzkC5a/GrSkytEGF40SMt0iXG" +
            "jKOnfQsjMbUTaH27pYD29k9/YSL4xdbz66bccM1WFTZ1uXZlHXv3neKJZ49y67WLqKoo5mTLMA67yT2/PkLY0NIfmsyZ8ZY+OZUY" +
            "h/jnOu7npk/CaqGFTHvmi2QrzeuNsm6Zm3/7aB3ffWCAR1/pYPOmFWzatIzvfOfXSJuOFBIzW2uXtQGyFrdlJQrE+EWRTcdH0wSx" +
            "GETCcRbOcXPZBSVEovD0i0OcPB1MmFzapWWhZIqezNiR8cffRFaH2eznDDglhSAeN1g+r4KxqIe6hdvoaD1DW+tZqiZPo1Dr58Tx" +
            "Yxxq7Mdmt1nz8Leg9+YQ/LL08SJb5WcJHFImsgKQnG0J0njKz+RqJ1vWlGIqQUdXEKWS+ICZWg5iwo5JdrdQZOsm3rrTmGBOahoH" +
            "D9Vz0w0bsNvsvL7vLP0+B9/4QAVneyI0tMZxOy2dAZFoQzPOFNX6/1WOIG28QUuWFMQyxDSFDZhCEo9GmVRbhyqYRzgmKbQHKdKH" +
            "iI+dpKf5MI3HTjE4HFIjISH8IXOqYfJL8TbLAO1tMIk0wBBC3OjQ1RcKHMo8b/EUzeZwcKJ1jI2rZ9Hd2cULLx3mykuXsnRxOd/5" +
            "9+c43RVB0zSLoUcmA1AWZVZuGpckTmUCxjjBiMxK8zKvmBiD5Q+ZzJ3m5GdfmsrPfjfAL55uY+aMSaxbt5Dv/+AhTCXS9WH27kkC" +
            "jhOo2XKxvjQFIHtWSDItT6T7FWV2brimkoI8nRd3jnCk3ouQCVAvbTsvslFtlRUEGbf5cyW1MvfJZcmnIRaNMndGKXH7ZFasu5hX" +
            "X3iW4cF+5i5ahl2Ncap+P4cb+7DZ7Zk5feM2vcg5aMUE0JsaV4enuyWWeat2R2LyzunmAGfagixbVMKalaX09YcYHg5hs2s5JYhg" +
            "ggM5+9mIt+ZbWLOnVDmwd38TN914IQF/gB17WggZLr52Wzn7mgK09sRwOSWGqSy2gNZxZCpbzSFSVGBh6f1b7dRUtlgtx+gl9fmG" +
            "YiaB4SGWzbBRJlsJDp6l6VQ3e48Ncrw5Qs+wIhKJydoyzLGAmu4L0fh224J/bAaQLNmFXSn1yMXrakpLXAaP/m6vmDq5gEBMMeCN" +
            "sWn9Mk41tXCmrZNoOM59TzRhdzrSDLD0sMxUf11kM+Csp3rq9MpO+8mIYiwZQsraSyRnzUejigKP5Jdfm8nBpij/+PMWpkyp4m/u" +
            "vI6f/OQJAuE4NpueIfhYRk1bAT6Vo8yzvr9SE6enmiaJx02iEYMN62pYt7qYN/eN8truEWKGwunUk+Qi63uILMDISm9Ko0oTAIDj" +
            "TSly+tHJ4yEWizOlpoSyuhWcv2Eze/fuofn0WVavWYsmDE7X7+FYU28yAEC2rZhFfmXFAHPTjhyxVdaPZJmekP7s7A6NaFTRcGKM" +
            "YCjKRVunU1RYzOmz/YlsQH+re7eoQLMyIZV5mmLizgDJkW3xuMmRIyf50G0X09LazY59fZSXuPjktWW8uN/HWMDEpmcNiU6stnGt" +
            "vVyQNNObtNLDcw85gUyv75S3ooHEHzZwmIOcaB5ib4Of9oEobifMn+Zi2bxiFi+oZe3apfQORsTZDu9ShbibtzFZSHsbP29KKd7n" +
            "tos7vvm5q4zP/M3F2t4DDTz34nGqSt3YnW46BoIsXTabFYuL+f5P9zEcFGialrH0VoxrjVmHMFjr//QDViotDpFpoA2Lq4wlOicf" +
            "TDQG37urBjOu+PT3O3DYND75kcu474GX6O4dxuW0YyQFPQmghuzxV+OISOOHRORaQaQGhAQDccpKbNx83VIMw+Sx37XQPxDB7dEy" +
            "VlppazCrvfTEXrwqN48VjKvzc/36Rc4BbSIoLSlg9vJtLFqykLbObna8+jpr167G7XZzun4P9Sc6sFlmBGYUmNn4RpZr8Tg8AIuy" +
            "bwIloBivqBMiEQj6ByMcPj7I9GkFbFpTQW9/gOGRMA6nLW3rJaxDYLPCS5aZf2Zd5LYKLeWnrksCwTAnTrVz842bONHYwvaDI2xY" +
            "Usx1G4t44o3RTCsw+d4pE9Px/o0W6a+0uAVjtbAjq9RL4D1qnGtdzJBEoiaTy23U1hazYHY1ixZOpbpuJgXVc5kyYx55JZNFWanL" +
            "OHjkTFkgrM4AR/7YLED+kRQAEyHspqm+svX8KUpodrG3fozvfedjbFk/jd89c4RTDU3EonEMKTh0qIOWngg2uz1DcVVk2StZ/dwz" +
            "iZKZNWQz68GPk8mQmQmYTBelVAT8cf72PWXMrnHwmR+0Ewj4+fTHL+XZF/Zw6nQbLpfTMgFGJeOLyKTy1kWmRFYcEFgm1CZdf1L8" +
            "byEEAX+Mlcvyuf6qWnbtaeHp504iNYHTpWEYWFL+3FRR5Jzf2dwDVK7NVnYfUGRZiamsoJGQTSt6BsMUl1UQjsSIxqKM9XfR2tqK" +
            "IZwE4nkTgFuZpr/IOV/HFdeWVl7mulRWAMmVAWfUPAk+hMOpY7NJXtp+mlde7+b6q2ezZtUkAv7EMFSZkwmJrFar5TmlQVSFsIr8" +
            "c97VMExcLic9PSPsfK2R2z90Jco0+MpPuykusvOV91UQDMTSeoyU5bzUtPGFj0Wnp0yVEQyJbEwpe62rHD5DBvvpGTKICzcz5y7B" +
            "VbaEkJzJWKSY3t4xGo8d5eWnn+LInl2irEAqu42vAHaR6KiKP2Qz/7EZgJbo+8vb3Dbu+PSHVptLl0zVDjd20NYT4n03rCISGuX5" +
            "l07jcURYPKeYe397BF/MngXSJYCU5MTXCRRe1lNDWFM6keEMiCSQY6WCqaQBpE2X+PwGF67O53M3V/Dp73VzqnWIj3z4cvr6Rnn+" +
            "5QN48vKJxw2L7Jhx+nqRm2ZbXIWVRdud+jNhJAKxmMm1V1RRXurkwcc66RsM4nbbEqO2raWLpVK2MuKyhUQqpy2Wa4c+caGbPmFy" +
            "LNFj0QiO/HKuvP699PX309XdzYEdL1JaNZnZC5bSdKKJ0yeOY3M4klOFRS4sMr7bkMvIeQvu/O+h/2cz+VRK529jeCTCkeNDrFk1" +
            "iSULi2loGsE0E8SjTAquLCVFbnvOyh8R41uIFvDZ6XLQ2tZNWamHCzbPY/trDew9FefzN01iYCzKsdOhJF5jUT4qC9VcZNf3E1ud" +
            "iay5Drmdr6yPUggMBIGxAJMr3fi8XjpaT3Gq6QSnm05x6lQ7/f3DRCMhUV6omWM+VR6IqLPqj8wCtD8yA1AOu/hpTbGqbjndogqL" +
            "C+SyRVN5+Y0zHD4xyCdv34LHESGm4rS0j/HG4X6Ebk+eyjJLu29pAyRSepFx9LUyANP/pJkVKuPIkvU0E5r4cBSmVtv5ny/W8sNH" +
            "R3j2jU4uumAppcUefnH/y3g8+elJs1Yqscox5rDGaGHRJqSYd5lFJdB0QShkkOeW3HZTDZ3dMZ55sRepS+y2JK8gl1OQpTHPNgkR" +
            "40qOzELPtMVUJpsS2UVDLlCa+iyj0SgLlp7P5q0XcvTIQQwp2b/zDQpLSlm56nz8vmEO79+NrtssYO0EyP9bbWvBuGwku6MiJqBu" +
            "TWwgkqn9FUeO9lJa7GDb1lJOnfISCJrY7TKRilvnclkZhOlDIhtkUxMC3ALTNHE4ndQ3NLNk0TRKS4rYe/AM/qiNz95Qzo4jPgbG" +
            "DBw2mRx1lg2KinHYSzZaKYQVNLToAywAQvpgk6lAITEUuMQg3V1d9PSOIlSEskLJwhn5rF9azIol1axaMUN1D8ZEc4d/soKf8keM" +
            "+tD+uNNfbCl086Wv33UxAa9P+9kDR0BE2LxmNh19PvY3jPDB966jrNzNv/zXG0SUPSF7GEedTCrrrDWrpR0opBxH8cw5jjO5gYWh" +
            "Z5ompqn48efraOuHb/2sg+nTJ3HVlefxg/9+JlnbmlmpmshqZYu3IJtYW0zKUmErdE0QDJhMqXVxw9W1vPr6IAePjuL26NlpoSBr" +
            "SMc4zC7XMmtcG06Ms6O2ugb9b6FbCEEsbnLBpdewcMECXnz+eUpqatn/+hvYnS5WrToPm83Gvl2vEovFxm3YcbMXyJqcPp40JcaL" +
            "eNSEIWD8dswG8QQOu87p5lEGh6Jcf3U1g0Mx+gfCOB1acnKTylxVDjaSLoSU9dm+tXWZbrNx6EgLN12/noEBLzv2djKzNp9btpbx" +
            "1Jve9Lj5VPdJWeje6TUix/MnMplBJkQrlVNSpjgW6ZkUJoaSBMOwdUUBF60uZfa0KibXTSa/rA57yWzyq5eh5c+STnee2n/wZHXM" +
            "4HWg5Q/NAuQfqABUyeEefz+1pkhOm7NI/e0X3sfN1y7gkceP8PQzO9m2qhK328Yjzzby0MP7GQ7Ek4w/kYnEyVreGgWtopAsIkV6" +
            "g6u0wkWKbLswLMw7gUkoGOMjV5dQnG/jaz9uw+mU3HbrZn5x32sYpshKjTNHhZpAsDMRz1bk4vIJAClgsni+g4u35PHw452cbPbj" +
            "ydMTtb41xVc5o7RyJbIq1VGwmmsqC1iWHoVpUZ1hGVzx+55e4nd0u4OpU6eiS+jp6cXuzkNoCbzAMGIUl5RSXFpBPBYb54ybzbZU" +
            "E34sGTFc9jWmOyW/N7fkLTAFRdwwcXsctHVGePDRHi65YBLnLS0lEDDQ9VyZmMriIqDEONtxcsamW387MXpccP+DO7nh2vU4HRr/" +
            "+mAPxfkOPn51GaGgSmIBlrWj0j0oy3rMfH7pjFUx/vmRkjbn+CMkswzDhMGxOG1DDsL5q+lRi+mJzWAwWsHgGAz199Jz9hDl9h41" +
            "b5pLotTf/zEZgJzoM895WBJQUjLPaRMbbrp2vfIFwtr++lGuue5i/u5zl3HgcCvf/cFTTC6FqhKN1/e2odvdSRFPMiSbKrHIrYBf" +
            "mls/IbMjre5LR9WkY1BWppCkwQaDJkvnuPnAZeX8wy+76Bsc5f3vXcP+/SdpaenG6bJnPnhLEFKI7Ll6E1A10778QmEmySm6Lgn4" +
            "42xYW8iGtSXc++AAI6MR3C6NuJE9sjrFb8qd/GPt/2d452bW5yHeIgUfv4h/X/QWGPEYDqeLybW15HlcVFZVYJgmAnC7HIk597qT" +
            "qkm1mGY8vWhTiPe4luNErL+s/8hBcXI2eNbGs1CW0+Pec+7RMBQul8aYL87PH2hh6XwPa1YUEvDH0bVcs1WVxUVQKTouKSm3BXq0" +
            "tCMVCkMpnE4H7e197HyjgffcvJWR0QD/cF83t15QyJpFbgIhEynUuHUrrEQDyzPOdC5kZk3k/lKW+UgKfE2EMVPoHGnsZ7i3g6n5" +
            "Q8z0tDDD2UBx7CBdjdupP7ibN944ork0pUry5QZgHr/Xf+0P6ALkxHilSflZt0PppxpPGiUeRVGezu9eOEpe2WS+/Plb6O4L8JtH" +
            "X2Pv3kbaB2Loup6lkzYxk7NxyGbOWGJVWuiS4/WfYXqZWVlEhueeEJ98/f2TePr1MV4/1M/K5TPxeGw8+/w+PHke4nEjS4Akck59" +
            "lbOTxk3vIWOCqUlBwB/igo2lLJxj48e/7EWJBJvPNEk/uIz11cTShoz5p8g2OE4+FsVEtNrxNNSJ6uv095PGKNFohNXrtjBz5kwM" +
            "08SmJyi3ms2FYUIsZhAIhVm7+RJsdkcWTpK1t4QVvLVOzhHjEnkrwJoSdaV5pOlWaDZvHqUmPI5S7Te7XUMhuOfBLmZOdXHZllIC" +
            "gXgaGFQq40CUsolDKcvKy9JMj8cjAMMwcHvyeH3XMex2jY0bFvLawX4e2+XnG++vwqGbxA0zY05jKYGUaSadqGTazs5Ml51q4iEo" +
            "SiU6X8pS/CQPuBTZbSCoceZUI+G+IzQ0nuClPW089Eofj+/y8crhMAdPhZFEjZoSqds0Pvv7dGp/zGSg1N6o8DjEDy9YM8l18kSr" +
            "PHK0ScybVYcnz8W+o2eJ4ebSrbOYPMnJbx4/wUhIWvzVUzck0w492e0QK6Gb8XVturuX7bmfCgK6JgmENT7/3jLm1Ln53A/OYnfY" +
            "uPOOi7n7nleIxa0sLks6nWNCKSyAg8pKfVUWF1jTJcFAkA3r11BRXsi9DzZht9sy3IRUcLH24y0OVhPp1hHZGnKFFWfI3Qhv/ahy" +
            "VXtKJabiRiIhqmpm8snPf5X8/DxQcPjwIUrqprF3+2tMnzadJcuXE/D7qaqajN1up+Hofhwup4UPYHU84i3xgSwthsqlS05wzzms" +
            "RtT4cWFCWig4STqxrkkOHvOyeV0R02udHG3040gyC7NxlFyimVVbIcZrC4TFely30djUyXtv2kjDiQ52HRvluk1FFOdp7DriT3QF" +
            "ss3ox1nTCd6CxTjOwk6MUwcKC93cUAJfIEb7QIzOgTiGoSjJ05lf52TFvCJWLKhi87o5Qne4Odw4OMVE3AsEmHi5pe/5f0sRNEBJ" +
            "wW3lRXrZxz58rfHVL94qFIp//cGDdHb0sWzeJFo7R+geEXiHg7T3htBtepZdU06BmAzAZjYqmsMWG5dFkiFjJCthpFQEwybzp+vc" +
            "dkkx//nIAN5AmPe9Zy07dhxnYHAsIe21LOLUuWR1d0mdyhmGm8q2cUpejK5Jgv4oG9cvpKTYxcOP7cXpdObIhRVZc0gnwC7Hp+xi" +
            "4mJYqVxQ4i1KO0FO9plsi4IyDfLzS/nQRz9DR0cnsVgMw1RoDifSZkOZCk3X0TSB2+Vg3/49bLrwMhavWEPA78sCQMeh26gcF2DT" +
            "4qIr3no0uOItwUImCpJKZN17ijjjdGn89IEeCgt1rr24gmAgjqaRRdEVFpqWmIjDrXKuycyUJJom8XkDvPTKUd5z0yZ8Ph//eG8P" +
            "77mghPnTXQRDcTRpmTStch+TysFRVHaFZKqJMTBUen6BddpF36iJy6Fz3ba5XLhxGeetWkXdvFUUT1nBnFUXUz57o1i7caNRXuoq" +
            "U0rdlrw7baLsPk1E+l8CgCGE0E3Fh5YsnKKCESkdBTV8/GPvY/bMWn7+wE5efvlNlszMY1adg5d2NCMdLgvTKbulp9IsfTUOoMrU" +
            "5xkCB8rKtst8pTzcUr/ylfeUsv1giOffGGLlefOx2Ry8uP0Ibo8nTfZRyeGU1haMUrmnwgRgoFBJtB8C/hhb1hczb0aMJ5/agcvt" +
            "yABjuVNkxe8/Hd+68MqEQ2UB0NJZqxg/Dt1KprGKdKQQhIJBrrrhvYQjUdrbWnG7XOg2G8MDQ/zmB99HaoLCwkLsNg2P20Ew4Of1" +
            "Xbu54dY7cbs9RCNhpNQmCDuKXJPuDFErFwQcX1Qqld3/zioB3wKhzyLjJr/hcuvc85teikscrFtVRjCQkBYrqz5DiXEvnllzFjOV" +
            "dGmY6EIZponb42b3ngbi8RirzpvDvvoBXj7k46u3TUYg01RukcSiRPJNlTLT65QsoVKS8Gta9kFqnLk1M87lpCiTuKkzOKaI2EoI" +
            "2ysJ40o4VMfHCPcdZfjkC/jPvionl0mlST5EckjP22UCpiLHRocuFnzw+vlq9cI8OTwyxPHTg6xcvYIrL17C4SMdvPzyG5xtOsvJ" +
            "9iBa8vS3cvWz6jsrQjoRkoxpIcaI8f3z5MetCQgGDK5al8f8Wjffvb8ft9vGNVeu5qFH96HbHEmtQfLMTwNxagIOfTarTaUfRLLP" +
            "rwkCAZPli13Mne3kngdakqBihluacirKGuuVTmHFW5/cOTPorRsnzS+xkoVymH/ZjYpUGypRggUDfhauWE9pZR2HDh8lL8+DFAq3" +
            "y4FDd9B54gTKiFFQWIAmBYZpokmNk00nOHWmhVs//LcgBNFYBF3Xs0q17KikJiAAjWf65QaLNFPOAgjm8BxzmINiXL9GKXC5NH7+" +
            "my6mTHaxdGERAb+ZIQuljh2RfTCnamtldfpNU8kzuI1pGtjsDh5+9DW2blqIy2XnB4/2Mb3ayfWbigmGMsQkZU1YstqlKj1hSOVk" +
            "culSJOlfoVROxEt7RUo0XdIzatJ84gRq4CCjLXs523iQoweP89jTe/n5bw/z8yfPyDFvUBV5xAIBG/+3Ul/7X4KDadPlN6sKWNLf" +
            "22vMmVEi16+q4WhDJ/VnhqmdXM3C2aXMnV3Ja/s6aGoPpqf7MGF/GItrbgYFU2aueCW7tWMtCVQy0hoGOOzwnY9U8ZtXvWzf38fN" +
            "N2yitbWfg4dO4HS5kwFAjGf5iVyVisix8cuM3ZIaRMKKKXUONq4p4J4HBtF1SXIYkQWzSABQcoIx3uqtOgz8Pi/939efFeN67Oma" +
            "TtMQKCLROBdedgObL7qKg4cOoZSiuKiIRQvno0yTWXPmsPO113A6HVx93bXJAaIxjh49ijIVXV2dTJ85l22XXkXzyQaG+nuxOxzZ" +
            "p7n4fdcnsvvvE6kDcwpz8ZZZUg5L0hpQkx+upgvqT4xx07VVDA7F6RsM47BJTCUmZAFmzVtIty4tTD5LS1PXJd4xLx6PmyWLZ7Dv" +
            "wCkM4eBj11TwxC4voUiiFFDmWzaU08S3jKGMzFZX5oyCT63ZjKNQ4p+4KQgGQ5xsGaWxLcSQN0ogkgB1C/MdlBc7WDqv3AiGkT2D" +
            "EaHgcX6PVFj7fbx/ISh36OI/b79+uts/6pX/de9h4Q/6ueP6JZQU2DnYOISzsISyQgcPPHaEqGnLMcXIcP1FVnGX7fmWFvlYR4Er" +
            "lT1BR2SmruhSEgyafPCyYqZU2fnaT9uorKpgy8Yl/OJXz2N3ujJWz1Z7sAlVbBPIHS3OLUZcUOCR3Hh1Ob9+dJhYLNF7Vuot3Gsn" +
            "GI4pckgz4+fhibc4QccPE1E5RBZhaSFJmRgD7vAU8MG/uYsvfukrNJ08ydmWVmw2GyBYvHghpjIpKy9j0uRaqmpqmVxXSywaJR43" +
            "OHniBPF4HE3TyfM4WbtmHUtXrmNoaIC25pNouo6U2lsv9NzAJtTEgYG3mhyUAv1+z6vmGsiojClL48kg115ZzZlmP6GwgaYlm71p" +
            "wpnIkuGm31lkD2614gWJeQN2zjR3cdGF59HdO8re46PcsLWMfDe8fsiL8/9j7D8D7LrKs3/4t3Y9bXrvozLqvVvu3QZsDJhOIEAg" +
            "CQnJk4SE/FNJCOEhQAJpkBB6INRQAjau2JZtdcnqXZrRaHo//eyy1vth79NGcp73m60yOmXtte5139f1u2yNYr2pCXGdkOw6GVVl" +
            "/tvip/O65rgoNZmVEriuy4aVjdy6cyXrV3Syalk3Pb1drFq7iq3bt7BlxzaRzikOHR3qkkJ8DUi/2lat/T8qg9fW1Rot9z14j/z0" +
            "375XvO2h5fzTv7/CG37t67TUK/7gVzewojvO8WOXmM94JQGIEBpCDxj+xft82cxTsbtVqO6Kc2dFtbBlcVKrrgnyLnR3WLz3/nq+" +
            "/PMFHMfhkYd28MRTh3C9MK5LVd6jVbm8U1SVazfuSpcv8NKXvP2Nzfz8yVkWUg6mFfjDq+7hQlWnx1aW85WNnUUa+cXRZWpRg6ZS" +
            "r17ddKvORSg23LKZFK2dS/mTj32aX3n3e/C8AvX1tZimha7ruK4TZBkKjeTCAps2bWTtujU4+Ry6rpeEVkKALz1i0RjJVBKF4N0f" +
            "/AhvfMcHkNLDdfLoul7sNt64l3FDwVDlRKGiFycWlfZK8GpwcFEa61V/VsFDqrGQ9HjsyQkefagzHKdW9AxUWZQVtoLLr0WVl1lV" +
            "07aC9CslPP3Lw7z+tdvI5zz+4fvjPHprPV1tUfKuBCWru/hChJvljTVOlVeEUh+havMoRsJVXhkU6Tx40qSjbxlmfR+O3U5BqyVT" +
            "8PHdLBPDl0RrrSOb6vUWgXrt/3bYv9oGIMP75aNb1/ephVwNe8/ZPPCaO/n7v7kX01C89QPf4fm9x7lpUw0HjgyhWZHrJZ1Cle7c" +
            "ZVqvqJA8UrXr3zhEsvLLViHYQvHBhxq4Nq34xd4J1q5dClJx8PAp4vFIePqr0kIsbwiU6cKibDxZvFaVUmiGTj7r8caHWjl6usDl" +
            "wSzR0M23WIlYGQxx3WhT3SjNSFY0yqqMtou08a/e8S/+IU0LEm9z+QI33/Uwn/rcF9mxaxczs3M4rsQ0rVJ1YJgWmggeFiE0fM9F" +
            "+l45iETXMQwTTeigQDcNfKnwPJdcLsW9r32U3/njv6WxpZVMOhn4O6rceWpRyVtdupcmQLJiIyweEIuEQ9e59yqw75WOv8oICd+X" +
            "xGIaV4ZSnDqf4g2vbSWf8xahFFSZRVAxClSLpLtq0VqREqKxKMeOD+FLwebN/Tz+0iTnrmb54GsbcPPlaLWycEyUuvlVoW8l+pVc" +
            "NJUQN54eFC3DxfVsWFy+Ooc3dYpo9hTuxBHmBg9y/shefvajx/jed5/ghecPkYhryjTEoxXzjf+/NoDiCu00dHHrjg0d4p7t9ZpJ" +
            "ii//6DJJt5lPfOxXedujG/jnrz7Hl77+PMOzEiH0UsSXqmrpqvIbrlzuYvHcVFR1Z1XFDLS0EwtFNuezst/i9bc38G8/n0MpyUOv" +
            "uZknnz6Mphth17/SpHGDA2VRs6ZSf1AkyGbTLju2NqDpJnv3zxCPm0i/mgCjFmm6b3SdWKwmVqqaHfD/lmFcp40tgU90XcNzHXQz" +
            "wvt/8yN8/G8/RXd3B7lsFsMIPgvbjqCkDwhMQ0c3tNJCL3atlQoUf0VSDhWjP9+XCKFh6DqZ9DwrVq7jD//iM2zbfQfZTCqcy2s3" +
            "uPsv3tao1sdXjRdv/E6rm4CiauLCDa5cAoHnSWJxk5f3zyKlz84tdeF4sGKqolTV1UQtetniBnFOxd6Mbhg8/tRR7r1zA0iPLz82" +
            "w+0bbXo7bBxPlPIdFsuMREUKcfE3ZYUitfgmpJLlsTWUNlhRGaCDxmxW45XTw/z8hSv8bM8Qv9g3zZOHFjh0Ps/VaQ8ftJ4mJeIR" +
            "7Vagk1exCd+oLDAAKeB9LbXa6wcvDnqj45P6XbuWsKSnhVfOjHLucpLNG5dx/619PPHCECcupTBNIyhfqr5sraLLWe6WK7GIELNI" +
            "8VXpFQCFVGW+XyHn8TuPNiF0i8/85zA7dqwnEbN55pcHicTiqKKCLSz1lBCvouYvklrCP1ccnWngeYqWRov772zjW98fxjA1Kqey" +
            "iupQ0leX616fbKtgES9u8e9Ufg7qhp02TQQE3XwuS3f/Sj7655/g9Y+8Acct4Hkehh7ENWi6wczsPCdOnETTdWKxCNs2bwyJTMHD" +
            "PTM7h5LBQ5wv5Dl/9iy+56OAgYEBautqUVKGUFMNx8lj2xG23XQHViTKudNH8V0Xw7RuKA8uGqj+N3l6ZcyXWCQF/982xlehyQea" +
            "DVPj7IUc997eyOhEgXRGYuii5BosKQRUdcCLWLSVlSLQw1dvWSaTEzMsWdKLYZgceGWY2zfX0d1q8vyRanFQ1cRm0QsW6voeTrFR" +
            "VcWZXNQU18JNwFMatuGyosemuyXCih6blT0J1i2tZeOKerasbRWrB7q9k+dnorNpfxjYX3y2K1+T9qrlP9yza3MfH3rvXeJHPzvJ" +
            "Wz74BSZGr/Kbb9nEyv5aHnvuClfGHI6dmQlVfxpCGKEEeNFdXvDqKFtV4awqlcWi2kEWlmEFR9LVZnHnxhr+5QfTSAX33LWdp545" +
            "jG5Y4cPP9VLLRf32V0urL34hruvx2vuX8PjTM7iuH5Z2FaRhsXgOXyHVfXVJdbXyuVKeeIOOZPlHy6pA6EAS65HN5thxy4N84rP/" +
            "ys6bdjG/sFA6rRFBia+UJJGIYxgmvufjeX7JmkyF8KkY+e06DrlcroRqsy0r2CQrr1NCo+AUSCfnuec1b+S3/+hvaWptJ5tJBtXD" +
            "DVp+18lgF9/rr+v5sKgkvpFwuwIFV3XbKqO4Pd/nqRdmeej+VjxPVegCisj4CvTb4ivcdc7TMGdBSkzL5KlnD3PrzVtRSL719Dyv" +
            "3d1Eb0cEx6129y0OVAlisCsq3/A1BRWYvAFpiZLfxTYNCA12SsG1aZ+Wjh7619xEU98uant2oBo2Eeu9ja4Nj7Ji55vEyhWdCMU9" +
            "4Q+Ti9em9irlf7ulc/vKFT3ced9d2mc/+T7Wr+rhLz/5P3z8777Jmj6b33//Jq5em2F0Jodpmui6gW1pJJNZspkCKImuX+9XL6by" +
            "Viqeio2sUpinuN51pgmB68Db72lkbFrx/OExtm1bw9xsiqvDI9i2vWjHFTc8b0omFFVWqxf/nK5pZLMF7rq1j/GJAhevzBKJmqHv" +
            "nArwFzfsgL9a6GVlitGrT/TUIg5BhcQ3PC40Tcd1C+hGjPf+5h/xl3/7SVpbm0kupKpIOZXWW9sy0A0dKX08z6sqLytcOaWY1cBS" +
            "HSQgm6ZZtdkppcL+SlCOphbmWDqwit//s79j07bdZNLJ0sz6uqOumIh0gxTnqveqFm2M4n/7rNV114sS/kwKIhGdq8NZhq/luee2" +
            "JnJZrwJE+yrGl+LhJaqlycG9PvgMLMtkYnyc6ekJNm9axS8PzzM1L3nLHQ04eT+c+ZeZ7qLCfVrpOal2MC7aBCtoRkIoPKmTyuuY" +
            "ho6hB0yCqXmfE+eT+L5EyQIWCzRYM5A8R3L4RaYuPKG1xHNYprgdaL/RNUC/UfkP4s297fZbfvt99/iTc642lXRZs7qH9Ssb2Xfg" +
            "DF/73mFam0wOHR3m4rUslmWRzzn81q+s440PrmBsYoHRiRROwQURQDEqWYAlwYyqkGxWQD6qkl5DgYbrQ22tyZ//Sgtf+vkk54bS" +
            "vPsdr+V/HtvDwkIWTa8ovW6kU68Ioiy6w4rXhJC9gOv6tLfVcMuuXr7747PYtl56+EVFp6hqHKVu4CmocqFVT71FxdFbIstUlbTi" +
            "OlCGFrIU87ksXf0r+ehffJI3vOmNuE4B3/PRNa0quqr4j2shrebYsRPk83misRhbN29CDx9QqSTTM3NBia9p5PMOF86dR0qFaZms" +
            "XbsG0zRQUpbk05VvStd0XCePHYmyY/cdaIbJ2ZOvoKTEMCphqzeQOS8SBoH4Xywri/Hb14NPr/OTCoVUYJk6Fy5nuf/ORkbHXRZS" +
            "HnoxR7FUmi/aSKrEQtUvX4niRimYn5/ntfdv4eX9l/GFzrvvq+dn+1JkC2FDUATGrsUu1OJkQFRVyRVJyGFV5vqSfD5IWu5ptXjj" +
            "zTYrezSOXHAxNIkrIaZlEblRrl69yvi1EUavjXP2/Dj7j17h0NEhcWU47ec8LVJw1GkCWlDVNUC/UcfFMsTHaqJyFU5arV3RqGXz" +
            "DodPjGJGarlpxwB5p8D4ZJJXzsySKgQ7vud5jExl+NLH7+bX37aZm7d1YhiKqZksU9N5HEeh61rZv12R1lulZqnkpRVFHpogl5W8" +
            "5c46Ni2N8LGvDLF8oJe+7iYef2Iv0XgsLKEWgSGoNF5QttyqyvGaCjUIGk7e59GHl/DMnmvML+QwdL3KrSDE9V3aG4VzXLeMVbUQ" +
            "SNygGih1wavzpkI4ik8+V2D3Ha/hT/7yE6xbt4ZkcqHMWqDaPFWJqFZKcez4SQoFh4hts2XzxkDVJwKL7fTMbKhU08jl81y4cAGA" +
            "WCzGihUrSnkJRVCqKk0fwvupriF9H9d1WbtxG/1LV3Du9HGSC/NEopFw4iBu6HmoSvMR1/dBqjaIV4nsZpFivpQCjQjGfVrwPqdm" +
            "XW7bWc+xUxksS1sUKlL+t6vhK+HPXnR1FUphWgbT0wts2tCP4yn2Hhnjjbc3knclR05niNhalY5D3bC3Q4UVvPx9FVyB40NNVLBx" +
            "ic0bb67jTbfE2LTU5uvPZJieczHCfBHHk2iaIplTQaoVOjVxA8syaayz6e2y1VxKajMpCfCdxTuxfoPyv07Xxd9uXdVQc+zEsHjs" +
            "qWOivzPGLVt7GZ9IcfTMHGtW94JX4Kn91zDD8Z9p6kxOzeMKm9fct4IlHXHeeO8Aj75mNVs3dqPrGiPjKebnMziuwjQNzOCOEHaE" +
            "ZRVIWi2ejyvFn7+zieeO++x5ZY5H37CDF/acYGomFZREsIiYc/3hIlT5QStHNYWJPTmPHVvrMS3B3gMTRGNh6b+oQbfYuKH+F8KM" +
            "WHTYXR/iUWWBoky2KZ+wnuugmVHe/t4P8bt/8EfU1ibIZDLlOfwN3GaiIhzUsi0uXLhEMplC02D9urXE41GkVPi+z/TMLIKgCei6" +
            "LpcuXURJRW1tHStWDgRac26wmVaJs4J/NJ/L0tO7hC07b2Fi/BojQ5dDxPjiO3HFmEv8v07/cie+vETFDV0Jr3YXsyyNqUmH3h6L" +
            "moTJ1ZE8pilevUG3yIClhLhOriAE+D7kHY97b1/DnpfPUZsweXBHHT/dm7xeri2qYbgl8ZYe/GOOpyi4CtsUrOmzeWhnlLfdnuC2" +
            "DTGa6wS2rvjRvgLPHc0RjxanM1BwPHasbeD+OzfT0d1Fd28HvX3t9C/tZ+PmTezYtV2kMp44cXqsVgnxZSBX+XFpNxgJbjY0Ov/o" +
            "Qw/Kn33jV8V9dyzn69/Zz9//68+pjfncvKUdy9I5djbIJCx2+hVg2TG+9v0TXL48h+tJZpIejfUx3vnQGr7z+dey59uP8pk/vo3d" +
            "W1uQvkcymSGbcxEodK0y/aWEDEXTBfm8ZP1ym+aGKN9+eoK2jiZs2+DMuWtBiq+s7riWMgRuhJqqEvyocPQiiFgaG9fEePb5CSy7" +
            "OO+vFq2ICkpPcelU0MuuX5SLtPpVTSqqHW4IVVYKhg9WNpuhuXMJf/LXn+GDv/GbKN+nkC9ghETaG8/JK8apYV+jWPLqmk7ZDh9M" +
            "V5RUYfCKCEhA4WI1TaN0tShfxW6E/AqMLJoAUzdIp5IkEnX8xv/5S+596C3kchl8zw/HWTd2N6oqv0B1X0RVdHPVdVeKSpdopbeU" +
            "Cj+KQPoKO6Lzwv4UWzbUELG1qhG8upHVqSJm/fp4sGAuH4lYnD59FcOw6elr579fmKOlTmPHygi5nB+sjRIPQlQdBLoWQGTTWYXn" +
            "SfrbDR65OcafvLWe3324ljvWmdQnoOBJlJKMzfn8fN8cthlg74SuB4eApjMy4+OKejy9CVdrZCbXyGQqStY1yRV0sXp5h6yJiU4U" +
            "mxc/93pVP0AICXxozdLGmzdu3eUnahq1Nz+0kVu2dbBn/yW+9cPTIFOsX9HM0y+cZyGvh/zzYv6bYmEhDUrw0L1LyeWCHkA2myWf" +
            "c2hpjHPbzj7e8fA67r21j6aGKMl0jmsjSRzHRzMCJHSRnUY49nAc+PBb2phMavzg6au8/rW7uHR5istXRrAsu6orLCoNz4tos+XR" +
            "YHnpaBrksz5339HI9JzP2fPpMLFGlcaWVT938X190TGvqpAjlcMOcd10S5XyPqrzxTUUruezY/c9/H8f+wQbNm4klUxVlIviOsus" +
            "uEFzTRFIWC9duszk5CR2xGbj+nVEIoHP3/MkU9MzQcS3YZBKJbly+TLSlzQ3t9DX34/neiWgh1YJdRU3muErEBqu5+J5Lhu27qKj" +
            "u4+LZ47jOuVkqBuGhryKYUIgqoQ11xcKweeuLSbrLnptugbptEdDvcFAf4wzFzJYdujmE9VZRouhy1X9yEWZf46Tx7JNVg10sv/Q" +
            "WVb3xRnotnj6UBbLFOH1KRjbilCslC1IPB/aGnR2rzZ46+01vOmWGBv7TSKWRsFVuDKkVfkQs+EHexY4N5TDto2yiCm4u4JfYGPr" +
            "FAk5hJ8cxkuPIHLD+AvnyM+cIjVzzT834mnzaX8KeCp87mWx6Vf8oHxAV3D3LVu7uWlzq3h2/yjfe3yEmzfW8pXPvYsnnjvLV7/9" +
            "Evv2nmAhI1EYFZt1cJKYls2XvnuED7xlHWtXtDK7kMPUdRSKguuRLfjousGO9V3cvKWXP/nNW3jhwBW+89NTPL33GlMzWdB0olET" +
            "Qxc4HnS0WNyyvpa/+PI4hl3D0qX9/Pzxg5hmJBhZqaJEVPyvaT6lTrQqd709T9DYYLFqaYR/++YEdmRR40+I6uCPcK5dEjZVhFOW" +
            "yvqSkInqTegGs/CSbVUWNfAKX8LDb/5Vfut3fieYTKTTmIZRGpPKCghmZfla5UYUoPzy6ywUAkefkoEzTYown7GS1Sig4Dh4TgFf" +
            "+qWU5JLaURPXXV9Koq0KQYQedqmzqXl27r6Dzs4u/uUzHyOVXEDXzetSnMu9D1E1mbgxLLCarluZ6SBQ1+PBw89DEvADXjywwDvf" +
            "0EZdrUmuIIMNWIkbDxtU+c6/GFJS/NysSIxDRy/ya+95AF3X+dGeWT7+a110tplMzXtETIFEkPfAczxq44LNAxF2roqyqsugJhKk" +
            "Q3meJOcFugRdDyov14O4JRidLvDiyRyWbYURduEYM6wwc47gpdNJxudccjkfxw+gKTFboyYq0JQQQklMQ9ztekqvtAjri0RrnTFb" +
            "+1gmvWDZWk7csq1LCE3x5J5BTl5Icdvu1Xzgfbez99AgL74yjW5YJQ5NcfkbetBNPndlngfvXE1TfZRcwUEPZ8RBQpCi4PjkcnkM" +
            "TbB+ZTtvemAVb7x/BSuXN5POFBgeXSCXdfBdye0bE6zsivG57w2xfv1KauI2e/efIBK1q6OzwximKveXENW+C1F+tbouyOck999Z" +
            "x+Cww6UrOWxLoxzSFP5cJap4bYsbeUJcf8MVi7FmvLpasNKDID0PO1rLb/3eR2lpaSSTzWKGTTshqufiotJ2WrHxSSnL8dy2ydWr" +
            "15hfSPLAfffQ19NVOlGVUszOzpWEMJFolJq6emZmpmltDSoA3/NKZpSSl72yohJU5zUUk5DDq1wum6GhuY1Txw4yMXoN07QqIrf/" +
            "Nxvx/yb6eTWqr7guY6FSsKVrgnzOJxbXWTMQ5/S5dCmfcPHcXSi1qD1RRsRV2n0NQyOdyrN8eSemqXP45ARvvquZfMHjyJkMrgLb" +
            "MlneYXLP5ghvvi3BPZuj9DRr+J5P3lVIgryBYs9JaMFhahsa6ZzLV55IMj4bYNIDspZW5TvxpKCjXrFpmUlTrcXSdotlnTYdjTpt" +
            "dTpLOi2hUOLqpF/rSb4GJIvvTK/YCBRwd0ON/isbBhL+d35yTnt6z1FWDbTy2ns3IZTgp89cwXcVz7xwiktjBQzduOHdzTQNzl+e" +
            "5adPn2Pbhh5WLGsjk8mFiPBgNFJ8IyifvONRKPg01ce5aUc/73pkA/fe3EVjjcbIVIbX7Yqz//QCh8/N88jrNnPw0Fkmp1LohlbV" +
            "YBJCVXw5lbPcG2TICZDhaPGmbTX87Km5UPFXFomUUl6Fqlrwrzb/Xxw99epL9fpmU3EaIn2PaE0D9zzwOhKJeOkqoglRFTJZ9DBI" +
            "P1gsiCB+zTBNLNvGskxQEiUliZoE27dtZenS/lLTUg9l29MzC6X5PGi0tLSydNkA9Q312KZZ9dArpZBShUh3VSXlLjYEi11uKYvj" +
            "MoXQdE6fOMzYtaHwynajXMMbKQVFlSX81VyFN7YQU5UlWawETEtndNzh5p31XB7KUXAUQitbuasFXuGaYnEGYMUBoxRSCXzpcfOO" +
            "XvYfGqSuIcKulXH2nU7xwI4G3n1vA/dttlneYWHrCtf3cXxQUkPXKEFNg/AYDV9CTdRgeMrhH344x8VRRTSqoVSI1ROVn7vA8xUR" +
            "S2fHjk00tPbT1NZFQ1s3NY1drFm3mg2b1or6xlb/5cNX7IKn9gBni898aQMQAgl8qLu9Zuc3Pv9u+dq7+rWhqzN87VtHOX36LNs2" +
            "9nL/nSuZW0jx3R8fJutaNyDrBMGfUios22B8KsN3/yfIDNy9tR0nnw9HbjqiAhmu6TpCC+S2+ZyL9CVLumq5/87lvOPhjaxb08+B" +
            "s/OMzzr0L2nhsV8cxY5GwsZh5V28fFqrYigj4rp+QJDko5HPedx3VwvjUz4XLqawbL3qCa4K7aw8yStWWyku6jrDz4098jd2IYvA" +
            "DEWg3qutb+HBhx4hkYjhuX4JGFmsoEzTxLYjRCJRrEgE3TCREtLZLNMzs5w/d46xkRG6uzvxpU80GgnYgPk8puah6RINHyULzM5M" +
            "I5SHjo/wC+S9AAoSiUZRykfX9NAfoBGNxTHtCLppoulGGPZS1JjJkIKjwg2grLqLRCIcf+UAYyPl3MEbj/TUdTP/64JDFsMchOA6" +
            "tNgiabmqOMF1XZDLesTiBgNLEpw5nyqxBCsTqCrdqVXVXsXtJAinUghNMDY6z/btPUxNztOUEGxebnPrxjpu31hDbcQnlXHIuxIh" +
            "FIZWLCO08P2FfpmQMBSLCPaeTvMvP55lNi2IRcNehXaDsW9Y8eVyBTram6mpq8GV4CkNVxo0tzTQ0tpEfX1MHjp6SZuYLUwBjxf7" +
            "AEbJg6AEGmrzmoFuTg3XiZgd5yO/1cybX3eV//rJQf7kY9/n3jt76OtqZj7jhw++HzQUFzniArmqJBo1yRUc3v/HP+b0+Wt84g/u" +
            "QKFRcIvOKQFa+LCGZY2hC6SSpDIuSkpqYiaNDZ18/mOP8OcfTvPSkVGGLixl/yujpNIZECaxmF0SVcjqmdV14RXBNxfMhmNxnfYW" +
            "k//8/giWrYWjFVEl1xWLZLyVxY4q0V5EVX5hcfHeSLxavG9WLspK2pUCauvqaW1uImLbGIYVEH40gZI+2UyOZHKW+blZpqYmuXp1" +
            "mJHhIUavXWVmepJUcp50co6ahg7++UtfY0lvF6l0Bk23MJmj/tpnEBRC+ChstwpIKdGUJCNqeEW9EyHMsKGnE43H+e7XvsD5M8fp" +
            "7OmnvrGFhqYWmltaaWpuoaGhCTsaD4RYKrAHu66H67qlD80yDZqbW0qKTrmo7C9/thXBGNqNo74qf63o6VFVc5WKEXJRLVgx/g3y" +
            "B3UOH0vx7je3k4gbOF44hVKVcu3yF64qxBVCC2hUvlTkHVCewjJ9tq+OszQ2zRc/shw3nyeZLlAX11jI5EsZEbqm0FCoqkCrYD1K" +
            "qdA1DdsS/GTvAv/9fBLT1InYIqyitIrUalGhpQg6HDlXMHrlLNmp8/g+uL5CFzB1weR4XMfzEJp0MHSx2fMVlU1AoYKeULOls2pJ" +
            "h83yTl8bHEnzlSfO09ue4KO//3auXh3imeeOcvzMGAVfDwsIsTibtRRvpJTAlz6maYCu8dmvHOL05RRf+fRDtDfHSC5kQ3NGMA5B" +
            "gCjqAmTQxBCahu8rZD6DEILGGo033b+cNz24nmNnRvnpU8f50RPnOX52OlDEGSaRiB6OfipTYVSJNx9UHYJMzuGmbbWMj3tksxBP" +
            "GKWm1yLbT0VZqKrurqJCIlvc9KoWzOJhl7qR1LfcYNRDk04sFkNJyeT4OMMjo4yMjDA8PMT46Ahj14aYm5kim05SyOfwXAeQ6OFY" +
            "yLQsElGLQmaGvS+/SF3iblKpNJ4UWGqOpsIEQjkILZD5RkN5r5AOLor0wixCs3BdF8/3mVKSU8cOMT01zsToNZTyg89R04hEotTV" +
            "N1Df2ExdYwstbR20tLbT2NxKLF6LbVvYlo0ViWBbNkr6JZ8BVSNVFbL1ijNzVaLrVLL0qnlrlXoEVdpYS6ixG1FFQuG/bmuk0zB4" +
            "Nc+G1VH2Hk5hxa2KsagsbSyBt6KcZFfwFL7joxuwui/BrRvr2TZg0dsRx7YC5kLW87HMoNemaeA4HkrKIIehhEQXJXcpShGzBa7v" +
            "8aXHkrx4LIsdCTX/koqHv+JaWgWN0BBIrk77zKcdpFRkC0GrOBHJYRtBneL5CttklefTLGC6WMcWu4K3NtVqLzREpFy+pFZ77b1b" +
            "iNU0Mzjhkkx7rFvewM4NtXz4T37IC0dnA5VXOOKocvaVEn1DeKeSKOmjGzrZjMPqFU38+988wM2bO5ieSWHHEtQ2xJCFPAVH4Ust" +
            "5P/L8E6pIXQ9GN8piVQ+mmYSi1pgKrLJPHuPjfKDX5zm8WcvMDQc9Dcs28KyinDHYCE5joP0fTRdQ/qSdz7SwhN70kzP5MKSzqiC" +
            "RVbRiSoY1YGbLnjvuq6V7I26rlcGP2GFd+jidmHoOkILbaAy2P0DEIdedowLQVNzG/FEgrm5GVKpJG6hECQjaeVuvKZpaFo4CxYg" +
            "tEAjrms6vu9TcAoIIYjFa4K48pxLY8LnH38zTiyioZSBpofcek9h6orJtOTD/5TGccH1CnieXyqFDUPHNALPh1QSp1AIsgOUxHNd" +
            "XD8YF+qGiWVZmKZNJBolXlNLNBpnemqcybERDNMqCbd8z8f3/SqPhZQKz/OqKjbP95B+mSLteW6FAag86QiaaBWQ2cVe7NAkZZgm" +
            "UglqYhp332Tyw8fn0HQDRPAZaqFmQQvZ/I4ncfMeAN0dEe7Y3MhNa+Ks6bNJxHRSGZ+FTPB9mppLwfHwfIke1jq5gk825+N6AU3K" +
            "NoLmYcEJTj7b0hmZLvDNZ+Y5eUkSjRbJx1rJ/VcFs630E4Rr1fM8VnTC+++vQ6KTyXlIBFETUA4RW2Nwwpdf+8WCNpeRtwF7AN0I" +
            "G7e+gk2JmM1ffHiHfHLPee0Tn3+Ovp44D927mc0DfQxPZ3luf4rzQ8lQd18R0rmoRKvGVQnQ9aDkjtmcOT/N7W/9Gg/dvYJ0Mk3U" +
            "9HnNXWvYsr6blQOd1LcmwHXJpXM4MihjBOXwUE1oCE2SLTjIjIeuSe7evYS771rF5NgcT75wlu///Cx79l1jbqGA0C1iUR3fc2ht" +
            "a6Whrg7Xl7Q2RahtqKW+aZrGZh+EhhEucKUkpmkGIMZQDlzcjHRdBI7HsI9QIuZWZMKXZMklmIQqUXqDjVGF+vtggQUzeQ/f89HC" +
            "k1wpRXdXB77fBkphWGbod3cD84dSVV3/onlH1zQ838f3AzCmrhtoIliEtREHQTqMIZOleTJaMCi3bYv+vgYyeYnjFEqQ0GLpblkW" +
            "lmmGIyofBEEjWAXOO1kKblU4TiFoCBs6fiFNIhGlfuVqDEPHMI3ySVsSEmnl3MaiJj6UuxajtiunB5XOueID4XpeOBZWeDJogBYr" +
            "DtdxQBB8zr7EMnUKjk9DQ4RdO/JMznrEYlGmp6dIzs+h0MgWJPgeDfUmW9bXcPuWJm5aF6epJkI255LM++STIGWwJgXl16/roAsN" +
            "XwZSaZRPPBL0jNJZycRshhODDsmswJOKl0+lcTydWMzAl+VErEoZulJykf6hnHsoNJ10zmdCrEK36yiIAoYh8DTobE3QUB8n3p+X" +
            "9S//WJvL5DchxB6U0ozSPEmpLU0NNaxcv4Obb93Fu86e4X+ePsGP/udFDGM/D967hZyvmJrLY9qxUrkmxKv5XcuxSwIQenBqRqIW" +
            "nqfzk6fPAxAxdSanD7H/4Bnamuto72hmw7puNq9po7G1HpROoeDjeH6pq6shEELHMIOueTadh4xDU8LmXW9cx7seWsW5wSxPvjjI" +
            "T546z77D18jnc3zow7/Ph3/7Q8zMzBKPRRCawR87Dq7rYRo6lmlU38kpK+YqH/BSS08rswbL98RyrFN1qKmqCB4pjpi00jjOLwI5" +
            "NIFlBHguGf565d8NTsygVxJ05WUVRJIKtoGuaRi6hu95FHyBm50m+dL7kH4WNCMU0AR6fk/61Dd38tVv/AuuLygUnFKlUYR+GHqo" +
            "KiRAZvtSoiQl5mOpUhIBjEvTNAwj2EAc1ws3lNBWW+lJr+iwVhnGKiR+6lU0D1WbQiU/URSVmlro+1doQsfzXDwv+L5FmCbtSQ/f" +
            "8+hsb+LDH/4dvvqlfyNW08C2NTb37Wzlts0NtNdJnIJHtqCYSTp4XiBd13QNQ5Po4TXGcxVChmRmLfiOXalYyPjMLHjMJj0ujhQ4" +
            "P+oyl9XIOgrlK0zTJGIFmoCgsRxWIouQa4qwehRlVqCUwWaYzHrMTYzTt8TAsBS6bpY+d8O0qKuP0dJcx5Wx/Jbix110BpkCNq1f" +
            "3cVMRtcOnZ0hlTJ4+OF7ePSNHt//0T6e2XOW3u5GZGVkd3HXrgAbLJbkFrloubyP70rsqIZt69hWQKzxJRwfhllXslkHkcjx0yde" +
            "4ZvfydHX3cptu5exdXN/UBn4UMjkcTwXTS8uHC3somq4PuSTQRjG0u56PvyB2/nQu3ey/9AQX/qv/XR31qMZNsKIYUUTxCM6edfH" +
            "cTwilo6uBSyA8qituswsquHK46EK1otSyJILr1KeK67TqStVyfEPFrIsGng0rSI5XRHc7lRVVFdQUaiKsWr5AQoOQFUS5Jh6QMnR" +
            "PDCJkDVNJBooN8C+hBhxoQT4DhHbQlcmhhnAPw1DK8FAygaeIMFQSlUqu0XFaxElxFt5gzMtu6rUr1TtaUVCrqqg5IhKrmJFpl8V" +
            "L0JVQTjL7z1ommlFCZemlV63bVt4suiv14j5ipwjyTk+mmnRWh/lDbe08Kb7lzHQY1ATi5J3FXMLORw3iAMzDR2EwpdeqPDU0A0T" +
            "N+8GGYYRDaEpJmccXrmQYWgsA8onV/CZTCouT2osZDWECg5APaIhwyrQKUiEphO1y1FmorKyVtV5EKVpmoCCbzE8NIjKXKPgayRi" +
            "JrmCYvaKx2SdhaHrmk0GTbBJKWUCvgi5cnVCyasf/71baz/yW/eqcxfnxH/+/CzXJlIs7WpgzfJm2usVn/3iU/z8xQmi0VgpwoqK" +
            "L0FVYbZleG/VcByfR+7vJ+8ont4zSC7rAQrT0rAsIzQ1KFxf0N5scedNbdy6uZmYJbhweYargynaO2q56/ZV7NyyhIbmGlA6Ts7F" +
            "cQtAMEoMyvFgOiGlxPdBQ8PQJdmcx3Q2xvSc5IWDw5y8OM/QtVmEphOxTRLxGLphlO6lWnjSqZKuXAvBGYGGQYYNrQCjpZcy5SpL" +
            "86IWP9AchGV7+IAXIRCVAp5KZZ+qeBAWX2cDg45CD++oSgYhFELTMPTAhiulxNADV5hCkck5NMZdfv/BGXRN4UgLoTw0YYBuoKs8" +
            "c2mHf322C8czkdIvNSZLvZ7wtPFcN6w8yvdlKpgKRYyVH5bjwSFeWbKr0CUIul6uuiobqlVZEuHGqGRFJSaK4RoVIirlI/1QNqwJ" +
            "9PD+LH0fJQSu64TXCUkun8fzwHU92pqirF5Sz4ouk9bIODViBsM08ISBbhigNHyvgO954cluIqUk7yqQEtsMmA2ZrMvYVIbzQ3PM" +
            "pxwKOQ/b1im4GoMzivPXfGZTFaNAFEpp+ErH9SSm5rGiU6e+RuPQRVVSVC4mLSnKSkAtbFIWGYPL2zyilsLxNbIFn0zeJ2JpJCIK" +
            "JaVK56QYmSGZc1QvsFD8sZsaa7SDfS2avnFtp7jvttXs3r6CjGfyy32X+eWBCVb0xPj5Ewc5fdUNQRHaItlm9Zy22IQpbgDrVjfx" +
            "5DffxMRYksefv8rPf3mJA69cI5tzQESIxS0MHfLZAo6bZ2lnnEcfHGDjtj62rGrk0sVJnn3uAsMjCyzpa+WeO1ezc9tyapsS4Pk4" +
            "WRfXV+FU0gjv4hLfc8nlfTI5SSqdI5PJkUllGB5Psf/YNZ59+SIXhzMlj4QIx21FNrWmBaxD0zRLp5xpmqXxnxa68gKgZvFuGyxi" +
            "w9BLc1sZTjY0Ta/gDwadWq2EfqK0qCs3kUqNQQDr0Eobi1IKGW5aCLBsG00IFhYWUEph2zaaBpmsQ3MdfPujTdQ09jKz5G/DpoqJ" +
            "4c9Tc+VjjE7O8GufHiPvBjJs3w/gIAqIxuJYpo3vezhuCBMNm5Clk760WVbIhFXxkFg8UaEq9LXoOtTCg0WF1x1QpQZgsRPu+V6Z" +
            "Wej5eL6HEOB5Pr70A3Wc55Z0Ar5buKHysK1OY9uaBjatrKO3NYKp+5i2RTQSIW7rxGMmQguCbqQSFAp5pFIYuoZlmpiWIJ9zGBnL" +
            "cubKHIOjKfKOpKPRpKM5wpVJB0MoDp8vcOCsJBrX0Ah6EAUvEAJFogZL2k02LDFZ0S3oaTb43H8nOTfsBvoEqf4XbUkZvhJcIyWr" +
            "OiUP37OevIqRSjtkCg6xqEl/R4JcJsXoxIL67s9O+ck824FXij/1TV0t1g9uWt/in74wos/Ow/oVtbz+gc3cftNSLDvCgVeG+bPP" +
            "Ps34vB6ceEIra7Uqo71EpYw2+MoNPSAFvf316/j2P90HeRdHWZy6MMVTLw/yi+eucvD4JOl0CggW+P03NTGf9Nl3cpb7bl7Kw/ct" +
            "57V3ryRi2zz/4hleePEs6UyBZUvbuWn7crZt6KOhowkQOFkn3O2DTrPjSjI5l2zeI5MtkM+5pcZTNpfn6vgCR06O8+zeQc5emkZJ" +
            "H80ww1FO+QQul52q6spTnPtrerU1UC86QIr/r+vVcMuwTA/CVKrJx8Hf18uwi+J9NxwVlhtkfhnFLgIptmFFWb9pK/FEHC1UCLqu" +
            "h/Q9Ni3VuX3XBoyeB/BkIMDyC0kGj/0PJ84OcfrSQqBHN4wSbtswTc6fPcH0xBiWHcHzPDzPC8NHy9LU6u40JUWgXyQPq2qkuZR+" +
            "qUoofsBKgPT8cn6kKKdCVxpzKr+HUrVU9CqE49wis8B1Fb4n0QzB0s4om1bUsbo/TlOtSTxmYBpBVyIcqBAxIR4z0TU9bKL6aJoB" +
            "0kPTDfI5h7lMnjNXUpw8P0sh57Cyx2bTijocaXPkfIrD53O8dGKKWzbU09Nu8f3n80HV6PrYEZ2eVov1fTablxn0d1pBxWbAN57J" +
            "8uS+LPEY+BWakerAmQrnLMUq0MeTira4w7seXotd107B1dDDNby0r4PGughTM3P+X3zyO/rodOFRBD8srs4/X9ZT89d/+jsPe8lU" +
            "3jh28gJXLl1kbDyLEvDAnStoaYrxuW+eJu1Y5ROrCsJQ6ZpSVS+6aJbJpHN8+f8+yK++cQXzGZ94PIYdiZAveJw8O8LTLw7y2LOX" +
            "OHJqgnffV8fzx1OcvuKwvK+Ji4PjJOIR3vy6Nfz6O7exc0sns9MpfrnnHM++cI65mRxL+lq59eZVbNvUS3NHDHyNbMojnS2Qdzwc" +
            "x8PzJK7v4/ngegqkwrJNorbJ/EKSoydG+MWey+w/NsL4VArQsSIRLCNoykk/VLtVzmOrfAaiqocgKubPZVT59ai7aoHLDZqpFbwA" +
            "VUoiotwR13RQPr7Uee9v/j6/+t73le/PBGYTx/PJOQrb0miptYNrgwg0EYeOXwimHkIifRlsJEZYBRkWg4OX+bfP/iXzM5NBfHhR" +
            "NKWJGzIWiw+o9iopH4srmyrRz+KZf+VdSJQFP2Wkb0XzUQsakI4ncQvBVbO9KcbGgTpu29rIQG8NUgoyeRdfSSIRM7hvy0DcFrV1" +
            "LM0P+xGCqCWIxGxcx+PqtXmOn5/n3FCGrCPpbbbYsCJBV1uEsZkCzx7N8svD88zM51jR38z5wUk2DtTw6J1N/N9vT9NWq7FpWZT1" +
            "y216W0ws4eMrhSM1bEOx/7zLF386T9QOehZKlBuY15GuK+hZxVhyXypiZoH7N1o0NkRwpaC1Tsc0BYYVwTQM4jHL+9JPBo1XLmT+" +
            "QsDHRVgaffeem3vf8n//+GH/7LCrn7s8R3ohSWphhrPnrzA9Pce6gSaePDCPI+1FibBlK6pSizLPRHUSsOs6NNbavPzD99DdESed" +
            "9YISW2hETR/L0sk7JheH06RnRvjklw6y58gUdQmbwWszGKaN5yp0A3Zt6uCDb9/Im1+/mWhbDeNnh3jyuTPsOzDE1FSaztY67r59" +
            "Jbt3rqG5rYV8Ps/cXJJ8wS0x7QIqjg9F5xuSiAlCN5iYLrD36BBP7LnEi4fGmZsPrgmWbZTCJxc7AtUibft1SXYVnPBqSISqhlEu" +
            "kiJX+lGrRl8VSkRQKM3iXe/7MG97+9txnHz4c0XFJEMhNDB1nYb62tJ3lM7mOHTkZKizECWsf4AUA8+XWJEEk+Mj/Mfn/orpyTFi" +
            "iTqU9Kow8GrRsyv+N6ivEtdl4ohFiV/XZX1XwZJEiRZdRGgpJcg5CjyfeFxjw0Atd21tYcfqBM21Jr4SZAuKghey/UydSMwKphQF" +
            "F08q4raitiaCrumkUnkuXp3n2LkZhkZT2Lqgt6eJDUviLO2IMDmT56VTCzx+YIaTgwVQGqat4ebyrBnoZGRilg1LLN51bwOTsx4d" +
            "9ToxW1CQEtcrXnuCK2G+4PPxb8+xkJZYlk7Y4r3us7hObl7xmXm+osZ2aK/1Wci6RC2IRcD3Bb7SidsarbXSH5lV+qlh+T3XU28V" +
            "QgihCfXcrVtbbvvUH97h9/Yt0S+N5Nl/bITzQyky2RzdLTazEyN8/ScX0K1YaWGV0V0V2njEdfFXwb1WoglFLlvgvtsHeOJrbyG5" +
            "kEUBhq7jKx8lg7I5Eo0AGo6TY+jaAi8eGeU7j53m0IkpkvP58F0HCriejhre+rq1vPsta1m/vQc0jWvn5njhxcvs23eWuZkU3T1t" +
            "bN+6nG2buulorwfNJptzyWazKOWhoYIxpVIEMkkNy7aJxSKA5PKVSZ7cc4kfPXWWQ8dGyOcLgIkdsbBMvdR0q+xQB6VoJVBkcUhG" +
            "JRn4BkaYyqjixXkyVQx7Dem5CCPC+z/0h7z5rW8mmUyVDD/F8WTxGfLDk7axLhHoGIRGKpNh/5FTJTcfJTdfWXLrej52JMrczBRf" +
            "/ZdPMDYyQjQWx/fcChevLG1y6jo0q6iyR9/Q8XtdOIBaZMqvmByEzUfXUzgFD5SPZRusG2ji/t0d3HNTGy0JgaZc8gUP19dRSkNK" +
            "Bw+dSMRG14NmnuO4eE6BWNxEOjkm5nwOHh3m3FCaZNqjpz3Bjg2tbFvXgmlZnL9wjZ+9vMATB6YZm8qEgzQNhEk8bjLQaXD71gZW" +
            "9UaptVxyBR9NUepzCK0oWgrGfrYp+OefznL4jEM8puOHwjIt1AIEEw5ZqqpLEuqKjVcL9SZSemzpV9yxuRbP88nmJTMpSSaTBzxM" +
            "E390VurHrvBCrqDuEEB9IiLOtNerdkug1q9uFHfeup6tG/qQRozjFzO4ruSpX7zIz18aQzftkiKOiilAEUJ5HS676tQLysZctsBH" +
            "f307n/y92yn4HnlHYZp62DgSoVDGR2gQMTWsaAJf6Zy7MsUvXz7PY8+eY++hYeaShdI/E4+b3HdbP+9762YevGsDemsLpB0unb/K" +
            "/pePs+fli0xOZ1nWW8+tN69h2+aldLQnQCnSWS/QGRA06YIHpyztjRiCiKkouD6nL8/z5EsXeWrPJY6enGB2Lg9IhG5gW0YpN7DY" +
            "DCwhwypHWYu0HFW0AXGdnKLKjiplGY6haYHIJHj4/4BH3/xm0mGUl6IsHAm0PsXIr+D7qqtJYBgC0zBIpXMcPHoy7BcsgrLKimQm" +
            "P4jLzmXTfPFzn+DyhTPE44nS5lfU8asbgLpuFJJSllJXG24q32PlVUHTgtdfcIK7NGjU11ks6Ypy86Ym7r2pjQ0DtdTEbbIFSSbj" +
            "4fs6SrrBhMaXODKAcdiWTU1tAkMTzMyluTg4yfGzY1y8MkfEtOnvbWBFbw1LOqPETEGuAAfOp3ls3xQvn5ghmykqEyW2LVjeGWXL" +
            "QIzd62robjODCDVXkcr6eBKUDxo+mh4gxjwv6EFFLMnP9qf47i/TxCI6vqQULiIWBU5U9kFEFW9ClKZDnuewstvm9Q/dgiZ0NOXi" +
            "5AvYhk97vaQuoauXjo6JL/33+fGCL1YLIURr1FRnPvUHuxoTtqv+87+Pi2PnXGJRePCOft7+5ltINNTzwd/9GqeuylLXe/GLKira" +
            "RAUDV1Z6xsNZd5BSo8jnsrzm9mX86yceoK+nleRCkXNXHPfIilj3QEYbsU10W6CcPOcuT/Hsvms8/txl9h29xvRspuRs3rW1h195" +
            "02be9OAa2roToDzIZBi8luHI8VFe3neaocFZWppquOO2AW7bvZL2rnpAx8kHp135TipR4QhP1wOdPtEoMp/n0pUJXj48wnMHrvLy" +
            "oSGuXJ3DDRemZZuYRjgClNWagsXUmuuOwMrMAFXyTF0PslSKeF0T7//NP+CBBx8kl8+GEeAiBLX6uOFd3TI0jPA78hXEYwEX0Cnk" +
            "yeTy7D90DEMLGXUKvHDGLypEOboWNBntSIxkMsWX/vETXBu6iGGYFSO58gyjjFIRi7BbFVBQUS0aq2QkFE8715MUCn6Amjd0+joT" +
            "bF5dz471bdy0qYUlPRGiuiKdzJHKeiGJ2sKwI/hSo5DPUMjnA2ViJI6hSxzXZ3AoyYGj1zh7eQYpffo7a9iyto2B/iZq4lEMb56x" +
            "OZdfHpnlJ8+PcfzSfGmN1dZYrOpNsGt1LRsHammuUdimIud4FMLyXkqF7yk8L+jQayJQZ3pSI2ZrzKRcvvX0HPvP5IlYeqhpWbQB" +
            "Uw0uLfslqq9YJQWk79LbpPPO129BsyzyXvjvxeL093VSW1unjhw9Kz79Tz+adQk2gLubE+rJv/2Ld4u7d3cJJznO8VODPPPiJQ4d" +
            "u8rcDNxxey8HTy5wZsTFLAE4RTXG+zp/troOm1W8h0oZsNNzuRzdnbV84W9ex+vuX0l2IReINBQl0wmaUSa/hNJOgSJiCcyIjpSC" +
            "KyNpntl7lcefPcueg9eYmQmgjL0dNbzjkdW8/eG1bFjdBtEGwALf4drwGC/tv8DzL15iejpFb2cdt928it271tDc2QS+h5vNks/n" +
            "QRgYmobQdGQoVtFQ2JZAt3XQTBbmC5w+P8oTe87zzJ7LnDg3xcJCsOiEbmLbBnrRK6/U4uS06ut/0QQiKm/JZdZdMdM+l81y92vf" +
            "xl/99d/gOgVGx8Y5sP8AdsRGNwwU4BQ8TEPj2ug4tbUJOtpacV0PpCSeiHPzrbvxPY/ha6Olpp+UCscNOvSaJjDD6YWua8zNLZDK" +
            "5IjEahm6fIbP/+1HMU27yipZcvRVRJ0r9Wp0H1EFRBHhOik4PtILTtm6Opu1yxu4fXs7t23vZEVvgoa4RyHn46IjdBOnIHGcPL7v" +
            "BbFphoVhRYJTR3oYhiKTcTl/ZYpDJ8c4cW4WJ++zZqCRLWtaWN7XSG3ECOLgXcWFoQWeeHmIJ4/McXUkKPMtU2f90gZ2rqtn9+oa" +
            "eltNbBsyBY+FjEcu7yOVjx7yHT0ffE+GIq5is9bANAyOXkzxn0/NMDkLkagWqkD16hwNVfaHiOvKflWyjwbXPBn2AXzaan3uWBts" +
            "KJpu0VgXpa7WpKHOIp6oYXjCVZ/95kmVzav7BHBPb4vx1F//6XuVpywxNjlFPOKxdUUNEUtw7OR50gWNv//SUSYWgqz0UpKPqsyz" +
            "r7ZNoq5P2y3l/lUEKOYDTyUf/dAt/NXv3oEuPNJpNxD26HqQ+KMUnuuCCgU6IchTSokmgtBGIx4DqXFpcIpn9pzjJ0+e5pkXL1Eo" +
            "BCaORx5Yza+/azd37OghEgc8F0wTNIvx8TQHDl9h796zjI0t0NFcx85t/dy0c4C27joQJl4umCIUVWaCYLylVMDUt0wbI6KDAV7O" +
            "48rwLPtfGeW5vZd58eAgF6/M4Xs+YGDZJpZZftjKVKMbFwSVeNMihAJNkM9mWLXpFj712X+kpameT3/6c9x/505aOzvAl5imEajL" +
            "HBc0jWgkEkp5FfmCA+g0t3ViWgY18UjgI/A88gU3ZO+GXfWwWWgYOleGRjl19iL1DQ3s2/M0X/vCp4lE4zc8xZV6tct9+c/ooZza" +
            "9RRO3gECV+fS3jp2bmjmjl1d7NzQzpKuOiKWIJd3SaVzOAWfQj6PphuYukKJoArxpUQhsS2BpfnMLXicv7LAsTNjnL84TT7n0Nfd" +
            "yI7NPfR1xTE0HelLahIGQujsPz3Ffz0+xNP7rgUSWttm+7pGdq6sZ/uKGtqbTMAnX/BC5aEf5g4qCgWHfN4Nr3AafnFq5LkIXVAb" +
            "NSi48J/PzPL4/nnQDCJWkUiklUa814lqRTk7o9hnKf6+DGnaJUOUUtTHJW01LqlscL2ORTTqYkEDUsOn4Ch1bkyJ+Yy6Vwj46LIu" +
            "6/9+9IO7ZX9vvzYyk+PohXmkgtp4jHXLaxgeusaff+ZZRCQRyCsrRzIVrHy1iKItKhpC4gYEWxnujFKBW8hy1039/NNf3M2aFR24" +
            "nobjBQopXShqajWQPk7Bo+ARAhK00LElkCEtJRrR0CyByjucHZzhhQPX+PmzZwIFYt5leV8jv/2r23n3m9bT0NGEl/WRPlhRCzTB" +
            "5MgkBw6e5cWXLzM2nqKzvZbdN63hph2raO6oBenh5RwcN9Dkl0b94ZcYyHfBsnRExARNZ2E2y4nT13hh3yWePzDM0dMTTE1lg+aR" +
            "ZhCpmCwEY0aui4iuzjqTYbqvR7Smha9+64ccPHyEqO7x53/0WyTzPqauhXZrcFyJZWrMzyeD64BpoBBk85JLg9eQvodtmWhC4Csw" +
            "TIuC4wSS18qiXYFu6Lxy4jSu1Pjvb3+Jp372A2LxmhKbUYnFnP3qzD89TIEu3eW94MrU2GCxbnk9t2zv5I5dvaxf0UxzXSBqyuZ9" +
            "Co5HPpdH+l7gndcNHMdF+S6u5xKJREjEE5iWzvz8HOcvjPDUi8NcGFpAU5K1K1vZvKGfJZ1xLCOQQ/uFFL5UTM5mOXJ2mh8+N8qR" +
            "07MIIdi2upGbN7awc3UDfV1xbN3Hkz4zqUBHIpGB0lBJlB9cD3XhByk+nmA+HczlcR1sSxGNWEzNe/zbYzMcPZfGsjWE0EuBn6Iy" +
            "/+AG1yVR1peXNoBiI7Fy+qaUwtRd3ntXDW2NNrML2cC96UqSGZdrM5J0Fjk852lT8/KPhabxmSVt2h/UGtI3o6a+Ynk3y5d00t3R" +
            "RM6zmEgKpsdH+Mp3X0ZYiVBeWQ3DYBHRf3FtK1h8fy3nAKpQ125ogkwmw/qBJv7qt25i6Yo+Nm5Ywv4Dp/iXLz5DZ2cDm9d3s31T" +
            "F71djRiJBPg6+YKL6/thEIQfklfdwOtuW+ixKEjFtbE5nnr+It/40XFeePkKDTUW73vbDn7tHdtYsaoVfEkqmUYXPrG4DYbN1GSO" +
            "g0eu8OJLZxkdnaatuZ7tW5Zy885ldPS3gGEhMwXy+VzQBA2rFqXC6sAPFIWmoWNFtKDi8GDw2iz7jlzl2Zcu8uLBYS4OzuM6HqBj" +
            "WnqweZTUXYsbakUBTGhZtaK85d2/zeUL5/jO1/+JSDRCLueEOX3BfLijpZ7P/uOX+ft/+Cdi0SiGFSOdmuEPPvKHdHX38Lu/83vU" +
            "1jYgpU8hn+EP/uiPuOvu28mkFgJ5tFSBU1ETRGyLyakZzl0Z49//4WOcfOUgsXgNvh8o8NCgArscmoKCJe24ErfgA15wyvfVcduO" +
            "Lu7e0cnGgTq6O2uJxSJ4PuRyLq4bHBC6bgYaB8/B83wc10fKYIMzNA/bkqSzLmcvzfPy0THOX57CyUsG+uvZtLKRgf4aErUJPOK4" +
            "+TzxqIkhHC4NzvCtJ4Z47MVh5lMumwYaeWB3B9vW1NNYIzA0g4Ljk3V8dOGjmwHP0nMc8o7E9VQg1iJQYuYLHlOzeQZHclydyLFz" +
            "dYKWRouRGR/bkHz72RRHLxSIJQS+L8qJWBX3/euy+orN9rCpW26MVvy/Kj5PYYKTl+GhW/rZtGUt0klj6Q6mymHINOlMGuH5/ndf" +
            "mNNPDjmfFULwN7vWN//pb75zs//iy6f0wyfHyOcVrQ0aPV3trF7dz6nzk3znicuYdrzCfcV1ZX45101VoberJzuVUlFZqhw0DfKu" +
            "xu41Bm01iscPpbltRz+7tnXQ226TTWUYuTbP5FQW29AYWN7G9m2rWb+un9rGGHh5vIIT3l2LG5MWzoqD+7oZs0AKLl3L8MRzZ/iv" +
            "Hx3hytA8uzZ38/537OTe3b0YcY1C2iXvQNSOYNXYoJtMjc2x9+WTPPPCWcZGF+hsq+Xm3au4eedKOrsbQddQOZeC65U8EmXUb4DI" +
            "gqDLbpkGmqVAeqSSHmeuzLLnwBWefO48R05NMj2TCQctFrYdZsEVOXsVdaFSQVNWGo1877vf4MH7b8PNO+iGyez8Ap4vaWtt5PHH" +
            "nuUt7/gQuq7QhEQzTFKTk3zy7z/FqlWreMMj76C2vhbfdyjkM9TVN/K1r/4H/Ut7SabSQWUVj1PIFfA9l8aWNr7zne/w6b/+QzzX" +
            "RTeMwPJKWaevhXfgvOOBH+gFmltibF7VzJ07O9mxoYM1y5pobbTwfUk+r8i7fjD/LhKLi2tFBH4Hp5BDKTBNHUNAMpPnwuAkLx64" +
            "wtGzM1iaYNvaDrZs7KKn2SYSMcm7ilQqg67p1MeDLvuJK2n+6+fn2Hdimr7OKA/e3M/2gXqa6w0UwVhzaiaFwkTTFFJIpNQxTA1L" +
            "VyQiQWU0PZ9ndCrH+aEUoxNpCnkHS4e6GhOJIJNXnLrqcOJyljff1cjojGLPsRy2XU6ZFWHVWBWOpcpuUSqk1SVfiJQV2PJyvaDC" +
            "aYznZnnNjlY2bV2PJ0w03aLgShobamhvTmDryv/Cf/xY33ts8hMCePK2bUvu/bP/713SlEktPT/DxNgE585d4eWjV0lmFT3dbTy5" +
            "bwLDssN7oV416lMhrKIszCj/d2VboAryWIE0KhJbMznJO++pJxGBf/vJNSzLxnE8TAO2buhg28YONq9rpbHOIjm/wNlTo4xNObQ0" +
            "N7B+dTs7NnezbFkTRjwBrqKQC6y+KBlilwLISDQaRa9JgOdx/twIP3v2Ii/uv4KlSR68cwX33bGcjq4G8BVOwcHxRMDhixmgCaZG" +
            "p9m3/xLPvXyBweF5+joauOmmAW65aQ0dPU2gachMjlwhaLYFfYvixU4CEj8M4bBMEytqg6Wh8jmGrs3z4pExnj8wxL4jw5y/NBtk" +
            "LCIwLTOIYddCcxGQy+Z58zvfz827d/D1r3+DpsYG/ugPf5+dN92Er+D0qdM88sh7MBJ1KCdLPpvBMDRmJyf5zOc+zcqVq3jkDe+k" +
            "tjaG7zlomkY2V2BJ/xK+8MV/JF6TIB61efLJJ/nKf/wbbiHPax56E3fcfS/vfftDZNIpDEMP9fLguD5uwQ3HYxbL+mrZtbmTu27u" +
            "Zcf6dnpaY9imoOBAJu/hFjw0ETTttPA+FRitvFAHH0weYhEdpSSj4/McPTHK/qPDnL86RyJmsHagjZu29bKs00KTkkwBsnmFphSW" +
            "qdB1j8k5j31HrvHC0RkcCdvWNnD71iY6mqJoBHzIbMEJJg0IUlkHXxPoQgWcCMMAv0Am5zE6lubKaDrQAEiwNLBMwXwORud9hqcl" +
            "g5M+tqVh6S4zszne93Anrq/zzV/ME48GzsWArCTCxrhaxDUUi3IOFqssF/tMyxW1EB4DrT61UYjHLWKxKJoeoakxwdL+Vno6m+V3" +
            "frJfe+zFkacEcPThu1dt+tM/eFheHM5pl6/N4rsuXQ0Whr+AZSp+/PQZvv/EILF4vEqkoipQycUXUG4Qqut078UToszRK/vng+AG" +
            "h/c80MTv/ep29p9NcfzCLHsOj3H8zHhVfumyZa3csaONmze30NtsMjeX5+T5SYYGFzBMg5Ur29mxpZ/1a/toaIqDUEhHki+4QSMu" +
            "nLPqQhCxBVoiDr7OyRNXeGHvBUbHUnR3N7Jtczd9nTW0tNWDHYG8g1PwUV4BywBhWkxM5jl6YpB9+84wODRDQ2MNu3YMsHvbAD29" +
            "raCDn3MohDqDYCYfkI2oYOv7UqILgWUKjFgUNJP0QpIT58Z4cf8gz+0d4tCJMeZSxQcMhA7LV2/j7jtv5d///d+xrIAbH48neOKJ" +
            "n9DS0sr9D76J86dO85r3/xa1za1877Mfp6GpmZnJaf7+Hz/DihUreOj1b6WuJhY6AAWmZTO/kGTn9m3825f+lX17X+a3fuMDgYvN" +
            "MMnMz/Onf/MpNBw+/mcfAWGDkpiRCE31NutWNHDbtk7u2tXN6mXNNNZGUMojm/UoOBJfVZe7wWeigx4AZaXvIzRFLGKFvYs0B49f" +
            "Y+8rI5w9N4qlaWxc28Et2/ro62nE0IMwEieTQnkOumWihMHUVIpLV6c5em6O2aygvSHG5pX1rOyPUxuHhVSB2fk80lfEa2rwUfhO" +
            "HiGDZnfBk6QzBWbmPcZmMgxfm2du3sHUDTqabWzbIlmAgxfSnL+aZnwqU763GxFW9sVZ220ihOKOjXEOXcjx9SdTJKJaybqsaaIi" +
            "u2KxaEpVTdpU5fxP3WisWuzDSbb2SVZ1S8bnZMAhSCs8HxoS0FxnyImk0E4Nua8ITXBw/bLEtnc+vEKuXr1K002bKyNJBkczTM9J" +
            "lnbFee6Fgzx7YJxINFqVjlvFAyx1J68TsVcJXaoY6xViFVDkHMUfPlqHptm8+1fuYvXKGkbHHS4PZ3nlzDj7j01w8MQE5y5OgwpE" +
            "QImYxa07ernvll42DjSh43F5eIaTp68xl/RorK9h4/oetmxawvKlLVg1EfAEbt6h4BRKWnrDMAMft63jZhTnB2c5d3mS42fGyWcd" +
            "mptq2bi6g1XLW+lqjaNFQo6SsAKwklBMj05w4OBFXjx4mdHxBRrrE2zftJSbd62gd1lbcE3I5sjnHWRYSQlND6TIRXxaSVgVaB9s" +
            "UyEMgfIFg8NJBkfnOXpimO8/dppDp2d476//Hvv37uHKlStEbAvDsJicnuW3P/QB4vEG/vavPkVjRwu5XJb3/tXf88ozj3P4mccp" +
            "SJ1/+MzfsGz5Mh5++FHq62vDUyg4hU3TYnp6hs/+w6d44rGf8tQTj9Pc0lJCgycStXzuH/+B//Nb76W3UfHw3UvYtKaFZUta6W6L" +
            "YGiSvCPJFwLxDiHbIBhj6iWpZCluHB3TDOhNunCZmclw/MwELxy4xLHTkxiGYOemdu64aYD+nkZMIwhz9XyJLgo4rsvEdIazg0nO" +
            "XplnejaFUoK25igr+mOsXd5KXUQj53hks3nyuQxCSXQ7iqGbGJrCsASO4zE2keHaWJZLQ7OMTeVRUtFSo9NSZ+EbFqPzOkfPz3Nm" +
            "KEUq6wAm6DpNtRqdjSbL2k02LI3S2aQTj2hcmpBMJz0ilsZnvjdNLGJUpyUKrdTIq8qarHrWF0ffVScUVVYGSvncvcHmzff0MJt0" +
            "yKQyzKezFAoFpO+RLgh5asjVTgx6hwwhkMlUlm997whCP0JHZx3Le9vp7W5i6YoGunoaeW6PVhIpqBsk3yrK7HpVGU6vKjvkZf1q" +
            "pXKpKBTRtICT1t0S4bvPTPLdF3/MS995Jy1NtbQ01HDLji5+W9jMLeQ4fX6UF/YPsufAIPuPT/D4cxd5/LmLAKxd0cx9t/Zz2+3r" +
            "6W2LM7/gcPbcCP/4hcdIZ30Glrdx0/YBNq3robUtDoYOriSfd0lnHGQaLMti7cpW1q5q5DW3L+f80AIHjlzmp08e40vfyRK1TLo7" +
            "atiwpo11Kzro72ogXmPT3FnLa16/g9c8tJ2ZsQUOnbjCnr0X+MUvj9PSFGPH1uXs3LaMvt4mME1UIeiEBw9IWCFoOkVqtJSSVNYL" +
            "qUqC9pZaOlvibF/bwiN3r+TffniZrBVjfGwEQw8SjVzXwbZ0XnnlGK95zUMYNfUIzUT5Pv/zhc/wa3/+ScYuXeTK2TMoBI7rge8u" +
            "QmsrPM8lHoviuy5XLl0gFouVxCZCCKamRplbSPPFv3s/PdGr9HQkMESwsWVSTmnCIzQDQwuUiUgIFBRl1JeuQSxiYttRZudzPP/K" +
            "RV7cf56zF6aIRi02reniox/cybqBBiIRE58IBQ8WUnmuDE1y9uIExy5MMzyeIZN16GlLsLynnvt29rCsv5GauIHn5Eil8oynHTTT" +
            "RDMtTMDWPKLRCAVHcXFwiuMXZrg8nCKblrQ02CzvrGGgt4PxeYfjF6b52dEFLo0WSte4RCLCljUtDHTZrOlJ0NduE7ck0ssHykMh" +
            "ybmSf//ZNOuXR7ltfaw6Rr4ybbrCuFWpmlSV3oeQZVC0Xy+KwC7HjwuYXNAZdNbi6B4ynsWOZemu8WlOeGiqQOaZqxy5OCUNX7L6" +
            "/jtW8mvv3CpefuE0ew5e4Yk958jnoL0lwsP3DmAIJ2zOEHbtqTLDFMGgRaZbJd1VKFGlXCvTcUVVlrvvKwwBUVsQjVpcOTXLx/95" +
            "P5/8o9vRdUV6Loum5bEtnZu2dHHzzn4+6kmujS3wyplpXj48xNMvXubY6XFOnZ/mH758iLraGPfcspSH7l7Jb//mBvALnLs8zS9f" +
            "OsvXvrOXqG2ydVMPN+8aYOVAGzUNCZAC31Fksh6ek0cAa5c1smFDO3ge2YzH0HiB46fHOHnmKo89ewHX8WhrirF2RSvr13SzrLeR" +
            "5tYa7n9kG/c/upv8aJJ9hy/wzPPH+e5PDtHckOD23SvZfdNq+vtbgp5BlkBI4quwgx+MOnVND4M7TAquQyGXZz7tks34oFksW7Yk" +
            "6DOEIA5NaHiei2kYbNq4Bt0IvAqReA3XLl3kpcd+zDt+7w/4xAfejeP6eFJW4MnL0VyeV8A0BD29fZhWNLTFauGJDbqAWLyWmN3E" +
            "/PxFrHmI2QrLEAH2SzMrKr9A3amkj5IBLDUWsxDA5HSKg0cu8PLhIS4OTRGPm+zcvIS3PbKNVf11YGj4BY+rE1kunBjh7MU5hsbT" +
            "DI/Ok804tDbFGOir48HdPSztSdBQXw9Cx3EV6UyWublUaTOKRKLE4ha5gs9M0uPAhSnOXJlndjZLwtRZ0lnLPdv7QBmcuZrm6WPz" +
            "HDw7wmwyVzrylnXH2TxQx9plCVZ3R6mvs1C+Qz7vk3M8HN/HcXw8L8Di/+JImtEpnw0DGo11GrZlBM+ItkgvISoDZSvo0+GoXUoZ" +
            "NFiVVr4KqOrkoqLc3FcCWxSYHDpDHpvamhoi0RpkvIFIRyOmIYVIvABMrTYE1KTzMVJqhRjY1EyieRm33jpHdmGGY2cmSGa9IE++" +
            "GPRQmgCo67NvKswjZSMzpXEUlW+O8pWhLGIA0wDD0NAjtbx0+Cq/+pGf8KMvvoUshXC0JslmHSQemhB0NEXpvauPh+9eQu7DtzM4" +
            "lufYmXH27L/IMy9d5oePneSHj50EYOuGTt744BoefWQHnW01DF6eYM/+y/zTF5/Glz79fS1s2dTPts3L6OhsBiLIfI5szsHLFBAC" +
            "bNtm9ZJ6Vq/p5K1iG2SSXB2Z5tylCU6cm+LbPz1OMp2jocZmaW8Da1Z0sWpZO3fcsZ47HliPN7HA3sND7Nl/jmd++QqRSIRtm3u5" +
            "dddyli/rATuKzBfI5vKlvkDZ/B8w4ZWChVSGkckcv/HH9/HTn3yPl1/eT1NTQ9Atz+R44MEHWLFyBbXxCHmngCYU9c1tPPfTn7Jy" +
            "+y52v/ldpJPzaNrScC2psBQNQyw9l4b6ZlauWsmtd9zBv3/hC8TiMTSpMb+wwJYtW1m7dg0T5wfxHBfpu4voNKHmHVCuh65rxOI2" +
            "moDZuQwvHbrE/sMXuDoyT3NzLds39vGBt2+mp7sehMnwWIZfvDjE8XPjjEykcAsutqnTXGuwcUUNb7irj/aGBImohhAeuVweV+rM" +
            "zmXx0dB0DdMKoa2+Tt4xGJtc4OjZMc5cmCOb9+mosdiyspHmjR3M5xSnBzP89CfDHDw1U1rffZ013Lyhh5U9EVZ0GrTUCqKWidQ0" +
            "pPRwCjmkFLgyAKN6XgASjVg6X/7FLGMLGsLUQmBqMLsPxHShIzJE6mmlBrmqTiYt8g0qHqzilKlUBRSv5ar8PS5kXV7cd5LptKSh" +
            "xqKtOU53Wx3zXXW0tNQLU2URghpDgdq6rkV0NPq8eGmBVy7OM7eQp6utlc07+unrjPLsvsfQjEWpiaIcpSSLLjhFxa+FjHxVCTMs" +
            "Vw8sgoYoNGpiOk01FvN5HduStDVG+fFTZ/nwx37B5//qQaTvkss7GKYVxBJIheNDLllASjAMkxU9CVavWMfb3rCJ7EKSi1em2Xds" +
            "mF/uHWTPgav86aee5k8/Bf1d9Txy/xoeeWA9H3z/PaRTKY4dH2T/wQv8908PUpOIsGp5F1s2dLN2VQf1rY3BOCrvksu5eOnZoGOs" +
            "Q3drDb09Ddx733qQGsn5PJeGklwYnOTAsWv87JnTOAWPjpYa1i9vY8vmZdx65xYo5Dh27AJPPH+Kv/y7x2ioibJl41Ju2bWa5Utq" +
            "0WwLr6CRd/2QZuvjecFGMDWXRlj1dLY38zd//ee87Z3vY+TaVaTn8+a3v5X3vu/deK6ku7OVU2cvkEgkUAii0Qj//YV/xJeK1+9a" +
            "j6GV7Gnlq5xu4EvBkqXLiEZM3vOe93Di+HFe3vM8moCu7h4+8od/hG2Z6HYDmaxLIe/gRww0I/BzoMAydWJRA+F7TEwusHf/OPuO" +
            "DHJ1eJq+ngbuuGUVWzYuIxYxuDw0yYtHRjnzg1NMz+XRDYOW+hi9bTXctL6dns4otbEIhgb5fJ50VlLIO0wuiEDx6OtYOkQiGnZE" +
            "p+BKxiaynDo/wakL41ybSFJrwZolDbzpzqXoumB23mHfqTme/sE1Ll9LA9BYZ3H3zjY2Lq1hXV+C3tYItQkTt5Aj5/qkc5J5Rwuy" +
            "GDRF1BIYRjDO83wN6btkXJf/eHKel09kuW17FxeuZkimJYmoRjyikXMIBVFUhaKIkr4jfGJC7FopJl2VPRJlHEp5zK6KEfNSMZeF" +
            "R3bVMJf2mEl6OG6aS5eTnDw7hKYUeV8jZgllmLoQCwszNMaTvOWeTh7c1cSpS1OcvTzHhaEktXUmnlexMVUkxqoKSm+1X7Ni/q9U" +
            "xbyyeIoFTLNisGSAcxLUxTUSEYNkxidiB+YfIeCfv3mQ80Oz/NsnH6a/v5H0fKYE3hRKoBsR9PCfz+ZdVM4J+O+6YN3yBjasbeSD" +
            "79xOKg2nL07y3N7z/OyZc/zj1/fyua+8TCxqcv8dK3nD/Wv51fc8QFujxdCVCZ7bd5Gvfvsl8rk8vb1NbNm0jM0bl9Hf0wyWAi8Y" +
            "Y+UcH1lwEFoIlbBMNq/rYPOWHpAubirNtdFZLgxNc+7KDAf+6xqFvE9nWw2r+pt451tv5oMRi1NnR3hh3wX+5rM/wDINdm/v57bb" +
            "NrFsSQdCU6TmU6Q9iecrxqdy1DQsoeAp1q3bwGM//wkvPPdLamrruP+BB5CepCYRZWDlMo4ePYYXTeC5Dkp6zIwNk0+OYkd+A8s0" +
            "wNMoOF4gWdU0rEgc15WsWr06kAIbBn/32X/g5RdfIJfJsPOmm2hrbyO5sIARb8XHpOAGBptITCdRk0DXLCYn5/jly+d4ad8lrl6b" +
            "pb2lhlt3LOedb96N4ytGxtN89YeHGRufR0qPjpYE29d3MtDfSEtzHfFIIJleWEiRyWRYSHsoBZ6v4TkuQvnU1NQSTcQQKBZmFzhz" +
            "cYL9J8c4f2UBN5tnoDvCtqUNPHTzUgoeDE2m+I/HR3ju8CS5nIdlGWxa0cADO1pZ1xujvz1Ca0uUfD6L50tybp7p+SyaCCZXhhbk" +
            "8DmORHqSvBQIPRh7NyYEV+YyfP6/Fzh/rYBhRWhtimFHo6Tz0FhnUBMPWH0lu/gNYtEqXX6lwJlSNqQq2YRL0zdZxqUVR4q2qdHU" +
            "NUCboWHIDLbI4xZyTMykmZwrcGnMQQglRFONUK0JRV0CurvbWLeim43rOli7vJH6ugQpV/Had32Di+OhZVcUpejihimuxbjmSm6L" +
            "uAHUoBLpJAQ4HnQ3G/zb73bzu1+4yvi8xmtuXcq3f/oK8USETDpLV3sdX/7MG7j/7mVkZhaCDjoaShglMpEK4R6h/SgEUAdyYdOy" +
            "sWM2aD4q7zAymeHoqXF+ufcyz7x0heNnJgBYsbSFN9y/ljfcv5YNa1spOD4nTl3h+ZdOc/rMGAqdVcvauXlHP1s299PYHtzjyebJ" +
            "h009GQqBhArEN5YpMGwDbBs8wezMApcGJzl6aoThsTS/8c7b6epMgPDJzC9w9MQoew5e5PylMSzTZv2qXnZu7qerM0ie/e7PTuE0" +
            "vo6P/OFvMzszSyIeoy4RwZMwt5BGycA5Nzc7h5PLgabhegE1JtBsSBKJOoTQmJ6axPUkeSd4wKIRC9vU0Y2gYeY4DpqmU1dXg6Hr" +
            "pFNp8oUCumFQcLKkTv4TS9ptGmthdnaeE6enOP7KMCNjs9TVR9ixtYebdvXR01mPYdcyOJzkh08cp6+jhiXdjXS12DTUWliWiSdF" +
            "GKRRQPkemmbieiA9ie/nkQriVhDomcs7DE/mOHVhmsHhWSbGFohYOv2dNaxeXk8iZjA+63Do9BzPHJrk9KU5fAlLOhJsWdnAjjV1" +
            "bFlRS2tLoGScT+bwVXCi+24wWXC9YDITsXQ0ofB98KWO50uyuTy5QrDCG2sNLl5L8fffm2R0VhGxFQVH8MG3buQ7TwzS1+Tzmd9o" +
            "4n2fnmBqXmLoqnSlpjg+FzeS+lYkTxWBqbDIdl3hClQBbGRpk8/Dr9kJsWZMI5Ap27pLY9QhSor9r4zwzceGMXJ5xW33raSlQWPv" +
            "4WG+/dPDfPE/IRGHZX31PHDnchIRHaW88uu7IcMhbCFJdR0WpqpXUWQJiutZF8Xrru/66Jqgu7cDtBNIFRh+RiYyvPbdX+PTf3Iv" +
            "v/fBm8inCxQ8H93QEMJAKR9DeERqTDAslBt02T3fD8EPXsDGC7PwWupsHrp3JQ+9Zj0y5zA0Ms/ew8M8vuci33/8OJ/90vM01sW4" +
            "fdcyHn1oPe971320NuhcujTOC3sv8f2fHOHL//kSXe21bFgXjBpXDPQSqY2C7+Jm8ziOh68g74LwfMgEp0mNrbF9XTvbt/aDq5HN" +
            "5knPJ4MHV9e4ZftSbrllFenZDMfPXOOlg5f4wlefxnVNevqauTaluHfbMnQUpqHjuS7Ts07YBdbwhcC2TObn5vn2f30PTTPwlcIw" +
            "bHTdIJ2c4e5776elpYXv/Nd3sewoBddFSh9D0zEMkze84SFqG+zSoksuJMMwzID3L6XEsqNML0gOHz7MyMgM07Mp2lpquXnnUt67" +
            "/Q46W+JoysEpOCTTEtILNNbp/J/37EJJj0LewfElqSyoXGCcV0LguT66AKeQIxaLE4loZHIaw+OzHLw0xrELc4xNZPAcn6UdCXas" +
            "62Lp/Stx8zkOnpzgy/8zyEvHZpiZd+hqibBpoJF3PbiEbasaaKo1MUTAy885kvlMIRAwOTKoLLVAo28YZdOWqUEqk8OXoGselqmR" +
            "LYQJUJrHk/tn+dqTC+Q8jWg00DOgHLRoN6jLSN9HynJ6YenBD7P+Si7QMDSmeCVQodUeVVnwU5WaXBTdlaz5QgPhcfKVV9Cj9XS3" +
            "NxCrq0PGEkQ7u+jsaKNp5hhKDmM4LtS19nP/AxvZsGWc+blZ5maTTEzOcuLcBMOTaZRW7EKalXrFRabORc6/ytjuGzGfSlbGMi46" +
            "cJwVI5AUYWxJQIKVEtvW8T3F7//Nkxw7N8u/fuK11DVGwAUnm0cIj1fOTPD5r+xj65oOdm7tZ+XKbprqE6B74Lq4rsDxJNL3KLiK" +
            "wkIOTeTRdEFve4wlb1rHO962FTfnc2logb2HLvH0C6f5w7/6CcmMR3d7PfffPsBr7lrOIw/vxjAMrgxOcPDwRf7jG8+TyTm0tzaw" +
            "aV03Wzd009vXihazoeDiOCEKSklcGZTMZDMoyvFegeVYkcx4yJSLhmLH5hXs3rWe6ekZDh+5wpMvXuH4uVk+tLwPgQpR5aK0UIq9" +
            "V8s0yeXyfP7vvxjMhnQToQfpR15qkMbWLtasWc0XPv95jNpWpOehlIdyHSLxBPc9eD91VHwfQiuLvwBNSOI19Ry/5HP1xEUeft0O" +
            "dmxdQldbAk1IctkCCwsZBIHOQguzH12pmJ1L4ftuGGtulqo5oQkMoaipj+J5kpHJBQ4dv8DxM5NcHV/Azbt0tdaycXUXb7ynBqGb" +
            "XBma4cWTs3z866cYGkmiGwZrljbw629Zz/aVMQbaI1h62EtBkA0rDN0KXJwoL6Dl6AJT14jHLTTdIu+4jE3mOXFpjpGxPDevryUe" +
            "04laBlHTJ1JvMkuWrzw+y8/3zaLpBpZpIP0yLt0TCZTv4fseoVo6nIhwvaOWcmVc+f/l5ycgcZUn6uXyvxwtF2DnDV1DuFnGptOM" +
            "j46CEFiWzWBvE1s3LSc9P49ugOEDiahOJBZjJmtyetjFc006u5byxtVr6GpR/Pzp4fBFypLST94wpf16qaJQpei8ReKHEti4dG0o" +
            "VhcBe70skyx+CIED0CASNfn6949w/vI8737LetYNtDHQm6Ct0WTLqmY+8Pat7Dt0hW985wUyOYeGujhdHY2sW93JhjXddHY2okei" +
            "4Lr4jo/rg+d7ZPMeKu+iiRyGYTLQE2fV8s289+0bKCzkOXlhgmf2DvLCwRF+8PgJ8vkCvR0N3Hrzau6+aQUP3LcN30lz/sIwB44O" +
            "84tnjmNZBsuWtLJtcx/r1/XT0FwPePjpDPlCIAlFVFh+VZAPL2WAJ3d9SXpmnmwui1PI0d6e4B2PbMBs8mlqaaVQcK7LtS/SdXK5" +
            "PL19fSxftYKp6Vks2w4cfZpgptBEPBbDMk2MWB2N9TXhYtTIZpKsWLGcxsZGHMcJ6MZUGLhC+lNgK5bcefsOtBVDdHTWohWSTI2l" +
            "0bWQgqzpIWpdItGrsEhKBhRgXYNYPErE1inkc1y4OMorp8c4cXaS4YkkuoINSxt4+KYu2lvrmZjLcfDMFF/+6TlOXZ4nX/BY0pFg" +
            "+6pGfv9tq1izopmmehulNFLz80ghmE6lyWYLmJaNaZoB9DQEpVimhSEE6UyBy2Mprk5mGJvJkVzI4XsQtU36uupoqg+8MMmsw5Xx" +
            "PMPTPk8dmOHouRxWxC6P80U5EKfSw68VpyyUU36L3X1VBH5UoOAqN9uSPFhwHd68HJtWjZu/d3c7nldgdCrPlTGHa1NZTp5KMzY8" +
            "hKsCFaxhGDAzMUzE7+W2NXE29nQxPuMwlfYZngpCH3WjHHBZekgXMeuqo5wrY5wqhUFlhWBJBBTGWZVR2Crg6RsWmmYVU4xLpS1h" +
            "uGY0FmXv4avsPXwJy9KwLJ0VS5q5bVsP99++il97z100tdXgZTJcuDjOvkOX+NnTx/jSt/ZSXxdjWW8za1e1s3FdL90d9STqoiA9" +
            "pKdwHInnCwqei0zlQXmYOmxa1cLWrd38kRknn/Y5eX6cF/efZ8/L5/k/jx9kfqFAd0cDu7f1c/uOZbz+4ZtwnDwXL43z3HNn+N4P" +
            "DhBNJFi7uoudm3tY1t+GFY3iOS6ZTA7XLaD8INfO9xXS11B6La6I4pgGMtKAFeshFm3m17a0EItZ5PJOKcREVFl3BY7jUldXS1d3" +
            "N8Mjk2HwiYfUNTwJtmUQsUx8KfGcQMRjGAaFgktf/xKisRiZdBIrhLKoRXHmnlR4qVliHdtx4x3MqnkycpqIs4Apk5gqhyYKGAYY" +
            "polmeCVFoKULErEomlDMp1xOX7jK4eNDXLg8gVdwaW2Ks7Inxm07lzAzOcfJS/P8+FvnuDySxDIES7sauGlLBx94dBUDHRbxiIGS" +
            "UPAknu8yvyDwfB+hNDQCtHk8pohEI1i2Tj6vMZ30OH15gvNDC4xMpMnlXUxD0FwXY3lHDau3tdDUVIdUknNX0/zghSkOn5nlyngW" +
            "x9NwnSAEMBozSolGVbw+tDBjUgfNQw8biZXz/gCFXgEAURU0aco8eHVjPOJ1cuDKicGCvRo9ptMSnae5PclWJ4NfSJMv5Dg55OB4" +
            "HkbERD313Anx3PMn0C1Bd0cj29d1sW5FJ5t3dOKT4XMFp8SuLzv9yuACGeZaqeqappJdG9BpIQimrIgNq4RceBURWQoDw6qvGCtU" +
            "eqbB9yXRmI7vC7rba/nI+7Zx/Nw4Lx4d5juPncL3FfU1UbZt6uGB2we46/aNvPddu8F1GBycYt+Ra+w7eIkf/+IYhinoaKtnzYo2" +
            "1qzoZNmSVmrrEoDEy2YoOAFeK5nxIZPBMBxM22Lb6ha2bWzl//zaLjLzGS5fneXI6Un2vzLC5776MjMLeRrr42xa18Oujcu45RaT" +
            "mYkpTl8Y4eUDZ9ANwZKeFjas7mL50g5MuxZlNmMkOhCRdgy7Gc1uJGIkqNFMEGYA60QhfZd8oYBhWwGtSBRVdqpqNNRYY7Np4zpe" +
            "fOlgeJcPIs6EYQUnoWmE5XexLR3ETS1fPoBt6mSraM+hOy2kGvmhbt+O1BBLbMLzFa4vcaWHIRw0P4lw5zDkLCZJhDsLzgwUFpib" +
            "nuTy0AynL00zt+DQVGvT0pxg3UALWUdw5VqSZ38+zNT8ZWxDsLKnjtfd2s/6pXUs6a2ltSGKpgtSqQy5gs9COo8vfQpOQNW1dBPL" +
            "UNimhfQcCsIktZDl7NUJzl5NMjS6QC7nUBeJ0Fpnc/fmdpZ01mIbism5PJfGc/zns1OcuTrE1Fwez1PUJzQ6Gmx2Lm/kqeM5xmYd" +
            "dD0QsWlhUEtlPBqAkE5pdOcWOZGiFFZcFYioRLXIvkyMVlW05OsyORdphBWCqAXCyZM1mxB6D8ryiCR8lrSZ1GizLPgXKRwdVka2" +
            "gLjnjpXs3trGk78c5OLgDD9+4jg/+tlxXGBgoJX6ugSDk1mEVRGUXsRa3UCvXKYCLtoRVUWpW+IIBBuCaWrMJT2yOUlXk8m5kQz5" +
            "fB47Yoca9QofQbjzFD/4y0PTHDw5zlf+5RHISxYWClwZmuDAkSEOHB/l3//zJT75zwVaGhNsWdPBtnWt7Ni4hLe8YQeaZTAxOsvR" +
            "kyMcPT3KM8+fI++4tDXXMbCkhVXLmlm1vJnmlgZ0zcB13MCTnndIZwohkUVi6gYDSztZv34V73mniZPJMjg8walzkxw+McQPfrKf" +
            "iakkkWgNG9f1ccedG+jtX8rh03nO57rpar2JaEsPQo9hmnZgEpESJQPqkFA+Snr4JVswGIaB43q4XkAATibn8DyvCrCJ59Da3IBU" +
            "finxSNPMYLMoBroIPdQCeEjPwzB0lg8sCdDgJS4jgI9hWAGeXUowJH4mFURvyWwQ90b4l4SF1FvB6kRqWvC6fQffTeNmJjl09ghX" +
            "J8+zeX0egyxHTo3wi/1XWZhLUZOIsG5FO+97ZDWr++vpb4sTi1ooX+FKSTqXY2J6Hi8MSlVaYL8VQiORMIhELQqOy+h4iouD81yb" +
            "SnFhcB7X8elrs1ja18Tuu5bSGJfYiTpGRlOcGMry5NErDE9kGJ8tYOga3c0Rdq+tZ2V/giWdUWptScIS/PvjcwxPzGHZeujqK9de" +
            "IlT5SaWIRCwaEnOkM1l6BuIks4LZlMTQyvbwxWaeygO98kpXCqGhPD5Xi5yAxaahoWkYuseBfYfIiyj1jY00NDTS3t6MHu2itmMt" +
            "8Qsm0h8Whi9JpZy6mr5Vt6k3Nq4Ro2MzWIZCFtKcuThCoq6e2dww0k8itAgiXDiyFAoaRjkVSeainFpSiYdmUXJr5eNfNED4JQNM" +
            "kGSTSs2X3YXF8IfKIIiwSRKJRvnq948SiVj866cewtJyrB+oZ9PqOj747u0gLabn8lwYnOHk+XH2nxjl+784hWFAf08jW9d2sGF5" +
            "C3ffshIzYZOcmObIyVEOnhjm2z+5Si5XoKk5wbb1Pawb6KCzJUZNbYLm+iie55MreDiFAqmUw0IyF4yKPJ+aiMltu9Zy710344lG" +
            "5nJxLo1H8fVaenq66evvZtfrIO9ANhvQbjShUF42cMxVMuBL9KUAsR6NRrl86Swf+7OP4shginD33a+hva0jdBoSxpzbzMwtYGkS" +
            "p1DAMCOgNIQqkM/ncV0fLYy+kr6P5+aJRuJ0d3WF4z+tJNoyDIv52QmuDZ5D6DqmYdDVuxoRYttE0Q9SiiyXgIOQAlksffU4Zt1y" +
            "7np4PfGIiZIuY+PTZLqG2HD3NGs7CzTH09jeGH52Arcwx3xyjLmkiaHZWLEYUklMW8PyPUw7CMDMFiTZXJaplODi0BBnryRRvqS1" +
            "xmBJR4Sb7++ioT5GLKozOuPyysUkp6/Mc23mElIq2uoi9LXHuHVjL53NJjVRjaipk/cIRrueix7x+cJPJ/nyE2kiEfM60lWll6KY" +
            "DGWZHp4XZF4Yuhak/1Z4ISubfKXKTVQ0AUXFuLBYcSsZNP8q6MFV4aEEVUZLg8X5a0muXptFaNDRWsv44Bk2rVuixoaHhS9IGcCZ" +
            "fC63w0llVCrriemkg6d0LKOW2rYIMdMlvZAKIJNShbmwZeVS0HAonsqilKIrSvrmaj5gOc1WlEYbxc3Ck4GQRxMByLGtxSAa0cnk" +
            "PCozKCsx0sV9LxqL8YVvHqK9o4G/+O3tzE1nEMIAXDRdEY9F2LGxl5u2dYNp4qTzjE0muXx1gbOXJvjGT46RTBdobkow0NvI6qVN" +
            "vO/N20jU2lw5c4xr12ZQYgI5O8WRQfjyT6dY2lfLquUtrFvZQ0dXN5pZA2YDJNrQI53o0SZcrY6siqA0i0iLwY4BHV2TuK5LOrlA" +
            "UgYIML0UsRWU8pWVTmV1VbxG6YbF3MQFGtRpYjWNTDkz3H/nRnbdfA+u56NpehjhrZhfSPGaB+/GNAwidoD+yhcKJOqbWcg4/Oe3" +
            "voJpmIGl1vUxDYPGpkbyjlPagFESOxLj1OGnePL7n6OhsRlN83jTBz9PW88anHy2XAYrKoCwepUXBBFUTIWMg5MNxsKJmhg7t24M" +
            "eAKeYlxKpJtDs5Jo/hzKmUErTGK4E4jMOG4uS3JumqFrM5wfTjI5L/nNN/XTXCvQVIHmVRa71zaRTFvk8pLpBYf9F7NMpjKksi61" +
            "MZOuJptbtnXR1qDRXKPTlLBIZVxSuWBK4/hQ8BQ5xyWTk7Q3WXz3uSm+/PMZIlGr/LhWgm8qskuUlFiWwULaACmJmALPC7wQSgNR" +
            "wfa7jruGqErVUkXHZPEzLaKWoMpDUJLbSYmuG2zcsoWepRkWZieZm5sjl80ydPkKZ85cUXM5TZiGOGNYBtrR4+f56jfmaW9rpK6+" +
            "lrraJpSuMZ/RaGyoY2l3La9cSIEmkL6sWBRlOyOVuGtV0bio6GwG+55WRQZSpf8G15XMpzz6Ww2QBTQjSjwWIZlOBqYYrg9KFBVm" +
            "qmjU5i//7hf0tUd5zzvWsTCRQTPM0CDjUSi44YaVQ9cEbQ0xetvi3Lm7D5RGKpVjZGyGodEkJ85P8NyBAkLTuXeDz8qlDRRciXTz" +
            "6IbijY/czfBcgjHa6KzdQc/S9RhWLWgWSgToKE1JkC6G7yMoILw8OU9UIKAC958hyuTX64JBVHGjLcpAQegCQ4cL584idJuOzhYM" +
            "3WNqYpiFrMTJp4PPSwUNRV3X2bZ9C7oeoMEDYq1kIZUh68ywcs1qTF2EKjuJ78tSkm7AqFdIX1FwXAqZaTo7Wujo6GRufoqRqxfo" +
            "6NtQUZFR5W9XFSdUcUwlwj5G0Vfiuh6u45ZjxRVohoYymxBaO4YWgFh838HNLeAXZpm8cpnzY+cpNEyxdlkK27oMStDcYFMT1zl6" +
            "Ls2XfjZKa71JS71JX1ucXRujdLXWETM0CrksOdcnn3eRrs/kXBZPCvJucO2K2CboCkMqmmp0XjqR4l/+ewLL1oNDMHRolspzqiGo" +
            "nueRqKnF19pBeTTWW8wkXRxXEYuIqo5eiaNRytgUpVO8HAAqKuy/2g1DeQJYbpB2FTM18p5BLtJLrKeH5r4sDVYe05/l7OURnj2y" +
            "gC9dzZAKAwSzM9NcvjxMKg1ZF+yIRX19gnUrWsllkhimEUYrq+ohYGWWfTjmKHUiqTAPVYynio4yQXmSUHyQM3mI2oGyb3y2BsOI" +
            "oNQcoN+g47mYngumZfGhP/s5NYkIb3zdGpxMjnzeQ6AFVYQwgsRbpci7irynUDIfSoc1+rqbWdrbhI9BMi25OpZEy50lnc3h+wLp" +
            "5LEblnHf6/+ZeCyBrkOu4AfASqUQfr6Etlbh2IbSfFaU7nZFt2QxsIMKzFpp8lEKX6EKux24/nwOHz7CS0fGaGluoqc9QTY5Edi2" +
            "y2OYIGtBKQq5XMWpHD7UMoBYZrNZjFJFRYWSs+J0EwKnkCOfHKOvo5bpZJrnXrqI3XSG3XfpOHnB4sy4qrtrpcdFVOhAKuLAS6+r" +
            "+OvKRyk/TGsKNkzdSoBZy8DWATbf+hCa0Milp/CPfBDHWQhkub5LxNJ55J4ulrTHqLEErhsEuOTzedIySMpxXYFQHpZtIj2n9Ln6" +
            "AvKuj6n7NNZGePKlCT73g9EAAKuJqiZc2eMiqhajlBCzoZCbBAStdUYQWxYyEqUqe32LEl9RcZJTof0XiOrUbVH5d8uJM6rCDuy4" +
            "HnNDh4jV1JJo7sY36vFrl9DRupW7V85xduIZTg4OGobnM7Wkr5PP/NVbmJmZY2x0mMmZeYauzgXIIydJT3stQmUCBd0iCmlgBQ7L" +
            "/wo3UzUrVF1HNRElKnCZFIRUzKZd+tojQcpvbo62lgSDQz5Y5dK/MnOARbHTum7guj6P/vr3+MDbN/NXv38X7W01zM8kg6jnkBWo" +
            "lIeum8HuqgdKQanAcwWer8jm82QyBfKOxFBgSBncnYWOptu4nmR+bq6UYlESQIU8PK0YyyXVIrVkMT1Zlq8/FX17WdHlLUZtSyUr" +
            "ItcUuq6TSqbYsSbGhu7t1NbEyaRTFDLTgahFq8BJhblRWsUoqVhGGrpeCgspbs5VDV1VvlNqmh4gw/w08USE5uYYPS3rSLSB47jB" +
            "qKviPVb6QSTBXFoUDwehhZ2jagRWuXlcPjy08EokS+lSXsAbLBRYKChAR3kuMcNAUyK8H0vyBZ9CQZDLF7DNOEozyeUcInZw2lqW" +
            "gScVhm4idB3P0wMIi2ViSA/L0JieK/DVx67xg1+OY5gGhqFXjKzFjVT8ZYCnVDTWRcgm5wCftnqDyXk3WEOIcOKiVTX/VOirKR6f" +
            "RZgqqtomHO4iFUlB5Q1DhVFjY3M+P9w7R3PtAmu6J+ltq8XKNDDv9dLUuQSlmQBTBnBgbi517/HBgspkLa6MxvEc6FrezrqtCZYv" +
            "a+MnP96D715BM6yqMdOimNcqH3A5Ar7cyAquD5StjTfwFUzO+6zoCh5SJz9GLBGaJasaLKqCKiiqyCgBKFPD1Ez+/duHePKFC3zs" +
            "/9zNu964HuUJUpl8wHHX9FICTZBEFJy4lmXh5/MQ8u3mF3KYuotthtFhuhaETuh6OLKsKHHDL0AChgiaQH6xQ6uJMHuvnJYTmiNL" +
            "7H1FEGOtAL3Ei6NksxUEdB1N10gtTOMXZmlvrcOyTFzHIZ+ZQrp5NKGXDSRaRUzpogASXdPQNYEnVUXZXq5Yis3d4saKn8XSciRi" +
            "EZoboni1zcwX5vGcDGgWUnoVIq8gnaiIQVQy4DLqml7at2VJ3yHCNKMAeiEDckgoDddKm6gsxrALEabHhFw0YWCaOsoP+aPhKDPn" +
            "eCgVhNkKI4ptSRwP8J3wnq1QKlhblmWTy7tEbaiJmhw4neLT3xzk6mQOy7arwJxUGNtuNIkL1rOPGa1lPhU0ZOsTgtNXZemgLPd1" +
            "yhqaYE3I8D1WUILKT1FJNVjEty0S3iBQuJ6ks9Gmq8ViZDLNyWsFXhmcIWbO0tFwmYHeoyo9k0EXHDCEIGLoilvXR5ied4jqFsfO" +
            "pbhwdR7HnebgsWuIvIumV8gSS+k1slQ2iopyV8mia6lS3aSqypVStHFJORg8jeNzkqilA4qJaUVNogEo8vRU1aYiq4aN1XRiIQTR" +
            "WIzBkQy/+pH/5sdPneZTH7mTFSs6yKYcPD+Al/ieF4YvBljviYkkkahONGrjeBq27SOcoFNeHHlqRdmt77M4BpGKnMSAiivDu3vw" +
            "RUdtPfg9N3jQA+hHULblXUXeCWSipiGJ2TpCI5Quh6/X90GzmZ4YRFMF4rF6LBPcuhhTqSTp1Bzx2hYUfvmKdV2QbOUvFqcLclFk" +
            "d5lUG2xgOtnkDDW2pKk+TiJm4HhxkvkM6flx7LpupOeihVkNuibQhYYURghWVRi6BpZBxATHccLw1OC9G2aQ8pRzXTxflHDiEU1D" +
            "02Rgg65k5lckDRm6hpBBCIdQQZqR0BWmaZKIWiQiFgVfkE5CzJIkc0G1p4SBkhLX94iYGk21NrMLGT7/3XEe3zeL5ysiERupREVp" +
            "XgntvD74tbwBKhrqjEAKrUWoSehMzrrl4b+ovgIU78DFiY+6LhlSVcfMK1HxFRZ/QFhrSZf61h6Wb1jFitwMfm6akckZhsbSXBxX" +
            "DE3Pkcz4aBoRQxNMjU3O8+l//JHo6mimLm6xc1ULjU0NWHYMO2az/8B5kIcR1zn/yuKeqqW1KPe+GgsuSj7IUAQYGiCCa8DwtIcd" +
            "0aiJG0zOZNm5uf+Gp9cNnYhVCzsQqti2icDkx0+cZf/BQT764Tt59xs2Y1gaiaiB0HyyC3kMTceyTb70P/u5eGmSeDyCacdJ+4I3" +
            "7CjQmDCQXihp9Vx8zysRjqRU5WugUjTWJ/j2f/2Ib33tX2hvqcUPnYEairFZl7/4+KfYunkDuXwe27Zx8jne/+u/heHPYhiBgs02" +
            "Da5OZPjTP/8bHrj7ZqbSgdXY1hXxiM6l9DXiEY14JAgVibRYHDx+mpOnznP7HV1kMk7YUKsYEVUYTMoNWkqy1Ooo6uoU4lgswmOH" +
            "zzB6foL3b1pONpdD0xWGmsfNjdO2ZDNeIYPnB1e7luYG/uenP+W7X/tXWhsjuL4kGjHxXQejtp/f++if4SsHXQjqamv45bPP8e2v" +
            "f5HOlhiu64V5iBrXRuf+f9z9dZwc15n2D39PYeMwj5gssCzJMjNj7Dh2mBkcfp7dZDe0u9lnIZxssmEndhxa24njmClmyRazNNII" +
            "RiMNc3MXnPePqu6u6h4l2d088Hv1+SiRNaOe7qo659z3dV/A9be+nVfddBOZTLqMaZTAREXxTlinLKLx3IrSGcmho1OMDowjXYeT" +
            "YwUaE1HeduN8cgVJvuiga2BoAhSDQsHi+Z1T/PzhY+w/nkc3dExDlKuOWbl3AX5LMKvPu94KjQ0xenqHqEuaxCLe+FEppSdVJT+L" +
            "gLFHJTlLVHw1y3R4b62VPQECVUKJsKEpgvqo9ASqRgdmoot5zTlWrJqiOD3IycEx8ezODI4rRzXXFVuLRYcNm3rE2NQBsnlIRqCt" +
            "ERriJmaijnhcp6k+wljWC/AIXoDqvHvvJiihixZER4XwQgA8D3MRSJGRqJpgdNrG1AWdLREGBkdJXrzEGyUFzFLkLKlEQWaBCABv" +
            "Unq7ohmJ4uDyP/7pKb7xky00N2p0tSZYtqiVt9+0DFe6qHqUq64+gwvOLzA2PMax46PsPTqFVTRQVR3L8TMKpYOumQhFxfFLsYip" +
            "Y+rguBDVYGg8w9nth3jPTe2MZzxPxWTU5X98Z4C+EyOsX2eTSc9QyDpMTaY4engP33qPoKHOIG/bNMUlf/X9Ue67525k+hBDo5P0" +
            "9x1hJm2hqSpKrpdF7TamLmloiDE0luWO+3bQveYg11x7JZl0rTFjOVJCBFKdw6TyymkS4HB4wiKN/r6j/PqhHm674WzmdtQxNZNC" +
            "SpfnH/kZkw/8Acu2qW+oY97cTtpb6njuD6+wtrOfj72micmsSiymMTGR5vO/SjM2NoqhSCKRGEKo9A9O0m0e5p9f1854xrt39XH4" +
            "+x8e5sTQNPXNrSiajqF5KdKFooVlOx6OIWwvVst/THRdMDqZY9/hcVYvSDKvs56uTo2GuEn/SBHbLmIVbR7bPM7ItMPoVJGhsTwn" +
            "x4q01KnejF+KsuYBGYwzE6FDTQTSsYORXULRqEvGGRhO0dmsggJDUzaqElgP/okuAjhQJS1ZCXBrfHxIuhVPTUVUHbIV1q1uqBTT" +
            "IygTGboamsnJViaKERrmnsH8leczZ3JAPLP7PlzpbtUQyJkM7ls/ep2Y191K77FhJibSZFJpxsan6BtIcVpbM8lEmtG049WrVGKg" +
            "S7ugrEJ+KydJZSQoRCUuKqwa9E5QTUjGpopkcjZzWnWe3z2Di0MkGvVK3wBcVOnBggzBcDZtMHDSdhSSCQ3DgL7+Gfr6C2wDePoQ" +
            "g6N5vvtP1zI9mWVwNEc671JARUSStHeY6EYKx7K926HqOLZL3+F95PMpDNPAsW0O9x4mn7ewbBvFTbHxhW1csaiVSDxC1PX8CGJx" +
            "iMXj/Oan/4vDL3+PQj6PtLOMT+WxCikSsUaiURXV0YhGHRKJODs3PYY59SyKqhGPG2h4Ip+iJXnqcIHfPt7D+9+8np8+cISJ6SLD" +
            "Qycq85IgqTyQ1BxUZ5Xtu8ouTZURXQhbcR2GTx5nJm3zTz/YwDuvX8gjzx4gk7eIGNDYsJ+2hgRyCo4O2hyyLA7vc1h2ToxYTKWA" +
            "gWkIzJjJzOQwv/7G+6lLamhanERM8NyOGVbNSaKbAsM2vGSnuKCxuYHt25/n198doSDjmPEWoqbCvHlzMMwIqXQOMxJluVNEVVVs" +
            "xxtlem1AhKzlbdzNcRMzGkGLKNRr8I27+3lg42SJLulp+utN4lGN8ZSNrgVCb8XsbD1RRWkvHYKu65BIRIiYGqnpNGctSTCVdZlI" +
            "OahqrQS+WkRXo5MPqgNF4N7KIFekchBHDYX9x/P09Odpb5qiu2mAlsYYRmKUSNMy0kIjnXNcIZCaEOxO5+XUoQHRNGdhm0y0RETf" +
            "9BBqQyMNsQ7MVpvm5ijxHUMIrNKeVKaHlvn8wdFfeGpZ+aBVegEZEEAoQqBqCjMZi4GJIou6ovxhywyGLmhtjnNycMozJCnvvKWL" +
            "4QYw9LAUuRyo7FcLtiOoi7oIxcuHl3gU2l/9bheaqnLXV15Ne0sRy7LI5ho5MTjDgcNTxCJ5FGGhSJtoROf48An+9h9uJJWaQdF0" +
            "YhEdQ/PCOsYnMlhWnolCIzeuWoorFY+Z54L0DR3HRk+S6cxTF4+hmYJ8wZsBF2yLiC1wHAXHdnAci2QiyZw5rZgRk0RMJRHVaW2O" +
            "0d6SxDQVxsam+Ltvv8TTG04gBBw82FsxjhBhIxYZcJERAdOJ8khKSALITHkkIBSFfD7PsePHEULwzEuHyc1M85n3n0NHewOOUJnJ" +
            "ukynC8zMZJmayZNKF4gcG8NyHH827eJY0oteR2LqRRqSCraVIjszRWqqgLagARfhxYwJcKRBsj7Jjode4tjOx7EciMXw2h5dRaAw" +
            "nSqiGSZ3fWYBHS0mFL0qrL1R5dyV9axYUE/CkDQ2GOi6hqm6fPnuPh7YOEYs4cXGSamRz9u01qtYUgXhBJKuqtOua9uA6nm8Zbl0" +
            "dsRQFAfbyrGoq4WxSYeZrCRqKGWjj6pWPjQS9Mtpb1okwiBOjU24JDBhkyQjcOVZXQyO5+npn2Tf8SniZpbT+mZYN9gnLdcQ+aKc" +
            "lJLdmhCi6CCLSTPDtRckGB52OfO0OYxN5plJFRkcyRBPxmmsjyBkLjSTFOVyRYYVTq5EKoJT5JyU6Y1CBHPQ/ZPIlgyOFlkxLwo4" +
            "TExadLY3crx/FNPQKhcvMHWQAeBFBpSIMqBZEEKSzknWLq9jf9+Ix1oXHgIeS0S4+zdbKRYs7viXaykULLJ5F03XaWmK4cg6hkt8" +
            "AgE52+RVV55G0bJJpS2KRRvbdplM5dHNLNMzWWbGffdXFYTilicfQggmJ3Mc65skFs0igUzBO5V1zffK93tZRVWpi+t0tsTRTYN4" +
            "RCUa8bLlHcfC0OMsmNPI8RPT5cvR23uIyekMiqrUpMsG74eUEsu2KVqedkAtk00q5YKC8EAlRWF8cpLhgZNemSu9LL71Z3SQKypM" +
            "p/KYmkMiCgLda6dUl3hcRdNUdMNAURwEtr8hK1i2zdBwhlTGZnwyy/iUQyxioOgmCNuPgfeSqDXdJBIXNJoKLc0RkjGdqCGI6BCN" +
            "auiawvFRwXjG9t17vOy9rpYIuupiu16MV1uD1vLU/QAAp65JREFUw1d/eZR7nh7GNDVsy4ugLyUSzeuOsvtw0T/iYPZCqkTMkuHn" +
            "rCy0UnAdh9aWJCNjWUCwdI7JiZECji0RZokBG24dyhtCeVeoBOiWqeCSyjg4CAD6lVwpBq+xIUbrkrNpnm8xf/EYJwdGGRoeY2im" +
            "yEOb89h2GsuWRaCoua47rakcfPzp7R35mQE3ETXVpuYk9ck4dTGTs5fE6Zhfz5OPGuA6ZSJE8EEKpZgGnE2CCGUwxFCgBHHEwGt4" +
            "D96RIYtbLqkDBEf7Juie0wFb9vuGF06ZRBJEX6us0UPJKV70GEzPFDENl4akTibvjakUvODLWDzKfzy0A8cpcudXX03RKgAq0YjB" +
            "yGQjY5MRJmcsCkUbQ1NpatCImCqGrhMxdSK6StGymJjOkc1kuP+FaXKW64/xvBZAKJ6fX6HgYLs22ZzEcgRjMzaWpaAqJrrqgJRE" +
            "NEHUEAxO5ihYRZqak8zpaKChPko0oqGqAl0XDAyOMjWT968NnOjvZ2R0lM7OLmyrWDamCCL8tuOgaSqRaJxINOvJkF0X1TcjQQSI" +
            "iNJFUXVOnjjJ+NgoihC4isrQRI6xyQKtrfWYpk6L68Vjp7NZTmqSURwMTUEzDSKRKLqWRnGLKIpGvuCw+8AEjUmNQq5ItmBTyGtY" +
            "joqqR9D1LLZtoysuRUdh2ZJWrlrp0lxvkEh4cXHFoqebEJrCTA6e3ZEjm3eJmJCM68xp1WlrVIgn4qgUieiC793fx6+fHiIai+C4" +
            "PidDEbgI6pImLS0mk9uy+DhjVZlemmTJ0GlfXe0KfwTY1dnMicEpQGV+u8aWnmwgNLfsj1vhsIQk9iWsRvGToAOtrhI4fAnnCArh" +
            "aTqSpkXSOcqw3YqMtTNvWRfnnidoMmbY3XPMfXpjv5ovchCY1vzXGZpO5+g50M/UdJGZrMvINFgOJCLQ1BBh4YIONF0EHEgqm5cM" +
            "OQIp5ajoyunuehbI1TnCkoAvmr+7qgqHBm2akgrNDTq9Rwa5/qp1PnknuLhFVdnq560xu1ZSALYNwxMW3R1R9h2x0DT/PSCwbZdI" +
            "NMJ9j+5DUTV+8M+vol01KRQdYhGVhqSBrim4rkHEUInFDGKmRjSqofrza8sWCFxaGwyWL5Lc/fgJHn7Rez+apmDZDscHitx09TIW" +
            "z0kyNpVncHiSgpMmUxR84rsTpDNZCkUP3BpNKTQnijz45DSxaIT25jhzOhtpa22gq6uBxXMTvLjxCGNTBcxoDKRkcnKSwZMnmD9v" +
            "PpaffFShHnkXvLkxycDQGNu27WZkfIblK06jo6OVqcmZgOVbpafUNZ2J8VFs28IwIwghGJsssHXvKK+6LEnfiVGmpi1ODkxydGCC" +
            "/qEMo5N5Tk5IDhw1eeKlEQqFAlK6JOIRYqZkxfwWWhsMIhETXbE5MmTz4q4cH/xynlSmSKFoETEEI2mDlYtMutshZpok4xEsu0DB" +
            "jqCpDghBPGZjai4zaQtFqMSigkRMQ1F1oqbAsSU/f2KEXz0xjBkxPHVpuTUEqyjp6o6QLyoUCran769+zoM+vAHWn2eSE+C7+P/b" +
            "0dbEMy/spaVRp6leofdkEaHKciRYJTPTN1gRSgXSkpWWo9JiuAif/BMs7Uo24MInVsRMBVN12L97H3XJBHXNbUijCUt2E+9ay1WL" +
            "17Dr8G+wenqHhBBS804Euae1rfn1X/2n18j0dJapqSmmp1JMpG0c20IIleNjRR56vh+UsPGHDHr/1WQA1jYA0icKBG2MlEBboRsK" +
            "vQM2Rdtm+fwImw+OkkiYRKIRH3EPMiX94BERlFCGjRXLP9/vZcenYenCOvYcHPXkzYGWwfMejHHPQ/s41j/Nx995Nuetm0tEkyDS" +
            "xGIGqqJi6BrRiEEsbhA1FRTh4roORcsmFlFJZx0uXtvK3DaDkbF0OZRUCsG1F0ZZvrCBrrYE0ahOOpVmZDzDxIzLiZEMR09MMzGZ" +
            "QwrBIiGoM20ihkRIl2IxzaGjMxw/fhx7i7epnDgxSTxm4qo6hWwO13UYGhjANBTSadc3TfXukWM7JJIJfv6L+/nnL3+b/v5jCEWj" +
            "o6OLd73jzdx8y01kc16bJ92SKs0lYhqMDg34BBQXTTeJRuE3v9/Eth09DE9kcVFxpUfSKdreRGdJp8ZUzsumT8QiNNSZLJ5bz6LO" +
            "CN3NGoam4EiPE7BqkcvpAxlOjGSZ1LxgUEXAmsWCrmZJLGrSVB+jLmlgaHEKtkM+V8DxN5V4JMJ0wsayHHTVpr4uTtRQ2bx/irsf" +
            "PMq+IynMiB7otUVZk+dYNnO7DU6OFmcZLVf6ayFmCeOoMutwXIlhmiSSMY4dH+PsFTGyBZcjJ4uYulK27Aj1+gGnn3JbEdAFCJ/Q" +
            "hVvhopSrbOkRp4TvKmSoXgT7ywcKuBRY1JFixbyTJIq9HE/tJ9G+VA6PzwDskYDmL9p9A8NZtvZIYRp1HOorMp0CQ4doRKArKlKM" +
            "EDEVcrYMiT1CumQRngyE6JGydNGDfbvij6QqXHhdkYxMWPQN51m7KMZLOwewHZuOtgb6ToxjGlr530NtVJmsFtUETjNdF/SdLHDO" +
            "2g4Mc9SP5AoSeASuC9G4yaadJ3nLJ/u5+Ow5vPcNa7lg/TwQBjPpPJoiPDedqOGPpWxcx0bXVKSr4AqLOlsypy1GXRRc3w9OKILG" +
            "+ijRiI4rIV+wkEIhFjVxpYOhC9qbIiAUGuoMGpIRIrokGQUXk3ReMDYxQyqTZnwyR66Q58DxLEUnj2PluOyKK9mxfTN79+4B8YYy" +
            "zuL6i7+uLsnPfvYrPnT7XxOvqyMiFJAuI8NDfP4znyWXz/HWt72F6ekpzyTEP2wUReXI4UO0d3Qzf9ESNr/8EqapM5F1WZGIsrKl" +
            "kabGCG3N9bQ0xlGEQ7FQxLY8KezkTIHRiQKK6lWTiYiGUBWkItBUgWFGcchTX69juRFamgykr/WPGp4iNBaNYUZ0FC2CYuhEDOlr" +
            "MyxUBeIxz00qGVMRWoztB2f47VMn2HEwjZQQiRq4spYQ5bqgqoKOZpOtu8fRdNXjpAgZer6CJiuiarwddEkq5ossnN+OgkIxn2HN" +
            "shb6R2ymUjbRiBKulgPIQqniqNDACWFbpQlAuRIpfZaQTFYgsFi4qJtF0uHosQEGx/OMpYo0Jgu0103T0nBcpKdSAPuQoPkf4HAq" +
            "nbVz6T51zqJObAtGxkEzDKZTeWZygo7OJrqaTA4NuX6iKYF5uwzNScu8HSFDM89ygGjYByFAJvKXq+2yuzfHWcuSgOTk4CTz5rZx" +
            "rG8YIfRylLKsJmCcwqOw9DVNU0ilLFIZSVerSd9ApryhBENLXVcSjXq05xc2n+CFzSe46uIFfPI9F3Pe2k6EtNB1Dd2Iev9eccC2" +
            "sS2XQsFmeiZDMqpQF9dIZ6M4to3leDl4iZhJY0McTfNupm2paKqKqlmoKmiqRzeOmBqGrlIXFzQ36tTVJTCjcRQ6cWyLbDaPqliY" +
            "RpRnNr1IW2sLP/npnWx8+WXu/809FC238gBLF8PQSaVSfONb3yViKiSbWmi87XbcQp7Re/+NeDzKz372C665/loSsZg3dvXl1qlM" +
            "lqGhIf72i9+ko7OT97/lBmZSaW64Yg0fe9NKcgWJYeqomo7tKKRm0kzOZJlO22QyRQzDpb7exTQ06uujRKMGhgaa4mLoKgoKuqZh" +
            "2Z5JpyJcFDzwzlAVmup0WpuSRCIqkajhY0gKCRMKhTyOK7AtGyfqsOdIinufHePF7aNIF0xTK1ejSqh09xes7dLdGUVoOhOTRSIR" +
            "tRJdF9DdlBZf+HgRIbhJUQWua7NgYTuDg6MArFkcZ1/vDK5doTMHMwHLz2woTitMCgqqKcNTiVCyCABxE+qa52LEm2jqmIebG2Fo" +
            "aIDe/jRHBhRiEUtJZR0bOOz5bnkvdtS23ew3vvNYnYMiFVUR9XGoj0dJZV0i0STNTSZNSRUGncq4TdbO32vMCqmQUMqCECHLiahy" +
            "FrNgFNh11OLWi6Ik4jH2HRxi/eo5PP/ijqpvrqrGAj6ENZUaFUXaiaFpVixNcqzfCxipaJIqQiPX/3fRaARXSp564SjPbjzOxWfP" +
            "pS6u+/x5QXNTjHjCwLFcFKEwv9PrxXMFF4lCS0ME23VwXUjGNJbMb6FoSeqTBpGIl2rjOAr5vOXN94u2556LgqFBxPDAvkLRplBM" +
            "45SZiA4drUmm0l4Wwic/9Vm6utt4/tln6DmwH9dxUPy4bSkhEY3Q23uY0Yk0EVWj8dXvpfHaN2M5UCwUmfzlvzI1neLo4WOsX7+W" +
            "bDaLUDx+fj6X41DPXja++Ac+8j8/zxve8QF+9O2vMD6ZQ0WSyTlkiwKEp7K0bc+IJBFViRg6EVPgygjRSIRkXZxIRMe1C1hFC01V" +
            "KOQdL8JdFijaFoWCjakJcjmb8ZkiMVOjqVmSK9i+PZeFoggmJnNMpovkCw6aqjA+mWPLgSlsyy2X+7IGrKpMnVRF4NqwcmmSI/1e" +
            "lgKoNWnWFUZkUNBWOwIsPW+L5jWxeccxItEE3c0Kdz+cBbXKMi88aa3Q5ANHmRtwBg6F7ZzCGVAgSURVDh06Sn2bTVdXB4mGbk7v" +
            "XszyZcfpOXhUHurPiXxRZoGj+JoVBUE2lXWPzFnVsvay8zpk0RZiajpLtigZHSswNJrC0HW65zTh7j+BpmsVDzMZDv8NQiYVzXNl" +
            "VFfWO7uyNl3AL4FUHXpOWiiK5IwlCbYd7OeaS5ZgmFFff+C3FFTRgyWn3Iy81xYYhsb+3mluurIFXVfLi7+caxC49SWuPhIPg3Ak" +
            "z2zsqxIlncqgUZTVXp6WwbP9rk9EMQyVlgaduqRGR1sD9ckYyaiKaQpamqI0N9XR3Z6kMWHS0lJH1DAxdc//H+kgpYZjS4xonG27" +
            "jrH6zPP50Ic+yLMvbOZHP/guHR0dpGamiUTjWJaFlBLH8UM9NR1H0bBVlaLPpNPrG1AUHU030TQNV7pelp3rWYvPTE+Rmp7mt7/+" +
            "CZdffR3veO/tPP3E42zZdZJ44hLaDYlQdaQrcBxJLp9nKp1HdQWTkynGpvKMT+XIFqbJFSRT03nGJ7PMZGzGp4pMTOeZTheYThUo" +
            "FB1/VAi25fiKUbUKb7f8/1bDu7/QMEyViKb65b6o6NQQoYyK0uJVNUFHq8KDT6VQdV9EVcKkRKW0LhvYlhZiFSEIKXFcMCMR6hIm" +
            "+w8MsHppDF1x6OkvoOtBsl6l3Pfs4P0+LThqrFZnBisGUS299taVprpEdOg5MoB1eJAVi9rpnjufJUsXsWz9ClasmZT3//5Z8UrP" +
            "0SMgsgKpaBIUgbAsR+6QRnLt6153rWsXFSVXyJPNZcjlirg2tLQmuPf+zQjZ5+vU3UqmmRDVk7dyvx/ETUqIv5Cz0KACpCBDFQyO" +
            "2hwbLnLByjgbdg6TzxXp7mri2PExIoYWwGQDfZLw5taKqJzqQQtyKSWaJpiadEilCszv0jlywsIwCEhYgyNNv5oQFVpoNBYJ7MQy" +
            "4G9IGYgpTSekS8At1rsKmbxNOmczMp7xL8i4/3UrcCEUTFMlYmjE4hFaGz3xTWOdRn3CpL0ljqLA3PZG9h2Z4ds/vZuIrvGVf/ki" +
            "llVkenqK/pODLF26zH/fCrl8nsWLFjCns40Dk6NM3f99iCbQTJPpB35IwXXoaGpk0eIFWL7VuJSem+7gwAkyGW809/Mff4fv/Ohu" +
            "PvWZf+QfP/V2vnn3DqayksnpLDMzRdLZImNTOY/RmS0yOZMnX7DJF+zaMFlP8gOK59WgiADyLgWarpUVhWXJOIA0yrwRAkKzEjkt" +
            "5FxdojOLkg+fLG8wxaLD3C6DogUTkxbRqFpZh+V7KUMof7lKDEjQS+PEQsFmyaIWCvkchXyai1e3cHzEZnTSJRZTA+tfVpHo/Dm1" +
            "DHAByqO+IMcm6P8fJg/hCoQssqArwbzmJAf7ZxgbG+TY8QH6+o6SPmsVa9atc8fSEcVy2YHAkhJNo7LPbes5PPbO57fnSMRj9J2Y" +
            "Zv/hIRSheN7xRp72pgba61VG814/W8P1D2r+S2/WlWVAqUQYQlRGKNXCCs/UUODaDtsO5ThvVRyAvhOTrF4+j6NHBxCKgXSdEBgT" +
            "VOJJajbIgGLZk+Ye7rdYe3qS3r5xFEUNxIkR0qMTarFK7sYB9JaQ1b1/0wS41bWIf+Ko3mvquhkuL6VOkD3tuC6ZvCSVzTA4lPFN" +
            "QuzAe9QAm7e954Nce80l3PHju3nisYeJJ+qYmZnh6JGjLF++EinzXqy365Csr+NjH34P73nfR1GGB3G+82lcKSjaBbKZDG976xtp" +
            "qK/3GI6KguO4CKFy9MgR8vksdQ1NvPj8H/jl3Xfx5nd9kEtveCuf/NK/AzEgW1UF6aAIX+noyaxLASYExltlDztZWVzBElwGVbeu" +
            "pKqurwiXQiW7DC3YkkI16FqkKALHhjNXJ+nty83iyiUCIqkgbChDrlcVeb7AdWxWnDaHY/1TgML5q+I8uz1d5vsH7C8CHP9grFeJ" +
            "aS9CgiBRQ6UL+sT47QIQU22ijXPQu+dxYccJ7NRJdvROs//EEMMDg+zato2Dx3II2OavWf8o9/5jx+RUmr4DW5X06D6icox6NU2z" +
            "MUOTPoFRHCQiCnQ2R/xeqfImS6NJ6XosNu/v3BB3vzIZKMkd3VCTLgPcZgkomsqL+3J0tmq0t8TZsus4ixd1V+yQgi7EVQnlVbkJ" +
            "oevsSoFhKhw8nCUe06mv03Gc2bTdQZQxIActG4CU/1j+a8X/PkV4UYHlMi7keFPx+ZM+d8F1vZvv+hHsUuD5DqgqhqETjelEYwbR" +
            "WJRIJEo8kcAwFFatWsXf/cMX6T08yL/+0995xCY/xGNk6CSxqCdWEgI0VWN6KsXr33ALP7nj28yZP5+CBMu1aW3r4Atf/CKvevWr" +
            "mJmZ8Reqt2qiEYPBwRNlVpqmKvz4u19n357dvOsDH+X0NWeiGxbxRJJIJEokGiMaixGN6URMDV1TvdwCRUEicPzP6Tjeiez6p32Q" +
            "SFZKOSpdS6GIsl5e+JVAMA3Ju7ZKYEYvytKnsqdBkDQmPLpwMqnT1KCye/8Mhq/8CyXxlDcEN2xIScWkMwgEKqrCksXz2LzzBN3t" +
            "cbpbVF7ck0FoIrRZiMC/LT8biDK4TohUFByxy9l8wJGu5w+QiGq0mTOYSpYJfRGZ+rNZtfp0Xn1+K2csjjI0Pq2MTeWQsMN/ZVej" +
            "clbtt6UY+8V9r7RoAlm0EY5byevL5eCMlXXMnVvP9qOjSNUIdc4E7IpDJ69SWfjlOaoMkCgCHIBKlSAwDMm+vgLpnMvl6xr49VND" +
            "aIZJS0sjk1NpNE0JTCKqaMeisuXLEIGzZMAhyeYc+k4WWHVagg2bJ4jFVBwZwGGC3u1+onHAgTF8AIUduyoJyMEqQTBLlGOp7Sit" +
            "+pCaKRC9JMs8ftefkliWzef+7n+xuLuVD37kExw/dpRINIZlWaiqxq9/9Sve9OY3kYjHKBYtD8VWFDKZLG99y21cccUlbNm6i4np" +
            "LKedtoym5kZmpmc8uS1g2w7RWJyhoQGeeuwhDzuwbTTdYGJ8mB9+50t89d9+yEc+/ik++oG3e55+5RJdlEdVsrqKkuH06PAFEaFr" +
            "jh8bLyShcVzFPyLcgwfZeGHFXVCr4nkVZLMuZ51TR/+gRT5nE43pFTxIVM3+Q6Pu6kBf7yEoFCza2xpxpWB4aJi3XtfF2KTFgb48" +
            "EUOUK0xZJvOJWv/HWowwTPgJjRwr7YIrJcJ1iJqCrbtPsHh8mCWL55NSu0ibC1i+7jRW5Q9KdcNhZXvv1JhA7vdf21UpeTIIkbEd" +
            "br78/DnzvvT5y92rL12uXHvZEq6+ZAHXXbaUG69azvVXr2ByKsfzW4bRDT2AhFbm/OWeWIiwWmqWHUyEKYQhXzVNFaTTDvPadU5f" +
            "GOORjSN0tDeQjJkcOTaIbpghhZSoIglW8usqZXoQzVUUhcmUy9lrW9h/cMo7ScpJLWHfhuANKqO9IuhzF7KHqBJ2VFFKy357oowz" +
            "yZC0mZB3n0d08l1wEGiaTi6b5qbX3Mrf/8MXePb5DfzNX38CRdHK5h26bnD0SC+9PYd44xvf6PENpIeNCCFIp7NEIhFOW34ajc2t" +
            "nhlJLoeqqmUTF1XVkNLlYx98J7u2b8U0o+UqTdN1DvfsZc7cBVx/82vp6zvGvt3biUTiYdNWETTOFGV6qwgBpQGjDSkCJ584hQek" +
            "qF2JgrDfvCRcsVXZjpVcey+/sInnNk5TtH3Xpapo+5APQAAfqgaYFcXzSzzv7JXk80X29xzj47fNZVtvnhe2ZYhGfIo1ldM+uEbK" +
            "79Gt3XCEUFB8RywRcN4SNXkgNsvnqhiaZGe/xeDoNIY1wZxGh86584h1r3W37htR9hwY2iaF+PcSQq2UDGy8Ek9uH5uGaNNK2dK9" +
            "EjU+h5RsJitaKaqtjKYbSdbV05RUfCslxUfjRdnyqsweKS143wyjZB9eIi8I3wqmTMkM2geWBDyK4LmdaVbONWmqj7N5xzFOX70g" +
            "NLMvbSRSEpIFh+alVdWbdD30Y2I8j8Rh9Yo6CnmnfIKJQNlV46ATSDaSgVZBBnZqAr+DpVuFwSzDPWWgtwy2CUHjmxKYZ1kW8+Yv" +
            "4F++/DWm0wW+8LnPkM8V0DS9XFo6rkM8Wcf9v/stH/jAB0jWJz1mn8/kUzWNVCrNzu07ONRzgEKhUA4ldaWnCYjFYvzN//gwm19+" +
            "iWg8UWnt/GmGZpj86Lvf4HjfMT70sU8zb9FSilah7A0YXNiiLMsO14dC1A5OKvTw6lGOqFHBzdIQB8UgIbPYYOWezzmsWh6jYLmM" +
            "jRUxNCUUZitnay2rWIHVb1woKqevmsvLWw/S3pJgaXeUJ7dkUQwlBPiFAW+/ZfavLaEcCCr2YUJWnIFn0cAgJbqwWTq/jSvPX8S1" +
            "a6JEdZcX907z6DP72PTUbxjseVEe6RvGlmwPILBld3EfeuEPh4+N8cqOCXHkRI5D/Sm27J1mZ2+KPUem2bx3gnhjOwu64jiOXX6Q" +
            "RegEVAInn6gymggYmSMD2QFV8kb/t2kKdh8pYjtFrjm7mf7jQ8SiUTo7WykWrYrBkJjdJaj6YQq+BVeCqiu88PIoa1YlatJYKkaM" +
            "gdcIEJvLD3NVbSgC7sdSilIaeo1leggTKbUoMmCTXq6SfFDMX3SuA7e97o3UxaJ8/7vfY8OLzxFLJDyPuEDgim3ZRGNx7vrpHfz9" +
            "Zz9Lc3MdjutSLBaJR0327e/h5te9l4988jMMDY+gaipFy8ZxQdEj/P3n/oqnHn+YWLzO93IMiLpcF9OI0N93hO9+68soiuDm17wJ" +
            "hIaq6xDwsyvRXCsWepVTrozKB0Dj8vWqbseCm2jwKQmMyErASrnT9DkQQf/JUs997rp6Xto0haoJ3+Par8tkCYSjzKGobd8qbjze" +
            "NMFm3rx2BIKBE6PceEEL41mHA8fzRHUR2nyqOSyipAGgtCE4uI5dPjhLD2BoPFntgyUlDQmVRPMCBtV1tC1ez/UXzOWKVTp5y+Wx" +
            "bTl++ZuNYmRoBOAPMrCTaiVszH/gN4+M5zOieCK+ftliuaTNFOcubUTVIx5q6kJdUuHZp2Ls6M2iqkZlCiBLYE1YPhk+P8NmitUB" +
            "46KqWdZVSKUlL+zNc/05CX79lMWe/Sc4c+1pPPzoC5im4YeM1m4i4FkihUYnwXQiF0xDof9Ejlw+yWmLo/QcyROJKKEFH1SCUdVm" +
            "hHPcqDDIQs66gdBGGTSWCCVoVJFPwloLoWpEkq2oqoqZaOU/fvsY993/MNNjx9F0o2yWUqrESsCs60qisThf/tI/09jYwKc//ddM" +
            "pgrETZ1kPIHwkX7NiJJI1CMUj833j5//K+775c+IxryNvpLhWPngtm1hmlEe/v1veHnLDkwjQkPrXFzHRjUdcjOjIJ1y+Guw3wva" +
            "kVGFjyiBK1EJ2ZC+QzKz0c3CrWiNEjVwsiqQy7msWBojX3A53p8jFtc8EDiEH/FHnX/LvAJ/M7OtAmtPn8/eA/2Ay3XnxPnDtiny" +
            "OYdknYrjhJ7ysMw45MHgVI3Hq+nHskqBi2+bbtOc1Kgv9iKAKdqZFi10LO3m5rYD9A1Pyj2DuporOhlgc3nNBzYAf4Ilh2xJz9e/" +
            "+9SZv/zFE26h6KhSCkxd9TnlnnQymYxi6hLHdf3giEokmJSV1J/qh19UOaJW5qmyrKkmFG4pUHWX329M8+8fS7KgM8GLG3bz7rfe" +
            "gGEY5R2akAdAZT5cm1dYhbu4Ek1X2LA1xVUXNdFz+GQwnKWGHRgMMQmJ7av+MzyFkEH3pxovuGBmgqyiSIsqpNj1xwSOY+PaXqKw" +
            "qio+Oap0JX19RSnK2/Xs0D7zt5+maFmcuW4NczqS9Pb0oggXp5ihd+/LkB9keDzLi88/x32/vBMzEi2fOjJwWpWTanwHZk3TsC0L" +
            "x7YqUe4+Ou9Ni2TgcwcantAiK829RS3OLWtBXkmVhsP3ylOCeXpBY5gSx17xwOHz19fxxHOTqKrAdWQIn6kFp2qxvyDnw5USwzRY" +
            "sKCDH9/5JEvnJ2hOCh7bNINqCN/+ssq8Q9RSej1VYKmVFiHmqigB5oqojQZHEIuoaKrNQ5sHOHPBJMuWzGdK6aBgdrNo1SKWrexx" +
            "M08dULcfKPQAQwFr3vIGUKJV2Y7L06mcc+Z5a+bIWDRCrmAxkymiqBquC9mCS1uDRjKaYSLjIhS1Mr4oZddVBrfIKiFF6SmX1XM7" +
            "IWpEF64riRgKe48WGZp0eP2VbXz550dIpWY4belc9uw/RsSMlB+I6ojy6vsZcsjxS3DTUOjvz5PNSdasTLBjX9ojhLhV7rhUl3Gi" +
            "7K8nZcD53619sCsPrajiGNTMBAJmkISJDbLSJyqKiqrp6IaBW7ZKCwCUAQfl0o/QdJ2/+/xnaW2K8M7XrqH3hBe64ToOGx77EX1t" +
            "Bnf9ZjsT00WMAMBaLslFeERFYOOqBJm64VaqypZQylOpNMK25cEroigylAcRrBxCepQqIpoMbc6e41Q243DmmgTZvEv/yawv+w2Y" +
            "aoiwelVU4Y6hpCsfmM3nC6xds4x8XpJJp7jllgUcHchyqN8iHqkQwTww160dI4iAWC5QVXiYT8CVWQTdnAiRnuoiLmcvizAwluXl" +
            "wxn6Jg6yqH2QefO60LR10Hyl7Bvvp1CcehohHCmlViKVaNVHlSt5RLr89WVXX6W0d3QwMTnJgaMjHpruOkxOF1ky12Bv7wQjB9Lo" +
            "hhGy/q4GSpRADvpsg7ByTyzDOWclcZCqCuysy+83pHjXtQ188z+ibNx6iAvOXs7uvYc9Q4dSjypF1clRAYfDN7RSYTjSkyA/+fwo" +
            "N13Vxr6DWf8RcGsesMpDKHxD01p7piAlWgZGm7ORlKt192UQsKSOxPWBu0pZHD5lVYTrVgFMgVZDVD6HoqioqkkyWU9LcyPDUxkc" +
            "ZxLN0OnsbGFep0l9fT1TqSn/3yn+4hdV5BtCSHuJdxAiggXeJyG/PBHq06s3gZI2npDDU+2pVwmIPZUMTIaA4pLng6krrD/d5DcP" +
            "j6Mb/iYfYPYJgkxCWcNWrWQClMbJCtJ1OP+cVTz7wk4MI8JVZ8b58YNjlbSg8r2oeo9hgqhv++37WvgcmkorHS79ZSVcA6RLc0LQ" +
            "edq5zFs0w2kn97PtcIand6VYcLKH81ODmC1LlCPHxpDwSPUDqwQ5Mv6Ovn1k0h4YONGnrF0k5boFBW67MME7rm3kjVckeOtVcW69" +
            "rJWzT2/BUAJjizIpqOJUIgO5ZyIUNhMg/ZTgx2DP5bufgkcYMU14+OUU0na4cn0D+/YdoS5p0t3VTrFYDCsQmd1wsSZXJPCQ6rpg" +
            "YqLIieE855/VQC7rCWkC3otV7saluaKcZSwlaqdTNVoJWcE7xCzmkAGKaVBXURmn+USrYLUgwnikCI2tvIXq+ptRU32UWMRjUyqK" +
            "QlN9lM62OkxT9zT9ilIlWBU1h3ZlMVS5RAeo4WEaX1i1GeZthMNkKpu4mN3+XcDsK0nWbAZeqIkgl7W55MIGevtsJiaLaJpSASgD" +
            "xppB7UCQPCSr37sQFAoF5s5tIxaFffuOcM15rQih8OS2AmZElN+/pDb22w0ZjFYdXCUQOOC7Wf3zRSmKHJe57XFsDIZZQMOSC7jq" +
            "7IWcOVcwMCV4eHNaPv7EFiWdKwxAeQLgBvmkIecsKeW0BZufenbnq9X8iDsxnVZPDBcASGfzTExbaIqgpSlCd1uMwSk39JDLoE45" +
            "oNIpp/YEqJUeNiTC1sah/HDvg+uaYHzC5sltGW69uI5HXx7klS2HuPCC1dxz35MeHuA4Ph9AhDsLgiqr0CFUPskcVxKJarzwyiRv" +
            "e+1cdu6dJpN3vQShsvdh+NQpC0KE9HtXWQUEyjCFtMpjSsoguB0oOUVV7lyZREUALCp5DDgeqcQH2UQNDdqvUvwyHQG6ptDeHCMe" +
            "y+G6LrZdJBoxaGhIoqolXr4oZUCHkPtQq1Ni2Tle4m3IErtqFypTpUPGmiIQPFKb7SBltVW5DLPxZld8lWqGUGtZLEpaW3QWzY/y" +
            "k18MEIn63pKBoBEZmsxQqX6krGpR/X5ZEeStIhecu4KNrxwAJLddXs+jm2aYmrZJJhXscs6bEm7nqOIqBEYXFZFQRZpWjoUvk6Rk" +
            "eSNpjGuobp78ye10dC1hqthM0VzB6Wd3MKe/h4PHZ9yDI5pqu9ZmkNN+q+/MVgEEP98Du3tGuOehnTy/8QjHT45x+PgE41MF6upM" +
            "mpqiXHX5EhbNiYXGgdINTUZnJU0ECRpCKGWySNDCG7+8EqVRjivRdHjg5RwrF5isXtzAK1sOMG9uB01NjViWXX6dcu9Z3ksq+IAM" +
            "QIzBeLJSPJdVdNm0fYYbr12OVbQ8am9gUQkxSzkswykuQsgAeCfDZJdAPxLyQhRh7nt1ZHT55PejtvFp1xVcgFA4RWWzccO1iVDQ" +
            "dZ2mphjRiOZtAFYRXfUSi1xHhkMnq6URIVKMKNNkpWOD65SBqtmEGJVKsTLnDjlICVkzxZnl3A3RYytYSwWPEVWtpaoIrKLDdVc0" +
            "8NyGSWzHDVUopZNeBJvqWcgDosrf0rIcmpqbmDOni1e2HmL9qmZO61Z54KUUuikqoqLS4i0HvopZK8Igf6EMMlcbEwaeY9fXtHTU" +
            "uaSyOZ7eMcSRfVtJpvaiW1OYHaez6uIbueKy1eA4FCwemA3P1KrWp+OXP49mcqTe+tZrkxecs0SOj6fE8cEsYxN5NE0lFjURpkZX" +
            "2wjCGQU15tOJwjW34ptriECYhwzFgrvl3V8oamU3lpXg0FIbFTEF+4/l2H6kyNuubedT3+1h/8HjXHPlOfz63ifQ40nfTlqEA3XL" +
            "JBsRoN4E1GKyAjhGoxq7946xfNkCzji9i117hojGNKQrwr4LIjQ6qXI2poq1NtuYihoRVEUFFhwIek+569pkp0d8Pr7tS6kp25yJ" +
            "KjC1EkBavX4UNE2jPhEnmYihahoCF10T6JrAcb2FLNArohdEKLe+srmBi4rj2qSnhspyZ0VR/Y3bqTqZAxWirPHWCQOMs8qrayup" +
            "GkRchisvVYVM2ubsM+spWnDgYJpYXCsj/9XcW3mKFCBRpeLTVJVcNstl15/Hzt1HsIs53nP9fDbtLXDkhEUiBo6sxuqVsi9GeFJU" +
            "uU9KQCJc0tK4UqIEgUkqIiVNdZjbleCSlXPZcuAwL/Vm2XnsMGvnj9ASLRJdc648ObpAHZ3amnKleLRU8FKlx6x2z1KAoVxRPrdx" +
            "ywlOjkXdvhGTg30ZTo7mSGVd0nmBpke5/trVxCKey2zpMinB3bUKIFNE2FCRwBCwgiCLWVWG+P3OXY+Pc85pJgu7Gnnmue0sWthK" +
            "XV0dtuNUAJMqoVVQdilkyJAFGVjQriuJRHQefmIP56xvoa7OwHFkSPQTfu8irIWoHldJAnqEWXq9wGYgZwMuAiWvYxWwi3kc28J1" +
            "bKRr+6QcGapuqg8wGSi/XddBIDF1E9MwUTQdVTfQDYNoxPBPYQtX2mXgrILriLBqz/9vL3XYQboOrl3EtnLYVr52wC8JjYJPtdbD" +
            "ZBkRkmYLZlucs+MEQoBtSxobNC48u5GHn5zAjPie/KLK7ENWJMKn9pSqVJWW5dDQWM+iBe08/+I2lsxvYM2iGHc+PoWqVdqJEs5V" +
            "GZ+WVrdS/rvS6ypCKUuXgnNoERA1BUVIriuJaRbzFnSTbljJ6StP4/LlUSwXntqf4YUNmxnc9Ft35ysbSeV4DhiSFbXJKSsAjxYs" +
            "pevCU7v3HnnVF+fn5dVn1ZNO60xnvblvoSDJZdKMjGWZ0xZhb1/BC2j0nXsrXubhKKWaJtz/HlWIyqkvQsyA8kp1pCRiwpb9WQ4P" +
            "FvjYazv45L/1snXHYS6/ZA0PPPQCsXjCk7BWzeNFcMgrCJV/1bdbVRWyOZsXXz7J9Vd28B/395fJImUjRxnusyunv5gV7lKqxkhh" +
            "nUAwZYlZRhYVz4VymaoEDCMCo6vSdh763OUdwQFZBGwcV5KIGcSiBipQl4yiaRqm7senOx4tWhFqWZlTbfgqhEBxvQhSFa0WxCv5" +
            "5FdNSqQUsxImgnhA2G4u8HezrsnSaFAp7+jS9+cvZC3e+poWnnxunEzGJhJVy957JWn6LDBcVW0S3vdVRSWTTXHTjRdyoOckxUKR" +
            "99+8iG2Hcuw8mCIe1zzL8YDUvRyZ57dM5fcaOJikdGf1tyzt5G4IVPbwtMaYQHFtz4ZOO436eY3c1HSAg8dnODZl8tCmITkw4mLD" +
            "U/4nVYIA4J+qt7rqomL/TZd21zUlhRwdSYnJyRwzOYt0zmVqxvvORfMa2HQwi1R0bywiAyNAJUgcUULGDbPOysuhoSJMwJGetbgi" +
            "IJeHi9bU86P/0cmtf9dH78k8H7/9Zn5y58PMpPOoqloBm6QIo+OzO4aHH1oJil86Xn9VC5msw/MbJj21oBsWhtQO9YKOSAGLcjkL" +
            "JzIw95SzjCoqbsfh6O7SRuHYkmRC5+5v3kZrYwzbcXyJbOC0CUROu44kny8ipENdXYJcTnJyNI1lWSzsShCNGqRzeaQEQ/U3GUX1" +
            "o8lleRzpEahsVGB6Jsc7P/0IY1P5sjV62fBFqZ3Nzz4LOIW9lZhl/DerMEjWfF3VBJmUzWUX1lOfNHjgsRHiCQ3bdgOboggmpFWZ" +
            "w84y+CgZrLqSWMzkw+9/LV/7t18xvzPKz/52Dh/8ej87D+WIRVQct8JdUHxij+NPbUpeBCXvyYqGxu/roSo6r7J5VKLoPcPepa1F" +
            "io7FkrmtrFy9kiL1qCJDt3mM8eF++eweR+w4bM9MptwVwMBsF0w7BTNDAQYKFi8888rJG1YuMN3O1oS6ck03dXET0zSI6ArJuiSO" +
            "A73f2cx4NjDyDM07ZU1ZL6oZdAKErJ1ni6Agx1fNxaOCDbszbO5J85Gbm7j9Gz1s3rqPa686k1/e8weMeF3FPrzqMQmf2jLMORSV" +
            "UsuxvcSZx5+d4D1v7qL/ZJ6+/jymqdRsJqGlGQh5FJJyYqsIWqRRlc8nwgtFBPWgiFnHmUIIHOEiXZulc2PM62zCkko5BISAMUkF" +
            "cFMoFm3S6SwTUzlszWV+RxQwAYmuS5a0tRCPGWiqG8ibEhWgVkgflHUQ0mZiOoXme91rqkcaEkHDlxpWn5xlkclZF3YYEwhYaFWP" +
            "1FwRahsUBXJZh2WLo5y2JMGPfn6SaEzxUnkCz1H5HlURlYQIujqFn2FFVcjnUtx2y0Vs2b6ffC7PR17TzfaDGbb35EnE1TKtWFE8" +
            "lqDjuP7BKEMuRZUsPzfcDgf1MTJYIVYwEBdBY6TIZWfUc2Rgiq37hhgem2bt6mWsXLOaZN1iGlr3u5sPbVOmMzMv+Iu/5vSfDQMI" +
            "/X3BlvdFohHxT198O//4D+/jdW98FUtXriFaP5+U00LPgEnaaeTc1c3IEgAXJBb4PH1mSUEJ7vSVgYdkViZPUEPu95DffmCS81ZF" +
            "OH1RI889v4O21nrmzumgUOIFhEC5oL5czGq5FAxckOVyT3D/I2PccHkj0Yg3LgwRfaqPbjmLSm0W5xcpgxMmGZZHU+HyV15IqZHO" +
            "lq5FvuCQK7rkCg75vE0ub5HLFcnmbe//c0VyOZtsrkih6EVzxaIa8biKaWoYhk48bnpW5a5LvmiTK7jkiy65vEOuYJPLWeXXyRds" +
            "ckVJoQhFm9B7DZtWipAEu1b9J0JUXyFOVZPKWQE/grTswC/bdonHFG6+oYN7HxxBVStMTRnorqQ/VqOGqxH24xOBZ7RYKNLV1cbc" +
            "zkae+sNm1qxo5dyVSb5z/5THK5AhismsYKWiVI29y9MGGZJQExyL+1HpZZcgaTGnzaRp8TrWrDuDi9c0MpnKsWHTbo7s3UJEzyEb" +
            "VnF0yBFI7vtja109NdwBQoiTuaz1zs72rngi0UbvkQnRP5ghk3eJJ2O0NNexeF49TbECL2wZwEYrM6SglporAiBgKd89aB0eThwK" +
            "By4IguWP4OigzeJOjUtWJ3hw4ziZvM11V5/Hy6/swjAj5QSjGjuwoO9fuW0Woele6UHQNMH0jMV02uK6y9rZvjuFplZAMCFqaD9U" +
            "uxRVTq7Z6suw67ysOhGrWNKhP3uApcZ733weDXVxDy32JwKlayv8lqDkmuPlynsiKU1TvWyDiJd0ZBgamqahKiqKqoUcjEpz8cpr" +
            "KSiqiuXCnffuYCZteRwC6WkRZifqiNnZkIGpQoXNKatGkWK2tR/+9z7IbFkO73pzF089N03/ySymWaJ1EzCNrXgxBP0sq3Gd4O1S" +
            "VJVCPs+bX38pL2zYy8DgGP/8gXnsO2bxyycmSMQEthue6lQD0EFdRyUGvOTtX7Eqq5YbC6GA4rXIrgRDtblgVROJ5i7GrQba2ttZ" +
            "3KXj5iY4eGSUocE+2dc/LLbuHhzLFsUn8Pza5H9mAwBQhRBpKTndULNrr7mw1cGaVlRrkmJ6jKnhAY4fOsizf9jG/oNDqKrGeMpF" +
            "qIo/j6dm8ZfFNP4D6bqVUzdohCCoshT3xSWVk9fbHfcft3jvjU30j9i8svMkZ61fjZSCvuODGKbhE1RkKJDkVBiADJEzKiexaQiG" +
            "hgvUN8Y5/8xWtu+ewDAVZkeKgkJhUYVzVDY0RYRPm1ACdZUaMJh/EGQXuq5LJKpx+zsvorUhgiIkhuFtWrquYBgKuq6iGyq6JtAU" +
            "zxC15CugqSqapnn5BroXb6apklhUwzR1DEP1sv10z5Zc1xUMHXRdQdcEpmmAovDjX21leqaIrouKU7Ooxjxq+3ZZw7SdrbcPbwSl" +
            "Z8LP8gxtnoqqkM3YvP6WFvpPWmzaOukBck7wGgYokjI8Kg1utsFRtRC+qWquwBmnL2TJoi4eeOhFLl/fzq0XJfjbO4bJFZyq4U21" +
            "t0OY7VjByEQFEKwGqwkfXkE8oLlOod7M08goybooOVFHpK6NtafFiDHFniNpZ/f+MXUiK37juPIX/jp3OQWicsoNAHCFEJd3NilP" +
            "dzQq7tCwpRSLUJ+EtiZBS3OChoY4S5e2Mj6a4/v3HkeLRMoqMlGdADJLTxjcHERgJ5ahbb5yOpSAQlWBdNrm/bc0c8sFdbzhiyeJ" +
            "1yV455uv5Jvf+Y2vnHIDyHygt+OPgYFhthuApipk0gVeff08crkiTzw7TDyhh2SkQcUjs4pIg6s4SLipJonNjhlU0mAqJBpVVViz" +
            "sg1TEz7uUUWYkWEQyXZc/vVvXsU5a+eQzuRLg1tcBImYwbZdx/j0vz6KpqkhRZ+sJj/5qLsrFXbsH6NQtAOMxKqMi1nGfLIquLW0" +
            "8YaF25I/95eqKmTSDq9/dTP5vM3vHx8nFtfLi7+2YiAUzS2r8JyqrA3Pu8Cx+fRfvZaf/OwPjI6Mcc8XlvLQKzP8+MFxEkktZPgp" +
            "A6XkbFkZMtBWVFSTnGJ9BMFciaG6rOi0yBQsVFXlstPr6J47H6dhIZ3zFqCle9n04kb3zsfGlVTevVJKnvHLf2e2n6H9kevq+BLh" +
            "58dn3L1NSW3lx99zhrtwUafS0lyHaRjkCgrTM0XGMzaoU7QkTzCSKaKqasjwoqziCvq4BUhBQRJn+WEPmvIFwhIr9F0wIwp3PzHF" +
            "6y5r5PbXtPOlu4+yt6eP17z6An71H08Siyc9owxZ5RMkZnkgqsdAVXlv8bjBA4+d5I2v6eDyC5p5ZsOEjyzLMqIvRLVGvWoEVvpc" +
            "VYLA0L4foBqHOQJBqzJvjOU4Lhs2HQ/cW3kKtLzy9+l0kUgsRiaTC7H6TDNCKgsvben/IxBR9WamYEaMihfgbCKvklpSlBDukPF6" +
            "eVJSEQ6devHP9hVv8ee55YZmmhoNvn/nGPG4juNWNxwyrGSsWvxUH0D+fVFVlUx6httecwmHjwxz8sQot9/WhSUlP39qkkhUqXgJ" +
            "liYvwTm0qAK7Q5uCCBnQBKu8YBss3QpvPG7YnHvmIqxsmq37TvDSwRlWpfazetkUsknFaF7iDhWOiZnc6F4hxPP+53ZOtci1P7W5" +
            "CrALlvzpdFb56qp15zttza3KsROT7Nh7nGzOwnIcDF3jjNOauOrCOdz10BHUWCwUB169AIIe7iK0KxJwDg4iyWGdZ+lC65pKpiD4" +
            "yr2TfP2DrTzyShOPPPoyf/XR17BoQSdHj48RjZg4UoZXtJxlIlA9sRPVbsKSaFTlP343yO1v70JTG3nyhcnAeImaHrcihQgu3sqD" +
            "6LoVE9SQPYoMMwhrRTKVByIaM/28+gB3oIpcVCpj83kbKRSmJqaJxzQi0Qiu45LNe9WDYWqoioER0SrVTGVMU9WaVBKZSz4Qsy1Q" +
            "TzVZPVcTNZPRarec2QTDbpVRh+cbmebMdafRWC/5/p1HicYMf1wrw4CcEGHkpWTGIUQN7yBY5eTzRebN6+K0pQv5yjfuYdVpTbz9" +
            "xiSf+OYg+aIkEfOYhW4Z+qzQrkv3w5WyaisKJP4E4r1LH1IGtCCVvcSzD1vUFaGpYxGWA9e3JOg5cIjd/RYnJvpZPzpN+9LV7o49" +
            "fRrwU+lJfsvS3z+KAfyR1lgIIXpnMta72hoT8dMWN+MUJ0Vro6S1waUhXsRwJuk9eJgDh4fIZF0KrjbLfLz6CgeosaXb5ccUhY9q" +
            "atRdlQdQIWoq7OuzWbvE4Ppz6rj36SFODozxjrdey0sbdqEoeqWMkmFXl2rmWG0HXjvNVFWFzTvT3HhFI/GI4OCRDBFTKy+A4BhL" +
            "CDnLGSZCXICy0WPZGDSo4aNmOF0RBFb7HpR9Y8NeLP7rK0LBsuGcNW3c/ctn+O2DWzlw6CRTkykUxaW9I8nOXSf41YN7MXypbLh+" +
            "EDW3JRTr5pNrhBSnbn2qKafVIN/s+XIBLn7g5FJV0ukC69efwYpli/n5vduIRLQaALJy4ob7+rKrTxVQHdzgFEXBtop86H2v4YGH" +
            "XmJ4ZIJvfLiLA8cL3PFQikSsNPN3w2nUQRJcCRkKiKVkTesjQh4QJap30PZcSpeoLlm3QDC/q46CVo8ab2RuRxIlP8qRYYeBKUf2" +
            "951UDp/MjOeKfOCPgX9/DghYJj9JSGsKyyiOrVczB50tm/cpr2zr45GnD/CH53vZf3CI4bEca9cupD6u0duXQtF0n/VUMk0UAQFJ" +
            "+AcoiNC4pdJLy9lpoKEHwlsUO3oLvPu6ODNZjRe3D9DS0sDpKxezY9d+jEiUCjFL1rQfp2R+yqqkYwlC9YwgNm6Z4brLGmio0zlw" +
            "OOOjzTLs2lqD4suAjLY6hCzQFwYWs6jSFgsZ3hNFIKcgiLuU9PzeRECgqgqFXIYrL1jA33z0EtpaGsgXbLbuPMbvHtrOY0/u5cTo" +
            "DFv2jGHoWtmnL3TthQhpDYJfD3EbauS+tVMBMdvGKE5Bzqop+wWZtMXlFzeyaOEc7vnNC2iq9L0IA7aeQtTkR4hATF15CiCDHBb/" +
            "Z2gq2XSK6685m0w6y7MvbOfN183h6vVxPv7dCWynmlcQeN1qFpRQKq7IVYeOqPrcpbG0EjAIla6H98xvdrAtGys9ysI2KKiNTDsN" +
            "LJzfTIM6wuRM0Tky7KrjM/KXjsuv/xj492dvAIFnv9e25Qf6h7LqwEhOpLNFYokkK5cv5OLzV7DuzNNobu8CKdh74ARFVw2cPuos" +
            "2u2wY29lx5Qh5ZisLUfC3mwSDA2GJ2xGpyw+/toW/rA9x8YtB7nm6guZnMowNDyOoWtV3IMwE0xQ5fhCNRBEgBjjjdI27cyw/oxG" +
            "Otvr6OmdRjdUKi7psmqqULLUqk4grFoAoqpKCUhqRWjjKG0IgcUXSpYVNX4ExWKBay5cxBXXnc7Czk7OWncal1+4jIvPm8dZZ3Rw" +
            "bCDNsy8f93wB3Cpr7TJyXhtwXWNSVdXnzn68i1lyHcQpXZ1KbZuiCLIZm1ff0MycLp2f/Xo/uu6JkCrVYXDUKwNEJhGSgYvqSy9K" +
            "Iz+FfLbIksVzuOTC1dxx16PM76rnS+9v5Sv3TLBlf46YKfwqya9kqnAuJVDViUBzHwR6wyQnX8MiRYjGLaULikKd7nLlmTEUYdMz" +
            "kGNifIrOmEO8rp6W9nnMnz8HmZ8SG/eknUxBvgMYC7JTxH9jAygxA0fzRfeyuZ31C9/4mvOd885erSxasgwRbSbvRphMO2QyGc5b" +
            "18H4+BSH+mbQdb2mdAsJOAIXJ+jfFoZugz2o4lULQglJM11XYuiS3b0Fzlhicv15DTz40gxHj53krW+6hi1bD+C4snxTgg9q1QEb" +
            "7glrk6Ar81xFoGkKO/emWLO6neVL6tnbM+GftiJgYxU20yw5Cc0+iAmX+UH9PYQzF6hqAyoblqgR1pR+plW0ueCseeTGZ5hO5YmY" +
            "CqahEYvodC5uZd/eER555jCGqZfVmKHWrbptqv4EQoYqhRq+g/8kyT8yiamuykSAQCOlIJ9zuO1VzRi64O57RjEjmk9PJhAyE8hd" +
            "CGxSouY+UvV8Vb5X11Te9+7r+cU9z5FO5/nKB7vZfyzPd3477jH+3CpT10CIiBDVeRjhe1h6fkMSc6oqOiqhHyBZvUDhwvNOp66h" +
            "lXxmhn0ncgyMpJgTy9He2UZj5wrnD6/0KXt7hp9zEV8rwSZ/atb1pzCAIBzsupLjluW8be2600VDc4cwlCKmHKXBGKPJGOfs0zSW" +
            "L2tgeirL3gNj2BghMCb4wJbIKhUrrGAvKEMlbnABiaC5AuG0V0URbOrJc/urm4hHYzz9ygAuCjdedz4bNu7AMCNlPnt47hP2+iu/" +
            "LyVYAsmQ517pgTcNhV17x+joiHHlRU3sOzBFrujN5Mu9XBWYOXvnMbuqrTIRCVJz/wg3XgRGiYHKQFEUrKLkusuWMTY8ys/v3cgj" +
            "T+1k666jjIymiJkGPUfGeez5I2i6DwKGxGPVtLlZKqRgoMYpPPxlFSFsNsa4DN0XLySmUHBRhMO73tzGxCT87tExojElWBoGJ74V" +
            "TX1gQw+wrwMuShV5bQn1z2XSfPB9N7B9x2F27DzKx14/h3NXxPjot096p7sSbNJKc/8w+a3cZlbhArOrRmWoKg3yXVxX0hiDVQtM" +
            "pNmOYjbS3NyELjOMTaaYzGSJ2yPkiwUeeHKHnEo775Ve9Lfy58xS/5wKIFgFHC0U3Jvi6mTXBQsnXWe6V7FTgxw5PsrmPZM8/PwA" +
            "P7tvJzPTKbraohwfKiCFGtCnB/jQIui2GyyJggqNYKkpQgm+MjCrK32XrgkmZ1yOjTr8wzua2XkUXtzUw8KF3Sxe0Maevb1EItEK" +
            "D7v8fpQa8sVsfWpoShHQ9kciKgd7p7Bth1df18ngUI7xiSKGqVV+jqg9pWW1K0wVICaZrTUWVTyC0gkf/HtCbjclLkOx6PDqq5bz" +
            "yY9fwqXru1izqpNoPMaRYyO8vKmXiUyBl7cPoahqhak5SylfxmqErNncatl+4hTyXTlrJSCqKrTSjL+rXectr+1ky440z2+cIhZX" +
            "vQrJ13PL2fZBUQvwVq5tZSpUWpvez0pxw3VnYRoGv/3d85y3to3PvaWJv/3xMAePF7yUH1fWsFaDP6vk0SCrZrzyFBu+EEooEixA" +
            "b0JVYEWXQ75osbtngHgiSl1TC91dbcxtsJiemWJgouDs3HNU6R2wthVsPlM6sMWfw6Hgz/+l+M+sZduFWybGp+TLe9LKKz05Dp/I" +
            "kcsXaK4TLOmKsHpJE11dDezcN4EtRRkkIVgi+QETwjegDEVyl+Oj/L7IX6A1VWigLwZwpOds09NnE43A7Tc388grWV7Zso/rrjkL" +
            "23LpOz6IGalQhRFhO64gMX9W/XlNT+MFS5imyomBAscH8tx6QyfxuMGhwylUTfFPDEGN0w6cGogUlclQbS8iwgtMOVULUDm1VVVQ" +
            "LNhceeE8LjijCV3V6OioZ8XSOZx79gpuvHIlPUcneey5Xq91E0rIk++UOYyzTntmV+mFjT3CaXBVTnAoqoJ0IZe1ufCcBq64pJUH" +
            "HhvjwMEs8bhaYfhVBemJ2WMDQhupDMS5lf6Bqqpk0znOXLeISy9azXe+/3saG+J85xPd/OqpSe57eppkQvVl4bPcM1eG3ZsIW6OJ" +
            "kPxZ1DgnBU1zgjtj0rC48uwGWuKC/f05hkdGqE9G6ZoznzPWriKu5jjWPyb39QtlMu1+Ftjx557+/9kNoPSZ9uWLvL5giZalHa5c" +
            "1GmIc9d0csaqucxbsJhE83yySgdqpA47N8mxwbznEhNE7gNmCTWIb0n3HnK4qeLWh4gmgZLSf4oMXfD8rhwXrtC5en0DD2/Osm/f" +
            "Ed75tlcxODTO8PAUhqmHPOSDNy1sUF4xHK1OiKkmdBimQjpjs23XFGetbeLMNc0cOpIik7EwTTV0s4PXo9S+eDn2YfAoiAaLqlRi" +
            "JbBJVF5TVmku/IRdwLKKLJ5XxyubDrG3ZwjHAVWRGIokUq/x6FOHeH7zcUwzElriASyy5j2UyS2B/1dE4F6Wf1d0GEros4hysnL5" +
            "oVQgm3ExdXjdTS3U10e4+74BpmeKRGOVRRj0za+21wvjOjV7e0gCqKgKVtGhpaWO97zzWv79+4+QzUu+9Yl5pHMOX/jJKLGYUrb4" +
            "Dvb7s+oTqpWuYpapSMDduRofLT2PinBYPd9k+eq1JBIJumIphqdcxoYHaEgaLFk8n7auOe7eg8PKjgNTBx0pbvf7fnmq5rK6GlL/" +
            "XF5w4Ptt25GpqCFec+tN57jL15yj1HefQdqpI2VFcV0HaU3h5IaRxTQDIxYFRwnvioHxRzAssUYmHFzwVaGNIkDWCDrmBgU/z+8p" +
            "8KFXNdDekuCpTeOcHBzlQ++9hU1b9pIvWCFL69l6UFHVFoRcxavEKN78Fu/EVxV27p7GNFVuvraVfM7ixEAeTfcqm6LjsQtLkeCu" +
            "K7H9mHDbBcf/uuN6Rije98rK3/nx2o7rSXHLf+/4X/N7R7f8dY+M4tgFzlzVxetvWMX+g0M8u+EgDz55gOc3HmFwcJrNu4fYe2gC" +
            "oejYjiz/DMd/jcrPL70nDwl3nar36Mia73WkHwkuwQ6+V/892q5E9TfBXNbm9BUxbru5g709OR59ehTDVNA1z5MhRI4SVbWHoBar" +
            "qabohvAKj4qrKJLb33s999z7Isf6J/nbd3Zz9nKDD3x1CMeRqAq4rggLl4LTjqpxpQhOFmSYz1HT7gYDTQMj3fqozaVr64g2djFR" +
            "rKe7zWBJU5rxlMPhIycYGxsnEo26v3tyvzI+U/grYNufGv3VAvJ/JuUy+LkkQtcVufu1N5+19PU3ne1Ojg4rM+P9HDo8ytETkwyP" +
            "Z0lnbVqaDVoaBI9vFqBq5Q/vOQZXEmYqqrPKDhsK+xQikOsWlNH6G4AI+7Z56cKQzklOX6hz96fn8+X/mOAXTxxj/Zkrue6q8/nS" +
            "13+G6gdq1ix+wlZRIWNhpbanUxDhfl16G0E6ZdFQDzdd3YZVdHjgiQlsV9DRbAQchk41LydULodj6cNyZxkab3pfqTjI+IgzDplM" +
            "jne+dh1f/OQlZPMuhVyKwcFR9veOMTKRZ9+RGR59aQhNVcuai6B1tZhdKFdBU2RlDBZ2AapuGgJ8Cf+EVBXB4HgRVRXcemMDpqnz" +
            "wKNjjI9bxBO+I1Mgky/oolv70FZpNGYZWMrASZvP5vjIB25lx+4eXtywm7fcOI+P39rAe//1JHuO5olHSw6/gdYwkIodopCHjGxq" +
            "Va41YTD+oVXyDPAOMQchYWm7RdyAdctbaV68ipwTp0UbxZnYy7M7MgyOF12pmsqRgfyhbIHVgEXYTfXPm/H/sS/KWVWCOFLyumXd" +
            "xj1Xrm9whoan1aHxAkNToBsq8zqTLOiup62tAU13ufOegwxntHKZG0RJq0jzob+Xs2hhQ+SZQJiIp5d2QyCPpgpSKYdbLq3n79/a" +
            "zoe+1c/GPWNcdfm5nLN+Kf/ytV8QiSaotrwqP9KyyqqLsI0Is42SAoEhigpW0cEqStasivP6y7q48bxmWhpsCpYol+f4EtuSv19p" +
            "3l363NJ1ywtaCWT/SemVDeWTQ1ECDkp+nynBdVxcx0ERCpFEFC0SwXHAtW1wLWKmRjyZZDqVJ5dKY9sFLx9AVSvKxZIrsSsBP6bK" +
            "lSHOuvDzGEv/7ZZYba5bnaRWKf8VHwNyXYbHcjyydZrfbZxi6440uuaga0rFYbcaUQsSrURtfqMQs1OKK4Qij+f/nrffwsnBcR57" +
            "8gUuXt/FNz/ewt98b5gnN6apq1MpWoEA3JpwThFC7UvqPu/ayPBYL+QyLENhKUFcwXEdmqIul68W7O0vEtEdrlzfSaxzDbbWQEd0" +
            "lOEjm9nSU3A2H7TVkSn79a7kXqosv//bG8AfKSNUKXGipnimu0lcumax4ba3NKjJhlZcvZ5kIkbBMZjJakRMh7H+HTzwh1Hy0sTz" +
            "M/Hn97JClpFVDLHy7um73LhuRe9eNtRw3XAZ788qAyJPbxPIwu23NPD+Gxp455f62XFwgtffdjltrQ185/sPEE8kygGb1Q+QnMXT" +
            "o/bhmi3uyfujoghsG7rbIrzy0/O4+5EB7n9mmGhMr1igUTH09NiTYYBNVD3opZhvIT3kWvhAaSmizQ1gG67rYNnezzFNw7dM83i+" +
            "haJNvuClLOuGiWmoSNfBsixcn31mGoafvuSUDSnKc3n/es8GZspAlsLs5adECLV8/1LpPNeck+QDN3dy0Qd30zeSx9AEjiv/JFuz" +
            "0irKahOfsDIxUCyoqkYmPc273v5a4lGN7/zg16xZ0cGP/6qLOx8Z499/66n8HDto1hEAnf0w3DJ5TIoaJWOoAgiW+QFBQri99doo" +
            "XRY5d1UTF164BEYP8PyeaabzkrOWtnDmBRdR39SGnT7h3PfA88oTm2aeyxXdy/8ri/+/vAGU+wwhLm2vU5751IcvdFYsW6bmiwaH" +
            "+tMMT8yQ0NJExRS6nCKbnuH3z6TYN+yNbpSyAYJbJaGVoVLJG6eIGiup8ExdCV3wsmuKUikRFQHpvOSf39vO5WsSvOkfj3FsYIo3" +
            "vv568rkCv3vwGaLxhB8xVmkjwjT8qhJS1kZFhcpP/+nzBCsWf/vuhbz+qjbWvXkHWnk8GEhJCkwjZI00rDrrTwYiyvyjVlExTP+2" +
            "BDLxHH/heoChjqIqnjZU4i9qGyEkiqKjqhqudLGKRVzXRdUUVNWbCCBdbNvbGKTleTwqho4qvIc2GIgSSogWs9eSZYvr8kjUxilY" +
            "vHzneh5+YZR/vKOXRCKC7cjZN+bQCVwbFFLj6BWgoWj+4n/z66+jvb2Lb3z7J8yb08wvP9fJM9tyfP7HI8RjvtBJehFttdyFSvkv" +
            "hax03SIsMEOELegrb3eWihMPDF7SXODm69dhRecQcadg7AC/e2WYybTguvX1XH3D5YxlDOeLX75XHRgrXA48xx+R/P4lpwDB66uC" +
            "OFoouKuyefX01acvcsiPKo3iKFr2CBNDfezae5JNuybYdShHV7vK5JRN1tbK8lFZNSMvqQKVWdC4sElI2DCE2cZfInxDdA0e35xh" +
            "7dIot9/UxNO7XF56+QBr1y5j8cI57Nnbg2lGK7PboHpMyFMEnIQw3/CIzleaKYqgWHS5bH093U06dz85QUNSQ9cFpu7l1Zmm4v2/" +
            "rmAaCoauEDG8P5u6gqEL78+agmkIDF0lElGJGCptzVHmdidpTOpMTadxbRshXIT0KqFk3MA0VHI5i6ipIqRDLuv518VjOtIFu2h5" +
            "tt6uRFUU6hIGEUOQyxYQUpKI6WSzBVThkoxpzGmP0tocJRbREQIiRuk9ivJ7Nv33H9HVymfQK58zUv47799FIzqWK3jz1W30DeZ4" +
            "btsEhqHhylqDlAqNV8ym7gqRgWRV2+Fx/NO8/U1n0tnZyNf+7dd0d9TzvY/N4cCxIn/74xEiZoCaHAj0EDWx3TIULCpKGFEA0ynz" +
            "TAK5ktUirqBGJmG6LOp0yKfStDdHSblxRKSR5fXjTKXyHJ8oQvaE8+Kmw+ruQ6l7XfjKn3P6i1NILTT+678kSBz47M7dR1794uMz" +
            "WneDLY8N5UXPCYdjQzaxiMrC7ihzOhO0ddSTKQ6zcU8GocW83lDKcIBFUOxSRb6pJu+UJR+uF6MqZKkcDTjTChECfyKG5JPfHeDf" +
            "P9rFjz7RyW1fLPLrex7hXW97Na+79Wru/e2TxOJ1fmUiqwicsxl+zCqArRom+qCcI1GFCggf+ZYQ9CcMh1SFQNCgr2JZpy4UptM2" +
            "X/v7S7ju6i5+/8A+6hNR5rQbjE/kiEUTNDbH+MxXN7B55wTf/seruHBdI1g5nn6pny/9pJdsTvK5j5zLuavrkI6Dbhj84sHj/Orh" +
            "Hmxb8qabV3L7m1dTn4CTg5P84/f2sqNnin/9m0u55KIufnDXPr7wjVdorDf8Ur0K6a5SfpWIQ6UTMEiV9Tz6FFRVCQd3zOoqMtuX" +
            "5SnR7tKhrCgK2dQM73rruXR0JPiXrz5Esq6O73yimyMDef7n94fQdXx6eanwU8qyXRmoCr2WtIrQJWRNBn2lIJCzLqFAo4frWszv" +
            "jNHcGGfHwRFS2R2cefYZZNVm5q64iNc3buDpXRPyhd1pceykVbQlnz31RapyhJCnJvf8V3+5eErBQzmbrz7y8qTywIa023M8T1uj" +
            "ylXndfCqq5dz4fmraZmzkpS7hLVnns7CDoF0HFzfB73cTwVn3YFT1vWjwTyuRVWEkq+0EsxuIS2qNgxV8ZhVt397iImMw52fnkc8" +
            "FuOndz9ALBbhlpuuJJtJhU74Ws+/4AN3isUfePZL0wqv3/d04yWVk6ymhQaUgrIq6DJs7+G1AI4raW+Os/GZPj72+Wd56Jmj/O6p" +
            "Pm65opvRiRnuuGcffScz/OSrN3LL9afxD9/Zwd9/bw9vfe0yfvjFC8mkC1x/8TwaG2Lccd8+tu8f5gdfvpgVixq57pIF/OJ71/Hc" +
            "lgE+/k8byRQU7viXi6lLRnn7Xz/NscOTJGMK0imG72ENB1BCSNsoQzr84LVzHKeMKYRSjkOP+CzBMQHCDbNAdEJ4gGY2k+a977iW" +
            "9tZm/uWrz2JG43zrY3OYmbH51A8G0DRvGuE4MtTClH37SuArsgzGehkYzGJ4KgPPgFv1qMiw74VPSW5JuqxbvYgFK89h1YI6Dp1M" +
            "s3vnXtpiadq6TqP19Js4Z0Wnm0q5ynSOrwKH/tjY788ZBfx3NoDSJqAUbfG1gQl3pLG5TnnXWy5yb73tRq687gbc+FLGC03omkJ3" +
            "coRV7UNccHqEqGZXtqVAT+tZI5X6b8UPS/DyTILni+tWEFShiBD/OliqlRef/2dXgq4KFCQf/vYg0oWf/c0C2prquOvnD1JX38iH" +
            "Pvh2ctks0pX+ZKGKX17FVZByliMpsHaD21V1jm3Y9pnQIoISy01WUXKCF8LBLhZwbYFlq/zytwf49l17mEprPPFcPz/42UvoqsKt" +
            "V8/lg59+it89fIQHHj3Gh/9+B7dcP5/ODoNUqsCWXRP86vd7+dzXt1DMFVk0L8n7X7eEhx89xGe/tJGXto7y1r9+kRs/8Ads2yVv" +
            "QSHvYBUK5WdPVLVciAoYKQOfT8qgUUwtm07WOP3KWcRYYbFTFThEtXGJBLLpNG99y6sxo/X86zcep7Gxjjs+003CdPjod0aRiupF" +
            "0TvhjT2IU1Row0GPoSq1ZyjePTiqrQpXCWxiAogYgotXGHQ0maQdnRVnnMHyOVEOnczQu2sbYnof8eZut2dqjnJ82B6xXb7GKay+" +
            "/zO//rsbQOkxnyhY8qMHjhVE1lwpzYYFKORZ2DDOXPMA0dxujh48wK8fPs6+o3nmtNgIP1S0QtyYXUFWCuj0FqBSRUjw2whlNgVZ" +
            "gFMfIFk4rheqkMlJ3vgvA8zkHO77wny62+r42c/vY2R4gL/6+BuR0qJoeW63ctY5swiMsU5Vf1Uiq5VZHt5gOlRVIoLPWCuBS6XG" +
            "V4adh1wL184hpQWKQlNzgvbWJKgxkokomqrS1aZjZacZGJ6hscWkrj7CwMg0lrRoaTKZmMpw66uW8NCd72DnQ29h34FRntnQx5KF" +
            "DfQcTqHpgo+/ZzU7HnkNd//rJZx7RjPSKqJqSrgyKlVMMnzqS6rn5DLErgyai5RPffmnYWsxi8V8ReEpywIo23ZwrCKf+PCrSc1M" +
            "8+/fv4fOjnp+9DfzcQqSd39liLwlMVQP9Ks2YZGhdOJAfmMgSrzmvQVwipC7sqhKmC6/rMu8xiJjKYuBI/toFOOkRQtnnLmalZ2C" +
            "XceyvLLxBfZufkI+/sIukXf4KFJO8J81T/xLbgCBz+34Zcg9/UOZJ++75/eqO/C4kzv+JMcPbufR5/v59ROjvLxnBtdxWdAV5eL1" +
            "7bQkRXmUQtVOGUrzqenpRCgwRIbUgzKg9Kr08KVpQ4l+6bigqxJdcXj/N06y81iOO/9mHgu76vjN/U+yfccBPvL+a2lqjJLN5NBU" +
            "JeTlH/JydwNdvAgLGhHBlORAUF8VaSnY54cJQKWM+hLiLyi7m5X+gWvhOEVwbVwpkKjYrortKtiOwYnBNJqmc9qCRibHZpiZnmTZ" +
            "/EZ0TIZGi5i6TU/vCPc9eoC/+/bLXP+eRxgeSTM84XLO2k5sK8fdvz3Iu//qeVbNr6erNYJ0s7iO5W9gim8IKmtSmML1jgg4JAUi" +
            "WWRw46gC24Schc1XWYinMhDykH6VXL5ALKry6f/5eo4cG+GBB59hyaIOfv53cxgezfL+rw5i22BqPiZTdm0WVfkPwdThqjSnkNTR" +
            "rVV+VnWQpee95PLjui4NEYu1i2KcHLfZdngSdXI/DXoKknO5/NLVzGu0eWlfwbnrvq3qxFT+SeCe/+rY7y8GAspZKgFXcPv2fcNb" +
            "fyom48WiK4cnbBE1YNn8JPPmtJCob8RRkuimwY2X9fDbJ4bJuDoSp3I6VMVtB2ep4Wy+MEEoyFirZALIqn6+RBd2sR2vj1MFfPw7" +
            "g/zDu9v55efm81c/GOXp57YxPDLBRz/4On517xPs23+ceCKB6zg1Lj/h1CNOkS9ViiiTNf4YQVmpFEE2RJgpGFZMln6O6qUqqy6q" +
            "qvoVk6S5QcU0FBQjwrGBHHc/cpwf/MtlNCVthFD40mcv4kf3HGV0JMW87ghb9g1z539sQmhxkvEIZizGP313G7+/41p+8c1reOS5" +
            "QS5Z34ER0xgYTqGq3nXUjQgIPRB7HujtpfDjwWQ4DVgE8vuC+IaAIAIS3k1q7T1FqLYQIbxBVVXS6Qzz57fxwffcwG9/t4HN2/az" +
            "dmUb3/5YBy/umOELPxlB9e3SbafK/7ASWeu1ovgOS0KW7dYE4bFe0FdyNnJ/dVIUvt+DqdlccHody9aegxo5xL5Dh9jcO8VFkQO0" +
            "Lj6PxrZLOLdgyROP7KVvVJkp2u7tf4mTv/QIafxlfnmAoKQ3ledLmw/Y/7R2SdS+9sI2bdnyReRlHcMzKkJVqFMyTI0PMDmeYn6r" +
            "pGfIDmTuhbX/sppYQlj9F46rllVpLGHShVCqgil8QEdVFaIqfP6OUVJvcvjB/2jnC3fq/PaZYwx/77fc/v7XsPHl3Tzx9CtEonEU" +
            "AW4Nch+E6QN9sJSz4AXh7SHs+S+oKojL7ZGUsrZvFiqKbmJZblkgk80V+PG9e+g9PoNpakQNlY9+4Wl27l3KbTcswLYkn/7Xjfzk" +
            "vh40XeF3Tw8wNpEnEmkgkTSwbZdYVOHJF49w9Zvu5cNvX8n73rKcwYEZbvrQI7y09SSOY5MtCHTDrHLyFQH//fCsvFy2BOm0gU2t" +
            "Ojgj6Lkg3YC5SaDdDxOmZDk7IpNOcfEFZ3DpJWv5/o8fo+/4IDdc1Mnfv7OJe5+Z4Cu/miRi+o63TtiRp7IhifIiFyIY6x6wSlPC" +
            "Cr5yiY9SGR/6n7+c+0eZ7IGmqaydD2ed0c1kUWPh8pWYzLDpwDAv7B7nSu0VaG4g2b3WGZ85oGUL9pekpPcvdfpL+ZfbAMqbgO3y" +
            "1cm081o90bru0htvcopuQp0YG8Aa2EdqepQdJ8fZcyRNJie47KwkipplyxEFw9QrF2xWl+nakWGFjxHwzJ+NNFImX7ihki1I+IlH" +
            "BV/+1RTDExb/673tzGs3+Oav+/hfX/45H3z3DXR3XcPPf/0sRReiUdMj2NTUQaIKuQ+/HyWk0gtuYBIZ6JlDgeLyFHfOtyaTisK1" +
            "1y3h4z3D3PHrHiQu7//048TiESKG6sWzuQ5f/8FWvv4DAUIDRaUuoaJGdT739a3oukYsZmBZ3vVxbJd4ROX5TcM8u2EINAVsC1RB" +
            "Q9Lkk++7jHPPm0vPsf3ltirYvtUYg85qZCIDBKeg4lCGorIqi382MLZyTKiqSi5fRMHlrW+6iuamer78jXsoFhw+/Pp5vPvqJP/8" +
            "81F+80KGeNxD9F1ZRVQqneSKCO3nshxzJkKZfjLgyTCbGWkQ0BRl+bv3mSTQ3VBARbBx63HOO6+elNNM92lnsGT6ZXoGcry8Z4gr" +
            "Gjc4j251taOD1naJ+Cp/hs/fn9O+y/8mEegUJYUQSGm7kk3DIzPvbm7QRdw6JjZt2Che2XqMvb0TFIs2C7sTnLW6je658+loq+PI" +
            "kTHyrlbhvwd7PSmrLmz17i/D81Yxi7hGSmpVlxV0Wfq+AhEDNu3Ls/1wlo+/rp3zVzfyws40z7+0g/a2Bl5z83mcPDnKyOhkWTIr" +
            "mUWzLypnuaJCsWhzybpmls1Lcudj45i6qPD1Q71isCiebRMRIQMTRVUYHM7R05diZDTLgd5JVBViMQOfvFfeBKMxHTOiEY3qxGJ6" +
            "ufGIRjR0XalQbkWlnI2aGtGYTsTUiEZ0ohEToegsmNfMM6+c5LFnjjI+lfMe7qCyczZ13CmYKSIAIBYtybtuaONQf5rnd4x76U5S" +
            "zPoEBzswRfXIPfPntPKRD91K3/FhfvaLxzBNg69+bC7XnhPjY98e4clNaerqNKQLrqyuumq1HiEZeijyTNa8l/LIN6B1CpmGBJoV" +
            "F0joBa46t4WRcYtjgzO0RNJ0dLaTdutYuTBJceoEo2khe/tm5MbtQ07G4ibg5F+i/Bd/ASbgqV5Y+rjCgO1KZfjEiSuOHul3Dh3P" +
            "Ko1JhYvXNrHmjCW0dy3ENrtJWY20tyWY3zzN/sMZHLSKoCfwEAV15TUdYZWOPxQzUvIOnCUOxqMKi5CJg5QQMQWH+4s89soUt17a" +
            "xDuubWN7b4ENWw4zPJLmbW++EsPQOdBzDImCoevIKr+A4KkghMAqSq48u5Gulgh3PTJEIqahKEpZz68qAkUVZRGQqngpt4rwYrC8" +
            "3543QOl7FcVjBPadSPHy5gH2HZogFlUDkmlC309VMIWqKKhqRZteEv0oiufC433Nr0kCDE1FEbyyfYAt2weZnMp57EL/enrvXZTf" +
            "qyi9b//9CuF9Nj/qDrX0/cJzLMoVJW+/oZW+gTTPbZ9A96/tbMKe0sK3ii6FfJ5rrljLDdddwL33P8dLG3eyemkLP/qrTmKGwge+" +
            "Osjeo3nq6jRsO7Dwa+TBQXdqMcvWHk74rWAfYeZfBXeqDZAVQiGiOVy9PsHC086guamZbGqEk2MZmo0sCxbMoXPuApobVPr6Bpzt" +
            "h21tKiv/0ZX82l9bzl94zf5v+aUCbsxUnlzYrl352qu7nKVL56t1zYvZdqTAyZEM7fEsc+vGEMUR9h3NsnVvjh19XuBkUH0X6vnL" +
            "TMEKQIMMllzUyDDL7qpVe7cQwkfwa11oVSHJFyWqrvLpN7Zx07lJvnP/GHc9Ooyqa7zlDZfRWB/lN/c/z4mBUWLxhD8QcEPzZ493" +
            "AOmM5F03NvO5t89hzbv3k05L0FQoxXnJWViF8hS5WiFeZ+n48QX7QeUQZfqbV4ZIxzMa8MlTqFrl6HJs7zVKNkSK6q1QxwXXLtE9" +
            "KnNLtUyH87+knPp9y2qwVDIrr1eqNDVH2Puz0/nij3r53m+PE4ubs0ZuCUWgIMhmM3R1tvDG113K9HSGn/7iGVy7wFuv6+CTtzXy" +
            "6KYc/+sXE9i2QzSi+lbeVbqTqqguWcPhlL7cexYpcRlOCvFFZwHMKwpGUxcs73aY16yzeOUKInWdzIyc4KWXt6AIwY0XLeC0865H" +
            "VVznG9/6pfry3umnLYer/6tc//9bG4Dir8pFcY3N73n7pfU333i5GB8dFemxo2TGj2EyxcHjKTbtz9Fz3OaSdTGGxmw2HRKoujZb" +
            "sV5lByZCu7IMVQNBFFeENduhRFgPzlNK/gQV0gCq70KbydjceEGSv39HKzt6c3zmR0OMTqZYt3Y5N914Kdt37Ofhx15GSkE8ZmKH" +
            "VIXeCe5KgSZcHvzX5bQ2xXhyW4aIIfzs+EooKr7FtETiOm4wwSLgvBMItZQuSLciqlIUr7LxS1yJ6520qoZQNPKFArZdRFVUVE3z" +
            "nZpKxiEurmMjBJhmBCFUXNfGcSwf1FJLhFVfcVnaSyrBFtL/OtIzJQm1av41dl03HJnlOGiqIFtQueGiDlKZLNd+dCs5y0UJ5UpR" +
            "Tp7O5YtIx+LKy8/kogtW8tAjm9i6vYfW1gY+/7Zmzl0W44u/GOPhF9PEYj67zyU0bg4dFOUpDadKdA89hzKA5IuQMkwGsiSq/BKl" +
            "xHVsVs5xaG/Q2Xk4y6XrGllx5nqESHBg9w527jnGvBaF1916rtx7Qpffu+uF6WxRng0c4U+4/P6/tgEQQCpf29Vk3PvX7zvP7oiO" +
            "a4ePDHFkqMjRIYuZdIF4RGHxvDgLFnTgyAi/+v0h+iZEeawVooSK6m64Wp9fK00NhozIQG9WWkCulFWqtIDdk/DGaum0y4I5Jv/w" +
            "9ia6mxS+es8kj70yjmpEeeNtl9LRluSRxzayv6cfw4ygaxq2a5etqoQQFIo2yajgU2+Zw+pldeQLjp9qq/mBFn7egPA09G5Adosf" +
            "DBmsLsqnTZkF6SPmMsi48zYIoQik0GhM6BialylI2SiEspzYcWwc2yad97ReEtdfGIr/ehUkv0bkV44Kc32mprdJlDwR8QMuHMcN" +
            "xY65joMrJbGYyf6jWb70s16mUg6mqZflxJ63gsB1JIV8gSWLO3nNzRczMjbNL371JLZd5PoLu/js2+o5NmDz+TvGOTpQIJlUcV0R" +
            "0nWE8/q88FglIOsNefUTVhQGH7NQfGvZwl3WJGJ7YKN3GLVG89x4xWISao5HN5zElS7XXTSfuu7VzGlr4aVn/kDPwT66OqL2tl5L" +
            "Ozpsvw647y+F+s8GBIr/zDfzn0AgSspLCbam8I0V3eITK+ab9oGTjoa0WdYtOG1BE/WNLWRFOzNWCy3NJtboNn503xHG8qbXmypK" +
            "hSQUMhCp7OiKECF78NLgNejRFowHr2i6ZZVbDaGMwtK/VRXIW15F/LaronzoVc1s65X8088HODkyxaKFc7jl5vOYns7wwEMvMzY2" +
            "iWHG0HW1QluWDpbj4lgulag2Qdgss7rWkX9KAcPsduLV0VwuhqZw8yWtRCM6tuN6o0O3VNELdMMT4RSKLk9uGiWTt/3nTgm8N3mK" +
            "nyn/yFNT7U8pT/FZ/ApDFeia4o+EFVRVxXUk+VyWuroYN1yzisWLF3H/7zexb38vTQ1xPvXWNi4/PcFdT07wo4dTSNclagp/vq+U" +
            "T/uyJTyEN/xSBeibqwTbwsqJ7gbeflm9HzKACdrKh59RqDcLXL62gTmrzkOXKfIntvHsngwNMYdrLl/H8rWXkUmnufee39qv7B7T" +
            "xjN8s2jJTwp/Df2lF/7/iQqgdGYrEogZ4qW5req5F51uOKcvbVS7Fyzj8EiC45MqdRHBgvpJZOEku3sm2Xs4xZ5+QcZSA2EeIpTe" +
            "Q5XmPBRfFZjNSlkdClo62ZVy/0d5MwjHlQfFJKWHKJN1WTzX4LNvbWd5V4QfPjTGnY8OAiqXXXo6552zhMOHB3n08e2kM3miMdN7" +
            "VFzXA9FUJZBYHAAyQ+5H1RZlctZwS/yxWVhlKmpgA8tymduqsmx+tAzEWbbvy+czCzWtkvpzdCDH0UELTVMric2yttI6BVWzht9Q" +
            "e9TIgCJQCXHtXV+Iowgv8rxYyBOLJ7ji0jWctrSZnbuO8dQz+wDBG6/t4CO31nFyxOIf7xxnz+E88biCULyphghOZKrub1hDVHJj" +
            "cqtWRhgXCBt+iFr8ppwOHK46oprFojYFTRWsOXsdbZ1dJKw+Du/dxSu9Nss6Fa685mLa569zfnDH/erTG3pfsaW40L/57n8H9f9T" +
            "B/b/3g3Az6Tw4tPEwqYYW97xunUNN73qaobHMmJibIKJsePEnAGOHB/llf15hsbhnJUGju3y+DYHSoYUiBowiKobHPQWdH1CRog2" +
            "JAS2bSOBYqFAIpEol4XSL9WCYo/ywyIqElZVSHJFsF3BGy5L8PFbWzk5ZvGVXw+zae8YihrhtlvOZ/myuWzacojnXthJPp9FN0wM" +
            "3Qg5ywbZgMg/5jp8ClztT9zWIGvSdhxsyw3w9mWAnRTKZ0PVFHRNObVXYnC+78oQ4dHz6pe133cqj8Aq8ZYiBFIo5DJZdENw+UWn" +
            "s3r1Yo71j/LwY7vIZ1OsXd7Ax25rY1m3xp1PTPGLp1IUChbxSKnXrzhOlfX6JfclpULlVXxbM8u20FRvMhNK8pU1lJMaoLPMOJXV" +
            "6L/39xoFrlirs2pOjEdemaarPcH6iy7FcRX06Z1s2XGEY2Nw8doGWVTb+cWD+6csl7Ok5Oj/rr6f/11jwD/yvKrARN7i8LH+idd3" +
            "d9TZjeqg2n9oCz0HjvH89kmODubpatG47MwEHZ1LSDbPIcYMQ5M2DmpI+SWq46VDmXgBYxGlIlRRVBXbtkkk67nrZ3eRmplh395d" +
            "RCJRhKKWTwDhZxKEjDZ9w8aSF5+uCQxVsv1QkQdfnmFxt8bttzSyYn6CgyccXnrlELv29nPmusVcetEqohGToaEJMtkCqqqiqmrY" +
            "tCTkXRAIQZlVYFsaPZWAN1F+zyWCbJC3XlpciqKg6yq6LtBVBU3zfqu66v9ZRdNUdF0pu/OGtAx+KS2qZdGh/LtgHxyODhIiaH0h" +
            "Qv9WEQJVU7Edl3wuh67rXHLh6dx8/Xqk6/Cre19kx85DzGmP8w/vmcNHb2tmT2+eT/1giGe35TANMFRv8Qej5WtJVBWQWBGCfCGP" +
            "bTm0NLeQL+R9um/wHcow8UzO7k0QGgMHwnB1UWDdkjgXX3g6nUmbQrHIvmMzKNg0tHbQ0tZJvT7J5FSavuG8vXX/qJrK8XYpeekv" +
            "Qfj5f2UDKD3iGrAnm3dE/9EjV0yPDljP75hR+0dslnYpXHpOJ2tXLSIfWUxGttMaT9GeyDIyXiCVAyvkBS9C5hhhuyZZSQ0KoOeq" +
            "qlIsWnz1a1/lbW9+A5dcdim6EeOZPzzrzeRVNfCAK4EIKVGWKgtKHoXez4qagnTO4alXUmztLXDl+gSfeEMn87vq2NEzw4sbd7Nn" +
            "Xx9rz1jCtVevo6U5yejoNFNTU9iuQDc0grqXCl2ZsimIqCntA2m8wfdISDAc2lCYJYwk+P2h6YIIEXP/KMYgEFXrQpw6Fh7C71t4" +
            "/gyKolIs2uRzaeoSUa69+kxuuuFcXMfhnvtfZvO2HpJxlQ/fNoe/e0cr+YLk7+8c4aePT5O3JPGYBw66wfGonA2vqOA/iiLI5XIs" +
            "WbKMO+74EV//+ldpaW3jwQd+RyyRqLQLNcnEgV5GVqLtkcFgEz+bQpMsbLVZsWIhWt1SpvIac5OTDEzBiRPDrFnewZKl84k3NCAy" +
            "Q9bOIwV9NCX+wbLld/+cef9fqnQXf6kX+TOBQU2CHTGUOzsblXecucSwz11dpy1YsoYpt4Pe4SJd0UnM7CG27htmw54snW0xChZs" +
            "PWiDpgcWR7UDjG/YUIXOehbdGumZGd72znfys5/+mLe+/e28vHEjTz/1B/YfOMAHP/QRRoYHUTXdE/wEdv+QblvUREr6m4IkV1AQ" +
            "quCasxN84KYmmpOCB1+c4c5HhhieyBGNN3LlZatYtaKL4ZEUmzb10HNoAMcpohkmhqF5iLF7CuYL1aV4VS96KvAw+DpSztqXixJl" +
            "Xwa2BcGsJis1PZ6UfwRekjXfr5TIUZZDsVAEobJwfgsXX7iChQvaOdAzxCNP7iQ1PUZnS5K3Xd/GTRfGGBq3+c5vxnhuZxahKCSi" +
            "atkAVbpuRTNRVmjKsuNweVLkbzrFYoGW1lYefuhBdu/awU9/+lPGxscZGBgik82BdENpw1LKms8sq9qAEJSDy+lzIRHXGJy0uPSi" +
            "80jWN9HCQXKT/Ty6KcXiOUlue9OrKDpR+9/+/X5t24HRuwq2eCdIjb8g6Pf/SgUQWje2wxNFS16zaH7T3Ote83onS7cickMkCocY" +
            "ObafhzcMcvBEkTlzmlmydAWL5nUwNTHKdMZzkgVZ5SFQKdZms35Op6ZYs+4sfn73XbiOjaYZ/PwXv+Tf/u1b3HzzzRw92svBnh4M" +
            "I+KPhir58tUnaoUEEpyFef52mgJ7j+S475kJTo7mufG8Ot57UwfzO5McHcjz8paDvLShh0jU5Oor1nLe2QuIxkympzJMT09jWQ6K" +
            "qqFqapUDdrjHPJUjcUUsJcKncYmfLyrtQ2jkUf6cCkEbtlOfF7P7L4Tiw6oCXlW/v87nLKxikWTC5NxzlvG6285nxbI5HOod5Ke/" +
            "2MDevUeY227w0du6+NzbO2ht0PnObyb411+OcGSgSDzmeSa6MvhzArbboYw+lUD8J0IpZQ1O8/o3vIlX3/wqrrv2Wrq65/I///pT" +
            "fOPrX6O9vYPHHn20nGYV/tglpWnAdzJAQ/cMWh3mNjtcd+kymowcR4fS4BRYsHABeRGlIzpBseCw69A0Md12nnn5iPbsK/2bLVe8" +
            "DqTNX8rT///Ua/wXiMmKh8+Ixogqt9507RkLr11vOD37etTdvRlOTrg0NtezaNECOrvmYEuDRn2ShNvDXY/McGhYwyq794qa0076" +
            "YwcXz9HHsgp0z5nL7x/4HRMTY7zn3e/me9/7PktPO403vOFNbHr5JRRFw/C5/UpwAhAYIYUiyUrTraDjoP+PFMVD13M5B9PUuOrs" +
            "OO+6oYVFHSov7kjziycneWXfJKDRNbeNi85bwOIFXaQyku07DrFnzxGmZ1KAgmYYGLpH73Vn1UbMdi/EHx8iioBddwDhE4FytiYy" +
            "O+jEXOWQXGvLLUIWWbbtUixYgEMsFmHl8jmsP3M+7e11HDs2zgsbD3P0yAlAcv7pLbzjhibOXR2l94TDD343yYY9abJZm1hMQVEU" +
            "j8NQToKqALhBRZ4MoPHBN+ltRCq5fJYlS5fyxBOPE42YxONxHnr4ER5//DG+8bWv8453vYvf3ncfyboGT0xVzSOQYTvvkrYfRWVu" +
            "Q4brL16I0bKCTtnLK7uOcGhQcuZZZ7L6jFVomV6OH9jM9iM4Rwbz6si0ezSVk+ulZJK/gMPPn1qT/0fHgH+KJCQEZyUMnli7WGmc" +
            "SbtuY0NEufiCFWC0kbej6KLA/IYhlMJJXtiV42CfxUzW4diYjhRq6EQsg9GyMiJUVZV8Psf6s87miccf4b77fst73v1OAL78la8w" +
            "MDDIt//tW8TjdVi2TTiZuBJcUSkxK+OkGh/8qguqeFkXZPNgGIJzTjN47SUJzlkRZWza5f6Xcjz4whhjUxnAYNXqJZxz5iLmdMQZ" +
            "G59m/8ET7D8wwPDIjF8Rauimga6pKErFK7FsuiUICGdmawlERZRXqiyEDOENs5ksV+cwSlndBJXcjz3dvGO7FIsW0rUAhcbGKCuX" +
            "d7F8+XxamuuZmU6zbWc/m7b1I+1p4lGDV1/axhsua6atXrClJ8VvXsryyv48+aJLzPBYybbrhto8AoYr1a1a6b0In5gUnBaVzEHT" +
            "qRRr1qzhzPVn8vRTT3K8rw9VNzl27Cif+MTH+c2995Gsa/Si7gLXQMpwTkBJLiyAuS0Oc+stujub6Fi2DulItOldPLZpAlWP8M43" +
            "XkN9UwPjfS+7Tz3fq7y435mcyTjX2I675U+RfU6FQf53D+X/WxtAeRNQFeXsmMGzl57VGHnfO25A6HXK0eOjZMaO050YpvfEJE9v" +
            "zjE6VWDVwjinLWnnkRdG6B10ED4mEFLShxarp7lOp2dYsHAhv/7lr7Achze+8Y2cOH4M3YhimGbZ9bXi514KflBqiEah0yAAAMmQ" +
            "XVDlrmk+gy2Ts0EKlswzuPXiJFesjxPVdXYcKvDoy9M8v2OKbCEPapQ1q7pZe8Y8OtsT5PJFRkdzHOodou/4GONTWRzbKu8yhqGj" +
            "qiJgpS7KFOfgOg36D4igg48Ml7lCzlIlyGDgZ4Xk4jgOluWxB71nV6O+PkF3dxNLF7cwb06SaEQyNl5k194Jduzpxy6kEMLk4nWN" +
            "3HBegrNXGCiK4OktRe75wwQHj+dRNIV4VK3IDaRbKbPdqkooYCRbUuOpfv/uLX4RYoiWroOqaWTSGVpaWvj8Fz5H7+HDvPs972P7" +
            "lld4z7vfQyQWr+n1a7EgWd4QlnW63Hhugg27psjkLC4+bzlWdDH16hjDx3bz4r4C61Z28va33ew+++I+7vj5s/nJnHKZ7bib/3cw" +
            "/f7cTUH8n/pBp/ilA5YieEd7Y+TO2997rXP6kgZl5MgOMTp8kp2HMvQOWDQmYNWyFhraFuFojejOKI88vpt9g4pfCfiz/9LCrYqJ" +
            "VVWVbDaDEPD973+fa669lmuvvY6+Y/2eDbXrlG9u0FnIdW0ikRi5Qh7VT94J4mnhk6iy3hQRNr70EnG9hzNfkNhFSCTggpVRbji/" +
            "nnNXJCnaLpv2pXliU4oXd0+TK1iARkdXI6tXzGPJ4nbaGyOkczYj4yn6+kYYGJxgZHSambSFdO3yxFUoKoqqoGminKYUTlcOR+bM" +
            "JpMuHZwlp14vBNTyK1QVRVWJRk2am2K0t9XT2dlCZ0cd8ahGvujQ3z/Crr0j9B2bAHKYhs65q5Ncvb6eC1bHqIurbDuY4YEXZ9iw" +
            "J8PUlItmQNT0WICln18xgglXI8H3XfGK9E5/y7KwHQfD0L2AE39DCArGVFXFcRzmzV/Av3/nW7S2tfH9732P7333u0RicVRFrVQP" +
            "wXYnSMiSXmjoqq4CV1+8jFjzfIYPbOTpHROsmBfntNXnICPNLIwe4OE/7GNkRpOrz1juPvrMIbV/JPdOV3JXaQ383zqF/29vAPgj" +
            "Dxt4X1u9/sO3XNPojI5llS09OdEQczj39ARzFixm0mmnKHUMd5rDh45yYmCaTN6h56QLil7xb69BZr2yzRsDFijks1xx1dVs37aD" +
            "QqEYOiYrTDCBpqukpif56te/Tiwe46Mf/hjRWNwT6VAZM4bYg360eelnV1xgZAAj8KTCluVSyHskr66OGJesTXLJapMlXSqapnPo" +
            "pOSlnVO8sHOaowNF/xIptLTVsWRhK/PntTFvTgeaamMVi0ynikxPpRgZzzM2NsH0TJaZdJF83sK2XZxyuqX1J+6Q4RNmJJomiEYi" +
            "xOMGDXUGLa2d1NWbNDUoJGL1xBMaQtEZH52m9+goh4+OcPLEGOBd166WOi46o46L1sRZt8wkYsK+ow5PbEnxwq4Mx4eL4EpM06uU" +
            "KpepwtUv50gGT31Z7QhVefKymRQNLe1842tfJZfNcPvtHyJZV++nIIVPcEVRPIFU0UKoAulYxOJJhFDDpX7ZrFSWqyCJQFccFnfA" +
            "kjaHpactwUksJWn18/KWbUykJdecu4hl516HJrP0bH5Q/v6FSff4qKNOZnh/0eZHgWef/7/ZAP6LvzTAVoR4X3uD+GFTUnEWd6rK" +
            "JecvFotXnMXBE5BKjTLUd5i9B/pI5x3WLI6ydlkTv31umh2HswjVoCSgkwHjjFKIZalXFUIhnZomEo35p4Drs8NkoGzXyOfznLlu" +
            "Dc+/8Byf+tSn+dY3v0GyvhnbsgIsN09UU0VtK5epQogqFF+GhEiK4lUrRRuKRe+l2ps1zlsZ59J1cZbP0UjEVKZSDlsO5Nm0L8Wu" +
            "3hlOjhb9k1gDLUZrc4w5nfV0tCRobW0iEbepr9OIRGNMphw0oSALwygKjKTayeQMb3F5qKcXPiohalp01o8hUbDVxWjaBIYewxVR" +
            "7NwJcvl6hobGGBgaoa9/mpHRKVw37z9IBvM6o6xcGOW81UlOX2jSlgSr4LD7mMWG/Xm29OQ5MlhAOi6mqWL4xijeQStDGKMMTFmU" +
            "AAA7CxkXRSjYtoVlO9x666184fOfJZ2a4bOf+xwbNryMoRs4pbCXavzG54h4OZMqtt9ehcJrA7p+b1NSMTWL9Ys1VnSbPLx1mnOW" +
            "6Jy2+iwKJHDGt/PiriEWNGvccOOVJOesldteft79ya82qONp9f35ovOjvzTH///rG0B5E4joyvs6Gvjh21+33jn/oguVYt4SkwM9" +
            "PPr0NjbtmaSlUePmcwxau+dyaHI+plZg/67tvLDbImOrfraACNFMyzl6uChCQdU0HNvxSzwZdvDxkX/Ltnn4od/T1tbKmjVrMM2Y" +
            "H6wZsO4KAGUiqD+oYsohQLgyFCFeopwqfrah6uMNRVtQtAW4DjHTZfEck7OXx1i1KMLirgjJiIJVdBmYsNh33GbfkRy9J3KcGCmQ" +
            "zRf8VlJ4laWiY5gaybhOc73XUycauhCK6X+OgBAGiWvnSM8MoQiFiWlBOpslly16XgLgn+w6yZhJe5PCgk6DZfNjLJ9vsqg7Qmud" +
            "SqbgcnTIZeuBPFsPpOk5nmVqxntPmiGIGEqZQVzia7kB1UyNpr5swCkRflkevO6KEDiOQyKZ5K67fsqCBQuYP28u3/zWt/jcZz5D" +
            "Y3M7+Vy2VgMQaOVKakVcieM6FZOYKrZp6Tmqi9icsyLGurPX0VA8zhOv9DGRKnLV+YvJR1dQp0yyb9dmdh0rcs257bJz6VnuD3/2" +
            "vHp8KPV+V3onvwBb/h9Y3PL/QxuAvwkIW1Pk+9qbkz98/1vOccgeV5558bCYygnmtxlceEYStWEhx1NdxPQspI+xdUc/Odvl2DAM" +
            "z6ihXr0ypiEEBjFrOIU3J06nprj5llt54P7fcP2NN/P4o4+QrKvHsqxABHTY188Nni4ynEqPCBJISjVBWIYc3C9UVfE56i75ousl" +
            "eSqC+qTO4u4Ip8/XWT5XZ0GHSUNSIRJVKTowPu2QzdhMTtsMTVoMjFtMp23Gpm1GJm00VTCdsijajq+R96YHmqrgut5CaG4wcB1J" +
            "XUKjvVmjPqEzr92krUmhrVEhEfdMLTThks1LRqbg6KDDoRNFevstjo9aTKVcpCNRNdA1z/vEL3qoVNIV+rbHsqwmH80uPPLCN8I8" +
            "DOm6aLrOhz74Pu644w5edfMt3HnHjzhjzXoOHNiHYZiBft5/HSVsJhPEG6A6pbpSATTEJGsX2FxwzlKmtCU0qxPkTu7i0Z0znL4g" +
            "ymlnnENbRyfH9m7i4Wd6pWbo7viMqx4bct7v8l8r+/8iFsD/H9kAypWAgPe11YsfNsRxupp05dIzdLFw4SKOF+cxmImxMDHEUN8h" +
            "Hn1phMmUy+uubscw4/z64X4mChpS0cqnsVKl9a/O3SshyJqmUSwUaGpu5LGnnmLrpld4z7veRWtbF9lcFsd2Kg+MCPDOZQU/ULy6" +
            "HteRZbRdBlDCkilkmM1XcTUoyU9LYx/F3xBc6VK0XIoWSNufhetQF1Npb9KZ32HQ3aYzp1mjo1GlKSkwdIU6nzijenrXygLCxXG8" +
            "a6H5Nt+ulHgcJC8hx0WQLbhMZQXD0zYj4wX6Ry2OD1ocHy4yNuOSyUlcy7OXVVUveUnzpxKu31qEcJby2NENVV61DjvUKDuD9m/V" +
            "6kPbcSjk0hhmFNd12LJlG/0nT3DTDdcRS9SXj3tZ8hcIRH2VsgDCY89w64aEha0WZ8xX2TfgsH5JHd1LVpCmngXs59mtx5lI27z6" +
            "skXMPeMyrEJGPnjfQ+6zuzLqdJb354ruj5D//Z7/L70ZaP8PbgA2Xn/0o/G0wJHih1eeHXfOvvhSMaMsUBYXxzD7DnBozyE27kyh" +
            "6iq3XtVFa7enIXjda1rYsGE3+wbAdkrk0KpyXQQQXRlIIBICy7Y5/4KLWLNyBfffdx9mtI7xiUmiEdM7mWU4s0AE2g1FUSkUCti2" +
            "RSyeqB3HBRd6ICpKBqynw77y3iL8/5V35lFyXuWZ/91vqb1639SbWlK39l22bMv7AoYQEiAZJpyBMwNMCJNMIJkJgSQnk5BAlskM" +
            "OEDCcDIxM8NmHCCZjDFYspGNN0m2FmuXWlLvra7u6uru2r/t3vmjtq/aIvEmWyZ1jv9Ql7vr+76673vf+7zP+zxIiVIllaJIGITS" +
            "q79nO4pLUxbnx61l7cfS0JJpQCxcos5KqehoNogEart/RWxEExqOJ5ldKPEhik4puG0XCkUPx1WUp20Qho4uFKYhiIQ1tAjVDoxS" +
            "4HkS6TtD+xmbdZp5fqffOjpybbFrZbReCIFuGCUwbxkQqMpHqMamNoQQpJcW+MQnP8neHzzEW+99O/v27SXe0ITnuiUmX/n3KyCt" +
            "n1peU/updZIMTbGhR3DPzRsIBMIMTx9geGKBlT1JZKCRpNbJms5ZRmYLHHphgp6hhJyeD6iDw66+mFUfKTqvHeD3WlcCOtfmSwKG" +
            "VOp522F65LLz842dQ2LtypA8c+xx8dgTlzgzYrF2IMCde1ZhxleRtFqIBzI0mQlS81mkZ5MteLhS8w3ZiDqb8eXag1IpgsEgw8Pn" +
            "eexHP+JX/8NH+fjHPsbc7CwXLlysMtDqhB6Fqo0ja4L7vnAfsViUEy8cq1KLNZ+Wn7qC+m7dHulDvauiqOUds4Zl+OzoRWmWP2gK" +
            "AmV77oBRajsKwHEluYIklfZYyLqMJ1wuzbiMzTiMXHYYmXEYm3EZTdiMJRyWsh6pjEe2IHHdUoVUSSSBgCAU1DANga75Zt+lwivb" +
            "6VaJUtTssKrtUE3UdWfqqM51u3ppAtPzPAr5HAitPClYJBQK1I8f+OSglZJI5RGJxDh98gTbduzgpj038a1vfpNgMIxUXv3kc9WI" +
            "pj4pCaFVk3BQd1ndKdk1GKGpez0q0ERUJhlNZOmKeTS1tWPG22g2C0xenmc+h0wvLGoP/ONxbSJR/Ijj8TfiKqP94o1MAFfxDCEF" +
            "GFLxfN6SE+fODN+1MHcx9NyxeS8x72q3bDe5867rWXT6yVhReuMJrPlT7H92mok5iy0bB+hpjzJ5eQEPo9wPrzd9rOns+UiASqHr" +
            "BufPnuf++/+WYCjAv/pX7+HBBx/Ek75g9j0ATWgUClmuu24Xf/2lL/K9v/97jr9wlFA4WuMY+NesJnxsNfEiV2ReVBYvG/gR9aSk" +
            "SlJQVfcxUYcpaJrA1AVmOVEETQ3TKAmWBgxFwCwdF0yjZAFg6JTIRXotPZaUjcpWZdUxZN8shqoZe1ZFXCqKMJpYpqBb3xqtEnpU" +
            "hVUocByH1rZ2/ssf/AGf/exn+OAH/x2u5/H8c89jmqZv0tgv4aWqo9FCCPbv38/evXvJ54slUpdU9ePCmlbH6xe+eUrX84gGLG7b" +
            "0oDrOlyYzNLbEcALtNAUdplJzLKUK7JldYjugc1gBAgWx73zU1I/ei6dSSy4v+op/vaV7vyv19n8Wq0A6ioB4LDtqscmZ+xfjIX0" +
            "yC/d2+ptu+E2Ldy6lZaYTtA6xfC5M+w9uAS6xk3Xr6N9xVra2+Osak2RTDkUHFEWq/Cfv/2EIZ+4pVKEQiEU8OSPn+BrX/8WoDDN" +
            "QB2YJHwqQ7Zt86d/9ucIw+DXf+3XiEQbqriAX0hCIXAcG13XMY1AfWxfkQLqdz/yC1FeSdNNXFFJCFULVKmoqySUqmcDKl8vXlSm" +
            "7XxAZjVRqeWyWb5hJFWfrLiCw65/aMfP2xdaSSw1Ho/z4IMPsGPbVr70pS/iOg5/8tk/5tLICM8fOkg4EvUxOKlj+lXowLlcjvRS" +
            "GjNg1q7XF+g1opbP1ktoaBr0t7m89cZuNm65jsXkLOOJLC0RSby5FfQgKp/kYsIhpufo7uumob3PO3zkon78YnphIcdbHU889FqV" +
            "/VczGRhXoxxRr+L9n4AJmFJyKGtx71jC/sbBi7GhNbtXuUGVNKbHnuLQcxMcvejS1R5g587NRBtW4DgWujXG+LRFY8ijs0lxZlJi" +
            "K5OaJ2q9Vp1/qMdxSz56sXhTlVLqua7P6bVWLRStImuG1vGud72L3/7t3y5PHOo4jlMjjsjSedb1PFZ0d5NaWCK9NA9ohMIRDN2o" +
            "tqDwm1b4J9IqIKas+tUs098qA471nmp140GiTi3oCjRGXw9csUwOqIJbaL72aqkXB+pKC1XVCaMqqepoxuIKlYAQGsVClvf+6/ey" +
            "bftW1g+tI5GYKdFGzQB/9Ok/5Dvf+W65HSiqCdlPBKuwmA3TQFBqE0K9ErAf/a90cKSCsGnR3y7oaxZ0r2inoEKsX9vHzNwcibkl" +
            "elcvIENdDA50cX7yImcnHbpHzrpHRy4Yjz4zM5wp8m88qZ57LRl+6s1SAYirl83K3oNq0nLFNy6Npe6aHB/vI3fJeezpaX066XDL" +
            "rgZ233A9ObeFgG6h50/z2DNTnJ+y2TkU4K5b1xMIBJhNLGArvTbpRz05RFY9oisLvjwQ5LftrFnZYpgmhVyWj33842zYuIGPfuQj" +
            "vsDxtZLKk2i24/Lnf/on/NGnP01zazu6bjCbnKdoWQQCZrVTUbMer9FXNc0HQvp61ULTl0mZqWpQVFx7qHIc/BwFrZ5Hf4W2ZPXn" +
            "mqi1Pyt4hv9Y46uoNK1myFKR8i6BjbJec19doQ2r6dhWnre89W1s3ryZL37xi8QbmgHB+Ng4H/v4r7N336OMjowRDAZK+gn+gK4b" +
            "E6+pOL04jFR51qPcRXBdogGbt+xupyMmODKcoyGiaO1oJRKN4GVnuTxfpK8Vtm3bQqyhhfz8CPMZ6Rw+NW8eODL9XM7iDqm4WI4r" +
            "92psrq91daD9pE8SrzBTqZeazV7iB/jWY9mGXKU8Ie4+cuLy/d98eMbMOqb3C+8cULfc81Yau7bS1SrJzR3h0adnmV4Q3L0zzHXX" +
            "rWPGG2Ldlk388s+1MtThETIlcvm6qABA1RazVr8DilrZXCGkFAsFVq0Z5FOf/AT/5/77SS8tEgyFfRJiqm5XjUbCfOYzn+Gzn/1j" +
            "fusTv8W3/+7bPPvMU7z/Ax+gUMhhGGadiUnFbKTSZRBaaSahlhhEPRbmo6sKn/twVfew0nP3/6zal6w7TNSN91ZaaFVNPalerPMn" +
            "VJ2xZyX4i1aRbCZd9jBQtfarEDW9R1EzABVC59ChQwys7Oemm25mfm6GQj6DpxRuWRpclq21X6T7VfUq9AuP1q89RW2yTwhBJKTY" +
            "stLlfW/rY83GG2nrWoFhKMYmF7CtHAUvQFdHC1IphkcXcHILdPStUX0DA95s0jFHE+79RU/crSDF6zDY81pWB/qrzUivM5GgMolv" +
            "ScQ/Oh7C0OSdA0PbxMo1271i6qR26shTPHk4C5rGvdcF6FuzjsliHxEjx9rIBcYTRcYSDr1tEqvgkLcUQjPqFGTrQDhfCVsNAt9O" +
            "KZVHNBImFAzwP//2f7K0lC2JX5RL1HrQsdRum52bJxCM8KEP/Vt+4T3v5oc/+D4zl6eZmpwqsw3L03e+a7Adh0Iug2M75VFnA03X" +
            "6sZi/fpUwkdR1vzCldWqp2b9VRugorZ7L0vUwtcyrfxM10tSajUhjvqqQNNLbdE9e27mVz76UZ568smyNLdWJ18mRE28VKEIBIKM" +
            "XLrITXtu4cMf/hAHDj7Hth07+PJX/gfPPXeIL3z+c0TKGIBQfuHWmkGHWFaFlfgZta5ERQOyLe6wukPS26yzYU0zadlFU0xQTM8x" +
            "u2DR3BQh1tRBZ2uIidEJJuccetsNb3re0r710Eltat75dNbiP6GUzWs0z/+KYlGI16yqeDO8Kqid1OC90YD25Ttv6m2JMOceOW0Z" +
            "zXF4z12ttPRv4/B4lJZQlrXhCxw4vcgjz5daSXfcth3PynHs2FnG5xQZx0TKsvuSqhsirSnkqPrUUKmUbNvBdQqYwUiJdea5NVBN" +
            "qmpbSQiBYRiklxb53F9+gfe8++cYWjOI45SGZ8KReJVpWAH+NE1QLOZZv2ETu3bt5Pz580xOTjGTmMWxLMLhUG3MVfnEfiqVh1YK" +
            "Nim9qga+khW5rNr/p+t66YhQZiF6nusbp11+fi4FlOO6uK4kHA5WlXf95bZhGGTSS7zz59/FP/7Dd9m6fRenT50hEgn7JjD9VYQq" +
            "9/R1XMehta2Fv/7yl7l+9w1ks2me2L+fT3ziExTyRQwz4NP0V8s6EaIuKOrl3kszHJqyWd0puP3GQTLpIifPjHLHzgYaBm4EFSI9" +
            "eYDHDs2wbmUTb3vnO1BGkOf2/z+OnZ51MULGhSkrlUrL/+ApHqTePOFN9TJeD7bRVaoElFAYEh7M2uro3qfGv9rWqN+8ulPz3n1X" +
            "l9Y1dLOQgS62uBfQ0sM8eiTDgTNFmptCXH/9DiKxRnpXuIhsEOVlWSxIplPgYdadj6vgGz6HMd8OI6XCNE1CoSCelFVNwWpQipok" +
            "tVIKx7YwTJO77ryDffsexXFsWlo7sCyrRMip1MJCVc+prmNz591385ef+wvOnj1HOBxmcWmR//Hlr/A3f/OVUuKoaBmW+9rKD+aV" +
            "S+/qzIIvj4lytZLN5nx6BhIzGKrKmIt64wEM3aBQzHPXXffw9rffyx/8wadxHLtOJFSIEpofCIV59plnmU8tcs/dd3HihaNoWrT6" +
            "HCsAXXVOQpWAPcM0mZub593vfg/9/X3ksjmScwnCkThmIIjruaU5ivL9VEk9oh7hr5suUIqAAY0RRVccdm9qoKWzHxkoYpojjF7O" +
            "c13/EmkZp6Gtg4boLIlklvziNL2bblZ9q/rks0cSxvii8/RSVn3QUwy/WqT/tYy1lyMa8k9iAG+WNKYqUjlKDRc9cUcqx32JJfSp" +
            "Qr8INvV7IVJE8id5/EiKI8N5eldEuGnPTsKRGN2hUaYunODRw1miMYMPvLWT23d20hSy0YSslsoCVdeOE3WT8zXKqOu6KClrZ05R" +
            "A8sqv1dRKNq6fQcbN27ke9/7LkKUmG5VjmAFcFT1u9eOnTv5/g9+yMYN63nb23+G+z5/HyOjI2iavoxIRJ30f9U6rFza187EpUrD" +
            "cz36+vr55Kc+xZ/82Z/yl1/8Er/zu79PZ+cKPE+WLNr8rL7y33Jdl+7ubj7yK79CJBKsdjyWz1cETJNkcpbDh49w+513lOYmpEsh" +
            "nyOXz9eOJMuKK6kkwWCIaCTK1OQ06XSWhsaW6pFDK+MzyudcjA/3qD270r9cxyFiFLhts877bjFwVJCRGQvXXsQIhAmEG7g4bbGU" +
            "nCMcUHT1rqOnLUQi5TIxNuqdOXFaPPAP5/XhhLhvIePd4Un1qoP/5caa+GfeUOrll/RXlQfwOp0vyta1eI6rHlnKqzPHT03ctbiY" +
            "ijZ6o+7+5xPixCVLbB80ueeeWyi4IZq1MRITF3n0cJEV7QHu3d2KE93AioEhdqzMUFxKk7OhYKsy8Uf4jGCWnS99BjHLmYU1dFqr" +
            "ltmWXeQ97/lFNm/ZxO9+6nd8QOPy1rmoFpVmwOTjH/s4PT29hKINCGFw4MABThw/RTgcqU3IiXoh75oXolbV36+KZ5RdiuxikYGB" +
            "VTzwwNfJZDPks1ne+95f4B0/+7N8/ZvfLGni+ck6VGTSSv9+7y+9j4cfeoiJ8TECoWBdF6N6z8U8K1b08u5feDef+++fw7YKrFoz" +
            "RE9vD8nZ2RK4SY0vULpWrcTskxLDMKotP1lNslfuWJRmHeq9/2JhxaY+h7fd0sO6LTfSHUsxejlPvujS1x1DC7ZQyGaZnEnRGLbY" +
            "smmASHMvujOuhi8teJcm88ZjT56avzRT/KDt8jnhW3O8yV/a64VQCiGuZmKoHFYN11MPZixx077Hzz7yxe+MGacmpLhpW9x7+zvu" +
            "prNvE+tbk4xevMDDB21W94R41+1tZM11zBeaiMkJCpkMSsDtG3W29ysCwgIha4i+qqnC1nT1Ke9ItS67VD5TU2olcTgS55vf+Aa3" +
            "33orhUKhCvr5H1qlXC051Ug6u7pZMzjIqVMnGVyzmk/93u/yZ3/xX0sGmqjq9KPw73zKTwqSLxJLqVy7pmksLi4wv5DhN37zN/no" +
            "r/wyH/rwR7jh+l10d3ViFYrlJFhD1Us7MExNTmBZFoNrh8rtPx1RVhau7L7Sk2h6gMefeIL2lla+8Fd/xbe/+3959NHH+MD7/w1W" +
            "sYBhGNUji//4VH0kUlbxgUpyFT5GYn0rskwe8TyQFr3NRdZ2uvS2BxlY0UDKbmBJNtESU8ynFZmlHKbusWpVN+2NJvNLFlZmnFhD" +
            "o+eaXSJTxDg3ZT8ys6huUvAgpTmVq+7Y84ZiAFcDB6gborl6+aY0SKTUcMEVb5tOyT+MB63fSxa6DRUdcrWF5/TTx18Qh05JVnbq" +
            "3L2rgZQ2SFZ10BsdY3r0FA8/m6GzSWPzptUMbm1ly/g5Dp2YZzwlKDoamq5VZbdLcwB+5SF8YiC13b+yLCvKvvl8nnR6iWBZiVig" +
            "UD6CD74zvOO69PT20tXRymc/8xmOHT1c3Y0DgRCBQLA6TlspeGvsYVHfBqxLv+VA1vWyPoLDv//wL5OcT/GhD/47jh0/wdTkJKFw" +
            "yMcRKCU1z3URuiCZnCM5N8vmzZvLu71R1ges8QckkmAwyJkzp/j+w9+nu6uTR/c9wqf/y+8wMjJGKBwrDfvUkbFUHS5Q35Qsv1dW" +
            "gdUq4IwmEEoilSQUgFVtHpvWtNM/MMjZM+c5P7XE5lVzhFuzZJ1mGqMajuexmEqxeUeISKyf0fOnmUosqLmZGe/0xF7j7x465i6k" +
            "xWcdV/2hL17cN2uwXymmjZe0e7+54M2SdhYKx+UPFz1+8MPHR/5yZPQrN2xZKZlJSm/DSqnv3tZEtO9G0otxOo0ZMtPnePJolrYm" +
            "jTtvXMU8qwlpNmtWGIyMCZrigrlFj4l5G08EUapscqHV2l+VXUosM+NQdSL/JfagYZhV7rxS9edV/8Sc69j09fUhgC/91Zc4c/Yc" +
            "Z06f5sCBAxx+/vk63TrlI9WJOnkt30x7vdZnrXIRgltuvYXxsXEeeeQHfOG+z+M4DqFwBMd1KA8lVu9DEwLPtZmammTnjh2AWTU2" +
            "UdUqyeeuKyXve9/7sIuF6qoKhaOlCUv/mvM57vjXnd8Utq5UEhpoGlK5mFi0NWjEg7C+L8iOTStY0ntoaJmnMJpkeq5IX7tFVjTT" +
            "2xWja2KBpcU8QZkm1LiWVWt6vBPD8/oDe2eNy3NTBzMWH5eKg75K2X0z7/bq5VQAL7dcfyOTxBXQz0pUGFJxUApx65nR3CcnZ8Rv" +
            "9XeYjW/Z0+QN7XirVvC6RK+6wPDJw+x/Pkd7k8bNu1eSMQbRPYt44QQ/eHaWpYLHPbeuJtLQxumTFzlxboGZtEbR0zB1s57x56MU" +
            "iypQJX1EI1E3CowSPl8/VS3LpZK4rks4HGHfIz/klttuZ+fOHQwODvFz73wHa9cOcuCZZ9DDRn15X74O6Tum1GFsqpYsRPl68/kc" +
            "wWCAv/riF/jWN75efqYGkWgU13V9rsqquvMKrXQuf+HYUW7YvRvDNHBc50XjzNVngMA0ggQbQlUjVlU+0wvfqLA/kS4/FlSk2ypH" +
            "Kyk9NKFoiiv62iTdK3rp7+3g1LETnBq1GFq9BE0WkVgcgIk5h1UqR0tzP60NHfRdTDEy67E0P60CrWl5diSnJxbEUtF1/5srxZ8r" +
            "pZzXZdd/A4PHeCVZ41rrHPwTrY9SNaCU48Fn0hYPXrjs3Pe/Hi68/R3MsW294Y6cflb/0aGc0HG4++aV0LiZXEbRo51k34EEo0m4" +
            "87pWmtv6sbU4K3uSjE+k6GzVyRdhfL6ILUMlGS/hAwA1X9mtVNmopOZlUEbRqsmg5DlY07mvOUNrpNNpnn7yaZ5+8sfVGzODUYKh" +
            "8IvWTzVohB+ErO3ELOPeS6XIZbMUi0W6urrQdYPG5haKhWI1OOv08SoSYkoRjsT5/OfuQ0oX0zTKcmx+lV4faFoOas/Dp4pU7xxY" +
            "k0uTdUlL8wmkKKWVqNjSIShsulpN4iGPG9dG6V7dw4LTRnvbMLMLS+QyaaKNNvF4A12tQbK5Ag3mAh0rbyCbmKMhdlYVJg3v8QNT" +
            "xvTDX9OPn0//wIHfkJLzPozMfUO25pcBsqurmQB+Cl61akCq83mbn7kwmf2lr/yvvf9982C8O6J7REJ4t+xo0tsGdoEWI+Ye4plD" +
            "M4wmFDvWRlg5sIa0FUIvXOD5F8bxNMWurf0E4l0szI5x+uwMyYzBzJKGq2qDQqqykIVWgsaEVjpHS1X2rCu9L6WsobFl3oFWnuJT" +
            "KAwzQCAYquoHKkVpcEipFxl1VDoRFe3Cuv1Y1dqSJV89iaZpFAp57n3LPSST8wRDkXLwK8QyanD9jESJTJTPF6pnClmx966jP1Nr" +
            "qfo+39/lUD7fYFU1NfWxDqugoCQalLQ1avS2GPT19hBr7eeJJ57l2MUCLd0FMDU6WyKc0xdZylo0Cou2thbW9zdx7Mw0c4kk3WsL" +
            "hJu7PVsF9MRi3rg0szhdsPnPHuKB8mxBZde/5oG+N5QK/EoQ/TeAPry8XSgUnPCk+PrMvGUt5bmxOYa568bdsqNnQGamD2kHDp3n" +
            "9IjLxn6d3Xu2knHb0YqTPHPwDDlbce/17RjNGyh6ASjMcmkyw9ZVgh1DIeyixLIltuPhVgBBreIqXNcvrHMzFD7nGn9dWMUYZOlI" +
            "4HluTZhUvWiQoUaxvZJF1rJzU8UpVyrF1NQUlmWXEPlq+7Cmxuu32apPBrWA1eqkz8RPXAFCq2EUykegq47rKqqcgop4acz0GOwx" +
            "WLtCJ2K63LIpzIqB1eREOzPT47hWlk2DrcjgCsIixdjkAkJ5bN/SS//gZvILkxw/O0s8qnlNjXF++OPz+iNPTdoLWe9PC474kCfF" +
            "QaVUxfrZuxpr/1pstOvX1g29LglTAbqCrFTstxz5D3OLsuXEmeSW9MK8dnl8RJ645KmeFle89W030Lt2DyE5y9NPHWF40uaGDXG6" +
            "BjaR8aIEC+f40bPj5B3Bnp2drFi1hS1ro/TGUli2juZa5PIWEq0qQimE39GGZZwB6lxu67QH/e/X6YNUJgLrOfxVWvAysRFFvaV6" +
            "Ze8NBIK+aUNBvbCAf9eut8XyD/VUaMh1TLzlfqKilqAqwV4VSVPlikEDHQcdh5Y4bO5X3HVdK9t2bqcxZnLi3DTxiE5zays2cZZS" +
            "M+RyGTasbMQLdxMNWExPzJDJe2xa20pz5xqc4qI8fmJETaY0/fFnh8WhF6YeyBXV+13Jt4FcORbklTZV8VMcG8a1co5/nV8V7Wxd" +
            "Kk7mHfW+8ZnM/RMPn/lEW6Pxls5Gj5tv3+AN7rhdZJKXtbPHDzOdKLJjjcnaTUMs2I20m5McPjtKzhbcvr0ZI76KmaUwa+IJkmkP" +
            "3dR5551dTC+EOH9xiqWcQ6YoyFkl8dGqPlGdwbz/exA+sFtVdfI1agrHNZENzddxqFMGqOcWlFt5VUMTXyapeejVC44sq/zrwEQ/" +
            "doFQCKmqge0XLBE+fT21rC2sKn5/SqGUQyyo0RqVdLTHWTvQjJudZTSRJRwKkfcasFUaQ4Oi42LqNiFNo6s9TmIO0otpVq2N0BBY" +
            "SVfTUU6PS+Znk7KxO6WOnV/UZ3OCdMHaV7DkXygl9pUrKUOV1oP3k/C4ayUurgZWqPMv+yUptZKFgotKiK/ZjjxnOdr6kSmrK1v0" +
            "RGL0lPfc4TF6OhC33rqJ9v7tNAfTDB87yqkxm+1DEQbXryVptdAVnGf0wnkOX8izpkvQP7ST1q4OVjfNMp2wWd2l0dkAtu2VEWxw" +
            "y1Wn5icW1c0iKp8lVW0wpzLdVjtrlzsI1A/F+P3wrqQ+5LcMq8l21R8tlrvv1A/b1CP4ok4MtPa3S/hHqfZXlGYoNE0QMhVhzaEx" +
            "7NLRIGiOCvasM9h98w0MrFqJtXSJo8M5+toNzMYePNfi8nQC04CVPXEsrZWQlufCaIJYUGdo7SDxpiYWp8/K6dmCnF2U+kOPndZ+" +
            "fGjkZM4SH7ds9UmluCQqXujXGJtPvM6fY7wmmehVpKZrgGNQkZTQhVLK8XgglVPfW7i49P7zl/b/ZnODvnlFk8a9OwbU2u13yfTS" +
            "gnb89FHx/JkM3W0GN90wyJzTRYPKk0sN88SJLE1RxZYt68iIFhrcMxw9v0Aqp3Hz1gBdKzcytWCQmz7FidECSkEq45GxBC6GT6JL" +
            "XuELqyWAqv9A2Rm52j9fri3os/4WV2iflEr3csAqsYywtfx3FcstwoU/6JclpLLDammiQgmEkDiuiy5tmqIa7U0G8YBi46oI8d4t" +
            "UEzy2JPnSOVCDLgOC2kbM6ATDZW6JqYucXSdUNAgk3dwrRwrVsYw2/p44ukXSCwUlLIWZKEY06YWdS2RFrwwnj6ZLfJ5IcTXVW1k" +
            "95oL/Ne72qh8p8ZrcpHq2rnhV5JQyr/jqWpVpGwF9zuIrycz6v0FR/vwN36Q2nNm5kl9TYfDwWMzntI0bceGDtHefx2N0iA9+jgP" +
            "PbNA0YJ1O3opmL3EtEXys5NMJT12Den09XUx7nTT3z7HyLxioeDxzt1NBFsGSM9PcmEkyWxaJ1uwSWUltlcS/1CUzE6qOKKqcAtE" +
            "tZNQDdjlsl6+M7tSos7mvFL6+91uWS6cWj56VO3X/UAfvoEcJasVgVSyzGqUKOUSNqEhWtrtW6OK7t4+1vRGicgp9h7IE45GibZ0" +
            "YCWzRIIKIVx0XBzNwAwEMMpApVAe0UiQSFhnNmVTyNn0REMEA5rqajTlfNrRH953TD8+8gzTicVnbJe/tR2+DsIu329VrOON3HSu" +
            "FWKdupbbgOJ1zoZXwAc0pZTtKXV/Oi/vz44svuXi6HOfaIiKu2JRU9+2WmNo+w1uvLFFK8yd1E6OjDE1L7huQ5RNm9YzlwsTss9x" +
            "6OwiTXGNPdsbyRr9NBsuoeIEh84XaAgqwq19iIZerm9bZHw8SUeTxs/esZbJ2TwT49NMpxSe8sjnLVwMMEw8TyAVeOU2YCWYNWrK" +
            "uJUdWfMdD6jTQRU1fv2LzDaFrzwqjQMLX/kvVSkh6OXjv17uVLi2gyEcgqZOJKoRDUB3e4Ce3h7iYThy9BLrV4ZZs2VjyYhlcQrL" +
            "9sjlbRpcD0MPEAlqOJ7CdiSWUoQNga5ppHMFtnboRKJtXDxpMDEjsV1HBjRHjk3MG3NpT59KKe+54ckfWS5/AezzfcMVgM+7Ftah" +
            "uoZi6TVJAP/cHPIrmVNWb+zDVf5EQIkFu89G7JvPsTXvuP/xufP6z81+7UDnzdfP0qouqOMj0hvsEfo9t60Vsa5BGhIX2P/4GBNJ" +
            "wZ07DQKxbrL5OH2hSU6en8eTkt1buvFCnbSrSS6OJjg9abFlYxeiZSPbWifpjSZ4+DmHPVsbMGIrsXPzXByZRSlwPI1MEbJFh2xR" +
            "UnQEruOVpqK0AKapI2XpSFBVAS77E2pardMuZT0OUDqb+3AFoVASPM9F4CGERjyqEw2URDRjEQNDuJiaoq1RJ9I8QFezRnZunEsJ" +
            "l5u3NWO0rSeVnKPoXqToaBRsF1PzyOUlWUtRdEtJJhSOEA6ZpDI2tmPR3BYhmzFQUmFbHk0RjXhHu+pdEfKGxxb1c+MF7ckz39fO" +
            "jcwnLEf+Y9HiS64njpdLHCFAU68w8H+agHH1UrsAr/gD1Kt7f3mGej12/5f4Gcq3eHSUkgqO5y31kbwlf39mfvoDx05Mf6Cz1dwa" +
            "Cwnjtp1NNK682dOUw/jwIe3YBVc0xxWDA+2ohs20ahnmpyZ44YLFqq4A3f39LDmSpsA0z0xYNMZMVq0ZwLEd8KY5PmITD0lW9HXh" +
            "xNcTK57m/Mg0mg637dmOMprITp/iyRfm6GjWMUMtZHIuwssyu2DTFNfxlIFUGpm8i+0oLMcpGfxoGrqmMPXSlGJJ4k8jEtQIGqXE" +
            "YAQMLFthCod4VEcLNNAecZhbcmhuUKxeM0RjQ5Qzx4+TWChy+85+5sNbaSTJxfkxCmUvRc9TWLaD7crSQJSgZPRhK2xX4bkOQd0j" +
            "HAygC7AdSWPEo60lij1ngkB5nisFLuPTS/roVM7IFRT7j+aPL+ayXxOCryklEuWvrJK0PfUy+/lXc83Vuw1fvYr45caO8VJ37KsZ" +
            "lK9l22X5g/5J1/0KPqOymCogUkIi/lvB5fPjs+7d0YD6pe/9aP5nDg5/p3PLqhBLsxkCAc29abMmYiu2alqsTYSK5/j++TmUlOzZ" +
            "0UugvYfg/BgTiTQTCZvBNd1EGhuJeUnmLicZm5XcuDGMHu0DL8PoyAQTcx4bB1txjHZMUWQpm8P2HNas6aOjfyuGmyI/c5zvPpWl" +
            "u7uJjVt30kSC4yfOcXrCYsOaXvSmXprVGOPjs9iex7q1qyDQgcyOc/jENH2dQQbWrMfRGzh46CjKKnL7rZuwAivodE/x98+kSBVD" +
            "rI914ngF5rOyTIXWkK6DEgWW8iUbLh0BusDzoGhJio5CoSOEpCEsCJslH8Whtf14uSRhwyUaFMTDSjU3x+VsIKJsVxojs4b+1//7" +
            "aS5OZhOZnPuwI8UDlqMeE0J4ZcBRrxQ1L3fHVy9xjb+ajerVBP/LWa8vN0kYL3XHftOoBC27+Ktw3bL2HJUOuFKxN2OxN2N7nclT" +
            "kz9z7hw/3xA374yHZcPIXIyGpEl/cM6bGB9hYlaK1T2GtmrddViimcXZJ3nqvE0spHPz9UO4ZojG3BTPTxSJBFz6BjooyhiGfZkz" +
            "I1mCAZ2BlT1IDCjMcG48Q3MsQGtHD3lL0WOmODNro2sQbmjHkkEKVpaplI0Cmrv6MWJttBbGeSoliYUFje39KLOVvD3JbEaxoiuI" +
            "irSTzUiWcg7tEQNlNKKUTtF2Kdge8ShIIXBtm1zBKyn9EEBDYOouFecCXdNQQlC0bYRQNMc0VvY0YaosMxloCGvEwxAO6rhEZDCo" +
            "KdvxGJ9O66cvH9IPHppkIkm64Hj7i9bi/1VCPCyllqh9DcrA18e/mkGm3qQx8U/dx8s6AlxrY8Hijf0iKvoDgspYuiLhIr6adfhq" +
            "fsHpnVsSv3hpZuHOx57/f3eu6o7EA8JCKcnGDX0y0jkk5ciTYnp2SRubtcWdO5sZGhokk0oyMZYgmdbYtCpEY9tq8lJweSLB9KxF" +
            "X28T4VgLurBYWkyRTEu2rW/CCDWgbAtTLTG3pOhoCdLR2QFunmRqgbEZh4HeBsLRKHhLpNM55tMeA51RLBmGYpa55AKhgE5XawRP" +
            "mRTySfIFm6auCEYwjPBspPKQUhIOm+iBAK4lcT1FOCgoSJOiI/Fw8DyIBaGhMUTnYC/FxSliAUVXk0lbcyPFTAGllNIMIU3dU25+" +
            "STt9KaWdnXC5nIL/89BoZjF9YX/RYb8SfEcpNVnbnZTuS8bXxIjuK8G5rvZafinxarycm1CvBAB8HY8Ob2BC9XzNNl2UeC6T0lP3" +
            "Afct5rzeI+czb4mFxM9Ggtrubz0y03to+NvayoZFLk1JWiKet2vneiW1kHCTJ7STl2wR0DzWruqhp38TdvYyR56cQmiweX0nLW1t" +
            "BO0pRucWMXSNzo5mcpZGi7nA7Gya2QWLlf1dmKEoAXuWRCpHvihpampAaiaNepo5x0HXoCEWpuCaGG6S6TkLU4eWxigFI4DyLDTl" +
            "EgyFKXgmIbVIruCQzbtEoyEi0RDFgofnKYKGoDEepaOjBTF7Fg1FLASRcJBgMERId2kIoSIhJcOhgErNIyaTnp4uCv3EJYfnPvdd" +
            "hsczk5bLIaV4yFNin0KbpNal0KjJcF1zPfxXWeEvt0l81X/vSvHxzwqCvJIP/WcBwH9Z7UUFuKqGFWjlTtokiK9mi+qr2aKKzy7l" +
            "dg9PDL8tZIrbG6P6psaIFvm7x6ZY028hU5c5exm5sh25cmgz4ZApxk6d0i4nimJVu862DQM09/axePYUs4sOg90G2zb1k9dbMZPD" +
            "PH+pSCbn0t3TQWM8RCSX5mjaJh4RrOhsJmAYRLUiwxmH5rCivb0BAgFkMUdyySNoQiAWI9QUJzlpETQUDY0RwuEIZnGO8ZRNsejS" +
            "1xpi59oVXCgOEwl4tDcGaG+JEWiKsDBrA0oZGlLXhFLKI5OztKyFdmbS1c9/50ccP3uZyzOFvO1yyvF4wrKLP1RwSCkytUepqs/Q" +
            "999P/etVVRL/RPJ4RYIgP3UP9/X7KP+C1cqLWQEZ4DGEeMxyFLNLbn8yza4L0xdv+7F+cUcopG0JmqLF8TTt+09O0r9iibMnR1jI" +
            "SXX79V2ye3CbMmRBnJq+jO0q7ZaNjaxYuVbML+SZPp/k0oxDc9xg1+ZeYi1NzJxcwnYUa3uD7NqyEoItpMeOM5NyaYxA/0Av0Y52" +
            "Lhw9hmVJuloMOru6aOpo4OLRHAETBvtirFjdxczwCIsZG0NAR0crwUhc4VkETSE7WzRa2hqUHQyKdN7TFrNSeErXf/hsgpm932Ns" +
            "bJpMXqQuPL14wrJSR13Fj4HDwHgdQaFE1hH/0oL+1XYYKnMgLzd5vGkTwMvdyV9pWfUaVQyyHjxEK/N9PaUY9xTjCPH3lgQ7J1s0" +
            "TWyZT3s7T40d32oKNoVC2lAkSNP+Yxl9JLOPzgaXi2czoDzija0UXFOp7CTJhYwsOnDHzib6+3vF0tISicQCnhRsW9ek9fSvYmkx" +
            "w/jiPHMLkqG+IM1tPYRCCqewSMDUWd0bp7O7D4mS2UyGUECjozVMLBZRhspi25KwiWYEA0xNzYjxqRQFR9MvJDQS/3CUy8mDTE0n" +
            "WcrIRU/K4UPD06dcj+PAEeAEqFQ98xAhULp6hQj+m0yu7nUBvl829nCNyXldc4DfVX4+GjXnrbodr+LDh1LNCNag6NVgi66xJRQU" +
            "baGAtsE0DDMSDrSGTYnnORQsyaqeCIPrtyCtBS5dvMT8osst13WyatMe7Owcx48c5MDJIts3NHLj7fegSYvDTz/OyGWbXZua6V+/" +
            "m/nkInv3PkvR8di+pQ9bNTM7eYGZ+SKOpwgGg2Ry9rzleI4Q2hnLVUnLkiek5ISESeAisLDcncd3NKq5kFzLQPBLsG+vCa6+MZyW" +
            "V3d7b8IU+lOe9StdhQr13lN+t416Ln8TJRvqrYCuaewIGKLF85QSHjvRaNZNTZk6wvVYpwkZDxhaRYoUSUnYNKBJDEND14WyHEQ2" +
            "52Y8yTlVIg8Kx2WhvIMLQxcpITjqSeUpxXGlcIBFv3cCdU4CpYlT3w6v3hTf6Uu4oDfiml9yJfsSr///A8ThtimZO3XdAAAAAElF" +
            "TkSuQmCC";

        private static Bitmap emblem;
        private static Icon trayIcon;

        internal static Bitmap Emblem
        {
            get
            {
                if (emblem == null)
                {
                    try
                    {
                        byte[] raw = Convert.FromBase64String(EmblemB64);
                        using (MemoryStream ms = new MemoryStream(raw))
                        using (Image img = Image.FromStream(ms))
                        {
                            Bitmap b = new Bitmap(img.Width, img.Height, PixelFormat.Format32bppArgb);
                            using (Graphics g = Graphics.FromImage(b))
                            {
                                g.Clear(Color.Transparent);
                                g.DrawImage(img, 0, 0, img.Width, img.Height);
                            }
                            emblem = b;
                        }
                    }
                    catch
                    {
                        emblem = null;
                    }
                }
                return emblem;
            }
        }

        // 트레이 · 창 아이콘 : 실행 파일에 박힌 app.ico 에서 꺼내 씁니다.
        internal static Icon TrayIcon()
        {
            if (trayIcon == null)
            {
                try
                {
                    Icon src = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                    if (src != null)
                    {
                        trayIcon = new Icon(src, SystemInformation.SmallIconSize);
                        src.Dispose();
                    }
                }
                catch
                {
                    trayIcon = null;
                }
            }
            return trayIcon;
        }

        // 지정한 자리에 size x size 로 그립니다. (모서리는 이미 투명하게 뚫려 있음)
        internal static void Draw(Graphics g, int x, int y, int size)
        {
            Bitmap b = Emblem;
            if (b == null)
            {
                return;
            }
            InterpolationMode oldI = g.InterpolationMode;
            PixelOffsetMode oldP = g.PixelOffsetMode;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(b, x, y, size, size);
            g.InterpolationMode = oldI;
            g.PixelOffsetMode = oldP;
        }
    }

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
    //  4-C. HUD 설정 저장 (%APPDATA%\TOPGUN\settings.ini)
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
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TOPGUN");
            return System.IO.Path.Combine(dir, "settings.ini");
        }

        // v1.4.0 : 설치기가 옮기지 못했을 때를 대비해 예전 위치도 한 번 더 봅니다.
        private static string LegacyFilePath()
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
                    p = LegacyFilePath();
                    if (!System.IO.File.Exists(p))
                    {
                        return s;
                    }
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
                sb.AppendLine("; TOPGUN 오버레이 HUD 설정 (프로그램이 자동으로 저장합니다)");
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

        private const string HintTextBoth =
            "F8 포병 · F9 HUD · F10 색 · F11 모드 · Alt+4~7 연동 · Alt+8 기체 · Alt+9 조정대상 · Ctrl+Alt+R 변화율 · Ctrl+Alt+방향키 이동 · Ctrl+Shift+F12 종료";
        private const string HintTextHeli =
            "F9 HUD · F10 색 · F11 모드 · Alt+4~7 연동 · Alt+8 기체 · Alt+9 조정대상 · Ctrl+Alt+R 변화율 · Ctrl+Alt+방향키 이동 · Ctrl+Shift+F12 종료";
        private readonly string hintText;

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
            : this(true)
        {
        }

        // withArtyHint : 포병 MFD 도 함께 켰을 때만 단축키 안내에 F8 을 넣습니다.
        internal HudForm(bool withArtyHint)
        {
            hintText = withArtyHint ? HintTextBoth : HintTextHeli;
            cfg = HudSettings.Load();

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            Text = "TOPGUN HUD";
            Name = "TopgunHudForm";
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
                Txt(hintText, surfW / 2.0f, surfH - 22.0f * s, 11.0f * s, A(c, 0.70), false, true);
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
            Text = "TOPGUN 포병 MFD";
            Name = "TopgunArtyForm";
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
            title.Location = new Point(30, 7);
            title.Size = new Size(136, 18);
            title.Font = new Font("Consolas", 8.5f, FontStyle.Bold);
            title.ForeColor = ColAccent;
            title.Text = "TOPGUN";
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
            // v1.4.0 : 헤더 왼쪽에 TOPGUN 클랜 마크
            TopgunArt.Draw(g, 8, 6, 18);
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
            title.Text = sph ? "TOPGUN · SPH-2" : "TOPGUN · L81";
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

        // v1.4.0 : 고른 모드에 필요한 단축키만 등록합니다.
        //   · 헬기 HUD 쪽 : F9 · F10 · F11 · Alt+4~9 · Ctrl+Alt+R · Ctrl+Alt+방향키/Home
        //   · 포병 MFD 쪽 : F8 · Alt+0~3
        //   · 공통 : Ctrl+Shift+F12 (종료)
        // 등록에 실패한 단축키 이름을 돌려줍니다. (다른 프로그램이 선점한 경우)
        internal List<string> RegisterFor(LaunchMode mode)
        {
            bool heli = (mode != LaunchMode.ArtyOnly);
            bool arty = (mode != LaunchMode.HeliOnly);
            List<string> failed = new List<string>();

            if (arty && !Register(IdArty, Win32.MOD_NOREPEAT, VkF8))
            {
                failed.Add("F8");
            }
            if (heli)
            {
                if (!Register(IdHud, Win32.MOD_NOREPEAT, VkF9)) { failed.Add("F9"); }
                if (!Register(IdColor, Win32.MOD_NOREPEAT, VkF10)) { failed.Add("F10"); }
                if (!Register(IdMode, Win32.MOD_NOREPEAT, VkF11)) { failed.Add("F11"); }
            }
            if (!Register(IdQuit, Win32.MOD_CONTROL | Win32.MOD_SHIFT | Win32.MOD_NOREPEAT, VkF12))
            {
                failed.Add("Ctrl+Shift+F12");
            }
            if (arty)
            {
                // Alt+0 (맵 보정) · Alt+1/2/3 (슬롯 선택 또는 커서 좌표)
                if (!Register(IdCal, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk0)) { failed.Add("Alt+0"); }
                if (!Register(IdAlt1, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk1)) { failed.Add("Alt+1"); }
                if (!Register(IdAlt2, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk2)) { failed.Add("Alt+2"); }
                if (!Register(IdAlt3, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk3)) { failed.Add("Alt+3"); }
            }
            if (heli)
            {
                if (!Register(IdGyro, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk4)) { failed.Add("Alt+4"); }
                if (!Register(IdInvert, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk5)) { failed.Add("Alt+5"); }
                if (!Register(IdPitchInv, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk6)) { failed.Add("Alt+6"); }
                if (!Register(IdBall, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk7)) { failed.Add("Alt+7"); }
                if (!Register(IdProfile, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk8)) { failed.Add("Alt+8"); }
                if (!Register(IdAdjust, Win32.MOD_ALT | Win32.MOD_NOREPEAT, Vk9)) { failed.Add("Alt+9"); }
                if (!Register(IdRate, Win32.MOD_CONTROL | Win32.MOD_ALT | Win32.MOD_NOREPEAT, VkR)) { failed.Add("Ctrl+Alt+R"); }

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
    //      ※ 이 이름은 v1.3.0 이하 자동 업데이트와 약속한 이름이라 바꾸지 않습니다.
    //         (프로그램 안의 이름만 TOPGUN 으로 바뀌고 릴리스 파일 이름은 그대로)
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

        private const string Agent = "TOPGUN_Overlay";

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
    //  7-C. 시작 런처 (v1.4.0)
    //    · 실행하면 처음에 뜨는 선택 창입니다.
    //    · 위쪽에 TOPGUN 클랜 마크를 크게 두고, 무엇을 켤지 고르게 합니다.
    //        1) 헬기 HUD만   2) 포병 MFD만   3) 둘 다
    //    · 고른 기능만 HostContext 가 만듭니다. 나머지는 창 · 타이머 · 단축키 ·
    //      클립보드 감시를 아예 만들지 않아 메모리에 올라오지 않습니다.
    //    · X · Esc 를 누르면 아무것도 켜지 않고 종료합니다.
    // =================================================================
    internal enum LaunchMode
    {
        HeliOnly = 0,
        ArtyOnly = 1,
        Both = 2
    }

    internal sealed class LauncherForm : Form
    {
        private static readonly Color ColBgTop = Color.FromArgb(17, 23, 32);
        private static readonly Color ColBgBottom = Color.FromArgb(7, 10, 14);
        private static readonly Color ColInk = Color.FromArgb(236, 242, 248);
        private static readonly Color ColDim = Color.FromArgb(140, 155, 172);
        private static readonly Color ColGold = Color.FromArgb(232, 196, 96);
        private static readonly Color ColLine = Color.FromArgb(46, 58, 72);
        private static readonly Color ColCard = Color.FromArgb(16, 23, 32);
        private static readonly Color ColCardHot = Color.FromArgb(26, 36, 49);
        private static readonly Color ColGreen = Color.FromArgb(62, 224, 166);

        private const int FormW = 500;
        private const int FormH = 636;

        private readonly Font fTitle;
        private readonly Font fVer;
        private readonly Font fPrompt;
        private readonly Font fFoot;
        private readonly LaunchCard cardHeli;
        private readonly LaunchCard cardArty;
        private readonly LaunchCard cardBoth;
        private readonly Button btnClose;
        private LaunchMode result = LaunchMode.HeliOnly;
        private bool picked;

        internal LauncherForm()
        {
            fTitle = new Font("Malgun Gothic", 16.5f, FontStyle.Bold);
            fVer = new Font("Consolas", 9.5f, FontStyle.Regular);
            fPrompt = new Font("Malgun Gothic", 10.5f, FontStyle.Bold);
            fFoot = new Font("Malgun Gothic", 8.5f, FontStyle.Regular);

            Text = "TOPGUN 오버레이";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(FormW, FormH);
            ShowInTaskbar = true;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = ColBgBottom;
            ForeColor = ColInk;
            KeyPreview = true;
            DoubleBuffered = true;
            try
            {
                Icon ic = TopgunArt.TrayIcon();
                if (ic != null)
                {
                    Icon = ic;
                }
            }
            catch
            {
            }

            cardHeli = NewCard("헬기 HUD만 실행", "파일럿용 · 조준선 HUD · 기울기 연동 · 착륙 가이드",
                "추천", ColGold, 312);
            cardArty = NewCard("포병 MFD만 실행", "박격포 L81 · 자주포 SPH-2 계산 창",
                "", ColGreen, 402);
            cardBoth = NewCard("둘 다 실행 (통합)", "헬기 HUD + 포병 MFD 함께",
                "", ColGreen, 492);

            cardHeli.Click += delegate(object sender, EventArgs e) { Pick(LaunchMode.HeliOnly); };
            cardArty.Click += delegate(object sender, EventArgs e) { Pick(LaunchMode.ArtyOnly); };
            cardBoth.Click += delegate(object sender, EventArgs e) { Pick(LaunchMode.Both); };

            btnClose = new Button();
            btnClose.Text = "×";
            btnClose.Font = new Font("Malgun Gothic", 15f, FontStyle.Bold);
            btnClose.ForeColor = ColDim;
            btnClose.BackColor = ColBgTop;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 38, 38);
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(92, 46, 46);
            btnClose.TabStop = false;
            btnClose.SetBounds(FormW - 44, 10, 30, 30);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += delegate(object sender, EventArgs e) { Close(); };
            btnClose.MouseEnter += delegate(object sender, EventArgs e) { btnClose.ForeColor = ColInk; };
            btnClose.MouseLeave += delegate(object sender, EventArgs e) { btnClose.ForeColor = ColDim; };

            Controls.Add(btnClose);
            Controls.Add(cardHeli);
            Controls.Add(cardArty);
            Controls.Add(cardBoth);

            KeyDown += new KeyEventHandler(Launcher_KeyDown);
            MouseDown += new MouseEventHandler(Launcher_MouseDown);
        }

        internal LaunchMode Mode
        {
            get { return result; }
        }

        private LaunchCard NewCard(string title, string desc, string badge, Color accent, int y)
        {
            LaunchCard c = new LaunchCard();
            c.SetCard(title, desc, badge, accent, ColCard, ColCardHot, ColInk, ColDim, ColLine);
            c.Location = new Point(34, y);
            c.Size = new Size(FormW - 68, 78);
            c.TabIndex = (y - 312) / 90;
            return c;
        }

        private void Pick(LaunchMode m)
        {
            result = m;
            picked = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void Launcher_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Win32.ReleaseCapture();
                Win32.SendMessage(Handle, Win32.WM_NCLBUTTONDOWN, (IntPtr)Win32.HTCAPTION, IntPtr.Zero);
            }
        }

        private void Launcher_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
            else if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1)
            {
                Pick(LaunchMode.HeliOnly);
            }
            else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2)
            {
                Pick(LaunchMode.ArtyOnly);
            }
            else if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3)
            {
                Pick(LaunchMode.Both);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!picked)
            {
                result = LaunchMode.HeliOnly;
                DialogResult = DialogResult.Cancel;
            }
            base.OnFormClosing(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (LinearGradientBrush bg = new LinearGradientBrush(
                new Rectangle(0, 0, FormW, FormH), ColBgTop, ColBgBottom, 90f))
            {
                g.FillRectangle(bg, 0, 0, FormW, FormH);
            }

            // 위쪽 얇은 금색 선
            using (Pen p = new Pen(Color.FromArgb(110, ColGold), 2f))
            {
                g.DrawLine(p, 0, 1, FormW, 1);
            }

            // --- 클랜 마크 + 타이틀 -----------------------------------
            int es = 158;
            int ex = (FormW - es) / 2;
            int ey = 32;
            DrawBrackets(g, new Rectangle(ex - 18, ey - 18, es + 36, es + 36), ColGold, 16, 2f);
            TopgunArt.Draw(g, ex, ey, es);

            using (StringFormat center = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;

                using (SolidBrush ink = new SolidBrush(ColInk))
                {
                    g.DrawString(TopgunArt.Title, fTitle, ink, new RectangleF(0, 214, FormW, 32), center);
                }
                using (SolidBrush gold = new SolidBrush(ColGold))
                {
                    g.DrawString("v1.4.0", fVer, gold, new RectangleF(0, 246, FormW, 20), center);
                }
            }

            // --- 안내 --------------------------------------------------
            using (SolidBrush ink = new SolidBrush(ColInk))
            {
                g.DrawString("무엇을 실행할까요?", fPrompt, ink, 36, 282);
            }

            // --- 아래 안내 ---------------------------------------------
            using (StringFormat center = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;
                using (SolidBrush dim = new SolidBrush(ColDim))
                {
                    g.DrawString("고르지 않은 기능은 메모리에 올리지 않습니다.  ·  숫자 키 1 / 2 / 3 으로도 고를 수 있습니다.",
                        fFoot, dim, new RectangleF(0, 592, FormW, 20), center);
                }
            }

            // 창 테두리
            using (Pen p = new Pen(ColLine, 1f))
            {
                g.DrawRectangle(p, 0.5f, 0.5f, FormW - 1f, FormH - 1f);
            }
        }

        // 모서리 브래킷 (HUD 느낌의 얇은 꺾쇠)
        private static void DrawBrackets(Graphics g, Rectangle r, Color c, int len, float width)
        {
            using (Pen p = new Pen(c, width))
            {
                p.StartCap = LineCap.Square;
                p.EndCap = LineCap.Square;
                g.DrawLines(p, new Point[] {
                    new Point(r.Left, r.Top + len), new Point(r.Left, r.Top), new Point(r.Left + len, r.Top) });
                g.DrawLines(p, new Point[] {
                    new Point(r.Right - len, r.Top), new Point(r.Right, r.Top), new Point(r.Right, r.Top + len) });
                g.DrawLines(p, new Point[] {
                    new Point(r.Left, r.Bottom - len), new Point(r.Left, r.Bottom), new Point(r.Left + len, r.Bottom) });
                g.DrawLines(p, new Point[] {
                    new Point(r.Right - len, r.Bottom), new Point(r.Right, r.Bottom), new Point(r.Right, r.Bottom - len) });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (fTitle != null) { fTitle.Dispose(); }
                if (fVer != null) { fVer.Dispose(); }
                if (fPrompt != null) { fPrompt.Dispose(); }
                if (fFoot != null) { fFoot.Dispose(); }
            }
            base.Dispose(disposing);
        }
    }

    // 런처의 커다란 선택 버튼 (테두리 · 제목 · 설명 · 배지)
    internal sealed class LaunchCard : Control
    {
        private string titleText = "";
        private string descText = "";
        private string badgeText = "";
        private Color accent = Color.Gold;
        private Color baseBg = Color.FromArgb(16, 23, 32);
        private Color hotBg = Color.FromArgb(26, 36, 49);
        private Color inkCol = Color.White;
        private Color dimCol = Color.Gray;
        private Color lineCol = Color.DimGray;
        private bool hot;
        private bool down;
        private readonly Font fTitle;
        private readonly Font fDesc;
        private readonly Font fBadge;

        internal LaunchCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            BackColor = baseBg;
            fTitle = new Font("Malgun Gothic", 12f, FontStyle.Bold);
            fDesc = new Font("Malgun Gothic", 9f, FontStyle.Regular);
            fBadge = new Font("Malgun Gothic", 8f, FontStyle.Bold);
        }

        internal void SetCard(string title, string desc, string badge, Color accentColor,
            Color baseColor, Color hotColor, Color ink, Color dim, Color line)
        {
            titleText = title;
            descText = desc;
            badgeText = badge;
            accent = accentColor;
            baseBg = baseColor;
            hotBg = hotColor;
            inkCol = ink;
            dimCol = dim;
            lineCol = line;
            BackColor = baseBg;
            Text = title;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hot = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hot = false;
            down = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                Focus();
                down = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            down = false;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            hot = true;
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            hot = false;
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                OnClick(EventArgs.Empty);
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color fill = down ? accent : (hot ? hotBg : baseBg);
            Color border = hot ? accent : lineCol;
            g.Clear(fill);
            using (Pen p = new Pen(border, hot ? 2f : 1f))
            {
                g.DrawRectangle(p, hot ? 1f : 0.5f, hot ? 1f : 0.5f,
                    Width - (hot ? 3f : 2f), Height - (hot ? 3f : 2f));
            }

            // 왼쪽 포인트 바
            using (SolidBrush br = new SolidBrush(accent))
            {
                g.FillRectangle(br, 0, 0, 5, Height);
            }

            Color tc = down ? Color.FromArgb(20, 26, 14) : inkCol;
            Color dc = down ? Color.FromArgb(38, 44, 28) : dimCol;

            SizeF ts;
            using (SolidBrush br = new SolidBrush(tc))
            {
                g.DrawString(titleText, fTitle, br, 22, 13);
                ts = g.MeasureString(titleText, fTitle);
            }
            if (badgeText.Length > 0)
            {
                RectangleF brect = new RectangleF(22 + ts.Width + 10, 17, 44, 20);
                using (SolidBrush bbr = new SolidBrush(down ? Color.FromArgb(20, 26, 14) : accent))
                {
                    g.FillRectangle(bbr, brect);
                }
                using (SolidBrush bbr = new SolidBrush(down ? accent : Color.FromArgb(22, 26, 14)))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(badgeText, fBadge, bbr, brect, sf);
                }
            }
            using (SolidBrush br = new SolidBrush(dc))
            {
                g.DrawString(descText, fDesc, br, 22, 43);
            }

            // 키보드 선택 표시
            if (Focused && ShowFocusCues)
            {
                using (Pen p = new Pen(Color.FromArgb(150, accent), 1f))
                {
                    p.DashStyle = DashStyle.Dot;
                    g.DrawRectangle(p, 6, 6, Width - 13, Height - 13);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (fTitle != null) { fTitle.Dispose(); }
                if (fDesc != null) { fDesc.Dispose(); }
                if (fBadge != null) { fBadge.Dispose(); }
            }
            base.Dispose(disposing);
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
        private System.Windows.Forms.Timer keepTimer;
        private bool exiting;

        // v1.1.0 : 자동 업데이트
        private SynchronizationContext ui;
        private bool updateChecking;
        private string pendingTag;
        private string pendingUrl;

        internal HostContext(LaunchMode mode)
        {
            // v1.4.0 : 고른 기능만 만듭니다.
            //   고르지 않은 쪽은 창 · 타이머 · 기울기 분석 · 클립보드 감시를
            //   객체조차 만들지 않으므로 메모리에 올라오지 않습니다.
            if (mode != LaunchMode.ArtyOnly)
            {
                hud = new HudForm(mode == LaunchMode.Both);
            }
            if (mode != LaunchMode.HeliOnly)
            {
                arty = new ArtyForm();
            }

            BuildMenu();
            BuildTray();

            hotkeys = new HotkeyWindow();
            hotkeys.HotkeyPressed += new Action<int>(OnHotkey);
            List<string> failed = hotkeys.RegisterFor(mode);

            if (hud != null)
            {
                hud.Show();
            }
            if (arty != null)
            {
                arty.Show();
            }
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
                Balloon(StartBalloonText(), ToolTipIcon.Info);
            }

            // v1.1.0 : 새 버전이 있는지 한 번만 조용히 확인합니다 (게임 방해 없이).
            ui = SynchronizationContext.Current;      // 폼을 만든 뒤라 UI 컨텍스트가 잡혀 있습니다
            CheckUpdate(false);
        }

        // 시작할 때 띄우는 단축키 안내 (켠 모드에 맞게)
        private string StartBalloonText()
        {
            if (hud != null && arty != null)
            {
                return "F8 포병 창 · F9 헬기 HUD · F10 색 · F11 모드\n"
                    + "Alt+0 맵 보정 · Alt+1/2/3 좌표 찍기(보정 전엔 슬롯 선택)\n"
                    + "Alt+8 기체 프로필 · Alt+9 조정 대상\n"
                    + "Ctrl+Alt+R 기울기 변화율 · Ctrl+Alt+방향키 이동\n"
                    + "Ctrl+Shift+F12 종료";
            }
            if (hud != null)
            {
                return "F9 헬기 HUD · F10 색 · F11 모드\n"
                    + "Alt+4~7 기울기·착륙 공 · Alt+8 기체 프로필 · Alt+9 조정 대상\n"
                    + "Ctrl+Alt+R 기울기 변화율 · Ctrl+Alt+방향키 이동\n"
                    + "Ctrl+Shift+F12 종료";
            }
            return "F8 포병 MFD 표시/숨기기\n"
                + "Alt+0 맵 보정 · Alt+1/2/3 좌표 찍기(보정 전엔 슬롯 선택)\n"
                + "Ctrl+Shift+F12 종료";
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

            // v1.4.0 : 켠 모드에 해당하는 메뉴만 만듭니다.
            if (arty != null)
            {
                miArty = new ToolStripMenuItem("포병 MFD 창 표시/숨기기");
                miArty.ShortcutKeyDisplayString = "F8";
                miArty.Click += new EventHandler(MenuArty);
                menu.Items.Add(miArty);
            }

            if (hud != null)
            {
                miHud = new ToolStripMenuItem("헬기 HUD 표시/숨기기");
                miHud.ShortcutKeyDisplayString = "F9";
                miHud.Click += new EventHandler(MenuHud);

                miColor = new ToolStripMenuItem("HUD 색상 바꾸기");
                miColor.ShortcutKeyDisplayString = "F10";
                miColor.Click += new EventHandler(MenuColor);

                miMode = new ToolStripMenuItem("HUD 모드 바꾸기");
                miMode.ShortcutKeyDisplayString = "F11";
                miMode.Click += new EventHandler(MenuMode);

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

                miRate = new ToolStripMenuItem("기울기 변화율 HUD (각속도 · 각가속도)");
                miRate.ShortcutKeyDisplayString = "Ctrl+Alt+R";
                miRate.Click += delegate(object sender, EventArgs e)
                {
                    hud.ToggleRate();
                    UpdateMenuText();
                };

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
            }

            menu.Items.Add(new ToolStripSeparator());

            miUpdate = new ToolStripMenuItem("업데이트 확인");
            miUpdate.Click += delegate(object sender, EventArgs e)
            {
                CheckUpdate(true);
            };

            miQuit = new ToolStripMenuItem("종료");
            miQuit.ShortcutKeyDisplayString = "Ctrl+Shift+F12";
            miQuit.Click += new EventHandler(MenuQuit);

            menu.Items.Add(miUpdate);
            menu.Items.Add(miQuit);
            menu.Opening += new System.ComponentModel.CancelEventHandler(MenuOpening);
        }

        private void BuildTray()
        {
            tray = new NotifyIcon();
            tray.ContextMenuStrip = menu;
            tray.Text = "TOPGUN 오버레이";
            try
            {
                // v1.4.0 : 십자 대신 TOPGUN 클랜 마크(app.ico)를 씁니다.
                Icon ic = TopgunArt.TrayIcon();
                tray.Icon = (ic != null) ? ic : SystemIcons.Application;
            }
            catch
            {
                tray.Icon = SystemIcons.Application;
            }
            tray.DoubleClick += new EventHandler(TrayDoubleClick);
            tray.BalloonTipClicked += new EventHandler(BalloonClicked);
            tray.Visible = true;
        }

        private void Balloon(string text, ToolTipIcon icon)
        {
            try
            {
                tray.ShowBalloonTip(4000, "TOPGUN 오버레이", text, icon);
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
            if (miUpdate == null)
            {
                return;
            }
            if (hud != null)
            {
                miHud.Text = hud.HudVisible ? "헬기 HUD 숨기기" : "헬기 HUD 표시";
                miColor.Text = "HUD 색상  (지금: " + hud.ColorName + ")";
                miMode.Text = "HUD 모드  (지금: " + hud.ModeName + ")";
                miGyro.Checked = hud.GyroOn;
                miGyro.Text = "기체 기울기 연동  (" + hud.GyroStateText() + ")";
                miInvert.Checked = hud.InvertOn;
                miPitchInv.Checked = hud.PitchInvertOn;
                miBall.Checked = hud.BallOn;
                miRate.Checked = hud.RateOn;
                miScale.Text = "HUD 크기  (지금: " + hud.ScaleText + ")";
                miProfile.Text = "기체 프로필  (지금: " + hud.ProfileName + ")";
                miAdjust.Text = "조정 대상  (지금: " + hud.AdjustName + " · Ctrl+Alt+방향키로 이동)";
                miZero.Text = "선택한 조정 대상 초기화";
            }
            if (arty != null)
            {
                miArty.Text = arty.IsShown ? "포병 MFD 창 숨기기" : "포병 MFD 창 표시";
            }
            if (pendingTag != null)
            {
                miUpdate.Text = "업데이트 확인   ※ 새 버전 " + pendingTag + " 있음";
            }
            else
            {
                miUpdate.Text = "업데이트 확인  (지금 v" + Updater.Current().ToString(3) + ")";
            }
            if (tray != null)
            {
                string t;
                if (hud != null)
                {
                    t = "TOPGUN | HUD " + (hud.HudVisible ? "켜짐" : "꺼짐")
                        + " | " + hud.ModeName;
                }
                else
                {
                    t = "TOPGUN | 포병 MFD " + (arty.IsShown ? "켜짐" : "꺼짐");
                }
                if (t.Length > 63)
                {
                    t = t.Substring(0, 63);
                }
                tray.Text = t;
            }
        }

        private void MenuHud(object sender, EventArgs e)
        {
            if (hud == null)
            {
                return;
            }
            hud.Toggle();
            EnsureTopMost();
            UpdateMenuText();
        }

        private void MenuColor(object sender, EventArgs e)
        {
            if (hud == null)
            {
                return;
            }
            hud.CycleColor();
            UpdateMenuText();
        }

        private void MenuMode(object sender, EventArgs e)
        {
            if (hud == null)
            {
                return;
            }
            hud.CycleMode();
            UpdateMenuText();
        }

        private void MenuGyro(object sender, EventArgs e)
        {
            if (hud == null)
            {
                return;
            }
            hud.ToggleGyro();
            UpdateMenuText();
        }

        private void MenuArty(object sender, EventArgs e)
        {
            if (arty == null)
            {
                return;
            }
            arty.ToggleVisible();
            EnsureTopMost();
            UpdateMenuText();
        }

        // 트레이 아이콘 더블클릭 : 포병 창이 있으면 포병 창, 없으면 헬기 HUD 를 토글합니다.
        private void TrayDoubleClick(object sender, EventArgs e)
        {
            if (arty != null)
            {
                arty.ToggleVisible();
            }
            else if (hud != null)
            {
                hud.Toggle();
            }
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
                if (hud != null) { hud.Toggle(); }
            }
            else if (id == HotkeyWindow.IdColor)
            {
                if (hud != null) { hud.CycleColor(); }
            }
            else if (id == HotkeyWindow.IdMode)
            {
                if (hud != null) { hud.CycleMode(); }
            }
            else if (id == HotkeyWindow.IdArty)
            {
                if (arty != null) { arty.ToggleVisible(); }
            }
            else if (id == HotkeyWindow.IdCal)
            {
                if (arty != null) { arty.OnAltKey(0); }
            }
            else if (id == HotkeyWindow.IdAlt1)
            {
                if (arty != null) { arty.OnAltKey(1); }
            }
            else if (id == HotkeyWindow.IdAlt2)
            {
                if (arty != null) { arty.OnAltKey(2); }
            }
            else if (id == HotkeyWindow.IdAlt3)
            {
                if (arty != null) { arty.OnAltKey(3); }
            }
            else if (id == HotkeyWindow.IdGyro)
            {
                if (hud != null) { hud.ToggleGyro(); }
            }
            else if (id == HotkeyWindow.IdInvert)
            {
                if (hud != null) { hud.ToggleInvert(); }
            }
            else if (id == HotkeyWindow.IdPitchInv)
            {
                if (hud != null) { hud.TogglePitchInvert(); }
            }
            else if (id == HotkeyWindow.IdBall)
            {
                if (hud != null) { hud.ToggleBall(); }
            }
            else if (id == HotkeyWindow.IdProfile)
            {
                if (hud != null) { hud.CycleProfile(); }
            }
            else if (id == HotkeyWindow.IdAdjust)
            {
                if (hud != null) { hud.CycleAdjust(); }
            }
            else if (id == HotkeyWindow.IdRate)
            {
                if (hud != null) { hud.ToggleRate(); }
            }
            else if (id == HotkeyWindow.IdNudgeL)
            {
                if (hud != null) { hud.Nudge(-1, 0); }
                return;
            }
            else if (id == HotkeyWindow.IdNudgeR)
            {
                if (hud != null) { hud.Nudge(1, 0); }
                return;
            }
            else if (id == HotkeyWindow.IdNudgeU)
            {
                if (hud != null) { hud.Nudge(0, -1); }
                return;
            }
            else if (id == HotkeyWindow.IdNudgeD)
            {
                if (hud != null) { hud.Nudge(0, 1); }
                return;
            }
            else if (id == HotkeyWindow.IdNudgeReset)
            {
                if (hud != null) { hud.ResetOffset(); }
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
                    return;
                }
                if (arty != null && arty.IsHandleCreated && !arty.IsDisposed)
                {
                    arty.BeginInvoke(cb, new object[] { null });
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
                            "TOPGUN 오버레이 업데이트",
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
            string path = Path.Combine(Path.GetTempPath(), "TOPGUN_Setup_" + tag + ".exe");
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
                mutex = new Mutex(true, "Local\\TOPGUN_Overlay_Single", out createdNew);
            }
            catch
            {
                createdNew = true;
            }

            if (!createdNew)
            {
                MessageBox.Show(
                    "TOPGUN 오버레이가 이미 실행 중입니다.\r\n\r\n"
                    + "화면 오른쪽 아래 트레이의 TOPGUN 마크 아이콘을 확인하세요.",
                    "TOPGUN 오버레이",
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
                // v1.4.0 : 런처 없이 바로 켜는 인자 (바로가기 · 확인용)
                //   --heli : 헬기 HUD만   · --arty : 포병 MFD만   · --both : 둘 다
                LaunchMode mode = LaunchMode.HeliOnly;
                bool direct = false;
                if (args != null)
                {
                    for (int i = 0; i < args.Length; i++)
                    {
                        string a = (args[i] == null) ? "" : args[i].Trim().ToLowerInvariant();
                        if (a == "--heli") { mode = LaunchMode.HeliOnly; direct = true; }
                        else if (a == "--arty") { mode = LaunchMode.ArtyOnly; direct = true; }
                        else if (a == "--both") { mode = LaunchMode.Both; direct = true; }
                    }
                }

                if (!direct)
                {
                    using (LauncherForm launcher = new LauncherForm())
                    {
                        if (launcher.ShowDialog() != DialogResult.OK)
                        {
                            return;      // X · Esc : 아무것도 켜지 않고 종료
                        }
                        mode = launcher.Mode;
                    }
                }

                HostContext ctx = new HostContext(mode);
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
                    "TOPGUN 오버레이 실행 중 오류가 발생했습니다.\r\n\r\n" + ex.Message,
                    "TOPGUN 오버레이",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch
            {
            }
        }
    }
}
