# Dock Maintenance

**Status:** draft
**Module:** Master
**Pattern:** A1 - CRUD Inline

---

## 1. Objective

Mengelola data Dock Master: Add, Edit, dan Delete record Dock.
Diakses dari Menu: Master >> Dock Maintenance

---

## 2. Source Tables

| Table | Role |
| --- | --- |
| `TB_M_DOCK` | Primary read/write |

---

## 3. Search Filter

| # | Label | DB Field | Type | Len | Control | Default | Mandatory |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Dock Code | `DOCK_CD` | Varchar | 2 | Textbox | Blank | N |
| 2 | Location Group Code | `LOCATION_GROUP_CD` | Varchar | 2 | Textbox | Blank | N |

---

## 4. Data Grid

Default sort: **DOCK_CD ASC, LOCATION_GROUP_CD ASC, DOCK_VALID_START ASC**

| # | Column | DB Field | Type | Keterangan |
| --- | --- | --- | --- | --- |
| 1 | Dock Code | `DOCK_CD` | Varchar(2) | Read Only |
| 2 | Location Group Code | `LOCATION_GROUP_CD` | Varchar(2) | Read Only |
| 3 | Palletize Code | `PALLETIZE_CD` | Varchar(2) | Read Only |
| 4 | Valid Start | `DOCK_VALID_START` | DateTime | Read Only, format yyyy-MM-dd |
| 5 | Valid End | `DOCK_VALID_END` | DateTime | Read Only, format yyyy-MM-dd |
| 6 | Maintain Status | `MAINTAIN_STS` | Varchar(2) | Read Only |
| 7 | Initial Palletize | `INITIAL_PALLETIZE` | Varchar(1) | Read Only |
| 8 | Created By | `CREATED_BY` | Varchar(20) | Read Only |
| 9 | Created Date | `CREATED_DT` | DateTime | Read Only, format yyyy-MM-dd HH:mm:ss |
| 10 | Changed By | `CHANGED_BY` | Varchar(20) | Read Only |
| 11 | Changed Date | `CHANGED_DT` | DateTime | Read Only, format yyyy-MM-dd HH:mm:ss |

Grid menyediakan Action per baris untuk seleksi Edit/Delete.

---

## 5. Inline Form Fields (Add & Edit Mode)

| # | Label | DB Field | Len | Control | Add | Edit | Mandatory |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Dock Code | `DOCK_CD` | 2 | Textbox | Editable | Disabled | Y |
| 2 | Location Group Code | `LOCATION_GROUP_CD` | 2 | Textbox | Editable | Disabled | Y |
| 3 | Palletize Code | `PALLETIZE_CD` | 2 | Textbox | Editable | Editable | Y |
| 4 | Valid Start | `DOCK_VALID_START` | — | Date Picker | Editable | Disabled | Y |
| 5 | Valid End | `DOCK_VALID_END` | — | Date Picker | Editable | Editable | Y |
| 6 | Maintain Status | `MAINTAIN_STS` | 2 | Textbox | Editable | Editable | N |
| 7 | Initial Palletize | `INITIAL_PALLETIZE` | 1 | Textbox | Editable | Editable | Y |
| 8 | Occupational Field Code | `OCCUPATIONAL_FIELD_CD` | 2 | Textbox | Editable | Editable | N |
| 9 | Binning Instruction Area Code | `BINNING_INSTRUCTION_AREA_CD` | 3 | Textbox | Editable | Editable | N |
| 10 | Receiving Standard LT | `RECEIVING_STANDARD_LT` | 3 | Textbox | Editable | Editable | N |

> `DOCK_CD`, `LOCATION_GROUP_CD`, dan `DOCK_VALID_START` adalah composite PK — disabled/read-only di Edit Mode.
> `SYNC_DT` diisi system (`GETDATE()`) saat Add/Edit, tidak ditampilkan di grid.
> Add/Edit dilakukan **inline di baris grid** — tidak ada modal/popup.

---

## 6. Button State

| Mode | Search | Clear | Add | Edit | Delete |
| --- | --- | --- | --- | --- | --- |
| Initial / 0 row dipilih | E | E | E | D | D |
| 1 row dipilih | E | E | E | E | E |
| > 1 row dipilih | E | E | E | D | E |

---

## 7. Operation Logic

### Search
- Filter opsional: `DOCK_CD` (LIKE) dan/atau `LOCATION_GROUP_CD` (LIKE)
- Tidak ada data → tampil pesan **B.1**

### Add
- Validasi saat klik [Save]:
  - `DOCK_CD` kosong → error **C.1**
  - `LOCATION_GROUP_CD` kosong → error **C.2**
  - `PALLETIZE_CD` kosong → error **C.3**
  - `DOCK_VALID_START` kosong → error **C.4**
  - `DOCK_VALID_END` kosong → error **C.5**
