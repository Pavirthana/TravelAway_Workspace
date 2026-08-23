CREATE DATABASE TravelAwayDB;
GO

USE TravelAwayDB;
GO

CREATE TABLE Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    PhoneNumber NVARCHAR(20) NULL,
    Address NVARCHAR(255) NULL,
    DateOfBirth DATE NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Packages (
    PackageId INT IDENTITY(1,1) PRIMARY KEY,
    PackageName NVARCHAR(150) NOT NULL,
    Destination NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    DurationDays INT NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    ImageUrl NVARCHAR(500) NULL,
    CreatedDate DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Hotels (
    HotelId INT IDENTITY(1,1) PRIMARY KEY,
    HotelName NVARCHAR(150) NOT NULL,
    Location NVARCHAR(150) NOT NULL,
    Rating INT CHECK (Rating BETWEEN 1 AND 5),
    PricePerNight DECIMAL(18, 2) NOT NULL,
    Amenities NVARCHAR(MAX) NULL,
    ContactNumber NVARCHAR(20) NULL,
    ImageUrl NVARCHAR(500) NULL
);
GO

CREATE TABLE Vehicles (
    VehicleId INT IDENTITY(1,1) PRIMARY KEY,
    VehicleType NVARCHAR(100) NOT NULL,
    ModelName NVARCHAR(100) NOT NULL,
    Capacity INT NOT NULL,
    PricePerDay DECIMAL(18, 2) NOT NULL,
    DriverIncluded BIT DEFAULT 1,
    ImageUrl NVARCHAR(500) NULL,
    IsAvailable BIT DEFAULT 1
);
GO

CREATE TABLE Contacts (
    ContactId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    Subject NVARCHAR(200) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    SubmittedAt DATETIME DEFAULT GETDATE()
);
GO

INSERT INTO Packages (PackageName, Destination, Description, DurationDays, Price, ImageUrl)
VALUES 
('Paris Romantic Gateway', 'Paris, France', 'Experience the City of Light with museum tours, luxury dining, and river cruises.', 5, 1299.99, 'https://images.unsplash.com/photo-1502602898657-3e91760cbb34'),
('Bali Tropical Escape', 'Bali, Indonesia', 'Relax in tropical villas, beaches, ancient temples, and private spa sessions.', 7, 950.00, 'https://images.unsplash.com/photo-1537996194471-e657df975ab4'),
('Swiss Alps Adventure', 'Zermatt, Switzerland', 'Skiing, mountain climbing, and breathtaking panoramic train journeys.', 6, 1850.50, 'https://images.unsplash.com/photo-1530122037265-a5f1f91d3b99');

INSERT INTO Hotels (HotelName, Location, Rating, PricePerNight, Amenities, ContactNumber, ImageUrl)
VALUES 
('Grand Palace Hotel', 'Paris, France', 5, 250.00, 'Free WiFi, Spa, Pool, Breakfast Included', '+33 1 23 45 67 89', 'https://images.unsplash.com/photo-1566073771259-6a8506099945'),
('Bali Sunset Resort', 'Bali, Indonesia', 4, 110.00, 'Ocean View, Bar, Private Beach', '+62 361 123456', 'https://images.unsplash.com/photo-1582719508461-905c673771fd');

INSERT INTO Vehicles (VehicleType, ModelName, Capacity, PricePerDay, DriverIncluded, ImageUrl, IsAvailable)
VALUES 
('SUV', 'Toyota Land Cruiser', 7, 120.00, 1, 'https://images.unsplash.com/photo-1533473359331-0135ef1b58bf', 1),
('Sedan', 'Mercedes E-Class', 4, 90.00, 1, 'https://images.unsplash.com/photo-1617814076367-b759c7d7e738', 1),
('Mini Van', 'Ford Transit', 12, 160.00, 1, 'https://images.unsplash.com/photo-1549317661-bd32c8ce0db2', 1);
GO