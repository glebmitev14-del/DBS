-- ============================================================================
-- Индивидуальное задание: Разработка базы данных «Информационная система библиотеки»
-- Вариант 4. Выполнила студентка гр. СА-24: Дугинова Д.С.
-- СУБД: Microsoft SQL Server (T-SQL)
-- ============================================================================

USE master;
GO

IF DB_ID(N'LibrarySystem_Duginova') IS NOT NULL
BEGIN
    ALTER DATABASE LibrarySystem_Duginova SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE LibrarySystem_Duginova;
END
GO

CREATE DATABASE LibrarySystem_Duginova;
GO

USE LibrarySystem_Duginova;
GO

-- ============================================================================
-- 1. СОЗДАНИЕ ТАБЛИЦ БАЗЫ ДАННЫХ (5 таблиц по варианту №4)
-- ============================================================================

-- Таблица 1: Библиотеки (Libraries)
-- Атрибуты по заданию: название, адрес, город
CREATE TABLE dbo.Libraries (
    LibraryID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Libraries PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Address NVARCHAR(300) NOT NULL,
    City NVARCHAR(100) NOT NULL
);
GO

-- Таблица 2: Фонд библиотеки (LibraryFunds)
-- Атрибуты по заданию: название фонда, библиотека, кол-во книг, кол-во журналов, кол-во газет, кол-во сборников, кол-во диссертаций, кол-во рефератов
CREATE TABLE dbo.LibraryFunds (
    FundID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LibraryFunds PRIMARY KEY,
    LibraryID INT NOT NULL,
    FundName NVARCHAR(150) NOT NULL,
    BooksCount INT NOT NULL CONSTRAINT DF_LibraryFunds_Books DEFAULT (0) CHECK (BooksCount >= 0),
    MagazinesCount INT NOT NULL CONSTRAINT DF_LibraryFunds_Magazines DEFAULT (0) CHECK (MagazinesCount >= 0),
    NewspapersCount INT NOT NULL CONSTRAINT DF_LibraryFunds_Newspapers DEFAULT (0) CHECK (NewspapersCount >= 0),
    CollectionsCount INT NOT NULL CONSTRAINT DF_LibraryFunds_Collections DEFAULT (0) CHECK (CollectionsCount >= 0),
    DissertationsCount INT NOT NULL CONSTRAINT DF_LibraryFunds_Dissertations DEFAULT (0) CHECK (DissertationsCount >= 0),
    AbstractsCount INT NOT NULL CONSTRAINT DF_LibraryFunds_Abstracts DEFAULT (0) CHECK (AbstractsCount >= 0),
    CONSTRAINT FK_LibraryFunds_Libraries FOREIGN KEY (LibraryID)
        REFERENCES dbo.Libraries(LibraryID) ON DELETE CASCADE
);
GO

-- Таблица 3: Тип литературы (LiteratureTypes)
-- Атрибуты по заданию: название типа
CREATE TABLE dbo.LiteratureTypes (
    LiteratureTypeID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LiteratureTypes PRIMARY KEY,
    TypeName NVARCHAR(100) NOT NULL
);
GO

-- Таблица 4: Сотрудники (Employees)
-- Атрибуты по заданию: фамилия сотрудника, библиотека, должность, год рождения, год поступления на работу, образование, зарплата
CREATE TABLE dbo.Employees (
    EmployeeID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Employees PRIMARY KEY,
    LibraryID INT NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Position NVARCHAR(100) NOT NULL,
    BirthYear INT NOT NULL CONSTRAINT CK_Employees_BirthYear CHECK (BirthYear BETWEEN 1940 AND 2008),
    HireYear INT NOT NULL CONSTRAINT CK_Employees_HireYear CHECK (HireYear BETWEEN 1970 AND 2026),
    Education NVARCHAR(100) NOT NULL,
    Salary DECIMAL(10,2) NOT NULL CONSTRAINT CK_Employees_Salary CHECK (Salary > 0),
    CONSTRAINT FK_Employees_Libraries FOREIGN KEY (LibraryID)
        REFERENCES dbo.Libraries(LibraryID) ON DELETE CASCADE
);
GO

