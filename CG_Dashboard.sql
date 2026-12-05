CREATE TABLE Admin_Table
(
	NIC_Number	CHAR(20) PRIMARY KEY,
	Full_Name_with_Initials	VARCHAR(30) NOT NULL,
	Full_Name	VARCHAR(50),
	Contact_No	VARCHAR(20),
	Contact_No1	VARCHAR(20),
	email		VARCHAR(20),
	Login_ID	VARCHAR(20),
	UPassword	VARCHAR(20),
	U_Status	VARCHAR(20),
);
INSERT INTO Admin_Table (NIC_Number, Full_Name_with_Initials, Full_Name,Contact_No,Contact_No1,email,Login_ID,UPassword,U_Status)
VALUES ('198824003211', 'JHS Nilanga', 'Jayasekara Herathge Sudath Nilanga','0711805322','0711805322','snilanga08@gmail.com','snilanga08@gmail.com','master','Active');

CREATE TABLE Member_Sign_Up
(
	NIC_Number	CHAR(20) PRIMARY KEY,
	Initials	VARCHAR(30),
	SurName VARCHAR(30),
	Name_with_Initials VARCHAR(100),
	NAVY_Official_Number	VARCHAR(50),
	SLCG_ID_TYPE VARCHAR(30),
	SLCG_Official_Number	VARCHAR(20),	
	email		VARCHAR(50),
	Contact_No	VARCHAR(20),
	Contact_No1	VARCHAR(20),	
	Login_ID	VARCHAR(20),
	UPassword	VARCHAR(20),
	SLCG_Appoinment VARCHAR(250),
	User_type VARCHAR(20),
	Clearance_level VARCHAR(20),	
	U_Status	VARCHAR(20),
);
-- drop table Member_Sign_Up

CREATE TABLE SLCG_Base
(
	Base_ID	int IDENTITY(1,1),
	Base_Name	VARCHAR(50) NOT NULL,
);
-- drop table SLCG_Base

CREATE TABLE SLCG_Electricity_Accounts
(
	Account_Number	CHAR(30) PRIMARY KEY,
	Location	VARCHAR(30) NOT NULL,
	Account_type	VARCHAR(20),
	Certified_officer VARCHAR(50),
	Certified_officer_ID VARCHAR(50)
);

--ALTER TABLE SLCG_Electricity_Accounts
----ADD Certified_officer VARCHAR(50);
--ADD Certified_officer_ID VARCHAR(50);

-- drop table SLCG_Electricity_Accounts


CREATE TABLE SLCG_Electricity_Masterbill
(
	ID	int IDENTITY(1,1),
	Invoice_Number	VARCHAR(50) NOT NULL,
	Document_Name	VARCHAR(300),
	Invoice	varbinary(max)
);
-- drop table SLCG_Electricity_Masterbill

CREATE TABLE INBOX
(
	Record_ID	int IDENTITY(1,1),
	MSG_RefID	VARCHAR(50),
	MSG_Type	VARCHAR(50),
	Certified_officer_ID VARCHAR(50),
	MSG_Status VARCHAR(10) DEFAULT 'Pending',
);
-- drop table INBOX
INSERT INTO INBOX (MSG_RefID,MSG_Type,Certified_officer_ID,MSG_Status) VALUES ('E/1 ','Electricity','198824003211','Pending');

CREATE TABLE Electricity_Forward
(
	ERecord_ID	int IDENTITY(1,1),
	MSG_Type	VARCHAR(50),
	MSG_RefID	VARCHAR(50),
	Invoice_Number	VARCHAR(50) NOT NULL,
	Account_Number	CHAR(30),
	Certified_Officer VARCHAR(50),
	Certified_Officer_ID VARCHAR(50),
	Remarks VARCHAR(3000),
	Bill_Status VARCHAR(10) DEFAULT 'Pending',
	Authorise_Date  date
);

--ALTER TABLE Electricity_Forward
--ADD Authorise_Date  date;

