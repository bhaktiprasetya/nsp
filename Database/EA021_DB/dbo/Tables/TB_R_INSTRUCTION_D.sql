CREATE TABLE [dbo].[TB_R_INSTRUCTION_D]
(
    [ORDER_DT]                         DATE          NOT NULL,
    [SHIPPING_PART_NO]                 VARCHAR (15)  NOT NULL,
    [SUPPLIER_CD]                      VARCHAR (4)   NOT NULL,
    [SUPPLIER_PLANT]                   VARCHAR (1)   NOT NULL,
    [CUSTOMER_ORDER_NO]                VARCHAR (8)   NOT NULL,
    [DESTINATION_CD]                   VARCHAR (7)   NOT NULL,
    [DETAILED_ITEM_NO]                 VARCHAR (4)   NOT NULL,
    [SERIAL_NO]                        VARCHAR (7)   NOT NULL,
    [SEQ_NO]                           VARCHAR (4)   NOT NULL,
    [SUB_SUPP_CD]                      VARCHAR (4)   NULL,
    [SUB_SUPP_PLANT]                   VARCHAR (1)   NULL,
    [ORDER_STATUS_QTY]                 NUMERIC (8,0) NULL,
    [PO_NO]                            VARCHAR (20)  NULL,
    [PO_ITEM]                          VARCHAR (4)   NULL,
    [MANIFEST_NO]                      VARCHAR (20)  NULL,
    [MANIFEST_ITEM]                    VARCHAR (4)   NULL,
    [PO_QTY]                           NUMERIC (8,0) NULL,
    [REMAINING_QTY]                    NUMERIC (8,0) NULL,
    [CASE_NO]                          VARCHAR (8)   NULL,
    [PO_STS]                           VARCHAR (1)   NULL,
    [HOLD_STS]                         VARCHAR (1)   NULL,
    [ALREADY_SUBMIT_STS]               VARCHAR (1)   NULL,
    [ASN_NO]                           VARCHAR (20)  NULL,
    [SUB_MANIFEST_NO]                  VARCHAR (20)  NULL,
    [ORDER_DT_REPLACEMENT]             DATE          NULL,
    [CUSTOMER_ORDER_NO_REPLACEMENT]    VARCHAR (8)   NULL,
    [DESTINATION_CD_REPLACEMENT]       VARCHAR (7)   NULL,
    [DETAILED_ITEM_NO_REPLACEMENT]     VARCHAR (4)   NULL,
    [SERIAL_NO_REPLACEMENT]            VARCHAR (7)   NULL,
    [ORDER_STATUS_QTY_REPLACEMENT]     NUMERIC (8,0) NULL,
    [REPLACEMENT_STS]                  VARCHAR (1)   NULL,
    [CREATED_BY]                       VARCHAR (20)  NOT NULL,
    [CREATED_DT]                       DATETIME      NOT NULL,
    [CHANGED_BY]                       VARCHAR (20)  NULL,
    [CHANGED_DT]                       DATETIME      NULL,
    CONSTRAINT [TB_R_INSTRUCTION_D_PK] PRIMARY KEY CLUSTERED
    (
        [ORDER_DT] ASC,
        [SHIPPING_PART_NO] ASC,
        [SUPPLIER_CD] ASC,
        [SUPPLIER_PLANT] ASC,
        [CUSTOMER_ORDER_NO] ASC,
        [DESTINATION_CD] ASC,
        [DETAILED_ITEM_NO] ASC,
        [SERIAL_NO] ASC,
        [SEQ_NO] ASC
    ),
    CONSTRAINT [TB_R_INSTRUCTION_D_TB_R_INSTRUCTION_H_FK] FOREIGN KEY
    (
        [ORDER_DT],
        [SHIPPING_PART_NO],
        [SUPPLIER_CD],
        [SUPPLIER_PLANT]
    ) REFERENCES [dbo].[TB_R_INSTRUCTION_H]
    (
        [ORDER_DT],
        [SHIPPING_PART_NO],
        [SUPPLIER_CD],
        [SUPPLIER_PLANT]
    )
);
