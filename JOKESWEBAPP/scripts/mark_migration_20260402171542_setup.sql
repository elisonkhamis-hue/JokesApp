-- Backup your database before running this script.
-- This marks the migration '20260402171542_setup' as applied without recreating existing tables.
-- Run this in the target database (e.g., in SSMS) if AspNetRoles and related tables already exist and are correct.

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = '__EFMigrationsHistory')
BEGIN
    PRINT 'Error: __EFMigrationsHistory table does not exist. Run Update-Database or ensure migrations are initialized.';
    RETURN;
END

IF EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = '20260402171542_setup')
BEGIN
    PRINT 'Migration already recorded.';
    RETURN;
END

INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
VALUES ('20260402171542_setup', '10.0.5');

PRINT 'Inserted migration record. You can now run Update-Database to apply remaining migrations.'