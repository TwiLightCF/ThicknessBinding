
--创建数据表
use SelfDisChargeDB
go

if exists(select*from sysobjects where name='SelfDisChargeDataTable')
drop table SelfDisChargeDataTable
go

create table SelfDisChargeDataTable
(
	sid int primary key identity, 
	DateTime datetime ,
	V varchar(50),
	R varchar(50),
	RVResult varchar(50),
	selfDischargeValue varchar(50),
    selfDischargeTime varchar(50),
	selfDischargeResult varchar(50),
	serviceId varchar(50),
	taskId varchar(50),
	returnTime varchar(50),
	IsOk varchar(50),
	returnMsg varchar(50),
	flag varchar(50),
	msg varchar(50),
	cellBarCode varchar(50),
	modelCode varchar(50),
	cellType varchar(50),
	barcodeType  varchar(50),
	gradeCode  varchar(50),
	gradeId   varchar(50),
	gradeTime  varchar(50),
	editTime  varchar(50),
	ocv1Value varchar(50),
	ocv2Value  varchar(50),
	ocv3Value varchar(50),
	dcirValue varchar(50),
	capcityValue  varchar(50),
	thicknessValu varchar(50),
	vPlusTcom varchar(50),
	fixCapacity varchar(50),
	selfDisCharge varchar(50),
	preWeight  varchar(50),
	preWeightTime  varchar(50),
	ocv1Time  varchar(50),
	ocv2Time   varchar(50),
	ocv3Time   varchar(50),
	statusTime  varchar(50),
	[status]   varchar(50),
	cellBatch  varchar(50),
	cellBatchDay   varchar(50),
	field2  varchar(50),
	field3 varchar(50),
	cellBatchCode varchar(50),
	thicknessData varchar(50),
)