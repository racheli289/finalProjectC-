

-- טבלת קטגוריות התנדבות
CREATE TABLE Categories (
    CategoryID INT  PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL
);

-- טבלת משתמשים
CREATE TABLE Users (
    VolunteerID INT PRIMARY KEY,
    IDNumber VARCHAR(20) NOT NULL UNIQUE,
    FullName VARCHAR(100) NOT NULL,
    Phone VARCHAR(20),
    Email VARCHAR(100),
    Password VARCHAR(255) NOT NULL,
    Address VARCHAR(255),
    Longitude DECIMAL(10,7),
    Latitude DECIMAL(10,7),
    Role BIT NOT NULL, -- 0 = מתנדב, 1 = מנהל
    MaxDistance FLOAT,
    DistanceType INT
);

-- טבלת קריאות (בקשות התנדבות)
CREATE TABLE Calls (
    CallID INT  PRIMARY KEY,
    Description TEXT,
    CategoryID INT,
    FullAddress VARCHAR(255),
    Latitude DECIMAL(10,7),
    Longitude DECIMAL(10,7),
    OpenTime DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);