# FILE:     Handbook/Update-FileList.ps1
# PURPOSE:  Writes the article "All files" from the comment at the top of every
#           code file and database script. Run it after adding a file.
# EXAMPLE:  powershell -ExecutionPolicy Bypass -File Handbook\Update-FileList.ps1
# CONNECTS: Handbook/13_All_files.md (the result)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot
$lines = @("<!-- icon: Files -->", "# All files", "",
    "This list comes from the comment at the top of each file.")
$folder = $null

$files = Get-ChildItem $root -Recurse -Include *.cs, *.sql |
    Where-Object { $_.FullName.Substring($root.Length) -notmatch
        '\\(bin|obj|Properties|Original|\.vs)\\' } |
    Sort-Object DirectoryName, Name

foreach ($file in $files) {
    $text = [IO.File]::ReadAllText($file.FullName)
    $purpose = [regex]::Match($text,
        '(?m)^(?://|--) PURPOSE: +(.+(?:\r?\n(?://|--) {3,}.+)*)')
    if (!$purpose.Success) { continue }

    # Only the first sentence, without the signs of a comment.
    $sentence = $purpose.Groups[1].Value -replace '\r?\n(//|--) +', ' '
    $sentence = ($sentence.Trim() -split '(?<=\.)\s|:$')[0].TrimEnd(':')

    $name = $file.DirectoryName.Substring($root.Length).Trim('\') -replace '\\', '/'
    if (!$name) { $name = "Main folder" }
    if ($name -ne $folder) {
        $folder = $name
        $lines += "", "## $folder", "", "| File | What it does |", "|---|---|"
    }
    $lines += "| $($file.Name) | $($sentence -replace '\|', '/') |"
}

[IO.File]::WriteAllLines("$PSScriptRoot\13_All_files.md", $lines)
Write-Host "$($files.Count) files listed."