-- Таблица 5: Пополнение фонда (FundReplenishments)
-- Атрибуты по заданию: фонд, сотрудник, дата, название источника литературы, тип литературы, издательство, дата издания, кол-во экземпляров
CREATE TABLE dbo.FundReplenishments (
    ReplenishmentID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FundReplenishments PRIMARY KEY,
    FundID INT NOT NULL,
    EmployeeID INT NOT NULL,
    LiteratureTypeID INT NOT NULL,
    ReplenishmentDate DATE NOT NULL CONSTRAINT DF_FundReplenishments_Date DEFAULT (GETDATE()),
    SourceTitle NVARCHAR(250) NOT NULL,
    Publisher NVARCHAR(150) NOT NULL,
    PublishDate DATE NOT NULL,
    CopiesCount INT NOT NULL CONSTRAINT CK_FundReplenishments_Copies CHECK (CopiesCount > 0),
    CONSTRAINT FK_FundReplenishments_Funds FOREIGN KEY (FundID)
        REFERENCES dbo.LibraryFunds(FundID) ON DELETE CASCADE,
    CONSTRAINT FK_FundReplenishments_Employees FOREIGN KEY (EmployeeID)
        REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT FK_FundReplenishments_Types FOREIGN KEY (LiteratureTypeID)
        REFERENCES dbo.LiteratureTypes(LiteratureTypeID) ON DELETE CASCADE
);
GO

-- ============================================================================
-- 2. ЗАПОЛНЕНИЕ ТАБЛИЦ ДАННЫМИ (по 6 записей в каждую таблицу)
-- ============================================================================

INSERT INTO dbo.Libraries (Name, Address, City) VALUES
(N'Центральная городская библиотека им. Е.И. Носова', N'ул. Октябрьская, д. 40',   N'Железногорск'),
(N'Библиотека семейного чтения №2',                   N'ул. Ленина, д. 76',        N'Железногорск'),
(N'Областная научная библиотека им. Н.Н. Асеева',     N'ул. Ленина, д. 49',        N'Курск'),
(N'Детско-юношеская библиотека №4',                   N'ул. Курская, д. 31',       N'Железногорск'),
(N'Техническая библиотека горнорудного комбината',    N'ул. Мира, д. 12',          N'Железногорск'),
(N'Городская библиотека филиал №6',                   N'пр-т Победы, д. 18',       N'Курск');
GO

INSERT INTO dbo.LibraryFunds (LibraryID, FundName, BooksCount, MagazinesCount, NewspapersCount, CollectionsCount, DissertationsCount, AbstractsCount) VALUES
(1, N'Основной абонементный фонд',         14500, 1200, 450, 620,  40, 180),
(1, N'Фонд справочно-библиографический',    4200,  850, 310, 290,  15,  95),
(2, N'Фонд художественной литературы',      9800,  640, 220, 410,   0,  60),
(3, N'Научно-исследовательский фонд',      22400, 3100, 890, 950, 380, 520),
(4, N'Фонд детской и учебной литературы',   8300,  520, 140, 310,   0, 110),
(5, N'Фонд технической и ИТ-литературы',    6900,  940, 180, 480,  85, 240);
GO

INSERT INTO dbo.LiteratureTypes (TypeName) VALUES
(N'Книги'),
(N'Журналы'),
(N'Газеты'),
(N'Сборники'),
(N'Диссертации'),
(N'Рефераты');
GO

INSERT INTO dbo.Employees (LibraryID, LastName, Position, BirthYear, HireYear, Education, Salary) VALUES
(1, N'Антонова Е.В.',   N'Заведующая библиотекой',  1976, 2005, N'Высшее',          54000.00),
(1, N'Белова М.А.',     N'Старший библиотекарь',    1984, 2012, N'Высшее',          43500.00),
(2, N'Крылова О.Н.',    N'Библиотекарь 1 категории',1990, 2017, N'Высшее',          41000.00),
(3, N'Громова Т.С.',    N'Главный библиограф',      1979, 2008, N'Высшее',          48000.00),
(4, N'Захарова А.И.',   N'Библиотекарь',            1996, 2021, N'Среднее проф.',   36000.00),
(5, N'Мельникова И.П.', N'Методист фонда',          1987, 2015, N'Высшее',          44000.00);
GO

