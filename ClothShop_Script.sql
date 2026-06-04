USE master;
GO

IF DB_ID('ClothShopDB') IS NOT NULL
BEGIN
    ALTER DATABASE ClothShopDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ClothShopDB;
END
GO

CREATE DATABASE ClothShopDB;
GO
USE ClothShopDB;
GO


CREATE TABLE Users (
    UserId    INT           IDENTITY PRIMARY KEY,
    UserName  NVARCHAR(100) UNIQUE NOT NULL,
    PassHash  VARBINARY(64) NOT NULL,
    UserRole  NVARCHAR(50)  NOT NULL
        CHECK (UserRole IN ('Admin','Manager','Staff')),
    IsActive  BIT           NOT NULL DEFAULT 1,
    CreatedAt DATETIME      NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME      NULL
);

INSERT INTO Users (UserName, PassHash, UserRole) VALUES
('admin1',   HASHBYTES('SHA2_256', N'Admin@123'),   'Admin'),
('admin2',   HASHBYTES('SHA2_256', N'Admin@123'),   'Admin'),
('manager1', HASHBYTES('SHA2_256', N'Manager@123'), 'Manager'),
('manager2', HASHBYTES('SHA2_256', N'Manager@123'), 'Manager'),
('staff1',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('staff2',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('staff3',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('staff4',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('staff5',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('staff6',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('staff7',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('staff8',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('staff9',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('staff10',  HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('sales1',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('sales2',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('sales3',   HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('cashier1', HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('cashier2', HASHBYTES('SHA2_256', N'Staff@123'),   'Staff'),
('cashier3', HASHBYTES('SHA2_256', N'Staff@123'),   'Staff');
GO

--  CATEGORY
CREATE TABLE ClothCategory (
    CategoryId    INT           IDENTITY PRIMARY KEY,
    CategoryName  NVARCHAR(100) NOT NULL,
    [Description] NVARCHAR(200) NULL,
    CreatedAt     DATETIME      NOT NULL DEFAULT GETDATE()
);

INSERT INTO ClothCategory (CategoryName, [Description]) VALUES
('Men Shirt',     'Formal & Casual'),
('Men Pant',      'Jeans & Gabardine'),
('Men Panjabi',   'Cotton & Silk'),
('Men T-Shirt',   'Round & Polo'),
('Women Saree',   'Cotton & Jamdani'),
('Women Salwar',  'Salwar Kameez'),
('Women Kurti',   'Stylish Kurti'),
('Women Hijab',   'Hijab & Scarf'),
('Kids Shirt',    'Boys Shirt'),
('Kids Pant',     'Boys Pant'),
('Kids Dress',    'Girls Dress'),
('Kids Frock',    'Cotton Frock'),
('Winter Jacket', 'Men Jacket'),
('Winter Sweater','Wool Sweater'),
('Caps',          'Caps & Hats'),
('Belts',         'Leather Belt'),
('Shoes',         'Formal Shoes'),
('Sandals',       'Ladies Sandal'),
('Bags',          'Ladies Bag'),
('Accessories',   'Fashion Accessories');
GO

 -- PRODUCT
  CREATE TABLE ClothProduct (
    ProductId    INT           IDENTITY PRIMARY KEY,
    ProductName  NVARCHAR(200) NOT NULL,
    Size         NVARCHAR(50)  NULL,
    Color        NVARCHAR(50)  NULL,
    UnitPrice    DECIMAL(18,2) NOT NULL CHECK (UnitPrice >= 0),
    StockQty     INT           NOT NULL CHECK (StockQty >= 0),
    ProductImage NVARCHAR(300) NULL,
    CategoryId   INT           NOT NULL,
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE(),
    UpdatedAt    DATETIME      NULL,
    CONSTRAINT FK_Product_Category
        FOREIGN KEY (CategoryId) REFERENCES ClothCategory(CategoryId)
);
CREATE INDEX IX_Product_CategoryId ON ClothProduct(CategoryId);

INSERT INTO ClothProduct (ProductName,Size,Color,UnitPrice,StockQty,ProductImage,CategoryId) VALUES
('Formal Shirt',   'M',    'White',  1800, 50, 'shirt1.jpg',   1),
('Casual Shirt',   'L',    'Blue',   1500, 40, 'shirt2.jpg',   1),
('Jeans Pant',     '32',   'Black',  2200, 35, 'pant1.jpg',    2),
('Gabardine Pant', '34',   'Ash',    2100, 30, 'pant2.jpg',    2),
('Cotton Panjabi', 'L',    'Cream',  3500, 20, 'panjabi1.jpg', 3),
('Silk Panjabi',   'XL',   'Golden', 5500, 15, 'panjabi2.jpg', 3),
('Polo T-Shirt',   'M',    'Red',    1200, 60, 'tshirt1.jpg',  4),
('Round T-Shirt',  'L',    'Green',  1000, 70, 'tshirt2.jpg',  4),
('Jamdani Saree',  'Free', 'Blue',   8500, 10, 'saree1.jpg',   5),
('Cotton Saree',   'Free', 'Pink',   4200, 25, 'saree2.jpg',   5),
('Salwar Kameez',  'L',    'Maroon', 3800, 20, 'salwar1.jpg',  6),
('Stylish Kurti',  'M',    'Purple', 2500, 30, 'kurti1.jpg',   7),
('Kids Shirt',     'S',    'Yellow',  900, 50, 'kids1.jpg',    9),
('Kids Pant',      'S',    'Navy',   1100, 45, 'kids2.jpg',   10),
('Girls Dress',    'M',    'Red',    2000, 25, 'kids3.jpg',   11),
('Winter Jacket',  'XL',   'Black',  6000, 18, 'jacket1.jpg', 13),
('Wool Sweater',   'L',    'Brown',  3200, 22, 'sweater1.jpg',14),
('Leather Belt',   'Free', 'Black',   900, 40, 'belt1.jpg',   16),
('Formal Shoes',   '42',   'Black',  4800, 20, 'shoes1.jpg',  17),
('Ladies Bag',     'Free', 'Golden', 3500, 15, 'bag1.jpg',    19);
GO

--  STOCK LOG 
CREATE TABLE StockLog (
    LogId          INT           IDENTITY PRIMARY KEY,
    ProductId      INT           NOT NULL,
    ChangeType     NVARCHAR(20)  NOT NULL
        CHECK (ChangeType IN ('SALE','RESTOCK','ADJUSTMENT')),
    QuantityChange INT           NOT NULL,
    StockBefore    INT           NOT NULL,
    StockAfter     INT           NOT NULL,
    LogDate        DATETIME      NOT NULL DEFAULT GETDATE(),
    Notes          NVARCHAR(300) NULL,
    CONSTRAINT FK_StockLog_Product
        FOREIGN KEY (ProductId) REFERENCES ClothProduct(ProductId)
);
CREATE INDEX IX_StockLog_ProductId ON StockLog(ProductId);
GO

 -- CUSTOMER
CREATE TABLE Customer (
    CustomerId   INT           IDENTITY PRIMARY KEY,
    CustomerName NVARCHAR(200) NOT NULL,
    Phone        NVARCHAR(20)  NULL,
    Email        NVARCHAR(200) NULL,
    [Address]    NVARCHAR(300) NULL,
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE(),
    UpdatedAt    DATETIME      NULL
);

INSERT INTO Customer (CustomerName, Phone, Email, [Address]) VALUES
('Rahim Uddin',      '01711111111', 'rahim@example.com',    'Mirpur, Dhaka'),
('Karim Mia',        '01822222222', 'karim@example.com',    'Uttara, Dhaka'),
('Sabbir Hossain',   '01933333333', 'sabbir@example.com',   'Dhanmondi, Dhaka'),
('Nusrat Jahan',     '01644444444', 'nusrat@example.com',   'Banani, Dhaka'),
('Ayesha Akter',     '01555555555', 'ayesha@example.com',   'Mohammadpur'),
('Imran Khan',       '01766666666', 'imran@example.com',    'Gazipur'),
('Hasan Mahmud',     '01877777777', 'hasan@example.com',    'Narayanganj'),
('Rafi Islam',       '01988888888', 'rafi@example.com',     'Chattogram'),
('Shuvo Ahmed',      '01699999999', 'shuvo@example.com',    'Cumilla'),
('Tanvir Hasan',     '01512121212', 'tanvir@example.com',   'Rajshahi'),
('Mithila Roy',      '01713131313', 'mithila@example.com',  'Khulna'),
('Farzana Islam',    '01814141414', 'farzana@example.com',  'Barishal'),
('Mehedi Hasan',     '01915151515', 'mehedi@example.com',   'Sylhet'),
('Sumaiya Akter',    '01616161616', 'sumaiya@example.com',  'Mymensingh'),
('Nazmul Huda',      '01517171717', 'nazmul@example.com',   'Rangpur'),
('Sajid Khan',       '01718181818', 'sajid@example.com',    'Bogra'),
('Jannatul Ferdous', '01819191919', 'jannatul@example.com', 'Pabna'),
('Arif Rahman',      '01920202020', 'arif@example.com',     'Noakhali'),
('Sonia Sultana',    '01621212121', 'sonia@example.com',    'Feni'),
('Fahim Chowdhury',  '01522222223', 'fahim@example.com',    'Coxs Bazar');
GO

  --SALES

CREATE TABLE Sales (
    SaleId         INT           IDENTITY PRIMARY KEY,
    CustomerId     INT           NULL,
    SaleDate       DATETIME      NOT NULL DEFAULT GETDATE(),
    TotalAmount    DECIMAL(18,2) NOT NULL CHECK (TotalAmount >= 0),
    DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (DiscountAmount >= 0),
    NetAmount      AS (TotalAmount - DiscountAmount) PERSISTED,
    OrderStatus    NVARCHAR(20)  NOT NULL DEFAULT 'Pending'
        CHECK (OrderStatus IN ('Pending','Confirmed','Delivered','Cancelled')),
    CreatedAt      DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Sales_Customer
        FOREIGN KEY (CustomerId) REFERENCES Customer(CustomerId)
);
CREATE INDEX IX_Sales_CustomerId ON Sales(CustomerId);
CREATE INDEX IX_Sales_SaleDate   ON Sales(SaleDate);
GO

  --SALES DETAILS
CREATE TABLE SalesDetails (
    SaleDetailId INT           IDENTITY PRIMARY KEY,
    SaleId       INT           NOT NULL,
    ProductId    INT           NOT NULL,
    Quantity     INT           NOT NULL CHECK (Quantity > 0),
    UnitPrice    DECIMAL(18,2) NOT NULL CHECK (UnitPrice >= 0),
    Amount       DECIMAL(18,2) NOT NULL CHECK (Amount >= 0),
    CONSTRAINT FK_SalesDetails_Sale
        FOREIGN KEY (SaleId) REFERENCES Sales(SaleId) ON DELETE CASCADE,
    CONSTRAINT FK_SalesDetails_Product
        FOREIGN KEY (ProductId) REFERENCES ClothProduct(ProductId)
);
CREATE INDEX IX_SalesDetails_SaleId    ON SalesDetails(SaleId);
CREATE INDEX IX_SalesDetails_ProductId ON SalesDetails(ProductId);
GO

--  PAYMENT
  
CREATE TABLE Payment (
    PaymentId      INT           IDENTITY PRIMARY KEY,
    SaleId         INT           NOT NULL,
    PaymentMethod  NVARCHAR(20)  NOT NULL
        CHECK (PaymentMethod IN ('Cash','Card','bKash','Nagad','Rocket','Other')),
    AmountPaid     DECIMAL(18,2) NOT NULL CHECK (AmountPaid >= 0),
    PaidAt         DATETIME      NOT NULL DEFAULT GETDATE(),
    TransactionRef NVARCHAR(100) NULL,
    CONSTRAINT FK_Payment_Sale
        FOREIGN KEY (SaleId) REFERENCES Sales(SaleId) ON DELETE CASCADE
);
CREATE INDEX IX_Payment_SaleId ON Payment(SaleId);
GO

--  TRIGGER — deduct stock on sale
  
CREATE TRIGGER trg_UpdateStock
ON SalesDetails
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM ClothProduct p
        JOIN inserted i ON p.ProductId = i.ProductId
        WHERE p.StockQty - i.Quantity < 0
    )
    BEGIN
        RAISERROR('Insufficient stock for one or more products.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    UPDATE p
    SET p.StockQty  = p.StockQty - i.Quantity,
        p.UpdatedAt = GETDATE()
    FROM ClothProduct p
    JOIN inserted i ON p.ProductId = i.ProductId;

    INSERT INTO StockLog (ProductId, ChangeType, QuantityChange, StockBefore, StockAfter, Notes)
    SELECT
        i.ProductId,
        'SALE',
        -i.Quantity,
        p.StockQty + i.Quantity,
        p.StockQty,
        'Auto-deducted via sale trigger'
    FROM ClothProduct p
    JOIN inserted i ON p.ProductId = i.ProductId;
END;
GO


DISABLE TRIGGER trg_UpdateStock ON SalesDetails;
GO

INSERT INTO Sales (CustomerId, TotalAmount, DiscountAmount, OrderStatus) VALUES
(1,  3600,   0, 'Delivered'),
(2,  4200, 200, 'Delivered'),
(3,  2200,   0, 'Delivered'),
(4,  8500, 500, 'Delivered'),
(5,  3800,   0, 'Delivered'),
(6,  1200,   0, 'Confirmed'),
(7,  5500,   0, 'Delivered'),
(8,  2100, 100, 'Delivered'),
(9,  1800,   0, 'Delivered'),
(10, 2500,   0, 'Delivered'),
(11, 6000,   0, 'Delivered'),
(12, 3200,   0, 'Delivered'),
(13,  900,   0, 'Delivered'),
(14, 4800,   0, 'Confirmed'),
(15, 3500,   0, 'Delivered'),
(16, 3000,   0, 'Pending'),
(17, 2000,   0, 'Delivered'),
(18, 5500,   0, 'Delivered'),
(19, 1000,   0, 'Pending'),
(20, 3200,   0, 'Delivered');
GO

INSERT INTO SalesDetails (SaleId, ProductId, Quantity, UnitPrice, Amount) VALUES
(1,  1,  2, 1800, 3600),
(2,  10, 1, 4200, 4200),
(3,  3,  1, 2200, 2200),
(4,  9,  1, 8500, 8500),
(5,  11, 1, 3800, 3800),
(6,  7,  1, 1200, 1200),
(7,  6,  1, 5500, 5500),
(8,  4,  1, 2100, 2100),
(9,  1,  1, 1800, 1800),
(10, 12, 1, 2500, 2500),
(11, 16, 1, 6000, 6000),
(12, 17, 1, 3200, 3200),
(13, 18, 1,  900,  900),
(14, 19, 1, 4800, 4800),
(15, 20, 1, 3500, 3500),
(16, 2,  2, 1500, 3000),
(17, 15, 1, 2000, 2000),
(18, 6,  1, 5500, 5500),
(19, 8,  1, 1000, 1000),
(20, 17, 1, 3200, 3200);
GO

ENABLE TRIGGER trg_UpdateStock ON SalesDetails;
GO

INSERT INTO Payment (SaleId, PaymentMethod, AmountPaid) VALUES
(1,  'Cash',  3600), (2,  'bKash', 4000), (3,  'Cash',  2200),
(4,  'Card',  8000), (5,  'Cash',  3800), (6,  'bKash', 1200),
(7,  'Cash',  5500), (8,  'Card',  2000), (9,  'Cash',  1800),
(10, 'Cash',  2500), (11, 'bKash', 6000), (12, 'Cash',  3200),
(13, 'Cash',   900), (14, 'Card',  4800), (15, 'Cash',  3500),
(16, 'Cash',  3000), (17, 'bKash', 2000), (18, 'Cash',  5500),
(19, 'Cash',  1000), (20, 'Card',  3200);
GO

  --FUNCTION — reusable amount calculator

CREATE FUNCTION dbo.fn_TotalAmount(@Qty INT, @Price DECIMAL(18,2))
RETURNS DECIMAL(18,2)
AS
BEGIN
    RETURN @Qty * @Price;
END;
GO

--  STORED PROCEDURE — Add Sale

CREATE PROCEDURE dbo.sp_AddSale
    @CustomerId     INT,
    @TotalAmount    DECIMAL(18,2),
    @DiscountAmount DECIMAL(18,2) = 0,
    @NewSaleId      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sales (CustomerId, TotalAmount, DiscountAmount)
    VALUES (@CustomerId, @TotalAmount, @DiscountAmount);
    SET @NewSaleId = SCOPE_IDENTITY();
END;
GO


CREATE PROCEDURE dbo.sp_LoginUser
    @UserName      NVARCHAR(100),
    @PlainPassword NVARCHAR(100),
    @UserRole      NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @UserRole = UserRole
    FROM Users
    WHERE UserName = @UserName
      AND PassHash  = HASHBYTES('SHA2_256', @PlainPassword)
      AND IsActive  = 1;
END;
GO


CREATE PROCEDURE dbo.sp_RestockProduct
    @ProductId INT,
    @Quantity  INT,
    @Notes     NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Quantity <= 0
    BEGIN
        RAISERROR('Restock quantity must be greater than zero.', 16, 1);
        RETURN;
    END

    DECLARE @StockBefore INT;
    SELECT @StockBefore = StockQty FROM ClothProduct WHERE ProductId = @ProductId;

    IF @StockBefore IS NULL
    BEGIN
        RAISERROR('Product not found.', 16, 1);
        RETURN;
    END

    UPDATE ClothProduct
    SET StockQty  = StockQty + @Quantity,
        UpdatedAt = GETDATE()
    WHERE ProductId = @ProductId;

    INSERT INTO StockLog (ProductId, ChangeType, QuantityChange, StockBefore, StockAfter, Notes)
    VALUES (@ProductId, 'RESTOCK', @Quantity, @StockBefore, @StockBefore + @Quantity, @Notes);
END;
GO

/*========================================================
  VIEWS
========================================================*/

-- Full sales report
CREATE VIEW vw_SalesReport AS
SELECT
    s.SaleId,
    c.CustomerName,
    c.Phone,
    s.SaleDate,
    s.OrderStatus,
    p.ProductName,
    sd.Quantity,
    sd.UnitPrice,
    sd.Amount,
    s.DiscountAmount,
    s.NetAmount
FROM Sales s
JOIN Customer     c  ON s.CustomerId = c.CustomerId
JOIN SalesDetails sd ON s.SaleId     = sd.SaleId
JOIN ClothProduct p  ON sd.ProductId = p.ProductId;
GO

-- Low-stock alert (products with fewer than 10 units)
CREATE VIEW vw_LowStock AS
SELECT
    p.ProductId,
    p.ProductName,
    p.Size,
    p.Color,
    p.StockQty,
    cat.CategoryName
FROM ClothProduct p
JOIN ClothCategory cat ON p.CategoryId = cat.CategoryId
WHERE p.StockQty < 10;
GO

-- Customer purchase history summary
CREATE VIEW vw_CustomerSalesHistory AS
SELECT
    c.CustomerId,
    c.CustomerName,
    c.Phone,
    c.Email,
    COUNT(DISTINCT s.SaleId) AS TotalOrders,
    SUM(s.NetAmount)         AS TotalSpent,
    MAX(s.SaleDate)          AS LastPurchaseDate
FROM Customer c
LEFT JOIN Sales s ON c.CustomerId = s.CustomerId
GROUP BY c.CustomerId, c.CustomerName, c.Phone, c.Email;
GO


SELECT 'Users'         AS [Table], COUNT(*) AS Rows FROM Users          UNION ALL
SELECT 'ClothCategory',             COUNT(*)         FROM ClothCategory   UNION ALL
SELECT 'ClothProduct',              COUNT(*)         FROM ClothProduct     UNION ALL
SELECT 'Customer',                  COUNT(*)         FROM Customer         UNION ALL
SELECT 'Sales',                     COUNT(*)         FROM Sales            UNION ALL
SELECT 'SalesDetails',              COUNT(*)         FROM SalesDetails     UNION ALL
SELECT 'Payment',                   COUNT(*)         FROM Payment          UNION ALL
SELECT 'StockLog',                  COUNT(*)         FROM StockLog;

SELECT * FROM vw_LowStock;
SELECT * FROM vw_CustomerSalesHistory ORDER BY TotalSpent DESC;
SELECT * FROM vw_SalesReport;
GO
