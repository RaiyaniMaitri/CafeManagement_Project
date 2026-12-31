create database CM

CREATE TABLE UserType (
    UserTypeID INT PRIMARY KEY IDENTITY,
    UserTypeName NVARCHAR(50) UNIQUE,
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE [User](
    UserID INT PRIMARY KEY IDENTITY,
    FullName NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255),
    UserTypeID INT FOREIGN KEY REFERENCES UserType(UserTypeID),
    PhoneNumber NVARCHAR(15),
    Address NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE(),
    LastLogin DATETIME
);

CREATE TABLE MenuCategory (
    MenuCategoryID INT PRIMARY KEY IDENTITY,
    MenuCategoryType NVARCHAR(100) UNIQUE NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UserID INT FOREIGN KEY REFERENCES [User](UserID), 

);

CREATE TABLE MenuItems (
    MenuItemID INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100),
    Description NVARCHAR(255),
    Price DECIMAL(10,2),
    MenuCategoryID INT FOREIGN KEY REFERENCES MenuCategory(MenuCategoryID),
    UserID INT FOREIGN KEY REFERENCES [User](UserID), 
    IsAvailable BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);



CREATE TABLE Orders (
    OrderID INT PRIMARY KEY IDENTITY,
    UserID INT FOREIGN KEY REFERENCES [User](UserID),
    OrderType NVARCHAR(20) CHECK (OrderType IN ('Online', 'DineIn', 'Takeaway')),
    Status NVARCHAR(20) CHECK (Status IN ('Pending', 'Paid', 'Failed')),
    TotalAmount DECIMAL(10,2),
    PaymentMethod NVARCHAR(50) CHECK (PaymentMethod IN ('Cash', 'Card', 'UPI', 'NetBanking', 'Wallet')),
    OrderedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE OrderItems (
    OrderItemID INT PRIMARY KEY IDENTITY,
    OrderID INT FOREIGN KEY REFERENCES Orders(OrderID),
    MenuItemID INT FOREIGN KEY REFERENCES MenuItems(MenuItemID),
    Quantity INT,
    Price DECIMAL(10,2),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UserID INT FOREIGN KEY REFERENCES [User](UserID)
);

CREATE TABLE Reservations (
    ReservationID INT PRIMARY KEY IDENTITY,
    UserID INT FOREIGN KEY REFERENCES [User](UserID),
    TableNumber INT,
    GuestsCount INT,
    ReservationDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) CHECK (Status IN ('Pending', 'Paid', 'Failed'))
);

CREATE TABLE Inventory (
    InventoryID INT PRIMARY KEY IDENTITY,
    ItemName NVARCHAR(100),
    Quantity INT,
    Unit NVARCHAR(20),
    SupplierName NVARCHAR(100),
    LastUpdated DATETIME DEFAULT GETDATE(),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UserID INT FOREIGN KEY REFERENCES [User](UserID)
);

CREATE TABLE Payments (
    PaymentID INT PRIMARY KEY IDENTITY,
    OrderID INT FOREIGN KEY REFERENCES Orders(OrderID),
    AmountPaid DECIMAL(10,2),
    PaymentMode NVARCHAR(30),
    PaymentDate DATETIME DEFAULT GETDATE(),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UserID INT FOREIGN KEY REFERENCES [User](UserID)
);

