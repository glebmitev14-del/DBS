-- ============================================================================
-- Индивидуальное задание: Разработка базы данных «Информационная система автопредприятия города»
-- Вариант 6. Выполнил студент гр. СА-24: Комаров П.С.
-- СУБД: Microsoft SQL Server (T-SQL)
-- ============================================================================

USE master;
GO

IF DB_ID(N'CityAutoEnterprise_Komarov') IS NOT NULL
BEGIN
    ALTER DATABASE CityAutoEnterprise_Komarov SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CityAutoEnterprise_Komarov;
END
GO

CREATE DATABASE CityAutoEnterprise_Komarov;
GO

USE CityAutoEnterprise_Komarov;
GO

-- ============================================================================
-- 1. СОЗДАНИЕ ТАБЛИЦ БАЗЫ ДАННЫХ (5 таблиц по варианту №6)
-- ============================================================================

-- Таблица 1: Автотранспорт (Vehicles)
-- Атрибуты по заданию: название транспорта, кол-во наработки, пробег, кол-во ремонтов, характеристика
CREATE TABLE dbo.Vehicles (
    VehicleID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vehicles PRIMARY KEY,
    VehicleName NVARCHAR(150) NOT NULL,
    OperatingHours INT NOT NULL CONSTRAINT DF_Vehicles_OperatingHours DEFAULT (0)
        CONSTRAINT CK_Vehicles_OperatingHours CHECK (OperatingHours >= 0),
    Mileage INT NOT NULL CONSTRAINT DF_Vehicles_Mileage DEFAULT (0)
        CONSTRAINT CK_Vehicles_Mileage CHECK (Mileage >= 0),
    RepairsCount INT NOT NULL CONSTRAINT DF_Vehicles_RepairsCount DEFAULT (0)
        CONSTRAINT CK_Vehicles_RepairsCount CHECK (RepairsCount >= 0),
    Characteristics NVARCHAR(300) NULL
);
GO

-- Таблица 2: Водители (Drivers)
-- Атрибуты по заданию: фамилия, имя, отчество, год рождения, год поступления на работу, стаж, должность, пол, адрес, город, телефон
CREATE TABLE dbo.Drivers (
    DriverID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Drivers PRIMARY KEY,
    LastName NVARCHAR(50) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    Patronymic NVARCHAR(50) NULL,
    BirthYear INT NOT NULL CONSTRAINT CK_Drivers_BirthYear CHECK (BirthYear BETWEEN 1940 AND 2008),
    HireYear INT NOT NULL CONSTRAINT CK_Drivers_HireYear CHECK (HireYear BETWEEN 1970 AND 2026),
    Experience INT NOT NULL CONSTRAINT DF_Drivers_Experience DEFAULT (0)
        CONSTRAINT CK_Drivers_Experience CHECK (Experience >= 0),
    Position NVARCHAR(100) NOT NULL,
    Gender NVARCHAR(15) NOT NULL,
    Address NVARCHAR(200) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(30) NOT NULL
);
GO

-- Таблица 3: Маршруты (Routes)
-- Атрибуты по заданию: название маршрута, транспорт, водитель, график работы
CREATE TABLE dbo.Routes (
    RouteID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Routes PRIMARY KEY,
    VehicleID INT NOT NULL,
    DriverID INT NOT NULL,
    RouteName NVARCHAR(200) NOT NULL,
    WorkSchedule NVARCHAR(100) NOT NULL,
    CONSTRAINT FK_Routes_Vehicles FOREIGN KEY (VehicleID)
        REFERENCES dbo.Vehicles(VehicleID) ON DELETE CASCADE,
    CONSTRAINT FK_Routes_Drivers FOREIGN KEY (DriverID)
        REFERENCES dbo.Drivers(DriverID) ON DELETE CASCADE
);
GO

