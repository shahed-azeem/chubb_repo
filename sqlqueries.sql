SELECT TOP (1000) [EmployeeID]
      ,[EmployeeName]
      ,[Department]
      ,[Salary]
      ,[City]
      ,[JoiningDate]
  FROM [EmployeeDB].[dbo].[Employees]

  INSERT INTO Employees
(EmployeeName, Department, Salary, City, JoiningDate)
VALUES
('Priya Reddy', 'HR', 45000, 'Bangalore', '2023-06-10'),
('Arjun Kumar', 'IT', 85000, 'Hyderabad', '2022-03-12'),
('Sneha Patel', 'Finance', 55000, 'Mumbai', '2024-02-20'),
('Vikram Singh', 'Sales', 40000, 'Delhi', '2025-01-10'),
('Neha Gupta', 'IT', 75000, 'Bangalore', '2023-07-15'),
('Amit Verma', 'Finance', 60000, 'Mumbai', '2022-11-25'),
('Sara Ahmed', 'HR', 48000, 'Hyderabad', '2024-08-12'),
('Rohit Das', 'Sales', 52000, 'Delhi', '2023-09-18'),
('Anjali Rao', 'IT', 95000, 'Hyderabad', '2021-05-22');


Select * from Employees
where Department='IT';

select * from employees
where salary>60000 and city='hyderabad'

select * from employees
where department='IT' and city='Hyderabad'

update employees
set Salary=50000,city='Hyderabad'
where employeeid=2

delete from Employees
where EmployeeID=5

select * from employees where city='bangalore'

select * from employees
where salary>50000 

select * from employees where department='IT' and city='Bangalore'