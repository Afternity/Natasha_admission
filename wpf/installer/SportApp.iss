[Setup]
AppId=SportApp.Exam.Belaya
AppName=SportApp Belaya
AppVersion=1.2.0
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
Source: "..\publish\Admission.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\*.dll"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "..\publish\Images\*"; DestDir: "{app}\Images"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\SportApp Belaya"; Filename: "{app}\Admission.exe"
Name: "{autodesktop}\SportApp Belaya"; Filename: "{app}\Admission.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Admission.exe"; Description: "{cm:LaunchProgram,SportApp Belaya}"; Flags: nowait postinstall skipifsilent
