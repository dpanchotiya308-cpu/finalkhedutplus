Add-Type -AssemblyName System.Data
$connStr = "Server=(localdb)\MSSQLLocalDB;Database=KhedutPlusDB;Integrated Security=True;"
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()

# Add Phone column if not exists
$cmd = $conn.CreateCommand()
$cmd.CommandText = @"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'AdminUsers' AND COLUMN_NAME = 'Phone')
BEGIN
    ALTER TABLE AdminUsers ADD Phone NVARCHAR(50) NULL;
    PRINT 'Added Phone column to AdminUsers';
END
ELSE
BEGIN
    PRINT 'Phone column already exists';
END
"@
$cmd.ExecuteNonQuery()
Write-Output "✔ Alter table AdminUsers completed"

$conn.Close()
