-- Учебная база магазина. Откройте отдельный файл ExamShop.db в SQLite.
-- Повторный запуск пересоздаёт только перечисленные ниже учебные объекты.
PRAGMA foreign_keys = ON;

BEGIN IMMEDIATE;
DROP VIEW IF EXISTS CustomerPurchaseSummary;
DROP VIEW IF EXISTS OrdersProductsCustomers;
DROP TABLE IF EXISTS Orders;
DROP TABLE IF EXISTS Products;
DROP TABLE IF EXISTS Customers;

CREATE TABLE Customers (
    Id INTEGER PRIMARY KEY,
    Age INTEGER NOT NULL CHECK (Age BETWEEN 0 AND 120),
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Email TEXT,
    Phone TEXT
);

CREATE TABLE Products (
    Id INTEGER PRIMARY KEY,
    ProductName TEXT NOT NULL,
    Manufacturer TEXT NOT NULL,
    ProductCount INTEGER NOT NULL DEFAULT 0 CHECK (ProductCount >= 0),
    Price NUMERIC NOT NULL CHECK (Price >= 0)
);

CREATE TABLE Orders (
    Id INTEGER PRIMARY KEY,
    ProductId INTEGER NOT NULL REFERENCES Products(Id) ON DELETE CASCADE,
    CustomerId INTEGER NOT NULL REFERENCES Customers(Id) ON DELETE CASCADE,
    CreatedAt TEXT NOT NULL,
    ProductCount INTEGER NOT NULL DEFAULT 1 CHECK (ProductCount > 0),
    Price NUMERIC NOT NULL CHECK (Price >= 0)
);

INSERT INTO Products (ProductName, Manufacturer, ProductCount, Price)
VALUES ('iPhone 6s', 'Apple', 4, 21500);

INSERT INTO Products (ProductName, Price, Manufacturer)
VALUES ('iPhone 7', 31500, 'Apple');

INSERT INTO Products (ProductName, Manufacturer, ProductCount, Price)
VALUES
    ('iPhone 6', 'Apple', 2, 29500),
    ('Galaxy S9', 'Samsung', 7, 44500),
    ('Galaxy S10', 'Samsung', 5, 51000);

INSERT INTO Customers (Age, FirstName, LastName, Email, Phone)
VALUES
    (20, 'Елена', 'Грачева', 'elena@example.test', '+7-900-100-20-01'),
    (36, 'Дмитрий', 'Воронцов', 'dmitry@example.test', '+7-900-100-20-02'),
    (29, 'Анастасия', 'Мельник', 'anastasia@example.test', '+7-900-100-20-03');

INSERT INTO Orders (ProductId, CustomerId, CreatedAt, ProductCount, Price)
VALUES
    (2, 2, date('now', 'localtime', '-14 days'), 1, 31500),
    (5, 2, date('now', 'localtime', '-5 days'), 2, 51000),
    (1, 1, date('now', 'localtime', '-1 days'), 3, 21500);

CREATE VIEW OrdersProductsCustomers AS
SELECT o.Id, o.CreatedAt, c.FirstName, c.LastName, p.ProductName,
       o.ProductCount, o.Price, ROUND(o.ProductCount * o.Price, 2) AS Total
FROM Orders AS o
JOIN Customers AS c ON c.Id = o.CustomerId
JOIN Products AS p ON p.Id = o.ProductId;

CREATE TRIGGER Products_IncreasePrice
AFTER INSERT ON Products
BEGIN
    UPDATE Products SET Price = ROUND(NEW.Price * 1.20, 2) WHERE Id = NEW.Id;
END;
COMMIT;

-- Поиск, сортировка, страницы и вычисляемые столбцы.
SELECT ProductName, Manufacturer, Price, ROUND(Price * ProductCount, 2) AS StockValue
FROM Products WHERE ProductCount > 0 AND Price BETWEEN 15000 AND 60000
ORDER BY Price DESC, Id LIMIT 4 OFFSET 0;

-- Агрегаты, условные выражения и даты.
SELECT Manufacturer, COUNT(*) AS ProductTypes, ROUND(AVG(Price), 2) AS MeanPrice,
       CASE WHEN SUM(ProductCount) > 0 THEN 'Есть на складе' ELSE 'Нет в наличии' END AS Availability
FROM Products GROUP BY Manufacturer HAVING COUNT(*) > 0;

SELECT Id, CreatedAt, CAST(julianday('now', 'start of day') - julianday(CreatedAt) AS INTEGER) AS DaysAgo
FROM Orders ORDER BY CreatedAt;

-- Подзапрос и внешнее соединение.
SELECT FirstName, LastName FROM Customers AS c
WHERE EXISTS (SELECT 1 FROM Orders AS o WHERE o.CustomerId = c.Id);
SELECT c.FirstName, c.LastName, COUNT(o.Id) AS OrderCount
FROM Customers AS c LEFT JOIN Orders AS o ON o.CustomerId = c.Id
GROUP BY c.Id, c.FirstName, c.LastName;

-- Изменение и удаление в транзакции. Проверочное изменение откатывается.
BEGIN;
INSERT INTO Products (ProductName, Manufacturer, ProductCount, Price)
VALUES ('Проверка триггера', 'Учебный пример', 1, 100);
SELECT ProductName, Price FROM Products WHERE Id = last_insert_rowid();
UPDATE Products SET ProductCount = 2 WHERE Id = last_insert_rowid();
DELETE FROM Products WHERE Id = last_insert_rowid();
ROLLBACK;

SELECT * FROM OrdersProductsCustomers ORDER BY CreatedAt, Id;
