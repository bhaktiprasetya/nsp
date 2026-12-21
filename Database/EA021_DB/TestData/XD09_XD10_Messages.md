# XD09 / XD10 message catalog

Reconciled against live localhost / EA021_NSP_DB.dbo.TB_M_MESSAGE on 2026-12-16. The database contained 188 messages. None of the proposed IDs were occupied by another text.

Eleven proposed messages now use eight existing IDs and their parameterized templates. There are 36 new messages. The seed also includes required existing messages for portability. It never updates existing ID, text, type or audit fields. A conflicting ID, or a new message already present under another ID, stops deployment and rolls back the seed.

## Reused IDs

| Proposed ID | Existing ID | Parameter |
| --- | --- | --- |
| MNSPXD00009I | MNSPXD01001I | Existing saved-success text |
| MNSPXD00023E | MNSPSTD100E | Existing process ID |
| MNSPXD00025I | MNSPSTD099I | Existing process ID |
| MNSPXD00026I | MNSPSTD021I | temporary process |
| MNSPXD00027I | MNSPSTD020I | temporary process |
| MNSPXD00028I | MNSPSTD002I | Data PO Supplier exist |
| MNSPXD00029I | MNSPSTD002I | Get data PO Supplier |
| MNSPXD00030I | MNSPSTD002I | Data order customer exist |
| MNSPXD00031I | MNSPSTD002I | Get Data Customer Order |
| MNSPXD00032I | MNSPSTD001I | XD09_UISS_Batch_MappingCustomerOrderPO |
| MNSPXD00036E | MNSPSTD010E | Delivery Date |

Saved-success text follows the existing **Data saved successfully.** wording. The common start template omits the original final period. Optional details of MNSPSTD100E are empty when only the process ID is available. Other process messages use existing templates and their corresponding parameters.

The XD09/XD10 seed also carries the two common messages referenced directly by the controller: `MNSPSTD019E` for system errors and `MNSPSTD101E` for an already-running process. Their existing IDs, text, and types are preserved by the insert-only conflict checks.

## Effective catalog

| ID | Type | Message |
| --- | --- | --- |
| MNSPXD00001E | E | Please select at least 1 record data! |
| MNSPXD00002E | E | Part No {0} Order Date {1} is on hold. Please select other records. |
| MNSPXD00003E | E | Some orders have changed. Please search and create the ASN again. |
| MNSPXD00004E | E | One ASN is for one Supplier / Sub Supplier and one Route / Rit. Please select other records. |
| MNSPXD00005E | E | Case No not available for create ASN Please contact TMMIN team |
| MNSPXD00006I | I | All case labels are available. |
| MNSPXD00007I | I | Case Lable Already update and available |
| MNSPXD00008E | E | TMMIN users only. |
| MNSPXD01001I | I | Data saved successfully. |
| MNSPXD00010E | E | Unable to save data. |
| MNSPXD00011E | E | Case Label {0} still used on ASN No {1}. Please Generate New Case Label! |
| MNSPXD00012E | E | Selected delivery date, route or rit is not available for the selected cases. Please select another combination. |
| MNSPXD00013E | E | CONVERT_MONTH not set for month {0} |
| MNSPXD00014E | E | ASN sequence is full for {0} |
| MNSPXD00015E | E | Sub manifest sequence is full for {0} |
| MNSPXD00016I | I | ASN {0} is submitted. |
| MNSPXD00017E | E | Generate Draft is already running. |
| MNSPXD00018E | E | Error found : Data order customer not exist |
| MNSPXD00019E | E | Error found : Data PO Supplier not exist |
| MNSPXD00020E | E | Error found : No PCS_CASE for part {0} period {1} |
| MNSPXD00021E | E | Error found : No Data CaseLable Available for Supplier/Sub Code {0}, Supplier/Sub Plant {1}, Palletize Code - |
| MNSPXD00022E | E | Error found : Case label sequence is full for {0} / {1} / {2} |
| MNSPSTD100E | E | {0} is ended with error {1} {2} |
| MNSPSTD019E | E | System error has occurred : {0} |
| MNSPSTD101E | I | Use by another user |
| MNSPXD00024E | E | Error found : {0} |
| MNSPSTD099I | I | {0} is ended with success |
| MNSPSTD021I | I | Succesfully Insert data into table {0} |
| MNSPSTD020I | I | Executing Insert data into table {0} |
| MNSPSTD002I | I | Executing {0} process |
| MNSPSTD001I | I | {0} is started |
| MNSPXD00033E | E | Unable to process the request. |
| MNSPXD00034I | I | Re-Map completed. |
| MNSPXD00035E | E | Unable to re-map orders. |
| MNSPSTD010E | E | {0} should not be empty |
| MNSPXD00037E | E | Unable to load orders. |
| MNSPXD00038E | E | Unable to load Part No. |
| MNSPXD00039E | E | Unable to load Route and Rit for this Delivery Date. |
| MNSPXD00040E | E | Unable to load case details. |
| MNSPXD00041C | C | Are you sure to create ASN? |
| MNSPXD00042E | E | Please select Delivery Date, Route and Rit. |
| MNSPXD00043C | C | Are you sure to re-map customer orders and PO? |
| MNSPXD00044C | C | Are you sure to {0} Order Date {1} and Part No {2} |
| MNSPXD00045C | C | Are you sure to {0} Case No {1} |
| MNSPXD00046C | C | Are you sure to submit ASN No from Case No {0} and PO No {1}? |
| MNSPXD00047E | E | Manifest number exceeds the existing ASN table column size. |
| MNSPXD00048E | E | Some case are in HOLD, Please request RE-MAP before create ASN |
| MNSPSTD006E | E | No Data Found |

## Deployment

Deploy FN_XD_MESSAGE, XD09/XD10 procedures and application changes together. Run Seed_XD09_XD10_Messages.sql, also included in PostDeploy. Repeating it makes no updates or duplicate inserts. Obsolete IDs from any earlier manual seed remain untouched.

Only a read of the database was performed. The seed, build and runtime tests have not been run.
