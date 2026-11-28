Add-Type -AssemblyName System.Data
$connStr = "Server=(localdb)\MSSQLLocalDB;Database=KhedutPlusDB;Integrated Security=True;"
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()

$cmd = $conn.CreateCommand()
$cmd.CommandText = @"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'SiteAboutContent')
BEGIN
    CREATE TABLE SiteAboutContent (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ContentKey NVARCHAR(100) NOT NULL UNIQUE,
        ContentValue NVARCHAR(MAX) NOT NULL,
        Category NVARCHAR(50) NULL,
        UpdatedAt DATETIME DEFAULT GETDATE()
    );
    PRINT 'Created SiteAboutContent table';
END

-- Seed initial values if table is empty
IF NOT EXISTS (SELECT 1 FROM SiteAboutContent)
BEGIN
    INSERT INTO SiteAboutContent (ContentKey, ContentValue, Category) VALUES
    ('HeaderBadge', N'🌱 ABOUT KHEDUTPLUS • ખેડૂત પ્લસ પરિચય', 'Header'),
    ('MainHeading', N'Empowering Farmers & Agro Retailers Across Gujarat', 'Header'),
    ('MainDescription', N'KhedutPlus is an all-in-one agricultural technology platform designed to bridge the gap between farmers needing scientifically-backed crop solutions and certified local agro stores offering authentic fertilizers, seeds, and farm supplies.', 'Header'),
    ('FarmerTitle', N'For Farmers (ખેડૂતો માટે)', 'Portals'),
    ('FarmerDescription', N'Access seasonal crop advisories, diagnose leaf and stem diseases with tailored remedies, check verified government subsidies, and find registered agro supply shops in your district.', 'Portals'),
    ('ShopTitle', N'For AgroStore Owners (એગ્રો વેપારીઓ માટે)', 'Portals'),
    ('ShopDescription', N'Manage your agro-input inventory, log warehouse stock replenishment, maintain transparent customer farmer records, and process orders smoothly with zero complex software.', 'Portals'),
    ('Stat1Number', N'10,000+', 'Stats'),
    ('Stat1Label', N'Active Farmers Supported', 'Stats'),
    ('Stat2Number', N'250+', 'Stats'),
    ('Stat2Label', N'Certified Agro Stores', 'Stats'),
    ('Stat3Number', N'45+', 'Stats'),
    ('Stat3Label', N'Crop Disease Guides', 'Stats'),
    ('Stat4Number', N'100%', 'Stats'),
    ('Stat4Label', N'Verified Subsidy Information', 'Stats'),
    ('HelplineTitle', N'Have questions or want to partner with us?', 'Helpline'),
    ('HelplineDesc', N'Our agricultural helpline team is stationed at Rajkot, Gujarat to assist you.', 'Helpline'),
    ('HelplinePhone', N'+91 96011 04603', 'Helpline');
    PRINT 'Inserted default AboutUs content';
END
"@
$cmd.ExecuteNonQuery()
Write-Output "✔ SiteAboutContent table created and seeded successfully."

$conn.Close()
