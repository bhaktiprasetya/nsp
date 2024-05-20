if OBJECT_ID('TB_T_ORDER_ASSIGNMENT') is not null return
CREATE TABLE TB_T_ORDER_ASSIGNMENT
(
   RTEGRPCD       varchar(4)   ,
   RUNSEQ         varchar(10)  ,
   RTEDATE        datetime     ,
   RCVCOMPDOCKCD  varchar(10)  ,
   SUPPCD         varchar(15)  ,
   SUPPPLANTCD    varchar(10)  ,
   SUPPDOCKCD     varchar(10),
   DHNDSTRTIME2   datetime,
   DHNDENDTIME2   datetime,
   UNLOADSTRDATE  varchar(12),
   UNLOADSTRTIME  varchar(10),
   UNLOADENDDATE  varchar(12),
   UNLOADENDTIME  varchar(10),
   DORDDATE       datetime,
   ORDDATE        varchar(12) ,
   ORDSEQ         varchar(2)  ,
   PLANE          int,
   CREATED_BY     varchar(20),
   CREATED_DT     datetime,
   CHANGED_BY     varchar(20),
   CHANGED_DT     datetime,
   TL_TYPE        varchar(2),
   PROCESS_ID     bigint      ,
   SEQ_NO         int        ,
   ERR_FLAG        BIT CONSTRAINT DF_T_OA_ERR_FLAG DEFAULT(0)
);

CREATE INDEX IX_T_ORDER_ASSIGNMENT  ON TB_T_ORDER_ASSIGNMENT(process_id, seq_no);

