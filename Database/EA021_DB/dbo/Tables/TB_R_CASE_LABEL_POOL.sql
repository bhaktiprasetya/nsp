-- XD09/XD10 label pool. The legacy TB_R_CASE_LABEL_LAST_SEQ remains unchanged
-- because its one-row-per-owner key is used by the existing ASN02 flow.
CREATE TABLE [dbo].[TB_R_CASE_LABEL_POOL] (
    [SUPPLIER_CD]         VARCHAR (4)  NOT NULL,
    [SUPPLIER_PLANT]      VARCHAR (1)  NOT NULL,
    [INITIAL_PALETIZE_CD] VARCHAR (1)  NOT NULL,
    [CASE_LABEL_LAST_SEQ] VARCHAR (2)  NOT NULL,
    [USED_FLAG]           VARCHAR (1)  NULL,
    [ASN_LAST_SEQ]        VARCHAR (20) NULL,
    [CREATED_BY]          VARCHAR (20) NOT NULL,
    [CREATED_DT]          DATETIME     NOT NULL,
    [CHANGED_BY]          VARCHAR (20) NULL,
    [CHANGED_DT]          DATETIME     NULL,
    CONSTRAINT [TB_R_CASE_LABEL_POOL_PK] PRIMARY KEY CLUSTERED
    (
        [SUPPLIER_CD] ASC,
        [SUPPLIER_PLANT] ASC,
        [INITIAL_PALETIZE_CD] ASC,
        [CASE_LABEL_LAST_SEQ] ASC
    )
);