-- drop table Electricity_Forward
INSERT INTO Electricity_Forward (MSG_RefID,Invoice_Number,Account_Number,Certified_Officer,Certified_Officer_ID,Remarks,Bill_Status)
VALUES ('E/1', '1 ','1','jhs nilanga','198824003211','testing','Pending');


CREATE TABLE Electricity_Conformation
(
	ERecord_ID	int IDENTITY(1,1),	
	MSG_RefID	VARCHAR(50),
	Invoice_Number	VARCHAR(50) NOT NULL,
	Certified_Officer VARCHAR(50),
	Certified_Officer_ID VARCHAR(50),
	SLCG_Appoinment VARCHAR(100),
	C_Status VARCHAR(10) DEFAULT 'Pending',
	Authorise_Date  date,
	stage int
);
-- drop table Electricity_Conformation


CREATE TABLE Location
(
	Location	CHAR(20) PRIMARY KEY,
);
INSERT INTO Location (Location) VALUES ('RDSR');
INSERT INTO Location (Location) VALUES ('RDER');
INSERT INTO Location (Location) VALUES ('RDWR');
INSERT INTO Location (Location) VALUES ('RDNR');
INSERT INTO Location (Location) VALUES ('COD BAY');
INSERT INTO Location (Location) VALUES ('MAHAWELI');
INSERT INTO Location (Location) VALUES ('ELARA');
INSERT INTO Location (Location) VALUES ('UTHTHARA');
INSERT INTO Location (Location) VALUES ('VIJAYA');
INSERT INTO Location (Location) VALUES ('BERUWALA');
INSERT INTO Location (Location) VALUES ('DIKOVITA');
INSERT INTO Location (Location) VALUES ('CHILAW');
INSERT INTO Location (Location) VALUES ('PANADURA');
INSERT INTO Location (Location) VALUES ('RANGALA');


CREATE TABLE Ship_Craft(
	Ship_Craft varchar(100),
	Location varchar(100),
	OP_NOP_Status varchar(100),
	NOP_Date date,
	Description varchar(8000))
-- drop table Ship_Craft

INSERT INTO Ship_Craft (Ship_Craft,Location,OP_NOP_Status,NOP_Date,Description)
VALUES ('SLCGS Jayesagara', 'ENA ','1','jhs nilanga','198824003211','testing','Pending');




CREATE TABLE CG_Deployment
(
ID int IDENTITY(1,1),
Ship varchar(100),
Location varchar(50),
Deployment_Time varchar(100),
Sector_Task varchar(1000),
Deployment_Date Date,
);

-- drop table CG_Deployment


CREATE TABLE Leisure_Yacht_movement
(
ID int IDENTITY(1,1),
Boat_Name varchar(100),
Location varchar(100),
Local_P int,
Foreign_P int,
Crew int,
Total_passengers int,
Out_Time varchar(100),
In_Time varchar(1000),
R_Date Date,
);

-- drop table Leisure_Yacht_movement

CREATE TABLE Whele_Watching_Mirissa
(
ID int IDENTITY(1,1),
Boat_Name varchar(100),
Local_P int,
Foreign_P int,
Crew int,
Total_passengers int,
Out_Time varchar(100),
R_Date Date,
);

-- drop table Whele_Watching_Mirissa

CREATE TABLE Whele_Watching_Kalpitiya
(
ID int IDENTITY(1,1),
Boat_Name varchar(100),
Local_P int,
Foreign_P int,
Crew int,
Total_passengers int,
Out_Time varchar(100),
R_Date Date,
);

-- drop table Whele_Watching_Kalpitiya


CREATE TABLE Whele_Watching_Duty
(
ID int IDENTITY(1,1),
Location varchar(50),
SS int,
JS int,
WS int,
Police int,
WL int, 
Total_Duty int,
R_Date Date,
);

-- drop table Whele_Watching_Duty


