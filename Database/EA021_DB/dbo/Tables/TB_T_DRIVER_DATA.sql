if OBJECT_ID('tb_t_driver_data') is not null return
CREATE TABLE dbo.TB_T_DRIVER_DATA
(
   DATAID        varchar(1),
   RTEGRPCD      varchar(4),
   RUNSEQ        int,
   RTEDATE       datetime,
   LOGPTCD       varchar(10)   ,
   PLANTCD       varchar(15)   ,
   DOCKCD        varchar(10),
   DOORCD        varchar(5),
   ARRVDATETIME  datetime,
   DPTDATETIME   datetime,
   LOGPARTNERCD  varchar(3),
   TL_TYPE       varchar(2),
   PROCESS_ID     bigint      ,
   SEQ_NO         int        ,
   ERR_FLAG        BIT CONSTRAINT DF_T_DD_ERR_FLAG DEFAULT(0),
   CREATED_BY     varchar(20),
   CREATED_DT     datetime,
   CHANGED_BY     varchar(20),
   CHANGED_DT     datetime
);

CREATE INDEX IX_T_DRIVER_DATA ON TB_T_DRIVER_DATA(process_id, seq_no);