-- Таблица 4: Сотрудники (Employees)
-- Атрибуты по заданию: должность (техники, сварщики, слесари, сборщики и др.), фамилия, имя, отчество, год рождения, год поступления на работу, стаж, пол, адрес, город, телефон
CREATE TABLE dbo.Employees (
    EmployeeID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Employees PRIMARY KEY,
    Position NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    Patronymic NVARCHAR(50) NULL,
    BirthYear INT NOT NULL CONSTRAINT CK_Employees_BirthYear CHECK (BirthYear BETWEEN 1940 AND 2008),
    HireYear INT NOT NULL CONSTRAINT CK_Employees_HireYear CHECK (HireYear BETWEEN 1970 AND 2026),
    Experience INT NOT NULL CONSTRAINT DF_Employees_Experience DEFAULT (0)
        CONSTRAINT CK_Employees_Experience CHECK (Experience >= 0),
    Gender NVARCHAR(15) NOT NULL,
    Address NVARCHAR(200) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(30) NOT NULL
);
GO

-- Таблица 5: Гаражное хозяйство (GarageFacilities)
-- Атрибуты по заданию: название гаража, транспорт на ремонте, вид ремонта, дата поступления, дата выдачи после ремонта, результат ремонта, персонал, производящий ремонт
CREATE TABLE dbo.GarageFacilities (
    GarageRecordID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_GarageFacilities PRIMARY KEY,
    VehicleID INT NOT NULL,
    EmployeeID INT NOT NULL,
    GarageName NVARCHAR(150) NOT NULL,
    RepairType NVARCHAR(150) NOT NULL,
    AdmissionDate DATE NOT NULL CONSTRAINT DF_GarageFacilities_AdmissionDate DEFAULT (GETDATE()),
    IssueDate DATE NULL,
    RepairResult NVARCHAR(150) NOT NULL,
    CONSTRAINT FK_GarageFacilities_Vehicles FOREIGN KEY (VehicleID)
        REFERENCES dbo.Vehicles(VehicleID) ON DELETE CASCADE,
    CONSTRAINT FK_GarageFacilities_Employees FOREIGN KEY (EmployeeID)
        REFERENCES dbo.Employees(EmployeeID) ON DELETE CASCADE
);
GO

-- ============================================================================
-- 2. ЗАПОЛНЕНИЕ ТАБЛИЦ ДАННЫМИ (по 6 записей в каждую таблицу)
-- ============================================================================

INSERT INTO dbo.Vehicles (VehicleName, OperatingHours, Mileage, RepairsCount, Characteristics) VALUES
(N'Автобус ЛиАЗ-5292',           14200, 285400, 3, N'Дизельный, 114 мест, низкопольный городской автобус'),
(N'Маршрутное такси ГАЗель Next', 9800, 196000, 2, N'Бензин/ГБО, 19 мест, малый класс'),
(N'Автобус НЕФАЗ-5299',          11500, 231000, 1, N'Газомоторный, 105 мест, городской'),
(N'Легковое такси Skoda Octavia', 6400, 148500, 1, N'Бензин 1.6 л, АКПП, 4 пассажирских места'),
(N'Грузовой транспорт КАМАЗ-65115', 16300, 312000, 4, N'Дизельный самосвал, грузоподъемность 15 т'),
(N'Автобус ПАЗ Вектор Next',      8100, 164200, 1, N'Дизельный, 53 места, средний класс');
GO

