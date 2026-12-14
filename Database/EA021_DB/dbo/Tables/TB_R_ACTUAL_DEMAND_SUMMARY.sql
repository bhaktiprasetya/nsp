CREATE TABLE [dbo].[TB_R_ACTUAL_DEMAND_SUMMARY] (
    [GROUPING_BUYER_CD]    VARCHAR (5)     NOT NULL,
    [GROUPING_PD_CD]       VARCHAR (2)     NOT NULL,
    [ORDER_TYPE_GROUP]     VARCHAR (1)     NOT NULL,
    [DEMAND_MONTH_YEAR]    VARCHAR (6)     NOT NULL,
    [PART_NO]              VARCHAR (15)    NOT NULL,
    [MAD]                  NUMERIC (30,15) NULL,
    [DAD]                  NUMERIC (30,15) NULL,
    [N01_QTY]              NUMERIC (9,0)   NULL,
    [N02_QTY]              NUMERIC (9,0)   NULL,
    [N03_QTY]              NUMERIC (9,0)   NULL,
    [N04_QTY]              NUMERIC (9,0)   NULL,
    [N05_QTY]              NUMERIC (9,0)   NULL,
    [N06_QTY]              NUMERIC (9,0)   NULL,
    [NUM_OF_OLD_PART_NO]   NUMERIC (9,0)   NULL,
    [NUM_OF_WORKINGDAY_6M] NUMERIC (9,0)   NULL,
    [EM_MS_FLAG]           VARCHAR (1)     NULL,
    [CREATED_BY]           VARCHAR (20)    NULL,
    [CREATED_DT]           DATETIME        NULL,
    [CHANGED_BY]           VARCHAR (20)    NULL,
    [CHANGED_DT]           DATETIME        NULL,
    CONSTRAINT [TB_R_ACTUAL_DEMAND_SUMMARY_PK] PRIMARY KEY CLUSTERED
    (
        [GROUPING_BUYER_CD], [GROUPING_PD_CD], [ORDER_TYPE_GROUP], [DEMAND_MONTH_YEAR], [PART_NO]
    )
);
