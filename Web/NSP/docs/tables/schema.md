# DDL Script - MSSQL
## Schema: NSP.dbo

---

## 1. TB_R_YELLOW_LINE_CY_STOCK_HEADER

``````sql
CREATE TABLE TB_R_YELLOW_LINE_CY_STOCK_HEADER (
    INTAK_PERIOD    VARCHAR(50)     NOT NULL,
    DATE_FROM       DATE            NOT NULL,
    DATE_TO         DATE            NOT NULL,
    INTIAL_QTY      INT             NULL,
    INTIAL_AMOUNT   DECIMAL(18, 2)  NULL,
    YL_QTY          INT             NULL,
    YL_AMOUNT       DECIMAL(18, 2)  NULL,
    RC_QTY          INT             NULL,
    RC_AMOUNT       DECIMAL(18, 2)  NULL,
    INV_QTY         INT             NULL,
    INV_AMOUNT      DECIMAL(18, 2)  NULL,
    GI_QTY          INT             NULL,
    GI_AMOUNT       DECIMAL(18, 2)  NULL,
    TOTAL_QTY       INT             NULL,
    TOTAL_AMOUNT    DECIMAL(18, 2)  NULL,
    CREATED_DT      DATE            NOT NULL,
    CREATED_BY      VARCHAR(20)     NOT NULL,
    CHANGED_DT      DATE            NULL,
    CHANGED_BY      VARCHAR(20)     NULL,

    CONSTRAINT PK_TB_R_YELLOW_LINE_CY_STOCK_HEADER
        PRIMARY KEY (INTAK_PERIOD)
);
GO
` ``

### Keterangan Field

| Field | Type | Allow Null | PK | Keterangan |
|---|---|---|---|---|
| INTAK_PERIOD | VARCHAR(50) | NO | ✅ | Primary Key, kode periode |
| DATE_FROM | DATE | NO | ❌ | Tanggal mulai periode |
| DATE_TO | DATE | NO | ❌ | Tanggal akhir periode |
| INTIAL_QTY | INT | YES | ❌ | Qty stok awal |
| INTIAL_AMOUNT | DECIMAL(18,2) | YES | ❌ | Nilai stok awal |
| YL_QTY | INT | YES | ❌ | Qty Yellow Line |
| YL_AMOUNT | DECIMAL(18,2) | YES | ❌ | Nilai Yellow Line |
| RC_QTY | INT | YES | ❌ | Qty Receipt |
| RC_AMOUNT | DECIMAL(18,2) | YES | ❌ | Nilai Receipt |
| INV_QTY | INT | YES | ❌ | Qty Invoice |
| INV_AMOUNT | DECIMAL(18,2) | YES | ❌ | Nilai Invoice |
| GI_QTY | INT | YES | ❌ | Qty Goods Issue |
| GI_AMOUNT | DECIMAL(18,2) | YES | ❌ | Nilai Goods Issue |
| TOTAL_QTY | INT | YES | ❌ | Total Qty |
| TOTAL_AMOUNT | DECIMAL(18,2) | YES | ❌ | Total Nilai |
| CREATED_DT | DATE | NO | ❌ | Tanggal dibuat |
| CREATED_BY | VARCHAR(20) | NO | ❌ | Dibuat oleh |
| CHANGED_DT | DATE | YES | ❌ | Tanggal diubah |
| CHANGED_BY | VARCHAR(20) | YES | ❌ | Diubah oleh |

---

## 2. TB_M_INTAK_PERIOD

`````sql
CREATE TABLE TB_M_INTAK_PERIOD (
    INTAK_PERIOD    VARCHAR(50)     NOT NULL,
    DATE_FROM       DATE            NOT NULL,
    DATE_TO         DATE            NOT NULL,
    CREATED_DT      DATE            NOT NULL,
    CREATED_BY      VARCHAR(20)     NOT NULL,
    CHANGED_DT      DATE            NULL,
    CHANGED_BY      VARCHAR(20)     NULL,

    CONSTRAINT PK_TB_M_INTAK_PERIOD
        PRIMARY KEY (INTAK_PERIOD)
);
GO
` ``

### Keterangan Field

| Field | Type | Allow Null | PK | Keterangan |
|---|---|---|---|---|
| INTAK_PERIOD | VARCHAR(50) | NO | ✅ | Primary Key, kode periode |
| DATE_FROM | DATE | NO | ❌ | Tanggal mulai periode |
| DATE_TO | DATE | NO | ❌ | Tanggal akhir periode |
| CREATED_DT | DATE | NO | ❌ | Tanggal dibuat |
| CREATED_BY | VARCHAR(20) | NO | ❌ | Dibuat oleh |
| CHANGED_DT | DATE | YES | ❌ | Tanggal diubah |
| CHANGED_BY | VARCHAR(20) | YES | ❌ | Diubah oleh |

---

## 3. TB_M_DOCK

```sql
CREATE TABLE [dbo].[TB_M_DOCK] (
    [DOCK_CD]                       VARCHAR(2)      NOT NULL,
    [LOCATION_GROUP_CD]             VARCHAR(2)      NOT NULL,
    [PALLETIZE_CD]                  VARCHAR(2)      NOT NULL,
    [DOCK_VALID_START]              DATETIME        NOT NULL,
    [DOCK_VALID_END]                DATETIME        NOT NULL,
    [SYNC_DT]                       DATETIME        NOT NULL,
    [MAINTAIN_STS]                  VARCHAR(2)      NULL,
    [INITIAL_PALLETIZE]             VARCHAR(1)      NOT NULL DEFAULT (''),
    [OCCUPATIONAL_FIELD_CD]         VARCHAR(2)      NULL,
    [BINNING_INSTRUCTION_AREA_CD]   VARCHAR(3)      NULL,
    [RECEIVING_STANDARD_LT]         VARCHAR(3)      NULL,
    [CREATED_DT]                    DATETIME        NULL,
    [CREATED_BY]                    VARCHAR(20)     NULL,
    [CHANGED_DT]                    DATETIME        NULL,
    [CHANGED_BY]                    VARCHAR(20)     NULL,

    CONSTRAINT [TB_M_DOCK_PK] PRIMARY KEY CLUSTERED (
        [DOCK_CD] ASC,
        [LOCATION_GROUP_CD] ASC,
        [DOCK_VALID_START] ASC
    )
);
GO
```

### Keterangan Field

| Field | Type | Allow Null | PK | Keterangan |
|---|---|---|---|---|
| DOCK_CD | VARCHAR(2) | NO | ✅ | Composite PK — Kode Dock |
| LOCATION_GROUP_CD | VARCHAR(2) | NO | ✅ | Composite PK — Kode Location Group |
| DOCK_VALID_START | DATETIME | NO | ✅ | Composite PK — Tanggal mulai berlaku |
| PALLETIZE_CD | VARCHAR(2) | NO | ❌ | Kode Palletize |
| DOCK_VALID_END | DATETIME | NO | ❌ | Tanggal akhir berlaku |
| SYNC_DT | DATETIME | NO | ❌ | Tanggal sinkronisasi (diisi GETDATE() saat Add/Edit) |
| MAINTAIN_STS | VARCHAR(2) | YES | ❌ | Status Maintenance |
| INITIAL_PALLETIZE | VARCHAR(1) | NO | ❌ | Initial Palletize, default '' |
| OCCUPATIONAL_FIELD_CD | VARCHAR(2) | YES | ❌ | Kode Occupational Field |
| BINNING_INSTRUCTION_AREA_CD | VARCHAR(3) | YES | ❌ | Kode Area Binning Instruction |
| RECEIVING_STANDARD_LT | VARCHAR(3) | YES | ❌ | Receiving Standard Lead Time |
| CREATED_DT | DATETIME | YES | ❌ | Tanggal dibuat |
| CREATED_BY | VARCHAR(20) | YES | ❌ | Dibuat oleh |
| CHANGED_DT | DATETIME | YES | ❌ | Tanggal diubah |
| CHANGED_BY | VARCHAR(20) | YES | ❌ | Diubah oleh |

---

## Prasyarat

### Buat Schema (jika belum ada)
````sql
CREATE SCHEMA NSP;
GO
` ``

### Opsional: Foreign Key
```sql
ALTER TABLE TB_R_YELLOW_LINE_CY_STOCK_HEADER
    ADD CONSTRAINT FK_YELLOW_LINE_INTAK_PERIOD
    FOREIGN KEY (INTAK_PERIOD)
    REFERENCES TB_M_INTAK_PERIOD(INTAK_PERIOD);
GO
` ``

---
