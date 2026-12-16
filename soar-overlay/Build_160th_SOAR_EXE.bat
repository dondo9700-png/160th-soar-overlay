@echo off
setlocal
title 160th_SOAR Overlay - Build
cd /d "%~dp0"

echo ============================================================
echo    [160th_SOAR] 통합 인게임 오버레이 v2.0 - 빌드
echo      1) 160th_SOAR_Overlay.exe        (프로그램 본체)
echo      2) 160th_SOAR_Overlay_Setup.exe  (설치 파일 - 배포용)
echo ============================================================
echo.

if not exist "%~dp0160th_SOAR_Overlay.cs" goto NO_SOURCE

set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" goto NO_CSC

set "ICON="
if exist "%~dp0installer\app.ico" set "ICON=/win32icon:"%~dp0installer\app.ico""

echo [1/3] 컴파일러 확인
echo       %CSC%
echo.
echo [2/3] 160th_SOAR_Overlay.exe 빌드 중...

"%CSC%" /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /warn:4 %ICON% /out:"%~dp0160th_SOAR_Overlay.exe" /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "%~dp0160th_SOAR_Overlay.cs"
if errorlevel 1 goto BUILD_FAIL

echo.
echo [3/3] 160th_SOAR_Overlay_Setup.exe (설치 파일) 빌드 중...
if not exist "%~dp0installer\Setup.cs" goto NO_SETUP

"%CSC%" /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /warn:4 %ICON% /out:"%~dp0160th_SOAR_Overlay_Setup.exe" /resource:"%~dp0160th_SOAR_Overlay.exe",payload.exe /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "%~dp0installer\Setup.cs"
if errorlevel 1 goto BUILD_FAIL

echo.
echo  빌드 완료
echo    %~dp0160th_SOAR_Overlay_Setup.exe
echo.
echo  * 클랜원에게는 160th_SOAR_Overlay_Setup.exe 하나만 보내면 됩니다.
echo    (받은 사람은 실행해서 [설치] 만 누르면 됩니다)
echo.
goto DONE

:NO_SETUP
echo     installer\Setup.cs 가 없어 설치 파일은 건너뜁니다.
goto DONE

:NO_SOURCE
echo [X] 160th_SOAR_Overlay.cs 파일을 찾지 못했습니다.
echo     이 .bat 파일과 같은 폴더에 두고 다시 실행하세요.
echo.
pause
exit /b 1

:NO_CSC
echo [X] .NET Framework 4.x 컴파일러 csc.exe 를 찾지 못했습니다.
echo     Windows 10 / 11 에는 기본으로 들어 있습니다.
echo     https://dotnet.microsoft.com/download/dotnet-framework/net48
echo.
pause
exit /b 2

:BUILD_FAIL
echo.
echo [X] 빌드에 실패했습니다. 위의 오류 내용을 캡처해서 보내 주세요.
echo.
pause
exit /b 3

:DONE
echo.
pause
exit /b 0
