IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    WHERE t.name = N'JobApplication' AND t.schema_id = SCHEMA_ID(N'dbo')
)
BEGIN
    CREATE TABLE dbo.JobApplication (
        Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_JobApplication_Id DEFAULT (NEWSEQUENTIALID()),
        Company NVARCHAR(200) NOT NULL,
        Role NVARCHAR(200) NOT NULL,
        Status NVARCHAR(50) NOT NULL,
        AppliedDate DATETIME NOT NULL,
        Notes NVARCHAR(max) NULL,
        Url NVARCHAR(2048) NULL,
        CONSTRAINT PK_JobApplication PRIMARY KEY CLUSTERED (Id)
    );

    CREATE NONCLUSTERED INDEX IX_JobApplication_Company_Role ON dbo.JobApplication(Company, Role);
    CREATE NONCLUSTERED INDEX IX_JobApplication_AppliedDate ON dbo.JobApplication(AppliedDate);
END
ELSE
BEGIN
    -- Add missing columns safely using dynamic SQL so validation doesn't require the table to exist at parse time
    IF COL_LENGTH(N'dbo.JobApplication', N'Id') IS NULL
    BEGIN
        EXEC(N'ALTER TABLE dbo.JobApplication ADD Id uniqueidentifier NOT NULL CONSTRAINT DF_JobApplication_Id DEFAULT (NEWSEQUENTIALID())');
    END

    IF COL_LENGTH(N'dbo.JobApplication', N'Company') IS NULL
    BEGIN
        EXEC(N'ALTER TABLE dbo.JobApplication ADD Company nvarchar(200) NOT NULL CONSTRAINT DF_JobApplication_Company DEFAULT (N'''')');
    END

    IF COL_LENGTH(N'dbo.JobApplication', N'Role') IS NULL
    BEGIN
        EXEC(N'ALTER TABLE dbo.JobApplication ADD Role nvarchar(200) NOT NULL CONSTRAINT DF_JobApplication_Role DEFAULT (N'''')');
    END

    IF COL_LENGTH(N'dbo.JobApplication', N'Status') IS NULL
    BEGIN
        EXEC(N'ALTER TABLE dbo.JobApplication ADD Status nvarchar(50) NOT NULL CONSTRAINT DF_JobApplication_Status DEFAULT (N'''')');
    END

    IF COL_LENGTH(N'dbo.JobApplication', N'AppliedDate') IS NULL
    BEGIN
        EXEC(N'ALTER TABLE dbo.JobApplication ADD AppliedDate DATETIME NOT NULL CONSTRAINT DF_JobApplication_AppliedDate DEFAULT (SYSUTCDATETIME())');
    END

    IF COL_LENGTH(N'dbo.JobApplication', N'Notes') IS NULL
    BEGIN
        EXEC(N'ALTER TABLE dbo.JobApplication ADD Notes nvarchar(max) NULL');
    END

    IF COL_LENGTH(N'dbo.JobApplication', N'Url') IS NULL
    BEGIN
        EXEC(N'ALTER TABLE dbo.JobApplication ADD Url nvarchar(2048) NULL');
    END

    -- Add primary key if missing
    IF NOT EXISTS (
        SELECT 1 FROM sys.key_constraints kc
        WHERE kc.parent_object_id = OBJECT_ID(N'dbo.JobApplication') AND kc.type = 'PK'
    )
    BEGIN
        EXEC(N'ALTER TABLE dbo.JobApplication ADD CONSTRAINT PK_JobApplication PRIMARY KEY CLUSTERED (Id)');
    END

    -- Create indexes if missing
    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes i
        WHERE i.object_id = OBJECT_ID(N'dbo.JobApplication') AND i.name = N'IX_JobApplication_Company_Role'
    )
    BEGIN
        EXEC(N'CREATE NONCLUSTERED INDEX IX_JobApplication_Company_Role ON dbo.JobApplication(Company, Role)');
    END

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes i
        WHERE i.object_id = OBJECT_ID(N'dbo.JobApplication') AND i.name = N'IX_JobApplication_AppliedDate'
    )
    BEGIN
        EXEC(N'CREATE NONCLUSTERED INDEX IX_JobApplication_AppliedDate ON dbo.JobApplication(AppliedDate)');
    END
END;