# XD10 / XD09 simulation data

Run these scripts manually in an isolated development/test database; they are not part of SSDT deployment or PostDeploy.

1. Run `XD10_InitialScreenSimulationSeed.sql` to add three current-day XD10 cases and missing destination names for both examples. Initial load and **Clear** show an empty grid. Enter `XD10SIM001`, click **Search**, then expand **Action**. TMMIN should see cases `52383XZ1`, `52383XZ2`, and `52383XZ3`, each with QTY 2, destination `9790110 - TOYOTA MOTOR CORPORATION`, and Hold Status `2 - No`. Use a case checkbox and **Hold** to verify the selected detail changes to `1 - Yes` while the part stays at `2 - No`. Use **Un-Hold** to restore the case. Supplier `5238` sees the cases and PO without destination, customer order, or case hold columns. Select the three cases together to exercise Create ASN.
2. Run `XD09_SimulationSeed.sql` to prepare the ten XD09 source orders, three cross-dock PO lines, part master, route/rit assignments with unload timestamps, and twelve free XD10 label-pool rows. It refuses to seed if unrelated un-mapped XD09 orders are present. Click **Re-map**, enter `52119BZV60` in **Part No**, and click **Search**. Leave **Submit ASN Status** empty to include every status across all delivery dates.
3. Run `XD09_NewPoSimulationSeed.sql` only for the later new-PO scenario from the XD09 brief.
4. Run `XD10_XD09_SimulationCleanup.sql` to remove the fixture rows.

Use a TMMIN company-code `1000` account for the Re-Map and hold actions; supplier code `5238` can view the supplier rows and test Create ASN checks. The fixtures use two-character dock codes (`X1` for XD10 and `X9` for XD09) to match `TB_R_DAILY_ORDER_MANIFEST.DOCK_CD VARCHAR(2)` during ASN submission.

XD09 processes each part in ascending `ORDER_DT` order, then by customer order number, detailed item, serial number and destination. Each order line takes the oldest `PO_DT` with enough available quantity for that entire line. To check the order of allocation in `TB_R_INSTRUCTION_D`, sort by `ORDER_DT, CUSTOMER_ORDER_NO, DETAILED_ITEM_NO, SERIAL_NO, DESTINATION_CD, SEQ_NO`.

XD09 reads `PO_MAPPED_FLAG` without changing it. Orders with flag `Y` or `1` are excluded. Other eligible orders can be reallocated even when instruction details already exist. To check reallocation, run Re-map again after changing PO availability in the test database. Compare `CHANGED_BY` and `CHANGED_DT` on the affected instruction details and headers. Existing rows retain `CREATED_BY` and `CREATED_DT`. Repeating the same allocation preserves the previous audit values.

XD09 checks `TB_M_PART_CANDIDATE` by part number and order month. A missing row or a null or nonpositive `PCS_CASE` produces one `MNSPXD00020E` entry per affected part and month in the Process ID log. Re-map preserves their instructions and mapping flags so they can be retried after the master data is corrected. Other parts continue. If no eligible orders remain, the process reports failure.

ASN02 and XD09/XD10 share `TB_R_CASE_LABEL_LAST_SEQ`. XD09 checks the exact combination of label owner (sub-supplier if present, otherwise supplier), owner plant and `INITIAL_PALLETIZE`. The initial comes from the first character of the manifest dock code, with `X` as the fallback for an empty dock. When the combination has no rows, XD09 creates all 1,296 sequences from `00` through `ZZ`. For example, owner `5238`, plant `3` and dock `X9` give `52383X00` through `52383XZZ`, even when labels already exist for `5238/3/Y`.

An existing pool is never extended. XD09 selects the lowest two-character sequence with a null `ASN_LAST_SEQ` and `ISNULL(USED_FLAG, '') <> '1'`. It excludes labels printed by ASN02 (`CHANGED_BY` or `CHANGED_DT` set) and labels referenced by instruction details. An open case can only be reused within the same pool and instruction unit.

Re-map processes cancellation-only parts first, then groups orders by part number in order of their first pending line. If a part runs out of labels, XD09 rolls back that part's changes across its order dates, logs `MNSPXD00022E` with the part number in the log's Location column, and continues with the next part. The Process ID log shows individual errors even when other parts succeed. If all work is skipped, Re-map reports failure.

The fixture keeps pre-existing label rows and deletes only rows it created. Labels initialized by Re-map belong to the shared pool and persist after fixture cleanup. The supplied `TB_R_H0253_ORDER_CONTROL_PRE` definition is included in the SSDT project. Its seed fills the required `CREATE_DT` and `CREATE_BY` columns and checks for any further required columns before inserting.

For an existing database that still has `TB_R_CASE_LABEL_POOL`, first publish the new `TB_R_CASE_LABEL_LAST_SEQ` schema, then run `../Migrations/Migrate_XD09_CaseLabelPool_To_TB_R_CASE_LABEL_LAST_SEQ.sql` once. The old table stays in the database project during this transition and can be removed after the migration and data reconciliation.

`TB_R_INSTRUCTION_D` does not store `CUSTOMER_CD` or `ORDER_TIME`. XD09 and ASN submit therefore match source rows using the fields available in D: order date, part, customer order, destination, detailed item and serial number. Those fields must uniquely identify the source order line.

The cleanup removes fixture-owned ASN rows, PO rows, instructions and label-pool entries. A completed Submit ASN can advance shared ASN numbering; use a disposable database when testing the full submit flow repeatedly.

## XD05 DAD Volume Calculation

Use `XD05_DADVolumeCalculation_SimulationSeed.sql` in an isolated development/test database after the XD05 stored procedure and its prerequisites have been deployed. It inserts two synthetic source candidates, existing target-period candidate rows, and the 31 demand rows per candidate from the DR Simulation values. The pre-existing target rows exercise the repeat-run path. The demand rows use month offsets 0–6 from the configured six-month lookback, so they follow the SQL Server `SystemMonth` that the app reads from `GETDATE()`.

The seed requires `PERIOD_ACT_DEMAND = 6`, `ORDER_TYPE = N;S;`, the Active status code `1` used by the XD05 operation-type function, and destination master rows `9715310`, `9722D10`, and `9811110`. It refuses to overwrite either synthetic part if that part already exists. It does not change shared system or destination master data.

The DAD button runs the full batch for every candidate in the source period, not only the two fixture parts. Use a disposable database or confirm the other candidates in the current period are safe to process before submitting it. Search the app using the next period (`SystemMonth + 1`) to see the generated output. As of December 2026, the seed period is `202612`, actual demand spans `202606`–`202612`, and the result period is `202701`.

Expected values for both parts are `TOTAL_MAD = 272.34`, `AVG_MAD = 45.39`, and part status Active. Because the target-period candidate already exists, Kanban should be written with `ACTION = EDIT` and `OPERATION_TYPE = 4`. `XD05SIM001` uses `MIN_MAD = 40`, so only destination `9811110` is registered at `100.00%`, `CASE_DAY = 25`, and `PCS_DAY = 250`; Export and GTOPAS should contain only that destination with `ACTION = ADD`. `XD05SIM002` uses `MIN_MAD = 10`, so `9715310` and `9811110` are active; their percentages are truncated to `4.96%` and `95.03%`, with case/day allocations `1` and `24`. Export and GTOPAS should contain only these two destinations with `ACTION = ADD`. Destination `9722D10` is below both thresholds and should not be registered or staged.

Run `XD05_DADVolumeCalculation_SimulationCleanup.sql` after testing to remove the source fixture, batch outputs, and history rows for the two synthetic part numbers.
