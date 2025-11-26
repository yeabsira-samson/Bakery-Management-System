create database Sarah_short_cake
use Sarah_short_cake

create table Customer(
Customer_Id int identity(1,1)primary key ,
First_Name varchar(50) not null,
Last_Name varchar(50) not null,
Email varchar(50) not null unique check(Email LIKE '_%@_%._%' AND LEN(Email) >= 6),
Phone_Number varchar(10) not null unique check( LEN(Phone_Number) = 10 AND Phone_Number NOT LIKE '%[^0-9]%')
)

create table orders (
Order_Id int identity(1,1) primary key,
Customer_Id int,
Foreign key (Customer_Id) References Customer(Customer_Id),
Delivery_Address varchar(50),
Order_Date date not null,
PickUp_date date not null,
PickUp_Option varchar(15) not null,
)

create table sales_order_detail(
Sales_order_detail_id int identity(1,1) primary key,
Order_Id int,
Foreign key (Order_Id) References orders(Order_Id),
Flavor_of_cake varchar(50) not null,
Cake_Color varchar(50) not null,
Flavor_of_icing varchar(50) not null,
Icing_color varchar(50) not null,
Decoration varchar(50) not null,
Quantity int not null,
 unit_price money  not null
)



create table Supplier(
Supplier_id int identity(1,1) primary key,
Supplier_Name varchar(50) not null,
Type_of_supplier varchar(50) not null,
Email varchar(50) not null unique check(Email LIKE '_%@_%._%' AND LEN(Email) >= 6),
Phone_Number varchar(10) not null unique check( LEN(Phone_Number) = 10 AND Phone_Number NOT LIKE '%[^0-9]%'),
Supplied_Amount int not null,
)

create table Ingrident (
Ingrident_Id int identity(1,1) primary key,
Ingrident_Name varchar(50) not null,
Phone_Number varchar(10),
Foreign key (Phone_Number) References Supplier(Phone_Number),
Stock_Quantity int not null,
LastUpdate  date  Default getdate()
)

create table Login_Info(
login_ID int identity(1,1) primary key,
Password varchar(10) not null,
Status varchar(10) not null
)
-- searching customer id 
go
create proc Search
@phone_number varchar(10),
@id int output
as
begin
  
	set @id   = (select Customer_Id 
	          from Customer 
			where @phone_number = Phone_Number)

end
go
-- submiting customer 
go
create proc Submit
@First_Name varchar(50),
@Last_Name varchar(50),
@Email varchar(50), 
@Phone_Number varchar(10)
as
begin
  
	insert into Customer(First_Name,Last_Name,Email,Phone_Number)
	values(@First_Name,@Last_Name,@Email,@Phone_Number)

end
go
-- deleting customer order 
ALTER PROCEDURE Cancle
    @id INT
AS
BEGIN
    -- First, delete from the dependent table
    DELETE FROM sales_order_detail
    WHERE order_id IN (
        SELECT order_id
        FROM orders
        WHERE customer_id = @id
          AND CAST(Order_Date AS DATE) = CAST(GETDATE() AS DATE)
    )

    -- Then delete the order itself
    DELETE FROM orders
    WHERE customer_id = @id
      AND CAST(Order_Date AS DATE) = CAST(GETDATE() AS DATE);
END

-- inserting in order table

CREATE PROCEDURE usp_InsertOrder
    @Customer_Id INT,
    @Delivery_Address VARCHAR(50),
    @Order_Date DATE,
    @PickUp_date DATE,
    @PickUp_Option VARCHAR(15),
    @Order_Id INT OUTPUT
AS
BEGIN
    INSERT INTO orders (Customer_Id, Delivery_Address, Order_Date, PickUp_date, PickUp_Option)
    VALUES (@Customer_Id, @Delivery_Address, @Order_Date, @PickUp_date, @PickUp_Option)

    SET @Order_Id = SCOPE_IDENTITY()
END
go
--insert on salary order detail
go
alter PROCEDURE usp_InsertSalesOrderDetail
    @order_id int,
    @Flavor_of_cake VARCHAR(50),
	@Cake_Color VARCHAR(50),
    @Flavor_of_icing VARCHAR(50),
    @Icing_color VARCHAR(50),
    @Decoration VARCHAR(50),
    @Quantity INT,
    @unit_price MONEY
AS
BEGIN
    INSERT INTO sales_order_detail (Order_Id, Flavor_of_cake,Cake_Color ,Flavor_of_icing, Icing_color, Decoration, Quantity, unit_price)
    VALUES (@order_id, @Flavor_of_cake,@Cake_Color ,@Flavor_of_icing, @Icing_color, @Decoration, @Quantity, @unit_price)
END
go

-- generating order report 

go 
create proc Daliy_report
as
begin
  select * from sales_order_detail
end 
go
-- generating delivery report 
go
create proc Delivery_Report
as
begin
  select *
    from sales_order_detail sod
	join orders o
	on sod.Order_Id = o.Order_Id
	where o.PickUp_Option = 'Delivery'
end
go

