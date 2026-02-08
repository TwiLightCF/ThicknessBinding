
--创建数据表
use SelfDisChargeDB
go

if exists(select*from sysobjects where name='VDataTable')
drop table VDataTable
go

create table VDataTable
(
	sid int primary key identity, 
	DateTime datetime ,
	cellBarCode varchar(50),
	V varchar(50)
);
go