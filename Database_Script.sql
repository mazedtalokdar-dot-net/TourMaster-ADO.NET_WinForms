Create Database Projectdb
go
Use Projectdb
go
create table TouristCatagory
(
	Id int primary key identity,
	CatagoryName nvarchar(50) not null
)
go
CREATE TABLE tourist
(
	TouristId INT IDENTITY PRIMARY KEY,
	TouristName NVARCHAR(40) NOT NULL,
	DateOfBirth DATE NOT NULL,
	InsideDhaka BIT,
	Picture NVARCHAR(50),
	Photo varbinary(max) not null,
	CatagoryId int references TouristCatagory(id)
)
GO
SELECT * FROM tourist
go
CREATE TABLE spot
(
	SpotId INT IDENTITY PRIMARY KEY,
	SpotName NVARCHAR(40) NOT NUll,
	StartingDate DATE NOT NULL,
	EndingDate DATE NOT NULL,
	TourFee MONEY NOT NULL,
	TouristID INT REFERENCES tourist(TouristId)
)
GO

GO
SELECT SCOPE_IDENTITY()
GO
SELECT * FROM spot
GO

GO

GO

CREATE TABLE GuideType
(
	id INT PRIMARY KEY IDENTITY,
	Type VARCHAR(20) NOT NULL
)
GO
CREATE TABLE locations
(
	id INT PRIMARY KEY IDENTITY,
	locationName VARCHAR(20)
)
GO	
CREATE TABLE TourGuide
(
	GuideId INT IDENTITY(1,1) PRIMARY KEY,
	Name VARCHAR(20) NOT NULL,
	locationId INT NOT NULL REFERENCES locations(id),
	TypeId INT NOT NULL REFERENCES GuideType(id),
	gender VARCHAR(10) NOT NULL
)
GO
--SP
CREATE PROC spTourGuide
(
	@GuideId INT=NULL,
	@Name VARCHAR(20)=NULL,
	@locationId INT=NULL,
	@TypeId INT=NULL,
	@gender VARCHAR(6)=NULL,
	@actionType VARCHAR(25)
)
AS
BEGIN
	IF @actionType='SaveData'
		BEGIN
			IF NOT EXISTS (SELECT * FROM TourGuide WHERE GuideId=@GuideId)
			BEGIN
				INSERT INTO TourGuide(name,locationId,TypeId,gender)
				VALUES(@name,@locationId,@TypeId,@gender)
			END
			ELSE
			BEGIN
				UPDATE TourGuide SET name=@name,locationId=@locationId,TypeId=@TypeId,gender=@gender
				WHERE GuideId=@GuideId
			END
		END
	IF @actionType='DeleteData'
	BEGIN
		DELETE FROM TourGuide WHERE GuideId=@GuideId
	END
	IF @actionType='FetchData'
	BEGIN
		SELECT t.GuideId,T.name,T.gender,T.locationId,T.TypeId,L.locationName,G.Type FROM TourGuide T
		INNER JOIN locations L ON T.locationId=L.id
		INNER JOIN GuideType G ON T.TypeId=G.id
	END
	IF @actionType='FetchRecord'
	BEGIN
		SELECT t.GuideId,T.name,T.gender,T.locationId,T.TypeId,L.locationName,G.Type FROM TourGuide T
		INNER JOIN locations L ON T.locationId=L.id
		INNER JOIN GuideType G ON T.TypeId=G.id
		WHERE GuideId=@GuideId
	END
END
GO
Select id,locationName from locations
go
select id,Type from GuideType
go

