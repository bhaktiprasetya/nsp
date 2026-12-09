CREATE TABLE [dbo].[TB_M_PART_CANDIDATE] (
    [PART_NO]             VARCHAR (15)    NOT NULL,
    [PERIOD]              VARCHAR (6)     NOT NULL,
    -- Derived from PERIOD (YYYYMM) as the first day of that month.
    [EFFECTIVE_START_DATE] DATETIME       NULL,
    -- TODO: screen item description lists 40 characters; source DDL allows 50.
    [PART_NAME]           VARCHAR (50)    NOT NULL,
    [MIN_MAD]             NUMERIC (30,15) NOT NULL,
    [PCS_CASE]            NUMERIC (8,0)   NOT NULL,
    [MAX_CASE_DAY]        NUMERIC (8,0)   NOT NULL,
    -- Screen mapping once calls this TOTAL_PCS_CASE; current XDOCK DDL field is TOTAL_PCS_DAY.
    [TOTAL_PCS_DAY]       NUMERIC (8,0)   NOT NULL,
    [PART_STATUS]         VARCHAR (1)    NULL,
    [SYNC_STATUS]         VARCHAR (1)    NULL,
    [SYNC_DT]             DATETIME       NULL,
    [SYNC_MESSAGE]        VARCHAR (500)  NULL,
    [LAST_SOURCE]         VARCHAR (50)   NULL,
    [LAST_UPLOAD_ID]      NUMERIC (20,0) NULL,
    [CALC_DT]             DATETIME       NULL,
    [CREATED_BY]          VARCHAR (20)   NOT NULL,
    [CREATED_DT]          DATETIME       NOT NULL,
    [CHANGED_BY]          VARCHAR (20)   NULL,
    [CHANGED_DT]          DATETIME       NULL,
    CONSTRAINT [TB_M_PART_CANDIDATE_PK] PRIMARY KEY CLUSTERED ([PART_NO], [PERIOD])
);
