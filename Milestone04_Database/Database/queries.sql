-- Example SQL queries for the Expense Tracker database.
-- The same queries are used in the repositories (Repositories/Sqlite*.cs).
-- You can try them with: sqlite3 expenses.db < Database/queries.sql

-- 1. All users
SELECT Id, Username FROM Users;

-- 2. All expenses of user 1, newest first, with the category name (JOIN)
SELECT e.Id, e.Date, e.Title, e.Amount, c.Name AS Category
FROM Expenses e
JOIN Categories c ON c.Id = e.CategoryId
WHERE e.UserId = 1
ORDER BY e.Date DESC, e.Id DESC;

-- 3. Search the expenses of user 1 by title
SELECT Id, Title, Amount FROM Expenses
WHERE UserId = 1 AND Title LIKE '%coffee%';

-- 4. How much user 1 spent in every category (LEFT JOIN + GROUP BY)
SELECT c.Name AS CategoryName,
       COUNT(e.Id) AS Count,
       ROUND(IFNULL(SUM(CAST(e.Amount AS REAL)), 0), 2) AS Total
FROM Categories c
LEFT JOIN Expenses e ON e.CategoryId = c.Id AND e.UserId = 1
GROUP BY c.Id, c.Name
ORDER BY c.Id;

-- 5. How many expenses every user has
SELECT u.Username, COUNT(e.Id) AS Expenses
FROM Users u
LEFT JOIN Expenses e ON e.UserId = u.Id
GROUP BY u.Id, u.Username;
