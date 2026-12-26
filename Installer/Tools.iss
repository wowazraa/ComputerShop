// FILE:     Installer/Tools.iss
// PURPOSE:  Small helpers of the installer: error messages, checking names and
//           running PowerShell commands.
// USED BY:  ComputerShop.iss, LocalDb.iss

procedure ShowError(Text: String);
begin
  Log(Text);
  SuppressibleMsgBox(Text, mbError, MB_OK, IDOK);
end;

function SetEnvironmentVariable(Name, Value: String): Boolean;
  external 'SetEnvironmentVariableW@kernel32.dll stdcall';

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

// Runs a command in the 64-bit PowerShell, like the program itself. Problem gets
// the reason when it fails. The reason comes in a small file, so every letter of
// the message arrives as it is.
function RunPowerShell(Command: String; var Problem: String): Boolean;
var
  Code: Integer;
  Path: String;
  Lines: TArrayOfString;
begin
  Path := ExpandConstant('{tmp}\problem.txt');
  DeleteFile(Path);
  SetEnvironmentVariable('SHOP_PROBLEM', Path);

  Result := Exec(ExpandConstant('{sysnative}\WindowsPowerShell\v1.0\powershell.exe'),
    '-NoProfile -ExecutionPolicy Bypass -Command "try { ' + Command + '; exit 0 } ' +
    'catch { [IO.File]::WriteAllText($env:SHOP_PROBLEM, ' +
    '($_.Exception.GetBaseException().Message -replace ''\s+'', '' '')); exit 1 }"',
    '', SW_HIDE, ewWaitUntilTerminated, Code) and (Code = 0);

  Problem := '';
  if Result then Exit;
  if LoadStringsFromFile(Path, Lines) and (GetArrayLength(Lines) > 0) then
    Problem := Lines[0]
  else
    Problem := 'PowerShell stopped with code ' + IntToStr(Code) + '.';
  Log(Problem);
end;
