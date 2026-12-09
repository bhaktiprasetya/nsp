# Sample Screen

**Module:** Master
**Pattern:** A — CRUD
**Status:** ready

---

## 1. Objective

Add, Edit, dan Delete data Range Intak Period.
Add dan Edit dilakukan melalui **Pop Up modal**.
Diakes dari Menu : Master >> Intak Period Maintenance

---

## 2. Source Tables

| Table | Role |
| --- | --- |
| `TB_M_INTAK_PERIOD` | Primary read/write |
| `TB_R_YELLOW_LINE_CY_STOCK_DETAIL` | Dicek saat Delete — jika ada record → tolak delete |

---

## 3. Search Filter

| # | Label | DB Field | Type | Len | Control | Default | Mandatory |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Intak Period | `INTAK_PERIOD` | Varchar | 50 | Textbox | Blank | N |
| 2 | Date | `DATE_FROM` / `DATE_TO` | Date | — | Date Picker | `GETDATE()` | N |

> Date filter: user memilih satu tanggal → sistem cek `param.Date BETWEEN DATE_FROM AND DATE_TO`.

---

## 4. Data Grid

Default sort: **Intak Period DESC**

| # | Column | DB Field | Type |
| --- | --- | --- | --- |
| 1 | Intak Period | `INTAK_PERIOD` | Varchar |
| 2 | Date From | `DATE_FROM` | Date |
| 3 | Date To | `DATE_TO` | Date |

Grid menyediakan checkbox per baris untuk seleksi Edit/Delete.

---

## 5. Pop Up — Add Mode

| # | Label | DB Field | Len | Control | Mandatory |
| --- | --- | --- | --- | --- | --- |
| 1 | Intak Period | `INTAK_PERIOD` | 50 | Textbox | Y |
| 2 | Date From | `DATE_FROM` | — | Date Picker | Y |
| 3 | Date To | `DATE_TO` | — | Date Picker | Y |

---

## 6. Pop Up — Edit Mode

`INTAK_PERIOD` ditampilkan read-only (tidak dapat diubah).

| # | Label | DB Field | Control | Editable | Mandatory |
| --- | --- | --- | --- | --- | --- |
| 1 | Intak Period | `INTAK_PERIOD` | Label | N | — |
| 2 | Date From | `DATE_FROM` | Date Picker | Y | Y |
| 3 | Date To | `DATE_TO` | Date Picker | Y | Y |

---

## 7. Button State

| Mode | Search | Clear | Add | Edit | Delete |
| --- | --- | --- | --- | --- | --- |
| Initial / 0 row dipilih | E | E | E | D | D |
| 1 row dipilih | E | E | E | E | E |
| > 1 row dipilih | E | E | E | D | E |

### Navigation Paging

| Kondisi | First | Prev | Next | Last | Go |
| --- | --- | --- | --- | --- | --- |
| Total ≤ N, halaman pertama | D | D | D | D | D |
| Total > N, halaman pertama | D | D | E | E | E |
| Total > N, halaman tengah | E | E | E | E | E |
| Total > N, halaman terakhir | E | E | D | D | E |

> Semua navigation button disabled jika grid kosong.

---

## 8. Operation Logic

### Search
- Filter opsional: `INTAK_PERIOD` dan/atau `DATE BETWEEN DATE_FROM AND DATE_TO`
- Tidak ada data → tampil pesan **B.1**

### Add
- Validasi saat klik [Save]:
  - `INTAK_PERIOD` kosong → error **C.1**
  - `DATE_FROM` kosong → error **C.2**
  - `DATE_TO` kosong → error **C.3**
  - `length(INTAK_PERIOD) > 50` → error **C.4**
- Sukses → insert ke `TB_M_INTAK_PERIOD`, tampil info **C.5**, refresh grid

### Edit
- Validasi saat klik [Edit]:
  - 0 row dipilih → error **D.1**
  - > 1 row dipilih → error **D.2**
- Validasi saat klik [Save]:
  - `DATE_FROM` kosong → error **D.3**
  - `DATE_TO` kosong → error **D.4**
- Sukses → update `TB_M_INTAK_PERIOD` (key: `INTAK_PERIOD`), tampil info **D.5**, refresh grid

### Delete
- Validasi: 0 row dipilih → error **E.1**
- Per row terpilih: cek `TB_R_YELLOW_LINE_CY_STOCK_DETAIL` by `INTAK_PERIOD`
  - Ada transaksi → error **E.2**, skip record ini
  - Tidak ada → delete dari `TB_M_INTAK_PERIOD`

### Clear
- Reset filter ke default, kosongkan grid, kembali ke Initial Mode

### Cancel (Pop Up)
- Tutup Pop Up, tidak ada perubahan data

---

## 9. Data Mapping

### Add → `TB_M_INTAK_PERIOD`

| Screen Field | DB Field | Notes |
| --- | --- | --- |
| Intak Period | `INTAK_PERIOD` | |
| Date From | `DATE_FROM` | |
| Date To | `DATE_TO` | |
| *(system)* | `CREATED_DT` | `GETDATE()` |
| *(current user)* | `CREATED_BY` | |

### Edit → `TB_M_INTAK_PERIOD`

| Screen Field | DB Field | Notes |
| --- | --- | --- |
| Intak Period | `INTAK_PERIOD` | WHERE key, tidak diupdate |
| Date From | `DATE_FROM` | |
| Date To | `DATE_TO` | |
| *(system)* | `CHANGED_DT` | `GETDATE()` |
| *(current user)* | `CHANGED_BY` | |

---

## 10. Validation Messages

| Code | Trigger | Type | Message |
| --- | --- | --- | --- |
| B.1 | Search — tidak ada data | Error | `No data found` |
| C.1 | Add Save — Intak Period kosong | Error | `Intak Period is mandatory` |
| C.2 | Add Save — Date From kosong | Error | `Date From is mandatory` |
| C.3 | Add Save — Date To kosong | Error | `Date To is mandatory` |
| C.4 | Add Save — panjang > 50 | Error | `Length intak period max 50 character` |
| C.5 | Add Save — sukses | Info | `Successfully save data` |
| D.1 | Edit — 0 row dipilih | Error | `One record should be selected for edit operation` |
| D.2 | Edit — > 1 row dipilih | Error | `Just one record should be selected for edit operation` |
| D.3 | Edit Save — Date From kosong | Error | `Date From is mandatory` |
| D.4 | Edit Save — Date To kosong | Error | `Date To is mandatory` |
| D.5 | Edit Save — sukses | Info | `Successfully edit data` |
| E.1 | Delete — 0 row dipilih | Error | `At least one record should be selected for delete operation` |
| E.2 | Delete — ada transaksi | Error | `Cannot delete data, because data already have transaction` |

---

## 11. Changelog

| Date | Change | Status |
| --- | --- | --- |
| 2026-05-18 | Initial spec | ⏳ pending |
