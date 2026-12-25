; FILE:     Installer/ComputerShop.iss
; PURPOSE:  Makes ComputerShopSetup.exe, the installer of the program. It copies
;           the program, asks for the SQL Server and creates the database.
; HOW TO:   Build the project as Release, then open this file in Inno Setup 6
;           (https://jrsoftware.org) and choose Build, Compile.
; CONNECTS: Database/Install.ps1 (creates the database), App.config

#ifndef Build
  #define Build "..\bin\Release\net48"
#endif

[Setup]
AppId=ComputerShop-SalesAndService
AppName=Computer Shop
AppVersion=1.0
AppPublisher=Shahzaib Rehman Khattak and group members
VersionInfoVersion=1.0.0.0
DefaultDirName={localappdata}\Programs\Computer Shop
DisableProgramGroupPage=yes
; The program saves pictures in its own folder, so it is installed for one
; person and needs no administrator.
PrivilegesRequired=lowest
MinVersion=10.0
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
Name: "{autoprograms}\Computer Shop"; Filename: "{app}\ComputerShop.exe"
Name: "{autodesktop}\Computer Shop"; Filename: "{app}\ComputerShop.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\ComputerShop.exe"; Description: "Start Computer Shop"; Flags: nowait postinstall skipifsilent; Check: DatabaseReady

[Code]
var
  ServerPage: TInputQueryWizardPage;
  Ready: Boolean;

function DatabaseReady: Boolean;
begin
  Result := Ready;
end;

// The name of the SQL Server on this computer. Empty when there is none.
function FindServer: String;
var
  Names: TArrayOfString;
  I: Integer;
begin
  Result := '';
  if RegGetValueNames(HKLM64,
    'SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL', Names) then
    for I := 0 to GetArrayLength(Names) - 1 do
      if CompareText(Names[I], 'MSSQLSERVER') = 0 then
        Result := 'localhost'
      else if Result = '' then
        Result := 'localhost\' + Names[I];

  if (Result = '') and RegGetSubkeyNames(HKLM64,
    'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions', Names) then
    if GetArrayLength(Names) > 0 then
      Result := '(localdb)\MSSQLLocalDB';
end;

function InitializeSetup: Boolean;
begin
  Result := IsDotNetInstalled(net48, 0);
  if not Result then
    SuppressibleMsgBox('Computer Shop needs .NET Framework 4.8. Please install it with ' +
      'Windows Update and start this setup again.', mbError, MB_OK, IDOK);
end;

procedure InitializeWizard;
var
  Found: String;
begin
  Found := FindServer;
  ServerPage := CreateInputQueryPage(wpSelectDir, 'SQL Server',
    'Where should the database be created?',
    'The server name was found automatically. Change it only if you use another ' +
    'SQL Server.');
  if Found = '' then
  begin
    ServerPage.SubCaptionLabel.Caption :=
      'No SQL Server was found on this computer. Install the free Express edition ' +
      'from microsoft.com/sql-server first, then start this setup again.';
    Found := 'localhost\SQLEXPRESS';
  end;
  ServerPage.Add('Server name:', False);
  ServerPage.Add('Database name:', False);
  ServerPage.Values[0] := ExpandConstant('{param:SERVER|' + Found + '}');
  ServerPage.Values[1] := ExpandConstant('{param:DATABASE|ComputerShopDB}');
end;

// Only signs that a name can have, because both go into a command.
function IsName(Text, Extra: String): Boolean;
var
  I: Integer;
begin
  Result := Text <> '';
  for I := 1 to Length(Text) do
    if Pos(Lowercase(Text[I]), 'abcdefghijklmnopqrstuvwxyz0123456789_' + Extra) = 0 then
      Result := False;
end;

function RunPowerShell(Arguments: String): Boolean;
var
  Code: Integer;
begin
  Result := Exec('powershell.exe', '-NoProfile -ExecutionPolicy Bypass ' + Arguments,
    '', SW_HIDE, ewWaitUntilTerminated, Code) and (Code = 0);
end;

function NextButtonClick(PageID: Integer): Boolean;
begin
  Result := True;
  if PageID <> ServerPage.ID then Exit;

  if not IsName(ServerPage.Values[0], '\.,()-') or not IsName(ServerPage.Values[1], '') then
  begin
    SuppressibleMsgBox('Please check the server name and the database name.', mbError, MB_OK, IDOK);
    Result := False;
    Exit;
  end;

  WizardForm.NextButton.Enabled := False;
  Result := RunPowerShell('-Command "$c = New-Object Data.SqlClient.SqlConnection ' +
    '''Data Source=' + ServerPage.Values[0] + ';Integrated Security=True;Connect Timeout=30''; ' +
    'try { $c.Open(); exit 0 } catch { exit 1 }"');
  WizardForm.NextButton.Enabled := True;

  if not Result then
    SuppressibleMsgBox('The SQL Server "' + ServerPage.Values[0] + '" does not answer. Check ' +
      'the name and that SQL Server is running.', mbError, MB_OK, IDOK);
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
  StringChangeEx(Text, 'Server=localhost;', 'Server=' + ServerPage.Values[0] + ';', True);
  StringChangeEx(Text, 'Database=ComputerShopDB;', 'Database=' + ServerPage.Values[1] + ';', True);
  SaveStringToFile(Path, AnsiString(Text), False);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep <> ssPostInstall then Exit;

  WizardForm.StatusLabel.Caption := 'Creating the database...';
  WriteConnection;
  Ready := RunPowerShell('-File "' + ExpandConstant('{app}\Database\Install.ps1') +
    '" -Server "' + ServerPage.Values[0] + '" -Database "' + ServerPage.Values[1] + '"');

  if not Ready then
    SuppressibleMsgBox('The program is installed, but the database "' + ServerPage.Values[1] +
      '" could not be created. If a first version of it exists already, start this ' +
      'setup again and choose another database name.', mbError, MB_OK, IDOK);
end;
