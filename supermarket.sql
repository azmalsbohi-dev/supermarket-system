
create database supermarket;
use supermarket;
go


create table Managers(
  ManagerID INT IDENTITY (1, 1) PRIMARY KEY ,
  ManagersName varchar(100) NOT NULL,
  ManagersPhoneNumber int NOT NULL,
  Email varchar(60) unique,
  salary numeric(8,2) check(salary between 100000.00 and 400000.00) ,
  Username varchar(10) unique,
  Password varchar(10) unique
);

insert into Managers (ManagersName,ManagersPhoneNumber,Email,salary,Username,Password)
  values ('Ahmed Ali Ahmed Altaib',6849865,'ahmedjhdjhgjdhb',150000,'admin','admin');



create table Employees(
  EmployeeID INT IDENTITY (1, 1) PRIMARY KEY ,
  EmployeeName varchar(100) NOT NULL,
  EmployeePhoneNumber int NOT NULL,
  Email varchar(60) unique,
  salary numeric(8,2) check(salary between 30000 and 150000) ,
  Username varchar(20) unique,
  Password varchar(20) unique
);

CREATE TABLE Products (
  ProductID INT IDENTITY (1, 1) PRIMARY KEY,
  ProductName varchar(50) NOT NULL,
  Description varchar(255) NOT NULL,
  Quantity int NOT NULL,
  Price float NOT NULL
  );
  
  select * from Employees;


CREATE TABLE Sales (
  SalesID INT IDENTITY (1, 1) PRIMARY KEY,
  SaleDate datetime NOT NULL,
  Qsold int NOT NULL, 
  TotalSaleAmount float NOT NULL,
  ProductID_fk int references Products(ProductID),
  EmployeeID_fk int references Employees(EmployeeID),
  BillID_fk int references Bills(BillID) 

  );
  select * from Sales


  create TABLE salesData
	(
		SaleDate Date,
		QSold int ,
		ProductID int,
		EmployeeID int,
	)

  create procedure CreateBill
  (
	@BillID int out,
	@Total decimal (10, 2)
)
  as
  begin
 
  --Select @BillNumber =
  --MAX(BillID) + 1 From Bills;

  insert into Bills(TotalSaleAmount,BillDate)
  values (@Total,GETDATE());
  set @BillID = SCOPE_IDENTITY();
  Insert into Sales (BillID_fk,SaleDate,Qsold,ProductID_fk,EmployeeID_fk)
  select @BillID,SaleDate,Qsold,ProductID,EmployeeID
  from salesData;
  end;


