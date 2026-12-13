-- Example SQL queries for the ExpenseTracker database (SQL Server / T-SQL).
-- The tables are created by the EF Core migration InitialCreate.
-- Run them in Azure Data Studio / SSMS, or:
--   docker exec -i finalproject-db-1 /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "Expense_Tracker_2026!" -C -d ExpenseTrackerDb -i /dev/stdin < Database/queries.sql

-- 1. All users (the password hash is not shown)
SELECT Id, Username, CreatedAt
FROM Users;

-- 2. JOIN: expenses of user "anna" with the category name, newest first
SELECT e.Id, e.Date, e.Title, e.Amount, c.Name AS Category
FROM Expenses e
JOIN Categories c ON c.Id = e.CategoryId
JOIN Users u ON u.Id = e.UserId
WHERE u.Username = 'anna'
ORDER BY e.Date DESC, e.Id DESC;

-- 3. FILTER: anna's Food expenses in December 2026 that cost more than 5 EUR
SELECT e.Date, e.Title, e.Amount
FROM Expenses e
JOIN Users u ON u.Id = e.UserId
WHERE u.Username = 'anna'
  AND e.CategoryId = 1
  AND e.Date BETWEEN '2026-12-01' AND '2026-12-31'
  AND e.Amount > 5
ORDER BY e.Amount DESC;

-- 4. SEARCH: expenses whose title contains "groceries"
SELECT e.Id, u.Username, e.Title, e.Amount
FROM Expenses e
JOIN Users u ON u.Id = e.UserId
WHERE e.Title LIKE '%groceries%';

-- 5. AGGREGATION: total and number of expenses per category for anna (GROUP BY)
SELECT c.Name AS Category, COUNT(*) AS ExpenseCount, SUM(e.Amount) AS Total
FROM Expenses e
JOIN Categories c ON c.Id = e.CategoryId
JOIN Users u ON u.Id = e.UserId
WHERE u.Username = 'anna'
GROUP BY c.Name
ORDER BY Total DESC;

-- 6. AGGREGATION: spending per user per month
SELECT u.Username, YEAR(e.Date) AS [Year], MONTH(e.Date) AS [Month],
       COUNT(*) AS ExpenseCount, SUM(e.Amount) AS Total, AVG(e.Amount) AS Average
FROM Expenses e
JOIN Users u ON u.Id = e.UserId
GROUP BY u.Username, YEAR(e.Date), MONTH(e.Date)
ORDER BY u.Username, [Year], [Month];

-- 7. LEFT JOIN + HAVING: categories that were used more than twice (by all users)
SELECT c.Name, COUNT(e.Id) AS TimesUsed
FROM Categories c
LEFT JOIN Expenses e ON e.CategoryId = c.Id
GROUP BY c.Name
HAVING COUNT(e.Id) > 2
ORDER BY TimesUsed DESC;
