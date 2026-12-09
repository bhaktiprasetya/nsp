CREATE TABLE [dbo].[TB_H_STG_APPOLE_EXPORT] (
    [PERIOD]               VARCHAR (6)   NOT NULL,
    [NSP_PART_NO]           VARCHAR (20)  NOT NULL,
    [DEST_CODE]             VARCHAR (5)   NOT NULL,
    [ACTION]                VARCHAR (10)  NOT NULL,
    [PART_NO]               VARCHAR (15)  NOT NULL,
    [BUYER_PD]              VARCHAR (2)   NOT NULL,
    [ORDER_TYPE]            VARCHAR (2)   NOT NULL,
    [TRANSPORT_CODE]        VARCHAR (4)   NULL,
    [MAX_SHIPPING_BOX_PCS]  NUMERIC (8,0) NULL,
    [SOURCE]                VARCHAR (20)  NULL,
    [SYNC_STATUS]           VARCHAR (1)   NULL,
    [SYNC_DT]               DATETIME      NULL,
    [CREATED_BY]            VARCHAR (20)  NOT NULL,
    [CREATED_DT]            DATETIME      NOT NULL,
    [CHANGED_BY]            VARCHAR (20)  NULL,
    [CHANGED_DT]            DATETIME      NULL,
    CONSTRAINT [TB_H_STG_APPOLE_EXPORT_PK] PRIMARY KEY CLUSTERED
    (
        [PERIOD], [DEST_CODE], [ACTION], [PART_NO], [BUYER_PD], [ORDER_TYPE]
    )
);
