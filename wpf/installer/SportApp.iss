[Setup]
AppId=SportApp.Exam.Belaya
AppName=SportApp Belaya
AppVersion=1.1.0
DefaultDirName={localappdata}\Programs\SportApp.Belaya
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\publish
OutputBaseFilename=SportApp-Belaya-setup
SetupIconFile=..\src\SportApp\Images\app.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\Admission.exe

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
Source: "..\publish\app\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*.pdb"

[Icons]
Name: "{autoprograms}\SportApp Belaya"; Filename: "{app}\Admission.exe"
Name: "{autoprograms}\SportApp Belaya - демонстрация"; Filename: "{app}\Admission.exe"; Parameters: "--demo"
Name: "{autodesktop}\SportApp Belaya"; Filename: "{app}\Admission.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Admission.exe"; Description: "{cm:LaunchProgram,SportApp Belaya}"; Flags: nowait postinstall skipifsilent
Filename: "{app}\Admission.exe"; Parameters: "--demo"; Description: "Запустить SportApp Belaya в режиме демонстрации"; Flags: nowait postinstall skipifsilent unchecked