- Sukses → INSERT ke `TB_M_DOCK`, tampil info **C.7**, refresh grid

### Edit
- Validasi saat klik [Edit]:
  - 0 row dipilih → error **D.1**
  - > 1 row dipilih → error **D.2**
- Validasi saat klik [Save]:
  - `PALLETIZE_CD` kosong → error **D.3**
  - `DOCK_VALID_END` kosong → error **D.4**
- Sukses → UPDATE `TB_M_DOCK` (key: `DOCK_CD` + `LOCATION_GROUP_CD` + `DOCK_VALID_START`), tampil info **D.6**, refresh grid

### Delete
- Validasi: 0 row dipilih → error **E.1**
- DELETE dari `TB_M_DOCK` by composite PK
- Sukses → tampil info **E.2**

### Clear
- Reset filter ke default, kosongkan grid, kembali ke Initial Mode

### Cancel (Inline)
- Batal edit/add pada baris aktif, kembalikan baris ke tampilan read-only

---

## 8. Data Mapping

### Add → `TB_M_DOCK`

| Screen Field | DB Field | Notes |
| --- | --- | --- |
| Dock Code | `DOCK_CD` | PK |
| Location Group Code | `LOCATION_GROUP_CD` | PK |
| Palletize Code | `PALLETIZE_CD` | |
| Valid Start | `DOCK_VALID_START` | PK |
| Valid End | `DOCK_VALID_END` | |
| Maintain Status | `MAINTAIN_STS` | |
| Initial Palletize | `INITIAL_PALLETIZE` | default to ''|
| Occupational Field Code | `OCCUPATIONAL_FIELD_CD` | |
| Binning Instruction Area Code | `BINNING_INSTRUCTION_AREA_CD` | |
| Receiving Standard LT | `RECEIVING_STANDARD_LT` | |
| *(system)* | `SYNC_DT` | `GETDATE()` |
| *(system)* | `CREATED_DT` | `GETDATE()` |
| *(current user)* | `CREATED_BY` | |

### Edit → `TB_M_DOCK`

| Screen Field | DB Field | Notes |
| --- | --- | --- |
| Dock Code | `DOCK_CD` | WHERE key, tidak diupdate |
| Location Group Code | `LOCATION_GROUP_CD` | WHERE key, tidak diupdate |
| Valid Start | `DOCK_VALID_START` | WHERE key, tidak diupdate |
| Palletize Code | `PALLETIZE_CD` | |
| Valid End | `DOCK_VALID_END` | |
| Maintain Status | `MAINTAIN_STS` | |
| Initial Palletize | `INITIAL_PALLETIZE` | |
| Occupational Field Code | `OCCUPATIONAL_FIELD_CD` | |
| Binning Instruction Area Code | `BINNING_INSTRUCTION_AREA_CD` | |
| Receiving Standard LT | `RECEIVING_STANDARD_LT` | |
| *(system)* | `SYNC_DT` | `GETDATE()` |
| *(system)* | `CHANGED_DT` | `GETDATE()` |
| *(current user)* | `CHANGED_BY` | |

---

## 9. Validation Messages

| Code | Trigger | Type | Message |
| --- | --- | --- | --- |
| B.1 | Search — tidak ada data | Error | `No data found` |
| C.1 | Add Save — Dock Code kosong | Error | `Dock Code is mandatory` |
| C.2 | Add Save — Location Group Code kosong | Error | `Location Group Code is mandatory` |
| C.3 | Add Save — Palletize Code kosong | Error | `Palletize Code is mandatory` |
| C.4 | Add Save — Valid Start kosong | Error | `Valid Start is mandatory` |
| C.5 | Add Save — Valid End kosong | Error | `Valid End is mandatory` |
| C.6 | Add Save — Initial Palletize kosong | Error | `Initial Palletize is mandatory` |
| C.7 | Add Save — sukses | Info | `Successfully save data` |
| D.1 | Edit — 0 row dipilih | Error | `One record should be selected for edit operation` |
| D.2 | Edit — > 1 row dipilih | Error | `Just one record should be selected for edit operation` |
| D.3 | Edit Save — Palletize Code kosong | Error | `Palletize Code is mandatory` |
| D.4 | Edit Save — Valid End kosong | Error | `Valid End is mandatory` |
| D.5 | Edit Save — Initial Palletize kosong | Error | `Initial Palletize is mandatory` |
| D.6 | Edit Save — sukses | Info | `Successfully edit data` |
| E.1 | Delete — 0 row dipilih | Error | `At least one record should be selected for delete operation` |
| E.2 | Delete — sukses | Info | `Successfully delete data` |

---

## 10. Bugs

| ID | Description | Location | Status |
| --- | --- | --- | --- |

---

## 11. Changelog

| Date | Change | Status |
| --- | --- | --- |
| 2026-05-19 | Initial spec generated from DDL TB_M_DOCK | ⏳ pending |
