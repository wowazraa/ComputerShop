; FILE:     Installer/ComputerShop.iss
; PURPOSE:  Makes ComputerShopSetup.exe, the installer of the program. It copies
;           the program, installs SQL Server LocalDB when it is missing, and
;           creates the database.
; HOW TO:   Build the project as Release, then open this file in Inno Setup 6
;           (https://jrsoftware.org) and choose Build, Compile.
; CONNECTS: LocalDb.iss (SQL Server LocalDB), Database/Install.ps1 (creates the database), App.config

#ifndef Build
  #define Build "..\bin\Release\net48"
#endif
#ifndef Name
  #define Name "Computer Shop"
#endif


[Setup]
AppId={#Name}-SalesAndService
AppName={#Name}
AppVersion=1.1
AppPublisher=Shahzaib Rehman Khattak and group members
VersionInfoVersion=1.1.0.0
DefaultDirName={localappdata}\Programs\{#Name}
DisableProgramGroupPage=yes
; The program saves pictures in its own folder, so it is installed for one
; person and needs no administrator.
PrivilegesRequired=lowest
MinVersion=10.0
ArchitecturesAllowed=x64compatible
OutputDir=.
OutputBaseFilename=ComputerShopSetup
SetupIconFile=..\Assets\app.ico
UninstallDisplayIcon={app}\ComputerShop.exe
WizardStyle=modern
Compression=lzma2/max
SolidCompression=yes

[Tasks]
Name: desktopicon; Description: "Create a desktop shortcut"

[Files]
Source: "{#Build}\*"; DestDir: "{app}"; Excludes: "*.pdb,Buckets\*,Database\*"; Flags: recursesubdirs ignoreversion
Source: "..\Buckets\*.jpg"; DestDir: "{app}\Buckets"; Flags: recursesubdirs onlyifdoesntexist
Source: "..\Database\*"; DestDir: "{app}\Database"; Excludes: "Original\*"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{autoprograms}\{#Name}"; Filename: "{app}\ComputerShop.exe"
Name: "{autodesktop}\{#Name}"; Filename: "{app}\ComputerShop.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\ComputerShop.exe"; Description: "Start Computer Shop"; Flags: nowait postinstall skipifsilent; Check: DatabaseReady

[Code]
#include "LocalDb.iss"

var
  KindPage: TInputOptionWizardPage;
  ServerPage: TInputQueryWizardPage;
  Ready: Boolean;

function DatabaseReady: Boolean;
begin
  Result := Ready;
end;

function IsAutomatic: Boolean;
begin
  Result := KindPage.SelectedValueIndex = 0;
end;

function ServerName: String;
begin
  if IsAutomatic then
    Result := '(localdb)\MSSQLLocalDB'
  else
    Result := ServerPage.Values[0];
end;

function InitializeSetup: Boolean;
begin
  Result := IsDotNetInstalled(net48, 0);
  if not Result then
    ShowError('Computer Shop needs .NET Framework 4.8. Please install it with ' +
      'Windows Update and start this setup again.');
end;

procedure InitializeWizard;
begin
  KindPage := CreateInputOptionPage(wpSelectDir, 'Database',
    'Where should Computer Shop keep its data?',
    'Automatic is right for most people. It uses the free Microsoft SQL Server ' +
    'LocalDB on this computer. If it is missing, setup downloads it from Microsoft ' +
    '(61 MB) and Windows asks for permission. By continuing you accept the ' +
    'Microsoft licence terms for LocalDB.', True, False);
  KindPage.Add('Automatic (recommended)');
  KindPage.Add('Use my own SQL Server');

  ServerPage := CreateInputQueryPage(KindPage.ID, 'SQL Server',
    'Which SQL Server should be used?',
    'Examples: localhost for the Developer edition, localhost\SQLEXPRESS for the ' +
    'Express edition.');
  ServerPage.Add('Server name:', False);
  ServerPage.Add('Database name:', False);
  ServerPage.Values[0] := ExpandConstant('{param:SERVER|localhost\SQLEXPRESS}');
  ServerPage.Values[1] := ExpandConstant('{param:DATABASE|ComputerShopDB}');

  if ExpandConstant('{param:SERVER|}') = '' then
    KindPage.SelectedValueIndex := 0
  else
    KindPage.SelectedValueIndex := 1;

  CreateLocalDbPage;
end;

function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := (PageID = ServerPage.ID) and IsAutomatic;
end;

function CheckServer: Boolean;
var
  Problem: String;
begin
  Result := IsName(ServerPage.Values[0], '\.,()-') and IsName(ServerPage.Values[1], '');
  if not Result then
  begin
    ShowError('Please check the server name and the database name.');
    Exit;
  end;

  Result := RunPowerShell('$c = New-Object Data.SqlClient.SqlConnection ''Data Source=' +
    ServerPage.Values[0] + ';Integrated Security=True;Connect Timeout=30''; $c.Open()', Problem);
  if not Result then
    ShowError('The SQL Server "' + ServerPage.Values[0] + '" does not answer. Check the ' +
      'name, or go back and choose Automatic.' + #13#10#13#10 + Problem);
end;

function NextButtonClick(PageID: Integer): Boolean;
begin
  Result := True;
  WizardForm.NextButton.Enabled := False;
  try
    if (PageID = ServerPage.ID) and not IsAutomatic then
      Result := CheckServer
    else if (PageID = wpReady) and IsAutomatic and not HasLocalDb then
      Result := InstallLocalDb;
  finally
    WizardForm.NextButton.Enabled := True;
  end;
end;

procedure WriteConnection;
var
  Path: String;
  Raw: AnsiString;
  Text: String;
begin
  Path := ExpandConstant('{app}\ComputerShop.exe.config');
  LoadStringFromFile(Path, Raw);
  Text := String(Raw);
  StringChangeEx(Text, 'Server=localhost;', 'Server=' + ServerName + ';', True);
  StringChangeEx(Text, 'Database=ComputerShopDB;', 'Database=' + ServerPage.Values[1] + ';', True);
  SaveStringToFile(Path, AnsiString(Text), False);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Script, Problem: String;
begin
  if CurStep <> ssPostInstall then Exit;

  WizardForm.StatusLabel.Caption := 'Creating the database. This can take a minute...';
  WriteConnection;

  Script := ExpandConstant('{app}\Database\Install.ps1');
  StringChangeEx(Script, '''', '''''', True);
  Ready := RunPowerShell('& ''' + Script + ''' -Server ''' + ServerName +
    ''' -Database ''' + ServerPage.Values[1] + ''' 6>$null', Problem);

  if not Ready then
    ShowError('The program is installed, but the database could not be created. ' +
      'Start this setup again after solving this problem:' + #13#10#13#10 + Problem);
end;
