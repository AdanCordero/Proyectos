-- RFID CORE AF SCHEMA


-- DROP

IF OBJECT_ID('TransferDetails', 'U') IS NOT NULL DROP TABLE TransferDetails;
IF OBJECT_ID('Transfers', 'U') IS NOT NULL DROP TABLE Transfers;

IF OBJECT_ID('DispatchDetails', 'U') IS NOT NULL DROP TABLE DispatchDetails;
IF OBJECT_ID('Dispatches', 'U') IS NOT NULL DROP TABLE Dispatches;

IF OBJECT_ID('InventoryDetails', 'U') IS NOT NULL DROP TABLE InventoryDetails;
IF OBJECT_ID('Inventories', 'U') IS NOT NULL DROP TABLE Inventories;

IF OBJECT_ID('UniqueCodes', 'U') IS NOT NULL DROP TABLE UniqueCodes;

IF OBJECT_ID('Logs', 'U') IS NOT NULL DROP TABLE Logs;

IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
IF OBJECT_ID('Roles', 'U') IS NOT NULL DROP TABLE Roles;

IF OBJECT_ID('Settings', 'U') IS NOT NULL DROP TABLE Settings;

IF OBJECT_ID('Locations', 'U') IS NOT NULL DROP TABLE Locations;

IF OBJECT_ID('Products', 'U') IS NOT NULL DROP TABLE Products;

IF OBJECT_ID('Providers', 'U') IS NOT NULL DROP TABLE Providers;
GO




-- TABLES


CREATE TABLE Products (
    ID                      VARCHAR(256) NOT NULL PRIMARY KEY,
    [Name]                  VARCHAR(MAX) NOT NULL,
    Unit_ID 			    VARCHAR(256) NULL,
    LastUpdateDate          DATETIME NULL,
    SystemCreationDate      DATETIME NOT NULL,
    IsEnable                BIT NOT NULL
);
GO


CREATE TABLE Logs (
    ID                   INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    EPC                  VARCHAR(MAX),
    ReaderName           VARCHAR(MAX),
    ReaderHost           VARCHAR(MAX),
    ReaderPort           INT,
    ReaderAntenna        VARCHAR(MAX),
    InventoryName        VARCHAR(MAX),
    RSSI                 INT,
    Sense                VARCHAR(MAX),
    [Location]           VARCHAR(MAX),
    Observations         VARCHAR(MAX),
    SystemObservations   VARCHAR(MAX),
    GroupKey             VARCHAR(MAX),
    SystemCreationDate   DATETIME NOT NULL,
    LastUpdateDate       DATETIME,
    Metadata             VARCHAR(MAX),
    IsEnable             BIT NOT NULL
);
GO


CREATE TABLE UniqueCodes (
    ID                   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Product_ID           VARCHAR(256) NOT NULL,
    Provider_ID          INT NOT NULL,
    EPC                  VARCHAR(MAX) NOT NULL,
    CurrentLocation      VARCHAR(MAX),
    FieldString01        VARCHAR(MAX),
    FieldString02        VARCHAR(MAX),
    FieldString03        VARCHAR(MAX),
    FieldString04        VARCHAR(MAX),
    FieldString05        VARCHAR(MAX),
    FieldString06        VARCHAR(MAX),
    FieldString07        VARCHAR(MAX),
    FieldString08        VARCHAR(MAX),
    FieldString09        VARCHAR(MAX),
    FieldString10        VARCHAR(MAX),
    FieldString11        VARCHAR(MAX),
    FieldString12        VARCHAR(MAX),
    FieldString13        VARCHAR(MAX),
    FieldString14        VARCHAR(MAX),
    FieldString15        VARCHAR(MAX),
    FieldString16        VARCHAR(MAX),
    FieldString17        VARCHAR(MAX),
    FieldString18        VARCHAR(MAX),
    FieldString19        VARCHAR(MAX),
    FieldString20        VARCHAR(MAX),
    FieldInt01           INT,
    FieldInt02           INT,
    FieldInt03           INT,
    FieldInt04           INT,
    FieldInt05           INT,
    FieldDecimal01       DECIMAL(18, 3),
    FieldDecimal02       DECIMAL(18, 3),
    FieldDecimal03       DECIMAL(18, 3),
    FieldDecimal04       DECIMAL(18, 3),
    FieldDecimal05       DECIMAL(18, 3),
    FieldDateTime01      DATETIME,
    FieldDateTime02      DATETIME,
    FieldDateTime03      DATETIME,
    FieldDateTime04      DATETIME,
    FieldDateTime05      DATETIME,
    FieldBool01          BIT,
    FieldBool02          BIT,
    FieldBool03          BIT,
    FieldBool04          BIT,
    FieldBool05          BIT,
    SystemCreationDate   DATETIME NOT NULL,
    LastUpdateDate       DATETIME,
    Metadata             VARCHAR(MAX),
    IsEnable             BIT NOT NULL
);
GO


