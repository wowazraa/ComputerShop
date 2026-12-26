// FILE:     Installer/DiskCheck.iss
// PURPOSE:  Finds disks that SQL Server cannot use. Some new SSDs report blocks
//           larger than 4096 bytes on Windows 11, and SQL Server does not start.
// SOURCE:   https://learn.microsoft.com/troubleshoot/sql/database-engine/database-file-operations/troubleshoot-os-4kb-disk-sector-size
// USED BY:  ComputerShop.iss, LocalDb.iss

#define DiskKey "SYSTEM\CurrentControlSet\Services\stornvme\Parameters\Device"
#define DiskValue "ForcedPhysicalSectorSizeInBytes"

type
  TSectorInfo = record
    Logical, Atomicity, Performance, Effective: Cardinal;
    Flags, SectorOffset, PartitionOffset: Cardinal;
  end;
  TIoStatus = record
    Status, Information: Cardinal;
  end;

function CreateFile(Name: String; Access, Share, Security, Creation, Flags,
  Template: Cardinal): THandle; external 'CreateFileW@kernel32.dll stdcall';
function CloseHandle(Handle: THandle): Boolean;
  external 'CloseHandle@kernel32.dll stdcall';
function NtQueryVolumeInformationFile(Handle: THandle; var Status: TIoStatus;
  var Info: TSectorInfo; Size, Kind: Cardinal): Integer;
  external 'NtQueryVolumeInformationFile@ntdll.dll stdcall';

// The block size of the disk that gets the database. 0 when Windows does not tell.
function BlockSize: Cardinal;
var
  Handle: THandle;
  Status: TIoStatus;
  Info: TSectorInfo;
begin
  Result := 0;
  // 7: others may use the folder too, 3: it must exist, $02000000: it is a folder.
  // $FFFFFFFF is the answer when it cannot be opened.
  Handle := CreateFile(ExpandConstant('{localappdata}'), 0, 7, 0, 3, $02000000, 0);
  if Handle = $FFFFFFFF then Exit;

  // 11 asks for the sector sizes.
  if NtQueryVolumeInformationFile(Handle, Status, Info, 28, 11) = 0 then
  begin
    Result := Info.Atomicity;
    if Info.Performance > Result then Result := Info.Performance;
  end;
  CloseHandle(Handle);
  Log('Block size of the disk: ' + IntToStr(Result));
end;

function IsDiskTooNew: Boolean;
begin
  Result := BlockSize > 4096;
end;

function IsDiskSettingThere: Boolean;
begin
  Result := RegValueExists(HKLM64, '{#DiskKey}', '{#DiskValue}');
end;

function DiskCommand: String;
begin
  Result := 'reg add "HKLM\{#DiskKey}" /v {#DiskValue} /t REG_MULTI_SZ /d "* 4095" /f';
end;
