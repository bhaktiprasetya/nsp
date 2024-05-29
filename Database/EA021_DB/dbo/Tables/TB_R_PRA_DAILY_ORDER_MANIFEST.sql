CREATE TABLE [dbo].[TB_R_PRA_DAILY_ORDER_MANIFEST] (
    [DEPOT_CD]                VARCHAR (2)   NULL,
    [SUPPLIER_CD]             VARCHAR (4)   NOT NULL,
    [SUPPLIER_PLANT]          VARCHAR (1)   NOT NULL,
    [SUB_SUPP_CD]             VARCHAR (4)   NULL,
    [SUB_SUPP_PLANT]          VARCHAR (1)   NULL,
    [SUPPLIER_NAME]           VARCHAR (50)  NULL,
    [PO_NO]                   VARCHAR (20)  NOT NULL,
    [PO_DT]                   DATETIME      NULL,
    [MANIFEST_NO]             VARCHAR (20)  NOT NULL,
    [MAKER_CODE]              VARCHAR (20)  NULL,
    [PO_TRANSPORT_CD]         VARCHAR (20)  NULL,
    [ORDER_TYPE]              VARCHAR (2)   NULL,
    [CROSS_DOCK_FLAG]         VARCHAR (10)  NULL,
    [COMPANY_CD]              VARCHAR (10)  NOT NULL,
    [RCV_PLANT_CD]            VARCHAR (10)  NULL,
    [DOCK_CD]                 VARCHAR (4)   NULL,
    [TOTAL_ITEM]              NUMERIC (18)  NOT NULL,
    [TOTAL_QTY]               NUMERIC (18)  NOT NULL,
    [TOTAL_QTY_DELIVERY]      NUMERIC (18)  NULL,
    [RECEIVED_QTY]            NUMERIC (18)  NULL,
    [TOTAL_QTY_REMAIN]        NUMERIC (18)  NULL,
    [DELIVERY_DT]             DATETIME      NOT NULL,
    [DELIVERY_DT_ACTUAL]      DATETIME      NULL,
    [SHIPPING_DOCK]           VARCHAR (5)   NULL,
    [SHIPPING_DT]             DATETIME      NULL,
    [SUB_ROUTE_CD]            VARCHAR (10)  NULL,
    [SUB_ROUTE_SEQ]           VARCHAR (10)  NULL,
    [SUB_ROUTE_DT]            DATETIME      NULL,
    [FST_X_DOC_CD]            VARCHAR (5)   NULL,
    [FST_X_PLANT_CD]          VARCHAR (5)   NULL,
    [FST_X_SHIPPING_DOCK_CD]  VARCHAR (5)   NULL,
    [FST_X_DOCK_ARRIVAL_DT]   DATETIME      NULL,
    [FST_X_DOCK_DEPART_DT]    DATETIME      NULL,
    [FST_X_DOCK_ROUTE_GRP_CD] VARCHAR (15)  NULL,
    [FST_X_DOCK_SEQ_NO]       VARCHAR (10)  NULL,
    [FST_X_ROUTE_DT]          DATETIME      NULL,
    [FTP_FLAG]                VARCHAR (4)   NULL,
    [STATUS]                  VARCHAR (1)   NULL,
    [REMARK]                  VARCHAR (100) NULL,
    [DOWNLOAD_FLAG]           VARCHAR (2)   NULL,
    [DOWNLOADED_BY]           VARCHAR (20)  NULL,
    [DOWNLOADED_DT]           DATETIME      NULL,
    [SEND_PO_ADM_FLAG]        VARCHAR (2)   NULL,
    [SEND_PO_ADM_DT]          DATETIME      NULL,
    [CREATED_BY]              VARCHAR (20)  NOT NULL,
    [CREATED_DT]              DATETIME      NOT NULL,
    [CHANGED_BY]              VARCHAR (20)  NULL,
    [CHANGED_DT]              DATETIME      NULL,
    [RECEIVED_DT]             DATETIME      NULL,
    [MANIFEST_LAST_SEQ]       VARCHAR (2)   NULL,
    CONSTRAINT [TB_R_PRA_DAILY_ORDER_MANIFEST_PK] PRIMARY KEY CLUSTERED ([MANIFEST_NO] ASC)
);











