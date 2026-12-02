-- Выполните после ExamShop.sql в том же файле SQLite.
DROP VIEW IF EXISTS CustomerPurchaseSummary;
CREATE VIEW CustomerPurchaseSummary
AS
SELECT c.Id AS CustomerId,
       c.FirstName,
       c.LastName,
       COUNT(o.Id) AS OrderCount,
       COALESCE(ROUND(SUM(o.Price * o.ProductCount), 2), 0) AS PurchaseTotal,
       MAX(o.CreatedAt) AS LastOrderDate
FROM Customers AS c
LEFT JOIN Orders AS o ON o.CustomerId = c.Id
GROUP BY c.Id, c.FirstName, c.LastName;

SELECT *
FROM CustomerPurchaseSummary
ORDER BY PurchaseTotal DESC, CustomerId;
