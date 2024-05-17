IF OBJECT_ID('ea021_db.dbo.TB_R_DRIVER_DATA', 'U') IS NOT NULL RETURN;
CREATE TABLE dbo.TB_R_DRIVER_DATA
(
   id            int identity(1,1),
   DATAID        varchar(1),
   RTEGRPCD      varchar(4),
   RUNSEQ        int,
   RTEDATE       datetime,
   LOGPTCD       varchar(10)   NOT NULL,
   PLANTCD       varchar(15)   NOT NULL,
   DOCKCD        varchar(10),
   DOORCD        varchar(5),
   ARRVDATETIME  datetime,
   DPTDATETIME   datetime,
   LOGPARTNERCD  varchar(3),
   CREATED_BY    varchar(20),
   CREATED_DT    datetime      CONSTRAINT df_r_driver_data_createddt DEFAULT (getdate()),
   CHANGED_BY    varchar(20),
   CHANGED_DT    datetime,
   TL_TYPE       varchar(2),
   CONSTRAINT [PK_TB_R_DRIVER_DATA] PRIMARY KEY CLUSTERED ([Id] ASC)
);
