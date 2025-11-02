-- Create the database
CREATE DATABASE ShopVerse;
GO

-- Use the database
USE ShopVerse;
GO

-- Table: Admin
CREATE TABLE Admin (
    AdminID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE
);

-- Table: Customer
CREATE TABLE Customer (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PhoneNumber NVARCHAR(15) NOT NULL,
    Address NVARCHAR(255),
    PaymentPreferences NVARCHAR(255)
);

-- Table: Seller
CREATE TABLE Seller (
    SellerID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PhoneNumber NVARCHAR(15) NOT NULL,
    ShopName NVARCHAR(100) NOT NULL
);

-- Table: Logistics
CREATE TABLE Logistics (
    LogisticsID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Contact NVARCHAR(15) NOT NULL
);

-- Table: Agent
CREATE TABLE Agent (
    AgentID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(15) NOT NULL,
    LogisticsID INT NOT NULL FOREIGN KEY REFERENCES Logistics(LogisticsID)
);

-- Table: Category
CREATE TABLE Category (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    ParentCategoryID INT NULL FOREIGN KEY REFERENCES Category(CategoryID)
);

-- Table: Product
CREATE TABLE Product (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX),
    Price DECIMAL(10,2) NOT NULL,
    StockQuantity INT NOT NULL,
    CategoryID INT NOT NULL FOREIGN KEY REFERENCES Category(CategoryID),
    SellerID INT NOT NULL FOREIGN KEY REFERENCES Seller(SellerID)
);

-- Table: Inventory
CREATE TABLE Inventory (
    InventoryID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT NOT NULL UNIQUE FOREIGN KEY REFERENCES Product(ProductID),
    Quantity INT NOT NULL
);

-- Table: Order
CREATE TABLE [Order] (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(10,2) NOT NULL,
    CustomerID INT NOT NULL FOREIGN KEY REFERENCES Customer(CustomerID),
    AdminID INT NOT NULL FOREIGN KEY REFERENCES Admin(AdminID)
);

-- Table: OrderItem
CREATE TABLE OrderItem (
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL FOREIGN KEY REFERENCES [Order](OrderID),
    ProductID INT NOT NULL FOREIGN KEY REFERENCES Product(ProductID),
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);

-- Table: Payment
CREATE TABLE Payment (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    Amount DECIMAL(10,2) NOT NULL,
    Date DATETIME NOT NULL DEFAULT GETDATE(),
    Method NVARCHAR(50) NOT NULL,
    OrderID INT NOT NULL FOREIGN KEY REFERENCES [Order](OrderID)
);

-- Table: Review
CREATE TABLE Review (
    ReviewID INT IDENTITY(1,1) PRIMARY KEY,
    Comment NVARCHAR(MAX),
    Rating INT CHECK (Rating >= 1 AND Rating <= 5),
    Date DATETIME NOT NULL DEFAULT GETDATE(),
    CustomerID INT NOT NULL FOREIGN KEY REFERENCES Customer(CustomerID),
    ProductID INT NOT NULL FOREIGN KEY REFERENCES Product(ProductID)
);

-- Table: Wishlist
CREATE TABLE Wishlist (
    WishlistID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL FOREIGN KEY REFERENCES Customer(CustomerID)
);

-- Table: CartItem
CREATE TABLE CartItem (
    CartItemID INT IDENTITY(1,1) PRIMARY KEY,
    WishlistID INT NOT NULL FOREIGN KEY REFERENCES Wishlist(WishlistID),
    ProductID INT NOT NULL FOREIGN KEY REFERENCES Product(ProductID),
    Quantity INT NOT NULL
);
GO