CREATE TABLE Locations (
    ID                  VARCHAR(256) NOT NULL PRIMARY KEY,
    LocationName        VARCHAR(256) NULL,
    LastUpdateDate      DATETIME NULL,
    SystemCreationDate  DATETIME NOT NULL
);
GO


CREATE TABLE Providers (
    ID                  INT PRIMARY KEY IDENTITY (1,1) NOT NULL,
    Code                VARCHAR(256) NOT NULL,
    RUT                 VARCHAR(256) NOT NULL,
    Name                VARCHAR(256) NULL,
    Company             VARCHAR(256) NULL,
    LastUpdateDate      DATETIME NULL,
    SystemCreationDate  DATETIME NOT NULL
);
GO


CREATE TABLE Inventories (
    ID                  INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    Location_Id         VARCHAR(256) NOT NULL,
    InventoryName       VARCHAR(256),
    SystemCreationDate  DATETIME NOT NULL
);
GO


CREATE TABLE InventoryDetails (
    ID                  INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    Inventory_Id        INT NOT NULL,
    UniqueCode_Id       INT NOT NULL,
);
GO


CREATE TABLE Dispatches (
    ID                  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DispatchName        VARCHAR(MAX),
    SystemCreationDate  DATETIME NOT NULL,
    IsEnable            BIT NOT NULL
);
GO


CREATE TABLE DispatchDetails (
    ID                  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Dispatch_ID         INT NOT NULL,
    UniqueCode_ID       INT NOT NULL,
);
GO


CREATE TABLE Transfers (
    ID                  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TransferName        VARCHAR(MAX) NULL,
    PreviousLocation    VARCHAR(256) NULL,
    NewLocation         VARCHAR(256) NULL,
    SystemCreationDate  DATETIME NOT NULL,
);
GO


CREATE TABLE TransferDetails (
    ID                  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Transfer_ID         INT NOT NULL,
    UniqueCode_ID       INT NOT NULL,
);
GO


CREATE TABLE Settings (
    ID                   INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    [Key]                VARCHAR(MAX) NOT NULL,
    [Type]               VARCHAR(MAX) NOT NULL,
    [Data]               VARCHAR(MAX) NOT NULL,
    SystemCreationDate   DATETIME NOT NULL,
    LastUpdateDate       DATETIME,
    Metadata             VARCHAR(MAX),
    IsEnable             BIT NOT NULL
);
GO


CREATE TABLE Roles (
    ID                   INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    [Name]               VARCHAR(MAX)
);
GO


CREATE TABLE Users (
    ID                   INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    Role_ID              INT NOT NULL,
    UserName             VARCHAR(MAX) NOT NULL,
    FirstName            VARCHAR(MAX),
    LastName             VARCHAR(MAX),
    BusinessName         VARCHAR(MAX),
    Email                VARCHAR(MAX),
    PasswordHash         VARCHAR(MAX) NOT NULL,
    Salt                 VARCHAR(MAX) NOT NULL,
    SystemCreationDate   DATETIME NOT NULL,
    IsEnable             BIT NOT NULL
);
GO




-- CONSTRAINTS


ALTER TABLE Users
    ADD CONSTRAINT Roles_fk 
	FOREIGN KEY ( Role_ID ) REFERENCES Roles ( ID );

ALTER TABLE Inventories
    ADD CONSTRAINT Locations_fk
	FOREIGN KEY ( Location_Id ) REFERENCES Locations ( ID );

ALTER TABLE InventoryDetails
    ADD CONSTRAINT Inventories_fk 
	FOREIGN KEY ( Inventory_Id ) REFERENCES Inventories ( ID );

ALTER TABLE InventoryDetails
    ADD CONSTRAINT UniqueCodes_fk
	FOREIGN KEY ( UniqueCode_Id ) REFERENCES UniqueCodes ( ID );

ALTER TABLE UniqueCodes
    ADD CONSTRAINT FK_UniqueCodes_Products
    FOREIGN KEY (Product_ID) REFERENCES Products(ID);

ALTER TABLE UniqueCodes
    ADD CONSTRAINT FK_UniqueCodes_Providers
    FOREIGN KEY (Provider_ID) REFERENCES Providers(ID);

ALTER TABLE DispatchDetails
    ADD CONSTRAINT FK_DispatchDetails_Dispatches
    FOREIGN KEY (Dispatch_ID) REFERENCES Dispatches(ID);

ALTER TABLE DispatchDetails
    ADD CONSTRAINT FK_DispatchDetails_UniqueCodes
    FOREIGN KEY (UniqueCode_ID) REFERENCES UniqueCodes(ID);

ALTER TABLE TransferDetails
    ADD CONSTRAINT FK_TransferDetails_Transfers
    FOREIGN KEY (Transfer_ID) REFERENCES Transfers(ID);

ALTER TABLE TransferDetails
    ADD CONSTRAINT FK_TransferDetails_UniqueCodes
    FOREIGN KEY (UniqueCode_ID) REFERENCES UniqueCodes(ID);