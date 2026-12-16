@echo off
setlocal
cd /d "%~dp0"

if not exist "%~dp0VFORGE_Heli_HUD.ps1" goto nofile

echo.
echo   VFORGE 헬기 HUD 실행 중...
echo   화면 오른쪽 아래 트레이의 초록 십자 아이콘을 확인하세요.
echo   단축키 : F9 표시/숨기기, F10 색상, F11 모드, Ctrl+Shift+F12 종료
echo.

start "" powershell -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "%~dp0VFORGE_Heli_HUD.ps1"
exit /b 0

:nofile
echo.
echo   VFORGE_Heli_HUD.ps1 파일을 찾을 수 없습니다.
echo   VFORGE_Heli_HUD_실행.bat 와 VFORGE_Heli_HUD.ps1 을 같은 폴더에 두세요.
echo.
pause
exit /b 1
