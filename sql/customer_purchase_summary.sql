-- Дополнение для Белая Наталья Владимировна. Сначала выполните ExamShop.sql.
USE ExamShop;
GO

CREATE OR ALTER VIEW dbo.CustomerPurchaseSummary
AS
SELECT c.Id AS CustomerId,
       c.FirstName,
       c.LastName,
       COUNT(o.Id) AS OrderCount,
       COALESCE(SUM(CONVERT(decimal(19, 4), o.Price) * o.ProductCount), 0) AS PurchaseTotal,
       MAX(o.CreatedAt) AS LastOrderDate
FROM dbo.Customers AS c
LEFT JOIN dbo.Orders AS o ON o.CustomerId = c.Id
GROUP BY c.Id, c.FirstName, c.LastName;
GO

SELECT *
FROM dbo.CustomerPurchaseSummary
ORDER BY PurchaseTotal DESC, CustomerId;
GO
