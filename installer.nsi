Unicode true
!include "MUI2.nsh"
Name "Osnovica"
OutFile "artifacts\Osnovica-Setup-win-x64.exe"
InstallDir "$LOCALAPPDATA\Programs\Osnovica"
RequestExecutionLevel user
SetCompressor zlib
!define MUI_ICON "src\Osnovica.ico"
!define MUI_UNICON "src\Osnovica.ico"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\Osnovica"
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\Osnovica.exe"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Croatian"

Section
  SetOutPath "$INSTDIR"
  SetCompress off
  File /oname=Osnovica.exe "artifacts\Osnovica-win-x64.exe"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  CreateShortcut "$SMPROGRAMS\Osnovica.lnk" "$INSTDIR\Osnovica.exe"
  WriteRegStr HKCU "${KEY}" "DisplayName" "Osnovica"
  WriteRegStr HKCU "${KEY}" "DisplayVersion" "1.0.0"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\Osnovica.exe"
  WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd

Section "Uninstall"
  Delete "$SMPROGRAMS\Osnovica.lnk"
  DeleteRegKey HKCU "${KEY}"
  Delete "$INSTDIR\Osnovica.exe"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
SectionEnd
