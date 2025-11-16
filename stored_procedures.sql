USE InvoiceDb;
GO

-- CreateProduct
CREATE PROCEDURE CreateProduct
    @Name NVARCHAR(100), @Price DECIMAL(18,2), @Stock INT
AS
BEGIN
    INSERT INTO Products (Name, Price, Stock) VALUES (@Name, @Price, @Stock);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

-- GetAllProducts
CREATE PROCEDURE GetAllProducts
AS
BEGIN
    SELECT Id, Name, Price, Stock FROM Products;
END
GO

-- CreateCustomer
CREATE PROCEDURE CreateCustomer
    @Name NVARCHAR(100), @Email NVARCHAR(100), @Phone NVARCHAR(20), @Address NVARCHAR(200)
AS
BEGIN
    INSERT INTO Customers (Name, Email, Phone, Address) VALUES (@Name, @Email, @Phone, @Address);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

-- GetAllCustomers
CREATE PROCEDURE GetAllCustomers
AS
BEGIN
    SELECT Id, Name, Email, Phone, Address FROM Customers;
END
GO

-- CreateInvoice
CREATE PROCEDURE CreateInvoice
    @CustomerId INT, @Total DECIMAL(18,2)
AS
BEGIN
    INSERT INTO Invoices (CustomerId, Total) VALUES (@CustomerId, @Total);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

-- CreateInvoiceItem
CREATE PROCEDURE CreateInvoiceItem
    @InvoiceId INT, @ProductId INT, @Quantity INT, @Price DECIMAL(18,2)
AS
BEGIN
    INSERT INTO InvoiceItems (InvoiceId, ProductId, Quantity, Price)
    VALUES (@InvoiceId, @ProductId, @Quantity, @Price);
END
GO

-- GetInvoices
CREATE PROCEDURE GetInvoices
    @CustomerId INT = NULL
AS
BEGIN
    SELECT i.Id, i.CustomerId, c.Name AS CustomerName, i.InvoiceDate, i.Total
    FROM Invoices i
    INNER JOIN Customers c ON i.CustomerId = c.Id
    WHERE @CustomerId IS NULL OR i.CustomerId = @CustomerId
    ORDER BY i.InvoiceDate DESC;
END
GO

-- GetInvoiceDetails
CREATE PROCEDURE GetInvoiceDetails
    @InvoiceId INT
AS
BEGIN
    SELECT 
        c.Name AS CustomerName, c.Email, c.Phone, c.Address,
        i.InvoiceDate, i.Total,
        p.Name AS ProductName, ii.Quantity, ii.Price
    FROM Invoices i
    INNER JOIN Customers c ON i.CustomerId = c.Id
    INNER JOIN InvoiceItems ii ON ii.InvoiceId = i.Id
    INNER JOIN Products p ON ii.ProductId = p.Id
    WHERE i.Id = @InvoiceId;
END
GO