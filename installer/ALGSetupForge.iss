[Setup]
AppName=ALG-SETUP FORGE
AppVersion=1.0.0
AppPublisher=ALG Software
DefaultDirName={autopf}\ALG-SETUP-FORGE
DefaultGroupName=ALG-SETUP FORGE
OutputBaseFilename=ALG-Setup-Forge-Installer-win-x64
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "arabic"; MessagesFile: "compiler:Languages\Arabic.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\ALG-SETUP FORGE"; Filename: "{app}\ALGSetupForge.exe"
Name: "{autodesktop}\ALG-SETUP FORGE"; Filename: "{app}\ALGSetupForge.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\ALGSetupForge.exe"; Description: "{cm:LaunchProgram,ALG-SETUP FORGE}"; Flags: nowait postinstall skipifsilent
