CREATE DATABASE FitnessDb;
GO
USE FitnessDb;
GO

-- 1. Таблица Треньори
CREATE TABLE Trainers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Specialty NVARCHAR(50) NOT NULL,
    ExperienceYears INT NOT NULL,
    Rating DECIMAL(3,2) NOT NULL
);

-- 2. Таблица Упражнения
CREATE TABLE Exercises (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    TargetMuscleGroup NVARCHAR(50) NOT NULL,
    DifficultyLevel NVARCHAR(20) NOT NULL,
    EquipmentNeeded NVARCHAR(50) NOT NULL,
    CaloriesBurnedPerMinute INT NOT NULL
);

-- 3. Таблица Тренировъчни програми
CREATE TABLE WorkoutPrograms (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(100) NOT NULL,
    Goal NVARCHAR(50) NOT NULL,
    DurationWeeks INT NOT NULL,
    TrainerId INT FOREIGN KEY REFERENCES Trainers(Id),
    Price DECIMAL(18,2) NOT NULL
);

-- Вкарване на тестови данни
INSERT INTO Trainers VALUES (N'Иван', N'Иванов', N'Кардио', 5, 4.8);
INSERT INTO Trainers VALUES (N'Анелия', N'Георгиева', N'Силови тренировки', 8, 4.9);

INSERT INTO Exercises VALUES (N'Лицеви опори', N'Гърди', N'Средно', N'Собствено тегло', 8);
INSERT INTO Exercises VALUES (N'Клякания с лост', N'Крака', N'Трудно', N'Щанга', 12);
INSERT INTO Exercises VALUES (N'Планк', N'Корем', N'Лесно', N'Няма', 5);