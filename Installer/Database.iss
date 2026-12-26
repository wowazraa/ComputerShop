// FILE:     Installer/Database.iss
// PURPOSE:  Creates the database after the files are copied, and writes the name
//           of the server into the settings of the program.
// USED BY:  ComputerShop.iss
// CONNECTS: Tools.iss, DiskCheck.iss, Database/Install.ps1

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

function CreateDatabase(var Problem: String): Boolean;
var
  Script: String;
begin
  Script := ExpandConstant('{app}\Database\Install.ps1');
  StringChangeEx(Script, '''', '''''', True);
  Result := RunPowerShell('& ''' + Script + ''' -Server ''' + ServerName +
    ''' -Database ''' + ServerPage.Values[1] + ''' 6>$null', Problem);
end;

// Makes the LocalDB instance of the program. When it is there already, it stays.
function MakeInstance: Boolean;
var
  Problem: String;
begin
  Result := RunPowerShell('$tool = Get-Item ($env:ProgramFiles + ' +
    '''\Microsoft SQL Server\*\Tools\Binn\SqlLocalDB.exe'') | ' +
    'Sort-Object { [int]$_.Directory.Parent.Parent.Name } | Select-Object -Last 1; ' +
    '$run = [Diagnostics.Process]::Start($tool.FullName, ''create {#Instance}''); ' +
    '$run.WaitForExit(); if ($run.ExitCode -ne 0) { ' +
    'throw (''SqlLocalDB stopped with code '' + $run.ExitCode) }', Problem);
end;

// An earlier setup made the instance. The folder alone is not enough, because it
// stays when somebody deletes the instance.
function FindInstance: Boolean;
begin
  Result := IsAutomatic and DirExists(ExpandConstant(
    '{localappdata}\Microsoft\Microsoft SQL Server Local DB\Instances\{#Instance}')) and
    MakeInstance;
end;

// The shared LocalDB of this person can be damaged or too old. Then the program
// gets its own one. Not when our data is in the shared one already.
function IsOwnInstanceAllowed: Boolean;
begin
  Result := IsAutomatic and not HasOwnInstance and not FileExists(ExpandConstant(
    '{localappdata}\ComputerShop\Data\') + ServerPage.Values[1] + '.mdf');
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Problem, Second: String;
begin
  if CurStep <> ssPostInstall then Exit;

  WizardForm.StatusLabel.Caption := 'Creating the database. This can take up to three minutes...';
  HasOwnInstance := FindInstance;

  Ready := CreateDatabase(Problem);
  if not Ready and IsOwnInstanceAllowed then
  begin
    HasOwnInstance := MakeInstance;
    Ready := HasOwnInstance and CreateDatabase(Second);
  end;
  WriteConnection;

  if not Ready then
  begin
    if IsAutomatic and IsDiskTooNew then
      Problem := Problem + #13#10#13#10 + 'The disk of this computer reports blocks ' +
        'larger than 4096 bytes. Restart the computer and start this setup again.';
    ShowError('The program is installed, but the database could not be created. ' +
      'Start this setup again after solving this problem:' + #13#10#13#10 + Problem);
  end;
end;