CREATE TABLE Drone_Operation
(
ID int IDENTITY(1,1),
Region varchar(20),
R_Date Date,
F_From varchar(20),
F_To varchar(20),
Location varchar(200),
Remarks varchar(400),
);

-- drop table Drone_Operation

CREATE TABLE Distress_SAR
(
ID int IDENTITY(1,1),
Vessel_Name varchar(40),
Reported_Incident varchar(20),
Reported_Date Date,
Remarks varchar(1500),
R_Date Date,
);

-- drop table Distress_SAR

CREATE TABLE Suspicious_Arrested_Boat
(
ID int IDENTITY(1,1),
Region varchar(20),
Vessel_Name varchar(40),
Vessel_Number varchar(30) PRIMARY KEY,
Arrested_Date Date,
Remarks varchar(1500),
R_Date Date,
);

-- drop table Suspicious_Arrested_Boat


CREATE TABLE Long_Distance_Vehicle_Movement
(
ID int IDENTITY(1,1),
Vehicle_Number varchar(15),
DTG varchar(25),
Remarks varchar(1500),
R_Date Date,
);

-- drop table Long_Distance_Vehicle_Movement

CREATE TABLE Weather_forecast
(
ID int IDENTITY(1,1),
Rain varchar(3500),
Wind varchar(3500),
Sea varchar(3500),
R_Date Date,
);

-- drop table Weather_forecast


CREATE TABLE Local_Traning_Course
(
	ID int IDENTITY(1,1),
	Course_Name	CHAR(500) PRIMARY KEY,
	Course_Type CHAR(100)
);

INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Combined Training and administrative Conference','COMMAN');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Multi skill training programme','COMMAN');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Capacity building exersice operation ‘Dise Rela’','COMMAN');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('First Bilateral political consulations between sri lanka and France','COMMAN');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Incident Command System (ICS) Training Programme-(USFS)','COMMAN');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Simulated Trial Training Programme','COMMAN');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Narcotics Training Course - Emerging Trends In Illicit Synthetic Drugs','COMMAN');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Basic Office Application Course','COMMAN');


INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Guidance on the Control of the Spread Dengue Diseas in Sri Lanka','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Maritime chemical and biological security framework development workshop','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Shark fin identification programme','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Stakeholder Workshop for the Implementation of the National Nuclear or Radiological Emergency Management Plan (EMP)','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Workshop on comparative study of the implementation of UNCLOS in Sri lanka','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Invitation to the Round Table Forum (wild life )','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('The workshop on risk ‘intergraded flood risk management’','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Maritime Disaster Prevention and Oil Spill Response Course','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Advance oil spill incident management training programme','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Drone operator training programme','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Maritime environment protection authority (MEPA)','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Regional IORIS SOP course','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Maritime disaster prevention & oil spill response course','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Adoption Of A Strategic Environmental Appraisal Approach To Marine Spatial Planning','Maritime Environment Protection');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('Basic Oil Spill Management Training Programme','Maritime Environment Protection');

INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
INSERT INTO Local_Traning_Course (Course_Name,Course_Type) VALUES ('','Maritime Law Enforcement');
-- drop table Local_Traning_Course

CREATE TABLE Ongoing_Training
(
ID int IDENTITY(1,1),
Course_Name varchar(500),
Venue varchar(100),
Remarks varchar(100),
Commence_date Date,Terminate_Date Date,
R_Date Date,
);

-- drop table Ongoing_Training

CREATE TABLE Arrested_Location
(
	ID int IDENTITY(1,1),
	Regional_Director	CHAR(10),
	Location CHAR(100)
);
-- drop table Arrested_Location
INSERT INTO Arrested_Location (Regional_Director,Location) VALUES ('RDWR','Dikowita');
INSERT INTO Arrested_Location (Regional_Director,Location) VALUES ('RDWR','Beruwa');
INSERT INTO Arrested_Location (Regional_Director,Location) VALUES ('RDSR','Galle');
INSERT INTO Arrested_Location (Regional_Director,Location) VALUES ('RDSR','Mirissa');
INSERT INTO Arrested_Location (Regional_Director,Location) VALUES ('RDSR','Suduwella');
INSERT INTO Arrested_Location (Regional_Director,Location) VALUES ('RDSR','Dondra');
INSERT INTO Arrested_Location (Regional_Director,Location) VALUES ('RDER','Valachchenai');
INSERT INTO Arrested_Location (Regional_Director,Location) VALUES ('RDNR','Milady');