CREATE TABLE Messages (
    MessageID INT PRIMARY KEY IDENTITY,
    SenderID INT FOREIGN KEY REFERENCES [User](UserID),
    ReceiverID INT FOREIGN KEY REFERENCES [User](UserID),
    Content NVARCHAR(500),
    SentAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE ReportTypes (
    ReportTypeID INT PRIMARY KEY IDENTITY,
    ReportTypeName NVARCHAR(100) UNIQUE NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UserID INT FOREIGN KEY REFERENCES [User](UserID)
);

CREATE TABLE Reports (
    ReportID INT PRIMARY KEY IDENTITY,
    ReportTypeID INT FOREIGN KEY REFERENCES ReportTypes(ReportTypeID),
    ReportDate DATETIME DEFAULT GETDATE(),
    ReportData NVARCHAR(MAX),
    UserID INT FOREIGN KEY REFERENCES [User](UserID)
);


CREATE TABLE InfoTypes (
    InfoTypeID INT PRIMARY KEY IDENTITY,
    InfoTypeName NVARCHAR(50) UNIQUE NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UserID INT FOREIGN KEY REFERENCES [User](UserID)
);

CREATE TABLE CafeInfo (
    CafeInfoID INT PRIMARY KEY IDENTITY,
    InfoTypeID INT FOREIGN KEY REFERENCES InfoTypes(InfoTypeID),
    Title NVARCHAR(100),
    Content NVARCHAR(MAX),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UserID INT FOREIGN KEY REFERENCES [User](UserID)

);


CREATE TABLE StaffSchedule (
    ScheduleID INT PRIMARY KEY IDENTITY,
    StaffID INT FOREIGN KEY REFERENCES [User](UserID),
    ShiftDate DATE DEFAULT GETDATE(),
    ShiftStart TIME,
    ShiftEnd TIME
);

CREATE TABLE Waitlist (
    WaitlistID INT PRIMARY KEY IDENTITY,
    UserID INT FOREIGN KEY REFERENCES [User](UserID),
    GuestsCount INT,
    AddedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE KitchenOrders (
    KitchenOrderID INT PRIMARY KEY IDENTITY,
    OrderID INT FOREIGN KEY REFERENCES Orders(OrderID),
    Status NVARCHAR(20) CHECK (Status IN ('Pending', 'Paid', 'Failed')),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    UserID INT FOREIGN KEY REFERENCES [User](UserID)
);

INSERT INTO UserType VALUES 
('Owner',GETDATE()),
('Manager',GETDATE()),
('Chef',GETDATE()),
('Staff',GETDATE()),
('Customer',GETDATE());

DBCC CHECKIDENT ('[User]', RESEED, 0);

select * from UserType



INSERT INTO [User] (FullName, Email, PasswordHash, UserTypeID, PhoneNumber, Address) VALUES
('Admin', 'admin@example.com', 'admin123', 1, '9913044466', 'sajdhisfhiudsfd'),
('Customer', 'customer@example.com', 'customer123', 5, '9913544466', 'dsfjhdfhgdt'),
('Alice Johnson', 'alice@example.com', 'pass123', 1, '9123456780', '123 Main St'),
('Bob Smith', 'bob@example.com', 'pass123', 2, '9123456781', '456 Oak Ave'),
('Charlie Ray', 'charlie@example.com', 'pass123', 3, '9123456782', '789 Pine Rd'),
('Daisy Green', 'daisy@example.com', 'pass123', 4, '9123456783', '135 Maple Blvd'),
('Ethan Brown', 'ethan@example.com', 'pass123', 5, '9123456784', '246 Elm St'),
('Fiona White', 'fiona@example.com', 'pass123', 5, '9123456785', '357 Cedar Dr'),
('George Black', 'george@example.com', 'pass123', 2, '9123456786', '468 Birch Way'),
('Helen Lee', 'helen@example.com', 'pass123', 3, '9123456787', '579 Spruce Ln'),
('Ian Clark', 'ian@example.com', 'pass123', 4, '9123456788', '680 Willow Ct'),
('Jenny Hall', 'jenny@example.com', 'pass123', 5, '9123456789', '791 Aspen Pl');

select * from [User]

 
-- Menu Categories
INSERT INTO MenuCategory (MenuCategoryType, CreatedAt, UserID) VALUES
('Starters', GETDATE(), 1),
('Main Courses', GETDATE(), 1),
('Desserts', GETDATE(), 1),
('Drinks', GETDATE(), 1),
('Salads', GETDATE(), 1),
('Specialty', GETDATE(), 1),
('New Arrivals', GETDATE(), 1),
('Most Selling', GETDATE(), 1);

select * from MenuCategory


-- Menu Items
INSERT INTO MenuItems (Name, Description, Price, MenuCategoryID, UserID, IsAvailable, CreatedAt) VALUES
('Spring Rolls', 'Crispy vegetable rolls', 120.00, 3, 2, 1, GETDATE()),
('Grilled Chicken', 'Served with herbs', 250.00, 4, 2, 1, GETDATE()),
('Chocolate Cake', 'Rich and moist', 150.00, 5, 2, 1, GETDATE()),
('Cold Coffee', 'Chilled coffee with cream', 90.00, 5, 2, 1, GETDATE()),
('Greek Salad', 'Fresh veggies with feta', 130.00, 5, 2, 1, GETDATE()),
('Chef Special Pasta', 'Signature pasta dish', 220.00, 6, 3, 1, GETDATE()),
('Paneer Tikka', 'Spicy grilled paneer', 330.00, 9, 1, 1, GETDATE()),
('Butter Naan', 'Soft Indian bread', 200.00, 10, 1, 1, GETDATE()),
('Ice Cream Sundae', 'Triple flavor dessert', 343.00, 4, 1, 1, GETDATE()),
('Mojito', 'Lime and mint cooler', 499.00, 9, 1, 1, GETDATE());

select * from MenuItems


-- Orders
INSERT INTO Orders (UserID, OrderType, Status, TotalAmount, PaymentMethod, OrderedAt) VALUES
(5, 'Online', 'Pending', 370.00, 'UPI', GETDATE()),
(6, 'DineIn', 'Paid', 450.00, 'Cash', GETDATE()),
(7, 'Takeaway', 'Paid', 290.00, 'Card', GETDATE());

select * from Orders

-- Order Items
INSERT INTO OrderItems (OrderID, MenuItemID, Quantity, Price, CreatedAt, UserID) VALUES
(1, 9, 2, 240.00, GETDATE(), 5),
(1, 4, 1, 90.00, GETDATE(), 5),
(2, 10, 1, 250.00, GETDATE(), 6),
(2, 5, 2, 260.00, GETDATE(), 6),
(3, 11, 1, 150.00, GETDATE(), 7),
(3, 6, 1, 220.00, GETDATE(), 7);

-- Reservations
INSERT INTO Reservations (UserID, TableNumber, GuestsCount, ReservationDate, Status) VALUES
(5, 10, 2, GETDATE(), 'Pending'),
(6, 5, 4, GETDATE(), 'Paid');

-- Inventory
INSERT INTO Inventory (ItemName, Quantity, Unit, SupplierName, LastUpdated, CreatedAt, UserID) VALUES
('Tomatoes', 50, 'kg', 'FreshFarm', GETDATE(), GETDATE(), 2),
('Olive Oil', 20, 'liters', 'OilCorp', GETDATE(), GETDATE(), 2),
('Flour', 100, 'kg', 'BakeBest', GETDATE(), GETDATE(), 2);

-- Payments
INSERT INTO Payments (OrderID, AmountPaid, PaymentMode, PaymentDate, CreatedAt, UserID) VALUES
(2, 450.00, 'Cash', GETDATE(), GETDATE(), 6),
(3, 290.00, 'Card', GETDATE(), GETDATE(), 7);

-- Messages
INSERT INTO Messages (SenderID, ReceiverID, Content, SentAt) VALUES
(1, 2, 'Please check today''s orders.', GETDATE()),
(2, 1, 'Done. All verified.', GETDATE()),
(3, 4, 'Shift change request.', GETDATE()),
(4, 3, 'Approved.', GETDATE());

-- Report Types
INSERT INTO ReportTypes (ReportTypeName, CreatedAt, UserID) VALUES
('Sales Report', GETDATE(), 1),
('Inventory Report', GETDATE(), 1),
('Reservation Summary', GETDATE(), 1);

-- Reports
INSERT INTO Reports (ReportTypeID, ReportDate, ReportData, UserID) VALUES
(1, GETDATE(), 'Total sales for July: ?45,000', 1),
(2, GETDATE(), 'Inventory status: all stocked', 2),
(3, GETDATE(), 'Reservations count: 12', 3);

-- Info Types
INSERT INTO InfoTypes (InfoTypeName, CreatedAt, UserID) VALUES
('Announcement', GETDATE(), 1),
('Offer', GETDATE(), 1),
('Policy', GETDATE(), 1);

-- Cafe Info
INSERT INTO CafeInfo (InfoTypeID, Title, Content, CreatedAt, UserID) VALUES
(1, 'New Opening Hours', 'Cafe will open from 8am to 10pm.', GETDATE(), 1),
(2, 'Diwali Offer', 'Get 20% off on all orders.', GETDATE(), 1),
(3, 'Refund Policy', 'No refunds after 24 hours.', GETDATE(), 1);

-- Staff Schedule
INSERT INTO StaffSchedule (StaffID, ShiftDate, ShiftStart, ShiftEnd) VALUES
(4, GETDATE(), '09:00', '17:00'),
(4, GETDATE(), '10:00', '18:00'),
(9, GETDATE(), '12:00', '20:00');

-- Waitlist
INSERT INTO Waitlist (UserID, GuestsCount, AddedAt) VALUES
(5, 2, GETDATE()),
(6, 3, GETDATE()),
(7, 4, GETDATE());

-- Kitchen Orders
INSERT INTO KitchenOrders (OrderID, Status, UpdatedAt, UserID) VALUES
(1, 'Pending', GETDATE(), 3),
(2, 'Paid', GETDATE(), 3),
(3, 'Paid', GETDATE(), 3);


