CREATE TABLE [dbo].[TB_R_DAILY_ORDER_MANIFEST] (
    [DEPOT_CD]                VARCHAR (20) NULL,
    [SUPPLIER_CD]             VARCHAR (4)  NOT NULL,
    [SUPPLIER_PLANT]          VARCHAR (1)  NOT NULL,
    [SUB_SUPP_CD]             VARCHAR (4)  NULL,
    [SUB_SUPP_PLANT]          VARCHAR (1)  NULL,
    [SUPPLIER_NAME]           VARCHAR (50) NULL,
    [PO_NO]                   VARCHAR (20) NOT NULL,
    [ASN_NO]                  VARCHAR (15) NOT NULL,
    [INVOICE_NO]              VARCHAR (15) NOT NULL,
    [PO_DT]                   DATETIME     NOT NULL,
    [ASN_DT]                  DATETIME     NOT NULL,
    [SUB_MANIFEST_NO]         VARCHAR (20) NOT NULL,
    [MANIFEST_NO]             VARCHAR (16) NOT NULL,
    [MAKER_CODE]              VARCHAR (20) NULL,
    [PO_TRANSPORT_CD]         VARCHAR (20) NULL,
    [ORDER_TYPE]              VARCHAR (1)  NULL,
    [CROSS_DOCK_FLAG]         VARCHAR (3)  NULL,
    [COMPANY_CD]              VARCHAR (4)  NULL,
    [RCV_PLANT_CD]            VARCHAR (1)  NULL,
    [DOCK_CD]                 VARCHAR (2)  NULL,
    [TOTAL_ITEM]              NUMERIC (18) NOT NULL,
    [TOTAL_QTY]               NUMERIC (18) NOT NULL,
    [DELIVERY_DT_ORI]         DATETIME     NULL,
    [DELIVERY_DT_ADJUST]      DATETIME     NULL,
    [DELIVERY_DT_ACTUAL]      DATETIME     NULL,
    [SHIPPING_DOCK]           VARCHAR (3)  NULL,
    [SHIPPING_DT]             DATETIME     NULL,
    [SUPP_REFF_1]             VARCHAR (25) NULL,
    [SUPP_REFF_2]             VARCHAR (25) NULL,
    [SUB_ROUTE_CD]            VARCHAR (10) NOT NULL,
    [SUB_ROUTE_SEQ]           VARCHAR (2)  NOT NULL,
    [SUB_ROUTE_DT]            DATETIME     NULL,
    [FST_X_DOC_CD]            VARCHAR (15) NULL,
    [FST_X_PLANT_CD]          VARCHAR (10) NULL,
    [FST_X_SHIPPING_DOCK_CD]  VARCHAR (10) NULL,
    [FST_X_DOCK_ARRIVAL_DT]   DATETIME     NULL,
    [FST_X_DOCK_DEPART_DT]    DATETIME     NULL,
    [FST_X_DOCK_ROUTE_GRP_CD] VARCHAR (10) NULL,
    [FST_X_DOCK_SEQ_NO]       VARCHAR (2)  NULL,
    [FST_X_ROUTE_DT]          DATETIME     NULL,
    [FTP_FLAG]                VARCHAR (3)  NULL,
    [STATUS]                  VARCHAR (3)  NOT NULL,
    [REMARK]                  VARCHAR (10) NULL,
    [SEND_ASN_FLAG]           VARCHAR (3)  NULL,
    [SEND_ASN_DT]             DATETIME     NULL,
    [SEND_GR_ADM_FLAG]        VARCHAR (3)  NULL,
    [SEND_GR_ADM_DT]          DATETIME     NULL,
    [MANIFEST_LAST_SEQ]       VARCHAR (2)  NULL,
    [CREATED_BY]              VARCHAR (20) NOT NULL,
    [CREATED_DT]              DATETIME     NOT NULL,
    [CHANGED_BY]              VARCHAR (20) NULL,
    [CHANGED_DT]              DATETIME     NULL,
    [CASE_DELIVERED]          NUMERIC (18) NULL,
    [ITEM_DELIVERED]          NUMERIC (18) NULL,
    [QTY_DELIVERED]           NUMERIC (18) NULL,
    [CASE_RECEIVED]           NUMERIC (18) NULL,
    [ITEM_RECEIVED]           NUMERIC (18) NULL,
    [QTY_RECEIVED]            NUMERIC (18) NULL,
    [COMPLETE_DT]             DATETIME     NULL,
    [SEND_GR_COMPLETE]        VARCHAR (1)  NULL,
    [SEND_GR_COMPLETE_DT]     DATETIME     NULL,
    CONSTRAINT [TB_R_DAILY_ORDER_MANIFEST_PK] PRIMARY KEY CLUSTERED ([MANIFEST_NO] ASC, [SUB_MANIFEST_NO] ASC)
);

















