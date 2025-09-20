CREATE TABLE Countries (
    ID SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL
);

CREATE TABLE Cities (
    ID SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Country_ID INTEGER NOT NULL,
    FOREIGN KEY (Country_ID) REFERENCES Countries(ID)
);

CREATE TABLE Museums (
    ID SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    City_ID INTEGER NOT NULL,
    Year_of_establishment INTEGER,
    Phone VARCHAR(50),
    FOREIGN KEY (City_ID) REFERENCES Cities(ID)
);

CREATE TABLE Authors (
    ID SERIAL PRIMARY KEY,
    Full_name VARCHAR(255) NOT NULL,
    Country_ID INTEGER,
    Date_of_birth DATE,
    Year_of_death DATE,
    FOREIGN KEY (Country_ID) REFERENCES Countries(ID)
);

CREATE TABLE Exhibit_Types (
    ID SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Description TEXT
);

CREATE TABLE Exhibits (
    ID SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Type_ID INTEGER,
    Author_ID INTEGER,
    Century_of_creation INTEGER,
    Year_of_acquisition INTEGER,
    Insurance_price NUMERIC,
    Museum_ID INTEGER,
    FOREIGN KEY (Type_ID) REFERENCES Exhibit_Types(ID),
    FOREIGN KEY (Author_ID) REFERENCES Authors(ID),
    FOREIGN KEY (Museum_ID) REFERENCES Museums(ID)
);

CREATE TABLE Exhibition_Halls (
    ID SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Capacity INTEGER,
    Museum_ID INTEGER,
    FOREIGN KEY (Museum_ID) REFERENCES Museums(ID)
);

CREATE TABLE Exhibition_Themes (
    ID SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL
);

CREATE TABLE Exhibitions (
    ID SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Theme_ID INTEGER,
    City_ID INTEGER,
    Start_date DATE,
    End_date DATE,
    Number_of_visitors INTEGER,
    Hall_ID INTEGER,
    FOREIGN KEY (Theme_ID) REFERENCES Exhibition_Themes(ID),
    FOREIGN KEY (City_ID) REFERENCES Cities(ID),
    FOREIGN KEY (Hall_ID) REFERENCES Exhibition_Halls(ID)
);

CREATE TABLE Events (
    ID SERIAL PRIMARY KEY,
    Exhibit_ID INTEGER,
    Exhibition_ID INTEGER,
    FOREIGN KEY (Exhibit_ID) REFERENCES Exhibits(ID),
    FOREIGN KEY (Exhibition_ID) REFERENCES Exhibitions(ID)
);

CREATE TABLE Users (
    ID SERIAL PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    RegistrationDate DATE,
    Role VARCHAR(50) NOT NULL,
    Museum_ID INTEGER,
    FOREIGN KEY (Museum_ID) REFERENCES Museums(ID)
);


INSERT INTO Countries (Name) VALUES
('Белорусь'),
('США'),
('Франция'),
('Италия'),
('Британия');

-- Вставка данных в таблицу Cities
INSERT INTO Cities (Name, Country_ID) VALUES
('Moscow', 1),
('New York', 2),
('Paris', 3),
('Rome', 4),
('London', 5);

-- Вставка данных в таблицу Museums
INSERT INTO Museums (Name, City_ID, Year_of_establishment, Phone) VALUES
('Эрмитаж', 1, 1764, '+7 (812) 710-90-79'),
('Музей современного искусства', 2, 1929, '+1 (212) 708-9400'),
('Лувр', 3, 1793, '+33 (1) 40 20 53 17'),
('Галерея Боргезе', 4, 1903, '+39 06 32810'),
('Британский музей', 5, 1753, '+44 (0)20 7323 8299');

-- Вставка данных в таблицу Authors
INSERT INTO Authors (Full_name, Country_ID, Date_of_birth, Year_of_death) VALUES
('Леонардо да Винчи', 4, '1452-04-15', '1519-05-02'),
('Винсент ван Гог', 1, '1853-03-30', '1890-07-29'),
('Пабло Пикассо', 3, '1881-10-25', '1973-04-08'),
('Микеланджело', 4, '1475-03-06', '1564-02-18'),
('Фрида Кало', 1, '1907-07-06', '1954-07-13');

-- Вставка данных в таблицу Exhibit_Types
INSERT INTO Exhibit_Types (Name, Description) VALUES
('Живопись', 'Произведения искусства, созданные с использованием краски и кистей'),
('Скульптура', 'Трёхмерные произведения искусства, созданные с помощью резьбы, литья или моделирования'),
('Фотография', 'Изображения, полученные с помощью камеры и сохраненные на фотоматериале'),
('Декоративное искусство', 'Произведения, созданные для украшения интерьеров или предметов повседневного обихода'),
('Графика', 'Изображения, созданные с помощью рисунка, гравировки или печати');

-- Вставка данных в таблицу Exhibition_Halls
INSERT INTO Exhibition_Halls (Name, Capacity, Museum_ID) VALUES
('Зал Ренессанса', 200, 1),
('Зал Современного Искусства', 300, 2),
('Зал Импрессионизма', 150, 3),
('Зал Скульптур', 100, 4),
('Зал Истории', 250, 5);

INSERT INTO Exhibition_Themes (Name) VALUES ('Возрождение величия'),('Инновации и выражение'),('Украшение и функциональность'),(' Взгляд сквозь объектив') ;


INSERT INTO Exhibition_Themes (Name) VALUES
('Ренессанс'),
('Современное Искусство'),
('Импрессионизм'),
('Скульптура'),
('История');

INSERT INTO Exhibitions (Name, Theme_ID, City_ID, Start_date, End_date, Number_of_visitors, Hall_ID) VALUES
('Выставка Ренессанса', 1, 1, '2023-01-10', '2023-02-10', 15000, 1),
('Современное Искусство', 2, 2, '2023-03-01', '2023-04-01', 20000, 2),
('Импрессионизм', 3, 3, '2023-05-15', '2023-06-15', 18000,3),
('Скульптура в Искусстве', 4, 4, '2023-07-01', '2023-08-01', 12000, 4),
('Исторические Артефакты', 5, 5, '2023-09-10', '2023-10-10', 25000, 5);


INSERT INTO Users (Username, Password, Email, RegistrationDate, Role, Museum_ID) VALUES
('user', 'user', 'user1@example.com', '2024-06-01', 'User', NULL),
('user2', 'password2', 'user2@example.com', '2024-06-02', 'Admin', NULL),
('moder1', 'moder1', 'moder1@example.com', '2024-06-03', 'Moderator', 1),
('moder2', 'moder2', 'moder2@example.com', '2024-06-03', 'Moderator', 2),
('moder3', 'moder3', 'moder3@example.com', '2024-06-03', 'Moderator', 3);