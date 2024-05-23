if OBJECT_ID('TB_T_ORDER_ASSIGNMENT') is not null return
CREATE TABLE TB_T_ORDER_ASSIGNMENT
(
   RTEGRPCD       varchar(4),
   RUNSEQ         int,
   RTEDATE        datetime,
   RCVCOMPDOCKCD  varchar(10),
   SUPPCD         varchar(15),
   SUPPPLANTCD    varchar(10),
   SUPPDOCKCD     varchar(10),
   DHNDSTRTIME2   datetime,
   DHNDENDTIME2   datetime,
   UNLOADSTRDATE  datetime,
   UNLOADSTRTIME  datetime,
   UNLOADENDDATE  datetime,
   UNLOADENDTIME  datetime,
   DORDDATE       datetime,
   ORDDATE        datetime,
   ORDSEQ         int,
   PLANE          int,
   CREATED_BY     varchar(20),
   CREATED_DT     datetime,
   CHANGED_BY     varchar(20),
   CHANGED_DT     datetime,
   TL_TYPE        varchar(2),
   PROCESS_ID     bigint      ,
   SEQ_NO         int        ,
   ERR_FLAG       BIT CONSTRAINT DF_T_OA_ERR_FLAG DEFAULT(0)
);

CREATE INDEX IX_T_ORDER_ASSIGNMENT  ON TB_T_ORDER_ASSIGNMENT(process_id, seq_no);

