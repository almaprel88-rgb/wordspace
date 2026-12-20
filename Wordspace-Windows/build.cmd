@echo off
setlocal
set "framework=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%framework%\csc.exe" set "framework=%WINDIR%\Microsoft.NET\Framework\v4.0.30319"
set "src=%~dp0src"
if not defined WORDSPACE_AVATARS set "WORDSPACE_AVATARS=%~dp0..\wordspace\dist\avatars.png"
if not defined WORDSPACE_COSMIC set "WORDSPACE_COSMIC=%~dp0..\wordspace\dist\cosmic.png"
if not defined WORDSPACE_VOYAGER set "WORDSPACE_VOYAGER=%~dp0..\wordspace\dist\voyager.png"
if not defined WORDSPACE_VERSION_SOURCE set "WORDSPACE_VERSION_SOURCE=%src%\Version.cs"
set "output=%~dp0Wordspace.exe"
if not "%~1"=="" set "output=%~f1"

"%framework%\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 ^
    /main:Wordspace.Program /out:"%output%" ^
    /reference:"%framework%\System.Web.Extensions.dll" ^
    /reference:"%framework%\System.IO.Compression.dll" ^
    /reference:"%framework%\System.Net.Http.dll" ^
    /reference:"%framework%\System.Security.dll" ^
    /reference:"%framework%\System.Xaml.dll" ^
    /reference:"%framework%\WPF\WindowsBase.dll" ^
    /reference:"%framework%\WPF\PresentationCore.dll" ^
    /reference:"%framework%\WPF\PresentationFramework.dll" ^
    /reference:"%framework%\WPF\System.Speech.dll" ^
    /resource:"%WORDSPACE_AVATARS%",Wordspace.avatars ^
    /resource:"%WORDSPACE_COSMIC%",Wordspace.cosmic ^
    /resource:"%WORDSPACE_VOYAGER%",Wordspace.voyager ^
    /resource:"%src%\words.json",Wordspace.words ^
    /resource:"%src%\Theme.xaml",Wordspace.theme ^
    /resource:"%src%\hero.jpg",Wordspace.hero ^
    /resource:"%src%\astronaut.jpg",Wordspace.astronaut ^
    /resource:"%src%\wordspace.ico",Wordspace.icon ^
    /resource:"%src%\pronunciation.zip",Wordspace.audio ^
    /resource:"%src%\placement-audio.zip",Wordspace.placementAudio ^
    /win32icon:"%src%\wordspace.ico" ^
    "%src%\Avatars.cs" "%src%\Accounts.cs" "%src%\App.cs" "%src%\Learning.cs" "%src%\MainWindow.cs" "%src%\StudyViews.cs" ^
    "%src%\CourseViews.cs" "%src%\Dialogues.cs" "%src%\DialogueViews.cs" "%src%\Ranking.cs" ^
    "%src%\GlassWindow.cs" "%src%\Placement.cs" "%src%\PlacementViews.cs" "%src%\Updates.cs" "%WORDSPACE_VERSION_SOURCE%"

if errorlevel 1 exit /b 1
echo Built "%output%"