INSERT INTO dbo.Drivers (LastName, FirstName, Patronymic, BirthYear, HireYear, Experience, Position, Gender, Address, City, Phone) VALUES
(N'Иванов',    N'Сергей',   N'Петрович',   1978, 2008, 18, N'Водитель автобуса 1 класса', N'Мужской', N'ул. Ленина, д. 42, кв. 15',      N'Железногорск', N'+7(910)211-34-56'),
(N'Смирнов',   N'Алексей',  N'Викторович', 1984, 2012, 14, N'Водитель автобуса',          N'Мужской', N'ул. Курская, д. 18, кв. 7',      N'Железногорск', N'+7(910)322-45-67'),
(N'Кузнецов',  N'Дмитрий',  N'Игоревич',   1990, 2018,  8, N'Водитель маршрутного такси', N'Мужской', N'ул. Мира, д. 9, кв. 54',         N'Курск',        N'+7(910)433-56-78'),
(N'Попов',     N'Андрей',   N'Николаевич', 1975, 2005, 21, N'Водитель грузового ТС',      N'Мужской', N'ул. Горняков, д. 5, кв. 12',     N'Железногорск', N'+7(910)544-67-89'),
(N'Морозов',   N'Павел',    N'Олегович',   1994, 2020,  6, N'Водитель легкового такси',   N'Мужской', N'ул. Энтузиастов, д. 11, кв. 31', N'Железногорск', N'+7(910)655-78-90'),
(N'Волкова',   N'Елена',    N'Сергеевна',  1987, 2015, 11, N'Водитель автобуса',          N'Женский', N'ул. Октябрьская, д. 27, кв. 8',  N'Курск',        N'+7(910)766-89-01');
GO

INSERT INTO dbo.Routes (VehicleID, DriverID, RouteName, WorkSchedule) VALUES
(1, 1, N'Маршрут №1: Автовокзал — Микрорайон №13',         N'Ежедневно 06:00–22:00 (2/2)'),
(2, 3, N'Маршрут №5: Ж/д вокзал — Заводской проезд',       N'Будни 06:30–21:00 (5/2)'),
(3, 2, N'Маршрут №7: Больничный комплекс — Центр',         N'Ежедневно 05:45–22:30 (2/2)'),
(4, 5, N'Городской таксомоторный вызов (Центральный р-н)', N'Сменный график 08:00–20:00'),
(5, 4, N'Грузовой маршрут: Промзона — Складской терминал', N'Будни 08:00–17:00 (5/2)'),
(6, 6, N'Маршрут №12: Автостанция — Дачный массив',        N'Ежедневно 07:00–20:00 (2/2)');
GO

INSERT INTO dbo.Employees (Position, LastName, FirstName, Patronymic, BirthYear, HireYear, Experience, Gender, Address, City, Phone) VALUES
(N'Слесарь',      N'Соколов',   N'Виктор',    N'Иванович',   1976, 2007, 19, N'Мужской', N'ул. Заводская, д. 14, кв. 3',   N'Железногорск', N'+7(915)101-11-22'),
(N'Сварщик',      N'Лебедев',   N'Николай',   N'Анатольевич',1982, 2011, 15, N'Мужской', N'ул. Гагарина, д. 22, кв. 19',   N'Железногорск', N'+7(915)202-22-33'),
(N'Техник',       N'Козлов',    N'Игорь',     N'Валерьевич', 1988, 2016, 10, N'Мужской', N'ул. Димитрова, д. 8, кв. 41',   N'Железногорск', N'+7(915)303-33-44'),
(N'Слесарь',      N'Новиков',   N'Артём',     N'Геннадьевич',1992, 2019,  7, N'Мужской', N'ул. Ленина, д. 60, кв. 10',     N'Курск',        N'+7(915)404-44-55'),
(N'Сборщик',      N'Фёдоров',   N'Максим',    N'Юрьевич',    1985, 2014, 12, N'Мужской', N'ул. Парковая, д. 3, кв. 25',    N'Железногорск', N'+7(915)505-55-66'),
(N'Техник',       N'Орлова',    N'Наталья',   N'Павловна',   1989, 2017,  9, N'Женский', N'ул. Молодёжная, д. 12, кв. 6',  N'Железногорск', N'+7(915)606-66-77');
GO

