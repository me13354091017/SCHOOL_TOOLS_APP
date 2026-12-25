#ifndef Arch
  ; 未指定架构时默认 x64（Inno Setup GUI 直接编译 / 调试用）；x86、arm64 用命令行 /DArch= 覆盖
  #define Arch "x64"
#endif

#define MyAppName "SCHOOL_TOOLS"
#ifndef MyAppVersion
  ; 默认版本号；正式版直接改这里，CI 用 /DMyAppVersion=1.2.2 覆盖
  #define MyAppVersion "1.0.1-beta.1"
#endif
#ifndef MyBuildLabel
  ; 测试构建显示后缀（如 -beta.1）；应用版本号仍取 MyAppVersion
  #define MyBuildLabel ""
#endif
#define MyAppPublisher "SCHOOL Tools"
#define MyAppURL "https://github.com/me13354091017/SCHOOL_TOOLS_APP"
#define MyAppExeName "SCHOOL_TOOLS.exe"
#define MyAppAssocName "PDF 文档"
#define MyAppAssocExt ".pdf"
#define MyAppAssocKey "SCHOOL_TOOLS.PDF"
#define MyAppUInkAssocName "UInk 墨迹"
#define MyAppUInkAssocExt ".uink"
#define MyAppUInkAssocKey "SCHOOL_TOOLS.UINK"
#define MyAppPptAssocName "PPT 演示文稿"
#define MyAppPptAssocKey "SCHOOL_TOOLS.PPT"
#define MyAppVideoAssocName "视频文件"
#define MyAppVideoAssocKey "SCHOOL_TOOLS.VIDEO"
#define MyAppWordAssocName "Word 文档"
#define MyAppWordAssocKey "SCHOOL_TOOLS.WORD"

; 各类型关联扩展（与 FileAssociationService 保持一致）
#define PptExts ".pptx,.pptm,.ppsx,.ppsm"
#define VideoExts ".mp4,.mkv,.avi,.mov,.wmv,.webm,.flv,.m4v"
#define WordExts ".docx,.doc"