CREATE TABLE Fishing_Vessels_IN_Custody
(
	ID int IDENTITY(1,1),
	Regional_Director	varchar(10),
	Location varchar(20),	
	Vessel_Number varchar(30),
	Vessel_Name varchar(50),
	Vessel_Type varchar(20),
	Arrested_Date date,
	Remarks varchar(max),
	Released_Date date
);
-- drop table Fishing_Vessels_IN_Custody

CREATE TABLE Court_Details
(
	ID int IDENTITY(1,1),
	Court_Number	varchar(20) PRIMARY KEY,
	Remarks varchar(8000),	
	person_involved varchar(1000),
	Court varchar(50),
	Court_Date date,
	Case_Closed_On date,
);
-- drop table Court_Details

CREATE TABLE CG
(
    ID INT IDENTITY(1,1) PRIMARY KEY,  -- Primary key for unique rows
    SignalDate DATE NOT NULL,           -- Date of document (can repeat)
    DTG VARCHAR(800) NULL,              -- Optional DTG/description
    PdfPath VARCHAR(300) NOT NULL       -- Path to PDF
);
--drop table CG

CREATE TABLE DG_Memo
(
    ID INT IDENTITY(1,1) PRIMARY KEY,  -- Primary key for unique rows
    MemoDate DATE NOT NULL,           -- Date of document (can repeat)
    Memo_Description NVARCHAR(800) NULL,              -- Optional DTG/description
    PdfPath VARCHAR(300) NOT NULL       -- Path to PDF
);
--drop table DG_Memo


CREATE TABLE AdminMeeting
(
    ID INT IDENTITY(1,1) PRIMARY KEY,  -- Primary key for unique rows
    AdminDate DATE NOT NULL,           -- Date of document (can repeat)
    Admin_Minute_Description NVARCHAR(4000) NULL,              -- Optional DTG/description
    PdfPath VARCHAR(300) NOT NULL       -- Path to PDF
);
--drop table AdminMeeting



USE [CG_Dashboard]
GO

-- First, check if table exists and backup data if needed
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[IN_OUT]') AND type in (N'U'))
BEGIN
    -- Create a backup of existing data
    SELECT * INTO [dbo].[IN_OUT_BACKUP_20260424] FROM [dbo].[IN_OUT];
    
    -- Drop the existing table
    DROP TABLE [dbo].[IN_OUT];
END
GO

-- Create new table with separate columns for Navy and SLCG
CREATE TABLE [dbo].[IN_OUT](
    [RID] [int] IDENTITY(1,1) NOT NULL,
    [NIC_Number] [varchar](100) NULL,
    [NAME_initial] [varchar](100) NULL,
    [SurName] [varchar](100) NULL,
    [Other_Name] [varchar](100) NULL,
    [Rank_Rate] [varchar](100) NULL,
    [Navy_Official_Number] [varchar](100) NULL,
    [SLCG_ID_Type] [varchar](100) NULL,
    [SLCG_Number] [varchar](100) NULL,
    [REASON] [varchar](100) NULL,
    [STATION] [varchar](100) NULL,
    [BASE] [varchar](100) NULL,
    [IN_OUT] [varchar](100) NULL,
    [IN_Out_Date] DATE NULL,
    [IN_OUT_TIME] TIME NULL,
    [REMARKS] [varchar](200) NULL,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [CreatedBy] [varchar](100) NULL,
    CONSTRAINT [PK_IN_OUT] PRIMARY KEY CLUSTERED ([RID] ASC)
) ON [PRIMARY]
GO

