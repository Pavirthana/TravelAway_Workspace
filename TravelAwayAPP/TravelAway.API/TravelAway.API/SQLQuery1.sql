USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'TravelAwayDB')
BEGIN
    ALTER DATABASE TravelAwayDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TravelAwayDB;
END
GO

CREATE DATABASE TravelAwayDB;
GO

USE TravelAwayDB;
GO

-- 1. Customers Table
CREATE TABLE Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    EmailId NVARCHAR(150) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Dob NVARCHAR(50) NULL,
    Gender NVARCHAR(10) NULL,
    Contactno BIGINT NOT NULL,
    Cusaddress NVARCHAR(MAX) NULL
);
GO

-- 2. Packages Table
CREATE TABLE Packages (
    PackageId INT IDENTITY(1,1) PRIMARY KEY,
    PackageName NVARCHAR(150) NOT NULL,
    ImageSrc NVARCHAR(500) NULL,
    CategoryId INT NOT NULL DEFAULT 1,
    Descriptions NVARCHAR(MAX) NOT NULL,
    PlacesToVisit NVARCHAR(250) NOT NULL,
    NumberOfDays INT NOT NULL,
    NumberOfNights INT NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    PackageType NVARCHAR(50) NOT NULL,
    Accommodation NVARCHAR(50) NOT NULL DEFAULT 'Available'
);
GO

-- 3. Hotels Table
CREATE TABLE Hotels (
    HotelId INT IDENTITY(1,1) PRIMARY KEY,
    HotelName NVARCHAR(150) NOT NULL,
    Rating INT NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    City NVARCHAR(100) NOT NULL
);
GO

-- 4. Vehicles Table
CREATE TABLE Vehicles (
    VehicleId INT IDENTITY(1,1) PRIMARY KEY,
    VehicleName NVARCHAR(150) NOT NULL,
    VehicleType NVARCHAR(100) NOT NULL,
    RatePerHour DECIMAL(18, 2) NOT NULL,
    RatePerKm DECIMAL(18, 2) NOT NULL
);
GO

-- 5. Insert Sample Tour Packages
INSERT INTO Packages (PackageName, ImageSrc, CategoryId, Descriptions, PlacesToVisit, NumberOfDays, NumberOfNights, Price, PackageType, Accommodation)
VALUES
('Goa Beach Holiday', 'https://images.unsplash.com/photo-1512343879784-a960bf40e7f2?w=800', 1, 'Relax on the golden sandy beaches of Goa with luxury beach resort stays, historic fort tours, and vibrant nightlife.', 'Baga Beach, Fort Aguada, Calangute', 4, 3, 14999.00, 'Domestic', 'Available'),
('Swiss Alps Adventure', 'https://images.unsplash.com/photo-1530122037265-a5f1f91d3b99?w=800', 2, 'Experience majestic snow-capped peaks, panoramic alpine trains, and serene Swiss lakeside villages.', 'Zurich, Lucerne, Mount Titlis, Interlaken', 6, 5, 84999.00, 'International', 'Available'),
('Paris Romantic Gateway', 'https://images.unsplash.com/photo-1502602898657-3e91760cbb34?w=800', 2, 'Discover the City of Light with museum passes, Seine river sunset dinner cruises, and iconic landmark visits.', 'Eiffel Tower, Louvre Museum, Notre-Dame', 5, 4, 72500.00, 'International', 'Available'),
('Kerala Backwaters Escape', 'https://images.unsplash.com/photo-1602216056096-3b40cc0c9944?w=800', 1, 'Sail on tranquil backwaters in private houseboats, explore tea gardens, and indulge in authentic Ayurvedic spa treatments.', 'Alleppey, Munnar, Kochi', 5, 4, 18500.00, 'Domestic', 'Available');
GO

-- 6. Insert Sample Hotels & Vehicles
INSERT INTO Hotels (HotelName, Rating, Price, City)
VALUES 
('Grand Palace Resort', 5, 4500.00, 'Panaji, Goa'),
('Alpine Luxury Lodge', 4, 8500.00, 'Zermatt, Switzerland');
GO

INSERT INTO Vehicles (VehicleName, VehicleType, RatePerHour, RatePerKm)
VALUES 
('Toyota Innova Crysta', 'Four-Wheeler', 250.00, 18.00),
('Royal Enfield Himalayan', 'Two-Wheeler', 100.00, 8.00);
GO