// FILE:     Installer/LocalDb.iss
// PURPOSE:  Installs what the database needs and this computer does not have:
//           SQL Server LocalDB, the Visual C++ runtime, and the disk setting.
// USED BY:  ComputerShop.iss
// CONNECTS: DiskCheck.iss, Tools.iss

// The free SQL Server LocalDB 2022, directly from Microsoft.
#define LocalDbUrl "https://download.microsoft.com/download/3/8/d/38de7036-2433-4207-8eae-06e247e17b25/SqlLocalDB.msi"
#define LocalDbHash "224d483992ef60368dac70cea174dcfaf43a3ca06ada331c67dc6119a26490f6"

// LocalDB does not start without this runtime, and does not bring it along.
#define RuntimeUrl "https://download.visualstudio.microsoft.com/download/pr/ced55bd0-7b56-4221-832d-ba87f2f40e8c/CC0FF0EB1DC3F5188AE6300FAEF32BF5BEEBA4BDD6E8E445A9184072096B713B/VC_redist.x64.exe"
#define RuntimeHash "cc0ff0eb1dc3f5188ae6300faef32bf5beeba4bdd6e8e445a9184072096b713b"

var
  DownloadPage: TDownloadWizardPage;
  RestartForDisk: Boolean;

procedure CreateLocalDbPage;
begin
  DownloadPage := CreateDownloadPage('Microsoft SQL Server LocalDB',
    'Downloading from Microsoft...', nil);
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

function HasRuntime: Boolean;
begin
  Result := FileExists(ExpandConstant('{sysnative}\msvcp140.dll')) and
    FileExists(ExpandConstant('{sysnative}\vcruntime140.dll')) and
    FileExists(ExpandConstant('{sysnative}\vcruntime140_1.dll'));
end;

// Tries three times, because a connection can fail for a moment.
function DownloadParts: Boolean;
var
  Attempt: Integer;
  Problem: String;
begin
  Result := HasLocalDb and HasRuntime;
  if Result then Exit;

  DownloadPage.Clear;
  if not HasLocalDb then
    DownloadPage.Add('{#LocalDbUrl}', 'SqlLocalDB.msi', '{#LocalDbHash}');
  if not HasRuntime then
    DownloadPage.Add('{#RuntimeUrl}', 'VC_redist.x64.exe', '{#RuntimeHash}');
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

// Changing a setting of Windows needs a clear yes.
function AskForDisk: Boolean;
begin
  Result := IsDiskTooNew and not IsDiskSettingThere and
    (SuppressibleMsgBox('SQL Server cannot work with the disk of this computer yet, ' +
      'because the disk reports blocks larger than 4096 bytes.' + #13#10#13#10 +
      'Microsoft recommends a setting in Windows for this. It needs one restart. ' +
      'Start this setup again after the restart.' + #13#10#13#10 +
      'Should setup make this setting?', mbConfirmation, MB_YESNO, IDNO) = IDYES);
end;

// Everything goes into one command, so Windows asks for permission only once.
function InstallParts: Boolean;
var
  Command: String;
  Code: Integer;
begin
  Result := DownloadParts;
  if not Result then Exit;

  Command := '';
  if not HasRuntime then
    Command := Command + ' & "' + ExpandConstant('{tmp}\VC_redist.x64.exe') +
      '" /install /passive /norestart';
  if not HasLocalDb then
    Command := Command + ' & msiexec /i "' + ExpandConstant('{tmp}\SqlLocalDB.msi') +
      '" /qb /norestart IACCEPTSQLLOCALDBLICENSETERMS=YES';
  if AskForDisk then
    Command := Command + ' & ' + DiskCommand;
  if Command = '' then Exit;

  Log('Command:' + Command);
  Delete(Command, 1, 3);
  if not ShellExec('runas', ExpandConstant('{cmd}'), '/c "' + Command + '"', '',
    SW_SHOWMINIMIZED, ewWaitUntilTerminated, Code) then
    Log('Not started: ' + SysErrorMessage(Code));

  RestartForDisk := (Pos('{#DiskValue}', Command) > 0) and IsDiskSettingThere;
  Result := HasRuntime and HasLocalDb;
  if not Result then
    ShowError('SQL Server LocalDB was not installed (code ' + IntToStr(Code) + '). ' +
      'Select Install again and choose Yes when Windows asks for permission.');
end;
