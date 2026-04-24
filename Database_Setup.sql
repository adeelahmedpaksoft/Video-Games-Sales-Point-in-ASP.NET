USE VideoGameSalesDB;
GO

DROP VIEW IF EXISTS vw_ProductSales;
GO

CREATE VIEW vw_ProductSales AS
SELECT 
    p.ProductID,
    p.Title AS ProductTitle,
    c.CategoryName,
    p.Platform,
    p.Price,
    p.StockQuantity,
    ISNULL(SUM(oi.Quantity), 0) AS TotalSold,
    ISNULL(SUM(oi.Subtotal), 0) AS TotalRevenue
FROM Products p
JOIN Categories c ON p.CategoryID = c.CategoryID
LEFT JOIN OrderItems oi ON p.ProductID = oi.ProductID
LEFT JOIN Orders o ON oi.OrderID = o.OrderID AND o.Status = 'Completed'
GROUP BY p.ProductID, p.Title, c.CategoryName, p.Platform, p.Price, p.StockQuantity;
GO