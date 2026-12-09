# Stock Taking Period Maintenance

**Status:** ready
**Module:** Master
**Pattern:** Pattern A1 - CRUD Modal

---

## 1. Objective
Used to Add, Edit, and Delete Range Intak Period.
Diakes dari Menu : Master >> Stock Taking Period Maintenance

## 2. Source Tables
- `TB_R_YELLOW_LINE_CY_STOCK_HEADER`
- `TB_M_INTAK_PERIOD`
- `TB_R_YELLOW_LINE_CY_STOCK_DETAIL` (for delete validation)

## 3. Search Filter
- **Intak Period:** Textbox (max 50 chars)
- **Date:** Date picker

*Search Logic:*
- `INTAK_PERIOD` = Param.IntakPeriod
- `Param.Date` BETWEEN `DATE_FROM` AND `DATE_TO`
- from `TB_R_YELLOW_LINE_CY_STOCK_HEADER`


## 4. Data Grid
- Checkbox (for selection)
- Intak Period [Read Only]
- Date From [Read Only] [yyyy-MM-dd]
- Date To [Read Only] [yyyy-MM-dd]
- Created By [Read Only]
- Created Date [Read Only] [yyyy-MM-dd HH:mm:ss]
- Changed By [Read Only]
- Changed Date [Read Only] [yyyy-MM-dd HH:mm:ss]

## 5. Pop Up / Form (Add & Edit Mode)
- **Intak Period:** Textbox, Mandatory, Max Length 50 (Disabled in Edit Mode)
- **Date From:** Date picker, Mandatory
- **Date To:** Date picker, Mandatory

## 6. Button State
- **Initial:** Search (E), Clear (E), Add (E), Edit (D), Delete (D)
- **Grid Selected 1:** Search (E), Clear (E), Add (E), Edit (E), Delete (E)
- **Grid Selected > 1:** Search (E), Clear (E), Add (E), Edit (D), Delete (E)
- **Pop Up Mode:** Save (E), Cancel (E)

## 7. Operation Logic
- **Search:** Retrieve data based on filter. Show error if no data found.
- **Clear:** Reset screen to initial state.
- **Add:** Open Pop Up in Add Mode. Insert data into `TB_R_YELLOW_LINE_CY_STOCK_HEADER`
- **Edit:** Open Pop Up in Edit Mode (must select exactly 1 record). Update data based on `INTAK_PERIOD`.
- **Delete:** Delete selected records from `TB_R_YELLOW_LINE_CY_STOCK_HEADER`. Validation: Cannot delete if data exists in `TB_R_YELLOW_LINE_CY_STOCK_DETAIL` for the selected `INTAK_PERIOD`.
- **Save:** Validate inputs and process Add/Edit.

## 8. Data Mapping
### Add / Edit Operations:
- `Intak Period` -> `INTAK_PERIOD`
- `Date From` -> `DATE_FROM`
- `Date To` -> `DATE_TO`

*System Fields:*
- Add: `CREATED_DT`, `CREATED_BY`
- Edit: `CHANGED_DT`, `CHANGED_BY`

## 9. Validation Messages
- **Search (No Data):** No data found (Error)
- **Add/Edit (Blank Intak):** Intak Period is mandatory (Error)
- **Add/Edit (Blank Date From):** Date From is mandatory (Error)
- **Add/Edit (Blank Date To):** Date To is mandatory (Error)
- **Add (Length > 50):** Length intak period max 50 character (Error)
- **Add/Edit (Success):** Successfully save data / Successfully edit data (Info)
- **Edit (No selection):** One record should be selected for edit operation (Error)
- **Edit (Multi selection):** just one record should be selected for edit operation (Error)
- **Delete (No selection):** At least one record should be selected for delete operation (Error)
- **Delete (Has Transaction):** Cannot delete data, because data already have transaction (Error)

## 10. Changelog
- Initial spec generated from DR Excel file.
