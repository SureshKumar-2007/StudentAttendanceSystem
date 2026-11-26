IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126075846_InitialCreate'
)
BEGIN
    CREATE TABLE [Students] (
        [StudentId] int NOT NULL IDENTITY,
        [EnrollmentNo] nvarchar(max) NOT NULL,
        [FullName] nvarchar(max) NOT NULL,
        [ClassName] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Students] PRIMARY KEY ([StudentId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126075846_InitialCreate'
)
BEGIN
    CREATE TABLE [Subjects] (
        [SubjectId] int NOT NULL IDENTITY,
        [SubjectCode] nvarchar(max) NOT NULL,
        [SubjectName] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Subjects] PRIMARY KEY ([SubjectId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126075846_InitialCreate'
)
BEGIN
    CREATE TABLE [AttendanceRecords] (
        [AttendanceId] int NOT NULL IDENTITY,
        [StudentId] int NOT NULL,
        [SubjectId] int NOT NULL,
        [AttendanceDate] datetime2 NOT NULL,
        [IsPresent] bit NOT NULL,
        CONSTRAINT [PK_AttendanceRecords] PRIMARY KEY ([AttendanceId]),
        CONSTRAINT [FK_AttendanceRecords_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Students] ([StudentId]) ON DELETE CASCADE,
        CONSTRAINT [FK_AttendanceRecords_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([SubjectId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126075846_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StudentId', N'ClassName', N'EnrollmentNo', N'FullName') AND [object_id] = OBJECT_ID(N'[Students]'))
        SET IDENTITY_INSERT [Students] ON;
    EXEC(N'INSERT INTO [Students] ([StudentId], [ClassName], [EnrollmentNo], [FullName])
    VALUES (1, N''5EC1'', N''92400103438'', N''Amit Kumar''),
    (2, N''5EC1'', N''92400103229'', N''Suresh Kumar''),
    (3, N''5EC1'', N''92400103007'', N''Nirbhay Mishra'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StudentId', N'ClassName', N'EnrollmentNo', N'FullName') AND [object_id] = OBJECT_ID(N'[Students]'))
        SET IDENTITY_INSERT [Students] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126075846_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SubjectId', N'SubjectCode', N'SubjectName') AND [object_id] = OBJECT_ID(N'[Subjects]'))
        SET IDENTITY_INSERT [Subjects] ON;
    EXEC(N'INSERT INTO [Subjects] ([SubjectId], [SubjectCode], [SubjectName])
    VALUES (1, N''01CE1523'', N''.NET Technologies''),
    (2, N''01CE1501'', N''Computer Networks'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SubjectId', N'SubjectCode', N'SubjectName') AND [object_id] = OBJECT_ID(N'[Subjects]'))
        SET IDENTITY_INSERT [Subjects] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126075846_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AttendanceRecords_StudentId_SubjectId_AttendanceDate] ON [AttendanceRecords] ([StudentId], [SubjectId], [AttendanceDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126075846_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AttendanceRecords_SubjectId] ON [AttendanceRecords] ([SubjectId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126075846_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126075846_InitialCreate', N'10.0.0');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126082318_UpdateClassTo5EC3'
)
BEGIN
    EXEC(N'UPDATE [Students] SET [ClassName] = N''5EC3''
    WHERE [StudentId] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126082318_UpdateClassTo5EC3'
)
BEGIN
    EXEC(N'UPDATE [Students] SET [ClassName] = N''5EC3''
    WHERE [StudentId] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126082318_UpdateClassTo5EC3'
)
BEGIN
    EXEC(N'UPDATE [Students] SET [ClassName] = N''5EC3''
    WHERE [StudentId] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126082318_UpdateClassTo5EC3'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126082318_UpdateClassTo5EC3', N'10.0.0');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083123_UpdateSem5Subjects'
)
BEGIN
    EXEC(N'UPDATE [Subjects] SET [SubjectCode] = N''5SEM-DAA'', [SubjectName] = N''DAA''
    WHERE [SubjectId] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083123_UpdateSem5Subjects'
)
BEGIN
    EXEC(N'UPDATE [Subjects] SET [SubjectCode] = N''5SEM-NET'', [SubjectName] = N''.NET''
    WHERE [SubjectId] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083123_UpdateSem5Subjects'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SubjectId', N'SubjectCode', N'SubjectName') AND [object_id] = OBJECT_ID(N'[Subjects]'))
        SET IDENTITY_INSERT [Subjects] ON;
    EXEC(N'INSERT INTO [Subjects] ([SubjectId], [SubjectCode], [SubjectName])
    VALUES (3, N''5SEM-OST'', N''OST''),
    (4, N''5SEM-CCE'', N''CCE''),
    (5, N''5SEM-FM'', N''FM''),
    (6, N''5SEM-AI'', N''AI'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SubjectId', N'SubjectCode', N'SubjectName') AND [object_id] = OBJECT_ID(N'[Subjects]'))
        SET IDENTITY_INSERT [Subjects] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083123_UpdateSem5Subjects'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126083123_UpdateSem5Subjects', N'10.0.0');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083725_UpdateSem5SubjectCodes'
)
BEGIN
    EXEC(N'UPDATE [Subjects] SET [SubjectCode] = N''01CE1503''
    WHERE [SubjectId] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083725_UpdateSem5SubjectCodes'
)
BEGIN
    EXEC(N'UPDATE [Subjects] SET [SubjectCode] = N''01CE1523''
    WHERE [SubjectId] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083725_UpdateSem5SubjectCodes'
)
BEGIN
    EXEC(N'UPDATE [Subjects] SET [SubjectCode] = N''01CE0526''
    WHERE [SubjectId] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083725_UpdateSem5SubjectCodes'
)
BEGIN
    EXEC(N'UPDATE [Subjects] SET [SubjectCode] = N''01CE0514''
    WHERE [SubjectId] = 4;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083725_UpdateSem5SubjectCodes'
)
BEGIN
    EXEC(N'UPDATE [Subjects] SET [SubjectCode] = N''01CE0509''
    WHERE [SubjectId] = 5;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083725_UpdateSem5SubjectCodes'
)
BEGIN
    EXEC(N'UPDATE [Subjects] SET [SubjectCode] = N''01CE0525''
    WHERE [SubjectId] = 6;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126083725_UpdateSem5SubjectCodes'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126083725_UpdateSem5SubjectCodes', N'10.0.0');
END;

COMMIT;
GO

