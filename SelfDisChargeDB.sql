--T-SQL
use master
go

if exists(select*from sysdatabases where name='SelfDisChargeDB')
drop database SelfDisChargeDB
go

create database SelfDisChargeDB
on primary
(
	name='SelfDisChargeDB_data',
	filename='D:\SQL\SQL Location\SelfDisChargeDB_data.mdf',
	size=10MB,
	filegrowth=5MB
)
log on
(
	name='SelfDisChargeDB_log',
	filename='D:\SQL\SQL Location\SelfDisChargeDB_log.ldf',
	size=10MB,
	filegrowth=5MB
)
go
