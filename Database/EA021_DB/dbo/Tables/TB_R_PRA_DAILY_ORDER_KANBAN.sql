CREATE TABLE [dbo].[TB_R_PRA_DAILY_ORDER_KANBAN] (
    [PO_NO]                       VARCHAR (20) NOT NULL,
    [PO_ITEM]                     NUMERIC (18) NOT NULL,
    [ORI_PART_NO]                 VARCHAR (15) NULL,
    [PART_NO]                     VARCHAR (15) NOT NULL,
    [PART_NAME]                   VARCHAR (50) NULL,
    [DELIVERY_DT]                 DATETIME     NULL,
    [KANBAN_SERIAL_NO]            VARCHAR (15) NOT NULL,
    [BACK_NO]                     VARCHAR (15) NOT NULL,
    [DELIVERY_UNIT]               NUMERIC (18) NULL,
    [KANBAN_CYCLE]                VARCHAR (5)  NULL,
    [RECEIVING_AREA_CD]           VARCHAR (3)  NULL,
    [RECEIVEING_CONTAINER_BOX_CD] VARCHAR (5)  NULL,
    [LOCATION_NO]                 VARCHAR (8)  NULL,
    [PALLETIZE_CD]                VARCHAR (2)  NULL,
    [INSPECTION_CD]               VARCHAR (20) NULL,
    [CAR_FAMILY_CD]               VARCHAR (20) NULL,
    [CROSS_DOCK_FLAG]             VARCHAR (1)  NULL,
    [CREATED_BY]                  VARCHAR (20) NOT NULL,
    [CREATED_DT]                  DATETIME     NOT NULL,
    [CHANGED_BY]                  VARCHAR (20) NULL,
    [CHANGED_DT]                  DATETIME     NULL,
    [MANIFEST_NO]                 VARCHAR (20) NOT NULL,
    [MANIFEST_ITEM]               NUMERIC (18) NOT NULL,
    [STATUS]                      VARCHAR (2)  NULL,
    [SUB_ROUTE_CD]                VARCHAR (10) NULL,
    [SUB_ROUTE_SEQ]               VARCHAR (10) NULL,
    [SUB_ROUTE_DT]                DATETIME     NULL,
    CONSTRAINT [TB_R_PRA_DAILY_ORDER_KANBAN_PK] PRIMARY KEY CLUSTERED ([MANIFEST_NO] ASC, [MANIFEST_ITEM] ASC, [KANBAN_SERIAL_NO] ASC)
);









