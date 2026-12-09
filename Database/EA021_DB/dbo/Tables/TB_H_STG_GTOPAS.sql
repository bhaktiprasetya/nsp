CREATE TABLE [dbo].[TB_H_STG_GTOPAS] (
    [PERIOD]                    VARCHAR (6)    NOT NULL,
    [ACTION]                    VARCHAR (10)   NOT NULL,
    [DEPOT_CODE]                VARCHAR (4)    NULL,
    [P_NO]                      VARCHAR (15)   NOT NULL,
    [DESTINATION_CODE]          VARCHAR (7)    NOT NULL,
    [MAKER_CODE]                VARCHAR (4)    NULL,
    [DOMESTIC_OVERSEAS]         VARCHAR (4)    NULL,
    [TOPAS_ORDER_TYPE]          VARCHAR (4)    NULL,
    [ORDER_TRANSPORTATION_CODE] NUMERIC (18,0) NULL,
    [SOURCE]                    VARCHAR (20)   NULL,
    [SYNC_STATUS]               VARCHAR (1)    NULL,
    [SYNC_DT]                   DATETIME       NULL,
    [CREATED_BY]                VARCHAR (20)   NOT NULL,
    [CREATED_DT]                DATETIME       NOT NULL,
    [CHANGED_BY]                VARCHAR (20)   NULL,
    [CHANGED_DT]                DATETIME       NULL,
    CONSTRAINT [TB_H_STG_GTOPAS_PK] PRIMARY KEY CLUSTERED
    (
        [PERIOD], [ACTION], [P_NO], [DESTINATION_CODE]
    )
);