-- checking if order is made 
GO
ALTER PROCEDURE Order_Check
AS
BEGIN
    SELECT c.First_Name, c.Last_Name, o.Delivery_Address, o.Pickup_date
    FROM orders o
    INNER JOIN Customer c 
    ON c.Customer_Id = o.Customer_Id;
END
GO

select * from Ingrident

-- checking if we have ingrident in stock 

GO
ALTER PROCEDURE Ingrident_Check
AS
BEGIN
   
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    DECLARE @LastUpdate DATE;

    SELECT @LastUpdate = LastUpdate FROM Ingrident;

    IF @LastUpdate < @Today
    BEGIN
        -- Reduce stock quantity by 1 (minimum to 0)
        UPDATE Ingrident
        SET Stock_Quantity = CASE 
                                WHEN Stock_Quantity > 0 THEN Stock_Quantity - 1 
                                ELSE 0 
                             END;

        -- Update the log table
        UPDATE Ingrident
        SET LastUpdate = @Today;
    END

    -- Show the stock
    SELECT Ingrident_Name, Stock_Quantity
    FROM Ingrident;
END
GO

ALTER TABLE Ingrident
ADD LastUpdate GETData()  NOT NULL

select * from Customer
select * from orders
select * from sales_order_detail
select * from Ingrident
select * from Supplier

drop table customer
drop table orders
drop table sales_order_detail

--Total price 
GO
CREATE PROCEDURE GetCustomerTotalPrice
    @customer_id INT,
    @total MONEY OUTPUT
AS
BEGIN
    SELECT @total = SUM(sod.quantity * sod.unit_price)
    FROM sales_order_detail sod
    INNER JOIN orders o ON sod.Order_Id = o.Order_ID
    WHERE o.customer_id = @customer_id
      AND CAST(o.Order_Date AS DATE) = CAST(GETDATE() AS DATE);
END
GO

INSERT INTO Supplier (Supplier_Name, Type_of_supplier, Email, Phone_Number, Supplied_Amount)
VALUES
('Addis_Flour', 'Flour', 'addisflour@eth.com', '0912345678', 500),
('Sheger_Flour', 'Flour', 'shegerflour@eth.com', '0923456789', 600),
('Lalibela_Flour', 'Flour', 'lalibelaflour@eth.com', '0934567890', 700),
('Selam_Dairy', 'Dairy', 'selamdairy@eth.com', '0945678901', 800),
('Ethio_Milk', 'Dairy', 'ethiomilk@eth.com', '0956789012', 750),
('Debre_Dairy', 'Dairy', 'debredairy@eth.com', '0967890123', 650),
('Gonder_Flour', 'Flour', 'gonderflour@eth.com', '0978901234', 550),
('Walia_Dairy_Farm', 'Dairy', 'waliadairy@eth.com', '0989012345', 700),
('Bahir_Flour', 'Flour', 'bahirflour@eth.com', '0990123456', 400),
('Tena_Dairy PLC', 'Dairy', 'tenadairy@eth.com', '0901234567', 900)

INSERT INTO Ingrident (Ingrident_Name, Phone_Number, Stock_Quantity)
VALUES
('All_Purpose_Flour', '0912345678', 150),
('Whole_Wheat_Flour', '0923456789', 200),
('Barley_Flour', '0934567890', 120),
('Pasteurized_Milk', '0945678901', 180),
('Yogurt', '0956789012', 100),
('Cheese', '0967890123', 140),
('Baking_Flour', '0978901234', 160),
('Fresh_Milk', '0989012345', 130),
('Maize_Flour', '0990123456', 170),
('Butter', '0901234567', 110)
-- add ing
GO
CREATE PROCEDURE Add_ingredient
    @name VARCHAR(50),
    @quantity INT,
    @phone VARCHAR(10)
AS
BEGIN
    -- Check if the ingredient already exists
    IF EXISTS (SELECT 1 FROM Ingrident WHERE Ingrident_Name = @name AND Phone_Number = @phone)
    BEGIN
        -- Update the existing ingredient's quantity
        UPDATE Ingrident
        SET Stock_Quantity = Stock_Quantity + @quantity
        WHERE Ingrident_Name = @name AND Phone_Number = @phone
    END
    ELSE
    BEGIN
        -- Insert a new ingredient
        INSERT INTO Ingrident (Ingrident_Name, Stock_Quantity, Phone_Number)
        VALUES (@name, @quantity, @phone)
    END
END
GO

--login 
go
create proc uspLogin_info
@password varchar(10),
@result int  output
as
begin
  if exists (select  Password
      from Login_Info
       where Password = @password and 
	     Status ='Owner')
		 set @result = 1
   else
     set @result = 2
end 
go
--hide the btn 
go
create proc hide
@val int output
as
begin
if exists (select  Status
      from Login_Info
       where  Status ='Owner')
		 set @val = 1
   else
     set @val = 2
end
go

select * from Login_Info
insert into  Login_Info(Password,Status)
values('ow001','Owner'),
      ('sf001','Staff'),
	  ('sf002','Staff'),
	  ('sf003','Staff')