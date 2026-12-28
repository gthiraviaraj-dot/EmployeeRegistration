using Microsoft.AspNetCore.Http.HttpResults;

Create table EmpMaster(
EmpMasterId int identity Primary key, EmpID int, EmpName varchar(100)
)
Alter table EmployeeSettlement add EmployeeSettlementDays int

select * from EmpMaster;


Create table AttendenceMaster(
AttendenceID int identity(1,1), EmpID int, intime datetime, outtime datetime
)


create table EmployeeSettlement(settilementID int identity(1,1), Empid int, SettlementDate datetime)



Create table Student_Totalmark( student varchar(10) , totalmark int )

insert into Student_Totalmark(student, totalmark) values ('A', 450), ('B', 420), ('C', 460), ('D', 350 )





Create table Students( YearId int, Student Varchar(100), Subject varchar(100), Mark int )
insert into Students  (YearId , Student, Subject, Mark  ) 
VALUES (1, 'A', 'Physics', 90),
(1, 'A', 'English', 80),
(3, 'B', 'Subject 1', 80),
(3, 'B', 'Subject 2', 50),
(3, 'B', 'Subject 3', 78),
(1, 'C', 'OOPS', 60),
(1, 'C', 'Physics', 80),
(1, 'C', 'English', 0),
(3, 'D', 'Subject 1', 90),
(3, 'D', 'Subject 2', 70),
(3, 'D', 'Subject 3', 65)


SELECT * FROM Students

CREATE TABLE YEARS (YearId int, Years Varchar(10))

insert into YEARS (YearId , Years ) values (1, 'First'), (2, 'Secound'), (3, 'Third'), (1, 'First')


Select y.Years,
  s.YearId ,
sum(Mark) as tm from YEARS Y
Left join Students s on  s.YearId = Y.YearId
group by y.Years, s.YearId
order by y.Years


Select y.Years,
  student,
Avg(Mark) as tm from YEARS Y
Left join Students s on  s.YearId = Y.YearId
group by y.Years, student
order by y.Years


Select y.Years,
 count(student) ,
count(Subject) as tm from YEARS Y
Left join Students s on  s.YearId = Y.YearId
group by y.Years
order by y.Years








