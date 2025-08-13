CREATE DATABASE ASM_1


-- BẢNG 1: tblProducts
CREATE TABLE tblProducts (
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    ProductName NVARCHAR(100),
    Price DECIMAL(10, 2),
    Quantity INT
);

-- BẢNG 2: tblEmployees
CREATE TABLE tblEmployees (
    EmployeeID INT PRIMARY KEY IDENTITY(1,1),
    EmployeeName NVARCHAR(100),
    Role NVARCHAR(20)
);

-- BẢNG 3: tblUserAccounts
CREATE TABLE tblUserAccounts (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    EmployeeID INT,
    Username NVARCHAR(50),
    PasswordHash NVARCHAR(255),
    FOREIGN KEY (EmployeeID) REFERENCES tblEmployees(EmployeeID)
);

-- BẢNG 4: tblCustomers
CREATE TABLE tblCustomers (
    CustomerID INT PRIMARY KEY IDENTITY(1,1),
    CustomerName NVARCHAR(100),
    Phone NVARCHAR(20),
    Address NVARCHAR(255)
);

-- BẢNG 5: tblSalesInvoices
CREATE TABLE tblSalesInvoices (
    InvoiceID INT PRIMARY KEY IDENTITY(1,1),
    EmployeeID INT,
    CustomerID INT,
    InvoiceDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (EmployeeID) REFERENCES tblEmployees(EmployeeID),
    FOREIGN KEY (CustomerID) REFERENCES tblCustomers(CustomerID)
);

-- BẢNG 6: tblSalesDetails
CREATE TABLE tblSalesDetails (
    SalesDetailID INT PRIMARY KEY IDENTITY(1,1),
    InvoiceID INT,
    ProductID INT,
    Quantity INT,
    UnitPrice DECIMAL(10, 2),
    FOREIGN KEY (InvoiceID) REFERENCES tblSalesInvoices(InvoiceID),
    FOREIGN KEY (ProductID) REFERENCES tblProducts(ProductID)
);

-- BẢNG 7: tblProductImports
CREATE TABLE tblProductImports (
    ImportID INT PRIMARY KEY IDENTITY(1,1),
    ProductID INT,
    ImportDate DATETIME DEFAULT GETDATE(),
    Quantity INT,
    FOREIGN KEY (ProductID) REFERENCES tblProducts(ProductID)
);


-- THÊM SẢN PHẨM VÀO tblProducts
INSERT INTO tblProducts (ProductName, Price, Quantity)
VALUES
    ('Widget A', 19.99, 100),
    ('Widget B', 29.99, 50),
    ('Gadget X', 49.99, 75),
    ('Tool Set', 59.99, 30),
    ('Headphones', 79.99, 20);

-- THÊM KHÁCH HÀNG VÀO tblCustomers
INSERT INTO tblCustomers (CustomerName, Phone, Address)
VALUES
    ('Alice Johnson', '555-1234', '123 Main St'),
    ('Bob Smith', '555-5678', '456 Oak Ave'),
    ('Charlie Brown', '555-9876', '789 Pine Rd'),
    ('Diana Prince', '555-6543', '101 Apple Way'),
    ('Ethan Hunt', '555-2468', '202 Orange Blvd');

-- THÊM NHÂN VIÊN VÀO tblEmployees
INSERT INTO tblEmployees (EmployeeName, Role)
VALUES
    ('Admin User', 'Admin'),
    ('John Sales', 'Sales'),
    ('Jane Cashier', 'Cashier');

-- THÊM TÀI KHOẢN NGƯỜI DÙNG VÀO tblUserAccounts
INSERT INTO tblUserAccounts (EmployeeID, Username, PasswordHash)
VALUES
    (1, 'admin', 'admin123'),
    (2, 'johnsales', 'pass123'),
    (3, 'janecashier', 'cashier123');

-- THÊM HÓA ĐƠN VÀO tblSalesInvoices
INSERT INTO tblSalesInvoices (EmployeeID, CustomerID)
VALUES
    (2, 1),
    (3, 2);

-- THÊM CHI TIẾT HÓA ĐƠN VÀO tblSalesDetails
INSERT INTO tblSalesDetails (InvoiceID, ProductID, Quantity, UnitPrice)
VALUES
    (1, 1, 2, 19.99),
    (1, 3, 1, 49.99),
    (2, 2, 1, 29.99),
    (2, 4, 1, 59.99);

-- THÊM LỊCH SỬ NHẬP HÀNG VÀO tblProductImports
INSERT INTO tblProductImports (ProductID, Quantity)
VALUES
    (1, 50),
    (2, 25),
    (3, 40),
    (4, 15),
    (5, 10);

-- KIỂM TRA DỮ LIỆU
SELECT * FROM tblProducts;
SELECT * FROM tblCustomers;
SELECT * FROM tblEmployees;
SELECT * FROM tblUserAccounts;
SELECT * FROM tblSalesInvoices;
SELECT * FROM tblSalesDetails;
SELECT * FROM tblProductImports;