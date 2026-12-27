; The Setup for Windows. Built by .github/workflows/setup.yml from the zip of a release:
;   ISCC /DVersion=1.0.45 /DSource=<unzipped game> Spellgrave.iss
; Installs for the current user only: the game updates itself by writing into its own folder.
#ifndef Version
  #define Version "0.0.0"
#endif
#ifndef Source
  #define Source "game"
#endif

[Setup]
AppId={{B7C1E0F4-5B0A-4B7E-9C55-5D0E6A1F7A10}
AppName=Spellgrave
AppVersion={#Version}
AppVerName=Spellgrave
AppPublisher=polemarxos
AppPublisherURL=https://polemarxos.github.io/app/spellgrave/
DefaultDirName={localappdata}\Programs\Spellgrave
DefaultGroupName=Spellgrave
DisableProgramGroupPage=yes
DisableDirPage=no
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=out
OutputBaseFilename=Spellgrave-Setup-{#Version}
SetupIconFile=Spellgrave.ico
UninstallDisplayIcon={app}\Spellgrave.exe
UninstallDisplayName=Spellgrave
WizardStyle=modern
WizardImageFile=big.bmp
WizardSmallImageFile=small.bmp
Compression=lzma2/max
SolidCompression=yes
CloseApplications=yes
ShowLanguageDialog=auto

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "el"; MessagesFile: "Greek.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[InstallDelete]
; no old files left behind when it is installed over an earlier version
Type: filesandordirs; Name: "{app}\Spellgrave_Data"
Type: filesandordirs; Name: "{app}\MonoBleedingEdge"

[Files]
Source: "{#Source}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Spellgrave"; Filename: "{app}\Spellgrave.exe"
Name: "{autodesktop}\Spellgrave"; Filename: "{app}\Spellgrave.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Spellgrave.exe"; Description: "{cm:LaunchProgram,Spellgrave}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; files that the game's own updates brought
Type: filesandordirs; Name: "{app}\Spellgrave_Data"
Type: filesandordirs; Name: "{app}\MonoBleedingEdge"
