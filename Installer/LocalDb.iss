// FILE:     Installer/LocalDb.iss
// PURPOSE:  Downloads and installs SQL Server LocalDB when it is missing, and
//           runs PowerShell commands for the installer.
// USED BY:  ComputerShop.iss

// The free SQL Server LocalDB 2022, directly from Microsoft.
#define LocalDbUrl "https://download.microsoft.com/download/3/8/d/38de7036-2433-4207-8eae-06e247e17b25/SqlLocalDB.msi"
#define LocalDbHash "224d483992ef60368dac70cea174dcfaf43a3ca06ada331c67dc6119a26490f6"

var
  DownloadPage: TDownloadWizardPage;

procedure CreateLocalDbPage;
begin
  DownloadPage := CreateDownloadPage('Microsoft SQL Server LocalDB',
    'Downloading from Microsoft...', nil);
end;

procedure ShowError(Text: String);
begin
  Log(Text);
  SuppressibleMsgBox(Text, mbError, MB_OK, IDOK);
end;

// Version 13 is SQL Server 2016, the oldest one that knows all our commands.
function HasLocalDb: Boolean;
var
  Versions: TArrayOfString;
  I: Integer;
begin
  Result := False;
  if RegGetSubkeyNames(HKLM64,
    'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions', Versions) then
    for I := 0 to GetArrayLength(Versions) - 1 do
      if StrToIntDef(Copy(Versions[I], 1, Pos('.', Versions[I]) - 1), 0) >= 13 then
        Result := True;
end;

// Tries three times, because a connection can fail for a moment.
function DownloadLocalDb: Boolean;
var
  Attempt: Integer;
  Problem: String;
begin
  Result := False;
  DownloadPage.Clear;
  DownloadPage.Add('{#LocalDbUrl}', 'SqlLocalDB.msi', '{#LocalDbHash}');
  DownloadPage.Show;
  try
    for Attempt := 1 to 3 do
    begin
      try
        DownloadPage.Download;
        Result := True;
        Exit;
      except
        if DownloadPage.AbortedByUser then Exit;
        Problem := GetExceptionMessage;
        Log('Download attempt ' + IntToStr(Attempt) + ': ' + Problem);
        Sleep(3000);
      end;
    end;
  finally
    DownloadPage.Hide;
  end;

  ShowError('SQL Server LocalDB could not be downloaded. Check the internet ' +
    'connection and select Install again.' + #13#10#13#10 + Problem);
end;

function InstallLocalDb: Boolean;
var
  Code: Integer;
begin
  Result := DownloadLocalDb;
  if not Result then Exit;

  Result := ShellExec('runas', 'msiexec.exe', '/i "' + ExpandConstant('{tmp}\SqlLocalDB.msi') +
    '" /qb /norestart IACCEPTSQLLOCALDBLICENSETERMS=YES', '', SW_SHOW,
    ewWaitUntilTerminated, Code) and ((Code = 0) or (Code = 3010));
  if not Result then
    ShowError('SQL Server LocalDB was not installed (code ' + IntToStr(Code) + '). ' +
      'Select Install again and allow it when Windows asks.');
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

// Runs a command. Problem gets the reason when it fails.
function RunPowerShell(Command: String; var Problem: String): Boolean;
var
  Code, I: Integer;
  Output: TExecOutput;
begin
  Result := ExecAndCaptureOutput('powershell.exe',
    '-NoProfile -ExecutionPolicy Bypass -Command "try { ' + Command + '; exit 0 } ' +
    'catch { $_.Exception.GetBaseException().Message; exit 1 }"',
    '', SW_HIDE, ewWaitUntilTerminated, Code, Output) and (Code = 0);

  Problem := '';
  for I := 0 to GetArrayLength(Output.StdOut) - 1 do
    if Trim(Output.StdOut[I]) <> '' then
    begin
      Log(Output.StdOut[I]);
      Problem := Output.StdOut[I];
    end;
end;