-- Create indexes for better performance
CREATE NONCLUSTERED INDEX [IX_IN_OUT_NIC_Number] ON [dbo].[IN_OUT] ([NIC_Number]);
CREATE NONCLUSTERED INDEX [IX_IN_OUT_Navy_Official_Number] ON [dbo].[IN_OUT] ([Navy_Official_Number]);
CREATE NONCLUSTERED INDEX [IX_IN_OUT_SLCG_Number] ON [dbo].[IN_OUT] ([SLCG_Number]);
CREATE NONCLUSTERED INDEX [IX_IN_OUT_CreatedBy] ON [dbo].[IN_OUT] ([CreatedBy]);
CREATE NONCLUSTERED INDEX [IX_IN_OUT_IN_Out_Date] ON [dbo].[IN_OUT] ([IN_Out_Date]);
CREATE NONCLUSTERED INDEX [IX_IN_OUT_IN_OUT] ON [dbo].[IN_OUT] ([IN_OUT]);
GO

-- Create view for last record
CREATE VIEW [dbo].[VW_Last_IN_OUT_Record]
AS
SELECT TOP 1 
    RID,
    NIC_Number,
    NAME_initial,
    SurName,
    Other_Name,
    Rank_Rate,
    Navy_Official_Number,
    SLCG_ID_Type,
    SLCG_Number,
    REASON,
    STATION,
    BASE,
    IN_OUT,
    IN_Out_Date,
    IN_OUT_TIME,
    REMARKS,
    FORMAT(IN_Out_Date, 'yyyy-MM-dd') AS Formatted_Date,
    FORMAT(CAST(IN_OUT_TIME AS DATETIME), 'hh:mm:ss tt') AS Formatted_Time,
    CreatedDate,
    CreatedBy
FROM IN_OUT 
ORDER BY RID DESC
GO


USE [CG_Dashboard]
GO

