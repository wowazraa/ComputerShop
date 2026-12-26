# FILE:     Database/Install.ps1
# PURPOSE:  Runs all files of this folder in the right order. Makes the database
#           when it does not exist. Running it again is safe, data stays.
# EXAMPLES: powershell -ExecutionPolicy Bypass -File Database\Install.ps1
#           ... -Server "(localdb)\TechSales"
# CONNECTS: 1_Tables, 2_Procedures, 3_Triggers, 4_SampleData

param(
    [string]$Server = "localhost",
    [string]$Database = "ComputerShopDB"
)

$ErrorActionPreference = "Stop"

if ($Database -notmatch '^\w+$') {
    throw "The database name may only have letters, numbers and _."
}

function Open-Database([string]$name) {
    $connection = New-Object Data.SqlClient.SqlConnection (
        "Data Source=$Server;Initial Catalog=$name;Integrated Security=True;" +
        "TrustServerCertificate=True;Connect Timeout=120")
    $connection.Open()
    return $connection
}

# Runs one step and returns its first value, if it has one.
function Invoke-Sql($connection, [string]$sql) {
    $command = $connection.CreateCommand()
    $command.CommandText = $sql
    $command.CommandTimeout = 120
    return $command.ExecuteScalar()
}

# LocalDB puts all databases in the user folder, and a file with our name can be
# there already. So our files get their own folder and a name that is free.
function Get-FileNames {
    if ($Server -notlike "(localdb)*") { return "" }

    $folder = Join-Path $env:LOCALAPPDATA "ComputerShop\Data"
    [void](New-Item -ItemType Directory -Force $folder)

    $name = $Database
    for ($i = 2; (Test-Path "$folder\$name.mdf") -or
                 (Test-Path "$folder\${name}_log.ldf"); $i++) {
        $name = "${Database}_$i"
    }

    $path = "$folder\$name".Replace("'", "''")
    return " ON (NAME = '$Database', FILENAME = '$path.mdf')" +
        " LOG ON (NAME = '${Database}_log', FILENAME = '${path}_log.ldf')"
}

$master = Open-Database "master"
if ((Invoke-Sql $master "SELECT DB_ID('$Database')") -is [DBNull]) {
    [void](Invoke-Sql $master ("CREATE DATABASE [$Database]" + (Get-FileNames)))
    [void](Invoke-Sql $master "ALTER DATABASE [$Database] SET RECOVERY SIMPLE")
}

$master.Close()

$connection = Open-Database $Database

try {
    $hasTables = (Invoke-Sql $connection "SELECT OBJECT_ID('Users')") -isnot [DBNull]

    if ($hasTables -and
        (Invoke-Sql $connection "SELECT OBJECT_ID('Categories')") -is [DBNull]) {
        throw "$Database has the older design without the table Categories. " +
            "Use another name with -Database, or delete the old database first."
    }

    foreach ($folder in Get-ChildItem $PSScriptRoot -Directory | Sort-Object Name) {
        if ($folder.Name -notmatch '^\d_') { continue }

        # Tables that are there stay as they are.
        if ($folder.Name -eq '1_Tables' -and $hasTables) { continue }

        # The examples are only for a new database. They run after the
        # triggers, so the sales are taken out of the stock.
        if ($folder.Name -eq '4_SampleData' -and
            (Invoke-Sql $connection "SELECT COUNT(*) FROM Users") -gt 0) { continue }

        foreach ($file in Get-ChildItem $folder.FullName -Filter *.sql | Sort-Object Name) {
            Write-Host ("{0}\{1}" -f $folder.Name, $file.Name)
            $text = [IO.File]::ReadAllText($file.FullName)

            # GO is not SQL. It only says where one step ends.
            foreach ($step in [regex]::Split($text, '(?im)^\s*GO\s*$')) {
                if ($step.Trim()) { [void](Invoke-Sql $connection $step) }
            }
        }
    }
}
finally {
    $connection.Close()
}

Write-Host "Done. The database $Database on $Server is ready."
