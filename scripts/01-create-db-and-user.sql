IF DB_ID('biteDB') IS NULL
BEGIN
    CREATE DATABASE biteDB;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'bite_app')
BEGIN
    CREATE LOGIN bite_app WITH PASSWORD = '$(APP_PASSWORD)';
END
GO

USE biteDB;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'bite_app')
BEGIN
    CREATE USER bite_app FOR LOGIN bite_app;
END
GO

ALTER ROLE db_datareader ADD MEMBER bite_app;
GO

ALTER ROLE db_datawriter ADD MEMBER bite_app;
GO