INSERT INTO dbo.FundReplenishments (FundID, EmployeeID, LiteratureTypeID, ReplenishmentDate, SourceTitle, Publisher, PublishDate, CopiesCount) VALUES
(1, 1, 1, '2026-09-05', N'Проектирование информационных систем и баз данных', N'Просвещение',  '2025-04-15', 15),
(2, 2, 2, '2026-09-12', N'Вестник информационных технологий №9',              N'Наука',        '2026-08-20', 10),
(3, 3, 1, '2026-09-20', N'Мастер и Маргарита (коллекционное издание)',        N'Эксмо',        '2024-11-10', 12),
(4, 4, 4, '2026-10-01', N'Сборник научных трудов по системному анализу',      N'Просвещение',  '2025-12-01',  8),
(5, 5, 1, '2026-10-08', N'Основы алгоритмизации и программирования на C#',    N'Питер',        '2026-02-14', 20),
(6, 6, 5, '2026-10-15', N'Автоматизация библиотечных каталогов на SQL Server',N'ДМК Пресс',    '2025-09-30',  5);
GO

-- ============================================================================
-- 3. ТРИГГЕРЫ (3 триггера по заданию)
-- ============================================================================

-- Триггер 1: При добавлении записи о пополнении фонда в таблицу FundReplenishments
-- автоматически увеличивает счетчик книг BooksCount в таблице LibraryFunds
CREATE TRIGGER TR_FundReplenishments_AddBooks
ON FundReplenishments
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE LibraryFunds
    SET BooksCount = BooksCount + i.CopiesCount
    FROM LibraryFunds f
    INNER JOIN inserted i ON f.FundID = i.FundID;
END;
GO

-- Триггер 2: При попытке добавить сотрудника, чей возраст на момент поступления
-- на работу меньше 18 лет (HireYear - BirthYear < 18), отменяет транзакцию и выводит ошибку
CREATE TRIGGER TR_Employees_CheckAge
ON Employees
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted WHERE (HireYear - BirthYear) < 18)
    BEGIN
        RAISERROR (N'Ошибка: Возраст сотрудника при приеме на работу не может быть меньше 18 лет!', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- Триггер 3: При попытке добавить запись о пополнении фонда, где дата издания
-- литературы позже даты поступления в фонд, отменяет транзакцию и выводит ошибку
CREATE TRIGGER TR_FundReplenishments_CheckDates
ON FundReplenishments
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted WHERE PublishDate > ReplenishmentDate)
    BEGIN
        RAISERROR (N'Ошибка: Дата издания литературы не может быть позже даты поступления в фонд!', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- ============================================================================
-- 4. ЗАПРОСЫ К БАЗЕ ДАННЫХ (5 запросов по заданию)
-- ============================================================================

-- Запрос 1: Вывести список всех сотрудников с высшим образованием и зарплатой выше 40 000 руб.
SELECT LastName, Position, Education, HireYear, Salary
FROM Employees
WHERE Education = N'Высшее' AND Salary > 40000;
GO

-- Запрос 2: Вывести журнал пополнения фонда с названием фонда, фамилией сотрудника и типом литературы
SELECT f.FundName, e.LastName AS EmployeeLastName, t.TypeName, r.SourceTitle, r.CopiesCount
FROM FundReplenishments r
INNER JOIN LibraryFunds f ON r.FundID = f.FundID
INNER JOIN Employees e ON r.EmployeeID = e.EmployeeID
INNER JOIN LiteratureTypes t ON r.LiteratureTypeID = t.LiteratureTypeID;
GO

-- Запрос 3: Посчитать общее количество библиотек в каждом городе
SELECT City, COUNT(LibraryID) AS TotalLibraries
FROM Libraries
GROUP BY City;
GO

-- Запрос 4: Показать все фонды библиотек и количество книг в них по убыванию объема фонда
SELECT FundName, BooksCount, MagazinesCount, NewspapersCount, CollectionsCount
FROM LibraryFunds
ORDER BY BooksCount DESC;
GO

-- Запрос 5: Найти все поступления литературы от издательства «Просвещение»
SELECT SourceTitle, Publisher, PublishDate, ReplenishmentDate, CopiesCount
FROM FundReplenishments
WHERE Publisher = N'Просвещение';
GO
