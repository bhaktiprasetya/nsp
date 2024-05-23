IF OBJECT_ID('ea021_db.dbo.TB_R_DRIVER_DATA', 'U') IS NOT NULL RETURN;
CREATE SEQUENCE SEQUENCE_DD_ID AS BIGINT INCREMENT BY 1 MINVALUE 1 MAXVALUE 2147483647 ;

CREATE TABLE dbo.TB_R_DRIVER_DATA
(
   DD_ID         BIGINT        NOT NULL CONSTRAINT DF_DD_ID DEFAULT (NEXT VALUE FOR SEQUENCE_DD_ID), 
   DATAID        varchar(1),
   RTEGRPCD      varchar(4)    NOT NULL,
   RUNSEQ        int           NOT NULL,
   RTEDATE       datetime      NOT NULL, 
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
   CONSTRAINT [PK_TB_R_DRIVER_DATA] PRIMARY KEY ([DD_ID] ASC)
);

CREATE UNIQUE INDEX IX_R_DRIVER_DATA ON TB_R_DRIVER_DATA (RTEGRPCD, RN_SEQ, RTE_DATE, LOGPTCD, PLANT_CD) 