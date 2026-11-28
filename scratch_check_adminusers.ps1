Add-Type -AssemblyName System.Data
$connStr = "Server=(localdb)\MSSQLLocalDB;Database=KhedutPlusDB;Integrated Security=True;"
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()

$cmd = $conn.CreateCommand()
$cmd.CommandText = "SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'AdminUsers'"
$r = $cmd.ExecuteReader()
Write-Output "--- AdminUsers Columns ---"
while ($r.Read()) {
    Write-Output ($r[0] + " (" + $r[1] + ")")
}
$r.Close()

Write-Output "`n--- Existing AdminUsers rows ---"
$cmd.CommandText = "SELECT Id, FullName, Email, Role, ProfilePhoto, PasswordHash, CreatedAt FROM AdminUsers"
$r2 = $cmd.ExecuteReader()
while ($r2.Read()) {
    Write-Output ("Id=" + $r2["Id"] + " | Name=" + $r2["FullName"] + " | Email=" + $r2["Email"] + " | Role=" + $r2["Role"] + " | Photo=" + $r2["ProfilePhoto"] + " | Hash=" + $r2["PasswordHash"])
}
$r2.Close()

$conn.Close()