INSERT INTO dbo.GarageFacilities (VehicleID, EmployeeID, GarageName, RepairType, AdmissionDate, IssueDate, RepairResult) VALUES
(1, 1, N'Ремонтный бокс №1', N'Замена тормозных колодок и дисков',   '2026-09-10', '2026-09-12', N'Исправен, допущен к выходу на линию'),
(2, 4, N'Ремонтный бокс №2', N'Регулировка газобаллонного оборудования', '2026-09-18', '2026-09-19', N'Исправен, ТО пройдено успешно'),
(5, 2, N'Грузовой цех №3',   N'Сварочные работы рамы и кузова',      '2026-09-25', '2026-09-29', N'Исправен, сварные швы проверены'),
(3, 3, N'Ремонтный бокс №1', N'Компьютерная диагностика двигателя',  '2026-10-03', '2026-10-04', N'Исправен, ошибок ЭБУ не выявлено'),
(4, 5, N'Легковой бокс №4',  N'Замена сцепления и масла в КПП',      '2026-10-10', '2026-10-12', N'Исправен, передан в таксопарк'),
(6, 1, N'Ремонтный бокс №2', N'Капитальный ремонт подвески',         '2026-10-15', '2026-10-18', N'Исправен, ходовая часть в норме');
GO

-- ============================================================================
-- 3. ТРИГГЕРЫ (3 триггера по заданию)
-- ============================================================================

-- Триггер 1: При добавлении новой записи о ремонте в таблицу GarageFacilities
-- автоматически увеличивает счетчик ремонтов RepairsCount у транспорта в таблице Vehicles
CREATE TRIGGER TR_GarageFacilities_IncrementRepairs
ON GarageFacilities
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Vehicles
    SET RepairsCount = RepairsCount + 1
    FROM Vehicles v
    INNER JOIN inserted i ON v.VehicleID = i.VehicleID;
END;
GO

-- Триггер 2: При попытке добавить водителя, чей возраст на момент приема на работу
-- меньше 18 лет (HireYear - BirthYear < 18), отменяет транзакцию и выводит ошибку
CREATE TRIGGER TR_Drivers_CheckAge
ON Drivers
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted WHERE (HireYear - BirthYear) < 18)
    BEGIN
        RAISERROR (N'Ошибка: Возраст водителя на момент приема на работу не может быть меньше 18 лет!', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- Триггер 3: При попытке указать дату выдачи после ремонта раньше даты поступления
-- в гараж отменяет транзакцию и выводит ошибку
CREATE TRIGGER TR_GarageFacilities_CheckDates
ON GarageFacilities
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted WHERE IssueDate IS NOT NULL AND IssueDate < AdmissionDate)
    BEGIN
        RAISERROR (N'Ошибка: Дата выдачи из ремонта не может быть раньше даты поступления!', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- ============================================================================
-- 4. ЗАПРОСЫ К БАЗЕ ДАННЫХ (5 запросов по заданию)
-- ============================================================================

-- Запрос 1: Вывести список всех водителей автопредприятия со стажем работы более 10 лет
SELECT LastName, FirstName, Patronymic, Position, Experience, City, Phone
FROM Drivers
WHERE Experience > 10;
GO

-- Запрос 2: Вывести список маршрутов с указанием названия транспорта, фамилии водителя и графика работы
SELECT r.RouteName, v.VehicleName, d.LastName AS DriverLastName, r.WorkSchedule
FROM Routes r
INNER JOIN Vehicles v ON r.VehicleID = v.VehicleID
INNER JOIN Drivers d ON r.DriverID = d.DriverID;
GO

-- Запрос 3: Посчитать общее количество проведённых ремонтов в каждом гараже
SELECT GarageName, COUNT(GarageRecordID) AS TotalRepairs
FROM GarageFacilities
GROUP BY GarageName;
GO

-- Запрос 4: Показать все транспортные средства, их наработку и пробег по убыванию пробега
SELECT VehicleName, OperatingHours, Mileage, RepairsCount, Characteristics
FROM Vehicles
ORDER BY Mileage DESC;
GO

-- Запрос 5: Найти всех сотрудников ремонтной службы, занимающих должность «Слесарь»
SELECT LastName, FirstName, Patronymic, Position, Experience, Phone
FROM Employees
WHERE Position = N'Слесарь';
GO
