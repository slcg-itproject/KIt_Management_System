$ErrorActionPreference = 'Stop'
$sourcePath = 'D:\ONGOING\CG_Dashboard\IT Equipment Management System For Many Users.accdb'
$tables = @('Desktop_Register','Laptop_Register','M_Media_Projector_Register','Monitor_Register','Printer_Register','Scaner_Register','Tab_Register','UPS_Register')
$keys = @{}
$connection = New-Object System.Data.OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.16.0;Data Source=$sourcePath;Mode=Read;")
try {
 $connection.Open()
 foreach ($table in $tables) {
  $command = $connection.CreateCommand(); $command.CommandText = "SELECT [Department_Serial_No] FROM [$table]"
  $reader = $command.ExecuteReader()
  while ($reader.Read()) {
   $key = [string]$reader.GetValue(0)
   if (-not $keys.ContainsKey($key)) { $keys[$key] = @() }
   $keys[$key] += $table
  }
  $reader.Close()
 }
 $duplicates = @($keys.GetEnumerator() | Where-Object { $_.Value.Count -gt 1 })
 "Unique serials=$($keys.Count) Cross-table duplicates=$($duplicates.Count)"
 $duplicates | Select-Object -First 30 | ForEach-Object { "$($_.Key) | $($_.Value -join ', ')" }
} finally { $connection.Close() }
