IF OBJECT_ID('ea021_db.dbo.TB_R_DRIVER_DATA', 'U') IS NOT NULL RETURN;

CREATE TABLE [dbo].[TB_R_DRIVER_DATA]
(
    [DATAID] [varchar](1) NULL,
    [RTEGRPCD] [varchar](4) NOT NULL,
    [RUNSEQ] [int] NOT NULL,
    [RTEDATE] [datetime] NOT NULL,
    [LOGPTCD] [varchar](4) NOT NULL,
    [PLANTCD] [varchar](4) NOT NULL,
    [DOCKCD] [varchar](5) NULL,
    [DOORCD] [varchar](5) NULL,
    [ARRVDATETIME] [datetime] NOT NULL,
    [DPTDATETIME] [datetime] NULL,
    [LOGPARTNERCD] [varchar](5) NULL,
    [TL_TYPE] [varchar](2) NOT NULL,
    [CREATED_BY] [varchar](20) NULL,
    [CREATED_DT] [datetime] NULL,
    [CHANGED_BY] [varchar](20) NULL,
    [CHANGED_DT] [datetime] NULL,
    [DD_ID] [bigint] NULL,
    CONSTRAINT [PK_TB_R_DRIVER_DATA] PRIMARY KEY CLUSTERED
    (
        [RTEGRPCD] ASC,
        [RTEDATE] ASC,
        [RUNSEQ] ASC,
        [LOGPTCD] ASC,
        [PLANTCD] ASC,
        [ARRVDATETIME] ASC,
        [TL_TYPE] ASC
    )
);