/****** Object:  Table [dbo].[Course]    Script Date: 4/25/2026 9:29:46 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[Course_Register](
	[Course_ID] [int] IDENTITY(1,1) NOT NULL,
	[Course_NAME] [varchar](100) NULL,
	[Course_Type] [varchar](30) NULL,
	[Duration_From] [date] NULL,
	[Duration_To] [date] NULL,
	[Course_Location] [varchar](100) NULL
) ON [PRIMARY]

GO

--drop table [Course_Register]


SET ANSI_PADDING OFF
GO

----

USE [CG_Dashboard]
GO

/****** Object:  Table [dbo].[Conference]    Script Date: 4/25/2026 10:20:52 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[Conference](
	[Conference] [int] IDENTITY(1,1) NOT NULL,
	[Conference_NAME] [varchar](100) NULL,
	[Conference_Type] [varchar](30) NULL,
	[Duration_From] [date] NULL,
	[Duration_To] [date] NULL,
	[Conference_Location] [varchar](100) NULL
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO
ALTER TABLE [dbo].[Conference] ADD [Details] NVARCHAR(MAX) NULL
GO


USE [CG_Dashboard]
GO

-- Drop existing table if exists (WARNING: This will delete all data)
-- DROP TABLE IF EXISTS [dbo].[Course_Enrollment]

-- Create Enrollment Table
CREATE TABLE [dbo].[Course_Enrollment](
	[Enrollment_ID] [int] IDENTITY(1,1) NOT NULL,
	[Course_ID] [int] NOT NULL,
	[Course_NAME] [varchar](100) NULL,
	[Course_Type] [varchar](30) NULL,
	[Duration_From] [date] NULL,
	[Duration_To] [date] NULL,
	[Course_Location] [varchar](100) NULL,
	[Course_Duration_Days] [int] NULL,
	[OFFICIAL_NO_Navy] [varchar](30) NULL,
	[NATIONAL_ID] [varchar](30) NULL,
	[SLCG_ID_TYPE] [varchar](10) NULL,
	[OCGN_SLCG_number] [varchar](30) NULL,
	[NAME_initial] [varchar](10) NULL,
	[NAME_surname] [varchar](30) NULL,
	[FULL_NAME] [varchar](800) NULL,
	[RANK_RATE] [varchar](50) NULL,
	[BASE] [varchar](50) NULL,
	[Station] [varchar](50) NULL,
	[DATE_OF_ENLISTMENT] [date] NULL,
	[DATE_OF_JOIN_SLCG] [date] NULL,
	[Seniority_Date] [date] NULL,
	[Enrollment_Date] [datetime] DEFAULT GETDATE(),
	[Status] [varchar](20) DEFAULT 'Enrolled',
	[Remarks] [varchar](500) NULL,
	[Created_By] [varchar](50) NULL,
	[Created_By_Name] [varchar](100) NULL,
	[Cancel_Reason] [varchar](500) NULL,
	[Cancelled_By] [varchar](50) NULL,
	[Cancelled_Date] [datetime] NULL,
	CONSTRAINT [PK_Course_Enrollment] PRIMARY KEY CLUSTERED ([Enrollment_ID] ASC)
) ON [PRIMARY]
GO

-- Create indexes
CREATE INDEX IX_Course_Enrollment_CourseID ON [dbo].[Course_Enrollment]([Course_ID])
CREATE INDEX IX_Course_Enrollment_OfficialNo ON [dbo].[Course_Enrollment]([OFFICIAL_NO_Navy])
CREATE INDEX IX_Course_Enrollment_Status ON [dbo].[Course_Enrollment]([Status])
GO

USE [CG_Dashboard]
GO

-- Create Conference Enrollment Table
CREATE TABLE [dbo].[Conference_Enrollment](
	[Enrollment_ID] [int] IDENTITY(1,1) NOT NULL,
	[Conference_ID] [int] NOT NULL,
	[Conference_NAME] [varchar](100) NULL,
	[Conference_Type] [varchar](30) NULL,
	[Duration_From] [date] NULL,
	[Duration_To] [date] NULL,
	[Conference_Location] [varchar](100) NULL,
	[Conference_Duration_Days] [int] NULL,
	[OFFICIAL_NO_Navy] [varchar](30) NULL,
	[NATIONAL_ID] [varchar](30) NULL,
	[SLCG_ID_TYPE] [varchar](10) NULL,
	[OCGN_SLCG_number] [varchar](30) NULL,
	[NAME_initial] [varchar](10) NULL,
	[NAME_surname] [varchar](30) NULL,
	[FULL_NAME] [varchar](800) NULL,
	[RANK_RATE] [varchar](50) NULL,
	[BASE] [varchar](50) NULL,
	[Station] [varchar](50) NULL,
	[DATE_OF_ENLISTMENT] [date] NULL,
	[DATE_OF_JOIN_SLCG] [date] NULL,
	[Seniority_Date] [date] NULL,
	[Enrollment_Date] [datetime] DEFAULT GETDATE(),
	[Status] [varchar](20) DEFAULT 'Enrolled',
	[Remarks] [varchar](500) NULL,
	[Created_By] [varchar](50) NULL,
	[Created_By_Name] [varchar](100) NULL,
	[Cancel_Reason] [varchar](500) NULL,
	[Cancelled_By] [varchar](50) NULL,
	[Cancelled_Date] [datetime] NULL,
	CONSTRAINT [PK_Conference_Enrollment] PRIMARY KEY CLUSTERED ([Enrollment_ID] ASC)
) ON [PRIMARY]
GO

-- Create indexes
CREATE INDEX IX_Conference_Enrollment_ConferenceID ON [dbo].[Conference_Enrollment]([Conference_ID])
CREATE INDEX IX_Conference_Enrollment_OfficialNo ON [dbo].[Conference_Enrollment]([OFFICIAL_NO_Navy])
CREATE INDEX IX_Conference_Enrollment_Status ON [dbo].[Conference_Enrollment]([Status])
GO



--....... personal details from users CGDASHBORD


-- Create the table with all columns including CertifiedOfficerID
CREATE TABLE [dbo].[PersonnelDetails](
    [Record_ID] [varchar](20) NOT NULL,
    [PersonType] [nvarchar](50) NULL,
    [OfficialNo] [nvarchar](50) NULL,
    [SurnameInitials] [nvarchar](100) NULL,
    [FullName] [nvarchar](200) NULL,
    [RankRate] [nvarchar](50) NULL,
    [ForceType] [nvarchar](50) NULL,
    [Intake] [nvarchar](50) NULL,
    [Branch] [nvarchar](100) NULL,
    [Specialization] [nvarchar](100) NULL,
    [DateEnlistment] [date] NULL,
    [DateJoiningSLCG] [date] NULL,
    [ShipEstablishment] [nvarchar](100) NULL,
    [SubStation] [nvarchar](100) NULL,
    [DOB] [date] NULL,
    [Gender] [nvarchar](10) NULL,
    [Religion] [nvarchar](50) NULL,
    [Race] [nvarchar](50) NULL,
    [NIC] [nvarchar](20) NULL,
    [Height] [nvarchar](10) NULL,
    [BloodGroup] [nvarchar](5) NULL,
    [PermAddress] [nvarchar](500) NULL,
    [PresAddress] [nvarchar](500) NULL,
    [Province] [nvarchar](100) NULL,
    [District] [nvarchar](100) NULL,
    [Electorate] [nvarchar](100) NULL,
    [GADivision] [nvarchar](100) NULL,
    [GSDivision] [nvarchar](100) NULL,
    [PoliceStation] [nvarchar](100) NULL,
    [Mobile] [nvarchar](20) NULL,
    [PermPhone] [nvarchar](20) NULL,
    [VaccineType] [nvarchar](50) NULL,
    [FirstDose] [date] NULL,
    [SecondDose] [date] NULL,
    [Booster1] [date] NULL,
    [Booster2] [date] NULL,
    [CovidPositive] [bit] NULL,
    [MaritalStatus] [nvarchar](20) NULL,
    [MarriageDate] [date] NULL,
    [NOKName] [nvarchar](200) NULL,
    [NOKRelationship] [nvarchar](50) NULL,
    [NOKAddress] [nvarchar](500) NULL,
    [SubmissionDate] [datetime] NULL,
    [IsDraft] [bit] NULL,
    [Recommendations] [nvarchar](max) NULL,
    [ReviewDate] [datetime] NULL,
    [CertifiedOfficerID] [varchar](50) NULL,
 CONSTRAINT [PK_PersonnelDetails] PRIMARY KEY CLUSTERED ([Record_ID] ASC)
)
GO
--drop table [PersonnelDetails]


--identity card system 

drop table [CG_IdentityCard]
drop table [CG_AuthorizationWorkflow]

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[INBOX]') AND name = 'FormID')
BEGIN
    ALTER TABLE [dbo].[INBOX] ADD [FormID] [int] NULL
END
GO

-- Create the identity card table if not exists
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CG_IdentityCard]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CG_IdentityCard](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [MSG_RefID] [varchar](50) NULL,
        [Surname] [varchar](100) NULL,
        [OtherNames] [varchar](200) NULL,
        [RankRate] [varchar](50) NULL,
        [OfficialNumber] [varchar](30) NULL,
        [Height] [varchar](20) NULL,
        [ColorOfEyes] [varchar](20) NULL,
        [ColorOfHair] [varchar](20) NULL,
        [DateOfBirth] [date] NULL,
        [NavalIdentityCardNo] [varchar](50) NULL,
        [BloodGroup] [varchar](10) NULL,
        [IdentificationMark] [varchar](200) NULL,
        [NationalIdentityCardNo] [varchar](30) NULL,
        [OldIdentityCardNo] [varchar](50) NULL,
        [ReasonForApplying] [varchar](500) NULL,
        [RecommendationOnIssue] [varchar](100) NULL,
        [ReasonForPayment] [varchar](500) NULL,
        [ShipEstablishment] [varchar](200) NULL,
        [DivisionalOfficerID] [varchar](50) NULL,
        [DivisionalOfficerSignature] [varchar](200) NULL,
        [DivisionalOfficerDate] [date] NULL,
        [CommandingOfficerID] [varchar](50) NULL,
        [CommandingOfficerRecommendation] [varchar](500) NULL,
        [CommandingOfficerDate] [date] NULL,
        [CommandingOfficerStatus] [varchar](20) NULL,
        [DirectorApproval] [varchar](20) NULL,
        [DirectorSignature] [varchar](200) NULL,
        [DirectorDate] [date] NULL,
        [NewIdentityCardIssueDate] [date] NULL,
        [NewIdentityCardValidTill] [date] NULL,
        [CG204ACardNumber] [varchar](50) NULL,
        [AnyOtherInfo] [varchar](500) NULL,
        [CreatedDate] [datetime] NULL,
        [LastUpdatedDate] [datetime] NULL,
        [CurrentStage] [varchar](20) NULL,
		
		[PersonPhoto] [varbinary](MAX) NULL,
		[PersonSignature] [varbinary](MAX) NULL,
		[IssuerSignature] [varbinary](MAX) NULL,
		[QRCode] [varbinary](MAX) NULL,
		[QRCodeText] [varchar](200) NULL,
        CONSTRAINT [PK_CG_IdentityCard] PRIMARY KEY CLUSTERED ([ID] ASC)
    ) ON [PRIMARY]
END
GO

--drop table [CG_IdentityCard]

-- Create workflow table if not exists
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CG_AuthorizationWorkflow]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CG_AuthorizationWorkflow](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [MSG_RefID] [varchar](50) NULL,
        [FormID] [int] NULL,
        [FromOfficerID] [varchar](50) NULL,
        [ToOfficerID] [varchar](50) NULL,
        [ActionType] [varchar](20) NULL,
        [ActionDate] [datetime] NULL,
        [Status] [varchar](20) NULL,
        [Comments] [varchar](500) NULL,
        CONSTRAINT [PK_CG_AuthorizationWorkflow] PRIMARY KEY CLUSTERED ([ID] ASC)
    ) ON [PRIMARY]
END
GO

--drop table [CG_AuthorizationWorkflow]

USE [CG_Dashboard]
GO

IF OBJECT_ID('sp_UpdateIdentityCardApproval', 'P') IS NOT NULL
    DROP PROCEDURE sp_UpdateIdentityCardApproval
GO

CREATE PROCEDURE [dbo].[sp_UpdateIdentityCardApproval]
    @FormID INT,
    @IssueDate DATE,
    @ValidTill DATE,
    @CG204A VARCHAR(50),
    @OtherInfo VARCHAR(500),
    @Approval VARCHAR(20),
    @Date DATETIME,
    @Stage VARCHAR(20),
    @PersonPhoto VARBINARY(MAX),
    @PersonSignature VARBINARY(MAX),
    @IssuerSignature VARBINARY(MAX),
    @QRCode VARBINARY(MAX),
    @QRCodeText VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE CG_IdentityCard SET 
        NewIdentityCardIssueDate = @IssueDate,
        NewIdentityCardValidTill = @ValidTill,
        CG204ACardNumber = @CG204A,
        AnyOtherInfo = @OtherInfo,
        DirectorApproval = @Approval,
        DirectorDate = @Date,
        CurrentStage = @Stage,
        LastUpdatedDate = GETDATE(),
        PersonPhoto = @PersonPhoto,
        PersonSignature = @PersonSignature,
        IssuerSignature = @IssuerSignature,
        QRCode = @QRCode,
        QRCodeText = @QRCodeText
    WHERE ID = @FormID
    
    SELECT @@ROWCOUNT AS RowsAffected
END
GO