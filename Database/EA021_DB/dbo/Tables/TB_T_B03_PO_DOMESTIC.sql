CREATE TABLE [dbo].[TB_T_B03_PO_DOMESTIC] (
    [DEPOT_CD]             VARCHAR (2)   NOT NULL,
    [SUPPLIER_CD]          VARCHAR (5)   NOT NULL,
    [FACTORY_CD]           VARCHAR (3)   NOT NULL,
    [SUPPLIER_NAME]        VARCHAR (50)  NULL,
    [PO_NO]                VARCHAR (20)  NOT NULL,
    [PO_DT]                DATETIME      NOT NULL,
    [MAKER_CD]             VARCHAR (20)  NOT NULL,
    [PO_TRANSPORTATION_CD] VARCHAR (20)  NULL,
    [ORDER_TYPE]           VARCHAR (1)   NOT NULL,
    [CROSS_DOCK]           VARCHAR (5)   NULL,
    [PO_ITEM_NO]           NUMERIC (18)  NOT NULL,
    [DELIVERY_DT]          DATETIME      NOT NULL,
    [PO_PART_NO]           VARCHAR (15)  NOT NULL,
    [PART_NAME]            VARCHAR (100) NULL,
    [PO_QTY]               NUMERIC (18)  NOT NULL,
    [SUPPLIER_PART_NO]     VARCHAR (100) NULL,
    [SEND_DATA_NSP]        VARCHAR (2)   NULL,
    [CREATED_DT]           DATETIME      NOT NULL,
    [CREATED_BY]           VARCHAR (20)  NOT NULL,
    [UPDATE_DT]            DATETIME      NULL,
    [UPDATE_BY]            VARCHAR (20)  NULL,
    [PURCHASE_UNIT_PRICE]  DECIMAL (18)  NULL,
    [PURCHASE_PRICE]       DECIMAL (18)  NULL,
    [SEND_DT]              DATETIME      NULL,
    [SEND_BY]              VARCHAR (20)  NULL,
    [PROCESS_DT]           DATETIME      NULL,
    [PROCESS_BY]           VARCHAR (20)  NULL,
    [PROCESS_ID]           VARCHAR (8)   NULL,
    CONSTRAINT [TB_T_B03_PO_DOMESTIC_PK] PRIMARY KEY CLUSTERED ([PO_NO] ASC, [PO_ITEM_NO] ASC)
);





