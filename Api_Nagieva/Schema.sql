SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    id int IDENTITY PRIMARY KEY,
    login nvarchar(32) NOT NULL UNIQUE,
    hash nvarchar(512) NOT NULL,
    admin bit NOT NULL DEFAULT 0
);
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
CREATE TABLE dbo.Categories (
    id int IDENTITY PRIMARY KEY,
    name nvarchar(150) NOT NULL UNIQUE
);
IF OBJECT_ID(N'dbo.Points', N'U') IS NULL
CREATE TABLE dbo.Points (
    id int IDENTITY PRIMARY KEY,
    name nvarchar(300) NOT NULL UNIQUE,
    active bit NOT NULL DEFAULT 1
);
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE dbo.Products (
    id int IDENTITY PRIMARY KEY,
    name nvarchar(200) NOT NULL,
    description nvarchar(max) NOT NULL,
    category int NOT NULL REFERENCES dbo.Categories(id),
    photo nvarchar(200) NOT NULL,
    price int NOT NULL CHECK(price>0),
    stock int NOT NULL CHECK(stock>=0),
    pack int NOT NULL CHECK(pack>0),
    active bit NOT NULL
);
IF OBJECT_ID(N'dbo.Cart', N'U') IS NULL
CREATE TABLE dbo.Cart (
    userId int NOT NULL REFERENCES dbo.Users(id),
    product int NOT NULL REFERENCES dbo.Products(id),
    qty int NOT NULL CHECK(qty>0),
    PRIMARY KEY(userId,product)
);
IF OBJECT_ID(N'dbo.Favorites', N'U') IS NULL
CREATE TABLE dbo.Favorites (
    userId int NOT NULL REFERENCES dbo.Users(id),
    product int NOT NULL REFERENCES dbo.Products(id),
    PRIMARY KEY(userId,product)
);
IF OBJECT_ID(N'dbo.Reviews', N'U') IS NULL
CREATE TABLE dbo.Reviews (
    id int IDENTITY PRIMARY KEY,
    userId int NOT NULL REFERENCES dbo.Users(id),
    product int NOT NULL REFERENCES dbo.Products(id),
    stars int NOT NULL CHECK(stars BETWEEN 1 AND 5),
    body nvarchar(1000) NOT NULL,
    UNIQUE(userId,product)
);
IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
CREATE TABLE dbo.Orders (
    id int IDENTITY PRIMARY KEY,
    userId int NOT NULL REFERENCES dbo.Users(id),
    created datetime2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    point int NULL REFERENCES dbo.Points(id),
    address nvarchar(300) NULL,
    status nvarchar(50) NOT NULL,
    total int NOT NULL CHECK(total>0),
    CHECK((point IS NULL AND address IS NOT NULL) OR (point IS NOT NULL AND address IS NULL))
);
IF OBJECT_ID(N'dbo.Lines', N'U') IS NULL
CREATE TABLE dbo.Lines (
    purchase int NOT NULL REFERENCES dbo.Orders(id),
    product int NOT NULL REFERENCES dbo.Products(id),
    title nvarchar(200) NOT NULL,
    qty int NOT NULL CHECK(qty>0),
    price int NOT NULL CHECK(price>0),
    PRIMARY KEY(purchase,product)
);
