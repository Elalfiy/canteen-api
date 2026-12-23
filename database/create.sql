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
CREATE TABLE [Customers] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Role] nvarchar(50) NOT NULL,
    [Class] int NULL,
    [Email] nvarchar(450) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([Id])
);

CREATE TABLE [MenuItems] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(150) NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [IsAvailable] bit NOT NULL,
    CONSTRAINT [PK_MenuItems] PRIMARY KEY ([Id])
);

CREATE TABLE [OrderItems] (
    [Id] int NOT NULL IDENTITY,
    [OrderDate] datetime2 NOT NULL,
    [Status] nvarchar(30) NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [CustomerId] int NOT NULL,
    CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderItems_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Wallets] (
    [Id] int NOT NULL IDENTITY,
    [Balance] decimal(18,2) NOT NULL,
    [IsActive] bit NOT NULL,
    [LastTopUp] datetime2 NOT NULL,
    [CustomerId] int NOT NULL,
    CONSTRAINT [PK_Wallets] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Wallets_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [MenuItemsOrder] (
    [MenuItemsId] int NOT NULL,
    [OrdersId] int NOT NULL,
    CONSTRAINT [PK_MenuItemsOrder] PRIMARY KEY ([MenuItemsId], [OrdersId]),
    CONSTRAINT [FK_MenuItemsOrder_MenuItems_MenuItemsId] FOREIGN KEY ([MenuItemsId]) REFERENCES [MenuItems] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_MenuItemsOrder_OrderItems_OrdersId] FOREIGN KEY ([OrdersId]) REFERENCES [OrderItems] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Class', N'Email', N'FullName', N'Phone', N'Role') AND [object_id] = OBJECT_ID(N'[Customers]'))
    SET IDENTITY_INSERT [Customers] ON;
INSERT INTO [Customers] ([Id], [Class], [Email], [FullName], [Phone], [Role])
VALUES (1, 3, N'youssefelalfiy1@gmail.com', N'Youssef Elalfy', N'01000000000', N'Student'),
(2, 2, N'student@test.com', N'Test Student', N'01000000001', N'Student');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Class', N'Email', N'FullName', N'Phone', N'Role') AND [object_id] = OBJECT_ID(N'[Customers]'))
    SET IDENTITY_INSERT [Customers] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsAvailable', N'Name', N'Price') AND [object_id] = OBJECT_ID(N'[MenuItems]'))
    SET IDENTITY_INSERT [MenuItems] ON;
INSERT INTO [MenuItems] ([Id], [IsAvailable], [Name], [Price])
VALUES (1, CAST(1 AS bit), N'Burger', 50.0),
(2, CAST(1 AS bit), N'Pizza', 80.0),
(3, CAST(1 AS bit), N'Pasta', 60.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsAvailable', N'Name', N'Price') AND [object_id] = OBJECT_ID(N'[MenuItems]'))
    SET IDENTITY_INSERT [MenuItems] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CustomerId', N'OrderDate', N'Status', N'TotalAmount') AND [object_id] = OBJECT_ID(N'[OrderItems]'))
    SET IDENTITY_INSERT [OrderItems] ON;
INSERT INTO [OrderItems] ([Id], [CustomerId], [OrderDate], [Status], [TotalAmount])
VALUES (1, 1, '2025-12-20T00:00:00.0000000', N'Completed', 80.0),
(2, 2, '2026-10-23T00:00:00.0000000', N'Pending', 50.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CustomerId', N'OrderDate', N'Status', N'TotalAmount') AND [object_id] = OBJECT_ID(N'[OrderItems]'))
    SET IDENTITY_INSERT [OrderItems] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Balance', N'CustomerId', N'IsActive', N'LastTopUp') AND [object_id] = OBJECT_ID(N'[Wallets]'))
    SET IDENTITY_INSERT [Wallets] ON;
INSERT INTO [Wallets] ([Id], [Balance], [CustomerId], [IsActive], [LastTopUp])
VALUES (1, 200.0, 1, CAST(1 AS bit), '2023-12-20T00:00:00.0000000'),
(2, 100.0, 2, CAST(1 AS bit), '2024-10-23T00:00:00.0000000');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Balance', N'CustomerId', N'IsActive', N'LastTopUp') AND [object_id] = OBJECT_ID(N'[Wallets]'))
    SET IDENTITY_INSERT [Wallets] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuItemsId', N'OrdersId') AND [object_id] = OBJECT_ID(N'[MenuItemsOrder]'))
    SET IDENTITY_INSERT [MenuItemsOrder] ON;
INSERT INTO [MenuItemsOrder] ([MenuItemsId], [OrdersId])
VALUES (1, 2),
(2, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuItemsId', N'OrdersId') AND [object_id] = OBJECT_ID(N'[MenuItemsOrder]'))
    SET IDENTITY_INSERT [MenuItemsOrder] OFF;

CREATE UNIQUE INDEX [IX_Customers_Email] ON [Customers] ([Email]);

CREATE UNIQUE INDEX [IX_MenuItems_Name] ON [MenuItems] ([Name]);

CREATE INDEX [IX_MenuItemsOrder_OrdersId] ON [MenuItemsOrder] ([OrdersId]);

CREATE INDEX [IX_OrderItems_CustomerId] ON [OrderItems] ([CustomerId]);

CREATE UNIQUE INDEX [IX_Wallets_CustomerId] ON [Wallets] ([CustomerId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251024195336_f', N'9.0.10');

COMMIT;
GO

