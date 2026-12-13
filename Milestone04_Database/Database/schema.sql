-- Tables of the Expense Tracker database (SQLite).
-- This file is run every time the program starts. "IF NOT EXISTS" makes that safe.

-- One row for every user.
CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash TEXT NOT NULL,
    PasswordSalt TEXT NOT NULL
);

-- The categories are shared by all users.
CREATE TABLE IF NOT EXISTS Categories (
    Id   INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);

-- Every expense belongs to one user and one category (two one-to-many relationships).
-- Amount is TEXT because Microsoft.Data.Sqlite saves decimal as TEXT (REAL would lose precision).
-- Date is TEXT in the format yyyy-MM-dd HH:mm:ss, the format Microsoft.Data.Sqlite uses for DateTime.
CREATE TABLE IF NOT EXISTS Expenses (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId     INTEGER NOT NULL,
    CategoryId INTEGER NOT NULL,
    Title      TEXT NOT NULL,
    Amount     TEXT NOT NULL,
    Date       TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users (Id) ON DELETE CASCADE,
    FOREIGN KEY (CategoryId) REFERENCES Categories (Id)
);

-- Makes "all expenses of one user" fast.
CREATE INDEX IF NOT EXISTS IX_Expenses_UserId ON Expenses (UserId);

-- Default categories. "OR IGNORE" skips them if they are already there.
INSERT OR IGNORE INTO Categories (Id, Name) VALUES (1, 'Food');
INSERT OR IGNORE INTO Categories (Id, Name) VALUES (2, 'Transport');
INSERT OR IGNORE INTO Categories (Id, Name) VALUES (3, 'Bills');
INSERT OR IGNORE INTO Categories (Id, Name) VALUES (4, 'Fun');
INSERT OR IGNORE INTO Categories (Id, Name) VALUES (5, 'Other');