[Setup]
; NOTE: The value of AppId uniquely identifies this application. Do not use the same AppId value in installers for other applications.
AppId={{8b1ee97b-32ad-4dbf-81b6-5b637393188f}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
;AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
AppVerName={#MyAppName} {#MyAppVersion}{#MyBuildLabel}
; 固定安装到当前用户 Programs 目录；UsePreviousAppDir=no 防止覆盖安装时沿用旧的 \Doubao\stp-test-* 目录
DefaultDirName={localappdata}\Programs\{#MyAppName}
UsePreviousAppDir=no
UninstallDisplayIcon={app}\{#MyAppExeName}
#if Arch == "x64"
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#elif Arch == "arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#elif Arch == "x86"
; 32 位程序不进 64 位模式：保证安装器注册表视图与 32 位 app 写入视图一致
ArchitecturesAllowed=x86compatible
#else
#error Arch must be one of: x64 x86 arm64
#endif
ChangesAssociations=yes
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
; Remove the following line to run in administrative install mode (install for all users).
PrivilegesRequired=lowest
OutputDir=dist
OutputBaseFilename=SCHOOL_TOOLS_{#Arch}_setup
SolidCompression=yes
WizardStyle=modern dynamic windows11

#ifndef UseEnglishOnly
  ; 本地编译默认中文向导（需要 Inno 自带语言包）；CI 未装语言包时传 /DUseEnglishOnly=1 走英文向导
  #define UseEnglishOnly 0
#endif

[Languages]
#if UseEnglishOnly
Name: "english"; MessagesFile: "compiler:Default.isl"
#else
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"
#endif

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "bin\Release\net10.0-windows10.0.19041.0\win-{#Arch}\publish\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net10.0-windows10.0.19041.0\win-{#Arch}\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "Resources\app.ico"; DestDir: "{app}\Resources"; Flags: ignoreversion
Source: "Resources\pdf.ico"; DestDir: "{app}\Resources"; Flags: ignoreversion
Source: "Resources\uink.ico"; DestDir: "{app}\Resources"; Flags: ignoreversion
; NOTE: Don't use "Flags: ignoreversion" on any shared system files
; 覆盖安装保留 Data：本节不登记 Data，安装期也无任何删除逻辑，同 AppId 升级只覆盖已登记文件

[Registry]
; PDF 与 UInk：应用内“设为默认”维护默认 ProgID；安装时登记候选打开方式与图标
Root: HKA; Subkey: "Software\Classes\{#MyAppAssocExt}\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\{#MyAppAssocKey}"; ValueType: string; ValueName: ""; ValueData: "{#MyAppAssocName}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\{#MyAppAssocKey}\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\Resources\pdf.ico,0"
Root: HKA; Subkey: "Software\Classes\{#MyAppAssocKey}\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""
Root: HKA; Subkey: "Software\Classes\{#MyAppUInkAssocExt}\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppUInkAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\{#MyAppUInkAssocExt}"; ValueType: string; ValueName: "{#MyAppUInkAssocKey}"; ValueData: ""; Flags: uninsclearvalue
Root: HKA; Subkey: "Software\Classes\{#MyAppUInkAssocKey}"; ValueType: string; ValueName: ""; ValueData: "{#MyAppUInkAssocName}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\{#MyAppUInkAssocKey}\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\Resources\uink.ico,0"
Root: HKA; Subkey: "Software\Classes\{#MyAppUInkAssocKey}\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""
; MyAppPptAssocKey 关联（.pptx / .pptm / .ppsx / .ppsm）
Root: HKA; Subkey: "Software\Classes\{#MyAppPptAssocKey}"; ValueType: string; ValueName: ""; ValueData: "{#MyAppPptAssocName}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\{#MyAppPptAssocKey}\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\Resources\app.ico,0"
Root: HKA; Subkey: "Software\Classes\{#MyAppPptAssocKey}\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""
Root: HKA; Subkey: "Software\Classes\.pptx\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppPptAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.pptm\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppPptAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.ppsx\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppPptAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.ppsm\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppPptAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
; MyAppVideoAssocKey 关联（.mp4 / .mkv / .avi / .mov / .wmv / .webm / .flv / .m4v）
Root: HKA; Subkey: "Software\Classes\{#MyAppVideoAssocKey}"; ValueType: string; ValueName: ""; ValueData: "{#MyAppVideoAssocName}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\{#MyAppVideoAssocKey}\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\Resources\app.ico,0"
Root: HKA; Subkey: "Software\Classes\{#MyAppVideoAssocKey}\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""
Root: HKA; Subkey: "Software\Classes\.mp4\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppVideoAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.mkv\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppVideoAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.avi\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppVideoAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.mov\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppVideoAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.wmv\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppVideoAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.webm\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppVideoAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.flv\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppVideoAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.m4v\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppVideoAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
; MyAppWordAssocKey 关联（.docx / .doc）
Root: HKA; Subkey: "Software\Classes\{#MyAppWordAssocKey}"; ValueType: string; ValueName: ""; ValueData: "{#MyAppWordAssocName}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\{#MyAppWordAssocKey}\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\Resources\app.ico,0"
Root: HKA; Subkey: "Software\Classes\{#MyAppWordAssocKey}\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""
Root: HKA; Subkey: "Software\Classes\.docx\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppWordAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.doc\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppWordAssocKey}"; ValueData: ""; Flags: uninsdeletevalue

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:ProgramOnTheWeb,{#MyAppName}}"; Filename: "{#MyAppURL}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Code]
var
  AlreadyInstalled: Boolean;
  RestartAfterInstall: Boolean;
  { 持有句柄即持锁（从不关闭），进程退出自动释放 }
  SetupMutexHandle: Cardinal;

procedure SleepMs(Milliseconds: Cardinal);
  external 'Sleep@kernel32.dll stdcall';

function CreateMutexInstance(lpMutexAttributes: Integer; bInitialOwner: Integer;
  lpName: String): Cardinal;
  external 'CreateMutexW@kernel32.dll stdcall';

function GetLastWinError: Cardinal;
  external 'GetLastError@kernel32.dll stdcall';

procedure SHChangeNotify(wEventId: Cardinal; uFlags: Cardinal;
  dwItem1: Cardinal; dwItem2: Cardinal);
  external 'SHChangeNotify@shell32.dll stdcall';

{ 启动：解析 restart 参数 → 检测已安装 → 抢互斥体防多开。
  已安装时由 ShouldSkipPage 跳过全部向导页直达安装、装完自动退出（单进程，不换子实例）。 }
function InitializeSetup(): Boolean;
var
  Dir: String;
begin
  Result := True;
  RestartAfterInstall := (ExpandConstant('{param:restart|0}') = '1') or
                         (ExpandConstant('{param:RESTART|0}') = '1');

  // 已安装检测：读卸载注册表 InstallLocation（InitializeSetup 阶段 app 常量尚未初始化，不能用它）
  AlreadyInstalled := RegQueryStringValue(HKCU,
      'Software\Microsoft\Windows\CurrentVersion\Uninstall\{8b1ee97b-32ad-4dbf-81b6-5b637393188f}_is1',
      'InstallLocation', Dir) and FileExists(AddBackslash(Dir) + '{#MyAppExeName}');

  { 防多开（同名互斥体已存在 = 另一个安装实例正在运行） }
  SetupMutexHandle := CreateMutexInstance(0, 0, 'SCHOOL_TOOLSSetupMutex');
  if GetLastWinError = 183 then { ERROR_ALREADY_EXISTS }
  begin
    SuppressibleMsgBox('安装程序已在运行，请勿重复启动。', mbError, MB_OK, IDOK);
    Result := False;
  end;
end;

// 向导是否跳过指定页：已安装时跳过全部前页直达安装进度、跳过完成页实现装完自动退出；
// 首次安装不跳任何页。/SILENT 下向导页本不显示，此函数无副作用（wpPreparing/wpInstalling
// Inno 不会回调，无需列出）
function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := False;
  if not AlreadyInstalled then
    Exit;
  case PageID of
    wpWelcome, wpLicense, wpPassword, wpInfoBefore, wpSelectDir,
    wpSelectComponents, wpSelectTasks, wpSelectProgramGroup,
    wpReady, wpInfoAfter, wpFinished:
      Result := True;
  end;
end;

{ 等待 SCHOOL_TOOLS.exe 所有实例退出后才开始写文件（静默/交互都走），上限 60 秒 }
function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  I: Integer;
  Rc: Integer;
  Running: Boolean;
begin
  Result := '';
  for I := 1 to 120 do
  begin
    Running := False;
    if Exec(ExpandConstant('{sys}\cmd.exe'),
        '/C "tasklist /NH | findstr /I {#MyAppExeName} >NUL"',
        '', SW_HIDE, ewWaitUntilTerminated, Rc) then
      Running := (Rc = 0);
    if not Running then
      Exit;
    SleepMs(500);
  end;
  Result := '{#MyAppName} 仍在运行，请先退出应用后重试。';
end;

{ /restart=1 → 装完拉起应用（无参数永远不自动启动） }
procedure CurStepChanged(CurStep: TSetupStep);
var
  Rc: Integer;
begin
  if (CurStep = ssPostInstall) and RestartAfterInstall then
    Exec(ExpandConstant('{app}\{#MyAppExeName}'), '', '', SW_SHOW, ewNoWait, Rc);
end;

function IsSchoolToolsProgId(const ProgId: String): Boolean;
begin
  Result := (CompareText(ProgId, 'SCHOOL_TOOLS.PDF') = 0) or
            (CompareText(ProgId, 'SCHOOL_TOOLS.UINK') = 0) or
            (CompareText(ProgId, 'SCHOOL_TOOLS.PPT') = 0) or
            (CompareText(ProgId, 'SCHOOL_TOOLS.VIDEO') = 0) or
            (CompareText(ProgId, 'SCHOOL_TOOLS.WORD') = 0);
end;

{ 卸载：解绑本应用设为默认的各类型关联（仅当指向本应用）+ 清理自注册 ProgID。用户数据保留在 LocalAppData。 }
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  ProgId: String;
  I: Integer;
  Exts: array[0..15] of String;
  ProgIds: array[0..4] of String;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    Exts[0] := '.pdf'; Exts[1] := '.uink';
    Exts[2] := '.pptx'; Exts[3] := '.pptm'; Exts[4] := '.ppsx'; Exts[5] := '.ppsm';
    Exts[6] := '.mp4'; Exts[7] := '.mkv'; Exts[8] := '.avi'; Exts[9] := '.mov';
    Exts[10] := '.wmv'; Exts[11] := '.webm'; Exts[12] := '.flv'; Exts[13] := '.m4v';
    Exts[14] := '.docx'; Exts[15] := '.doc';
    ProgIds[0] := 'SCHOOL_TOOLS.PDF';
    ProgIds[1] := 'SCHOOL_TOOLS.UINK';
    ProgIds[2] := 'SCHOOL_TOOLS.PPT';
    ProgIds[3] := 'SCHOOL_TOOLS.VIDEO';
    ProgIds[4] := 'SCHOOL_TOOLS.WORD';

    for I := 0 to 15 do
    begin
      { 1) UserChoice / HKCU 类默认值仅在指向本应用时删除，不动用户其他默认选择 }
      if RegQueryStringValue(HKCU,
           'Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\' + Exts[I] + '\UserChoice',
           'ProgId', ProgId) and IsSchoolToolsProgId(ProgId) then
        RegDeleteKeyIncludingSubkeys(HKCU,
          'Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\' + Exts[I] + '\UserChoice');
      if RegQueryStringValue(HKCU, 'Software\Classes\' + Exts[I], '', ProgId) and
         IsSchoolToolsProgId(ProgId) then
        RegDeleteValue(HKCU, 'Software\Classes\' + Exts[I], '');

      { 2) 清理候选打开方式与自注册 ProgID }
      RegDeleteValue(HKCU, 'Software\Classes\' + Exts[I] + '\OpenWithProgids', 'SCHOOL_TOOLS.PDF');
      RegDeleteValue(HKCU, 'Software\Classes\' + Exts[I] + '\OpenWithProgids', 'SCHOOL_TOOLS.UINK');
      RegDeleteValue(HKCU, 'Software\Classes\' + Exts[I] + '\OpenWithProgids', 'SCHOOL_TOOLS.PPT');
      RegDeleteValue(HKCU, 'Software\Classes\' + Exts[I] + '\OpenWithProgids', 'SCHOOL_TOOLS.VIDEO');
      RegDeleteValue(HKCU, 'Software\Classes\' + Exts[I] + '\OpenWithProgids', 'SCHOOL_TOOLS.WORD');
    end;

    for I := 0 to 4 do
      RegDeleteKeyIncludingSubkeys(HKCU, 'Software\Classes\' + ProgIds[I]);

    { 3) 通知 Shell 刷新文件图标与打开方式缓存 }
    SHChangeNotify($08000000 {SHCNE_ASSOCCHANGED}, $1000, 0, 0);
  end;
end;
