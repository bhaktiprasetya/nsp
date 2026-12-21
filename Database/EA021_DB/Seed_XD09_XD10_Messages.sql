-- Reconciled with localhost / EA021_NSP_DB.dbo.TB_M_MESSAGE on 2026-12-16.
-- Insert only. Existing IDs, text, types and audit fields are preserved.
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @MESSAGES TABLE (MSG_ID VARCHAR(15) PRIMARY KEY, MSG_TYPE VARCHAR(3), MSG_TEXT VARCHAR(1000));
    INSERT @MESSAGES VALUES
    ('MNSPXD00001E', 'E', 'Please select at least 1 record data!'),
    ('MNSPXD00002E', 'E', 'Part No {0} Order Date {1} is on hold. Please select other records.'),
    ('MNSPXD00003E', 'E', 'Some orders have changed. Please search and create the ASN again.'),
    ('MNSPXD00004E', 'E', 'One ASN is for one Supplier / Sub Supplier and one Route / Rit. Please select other records.'),
    ('MNSPXD00005E', 'E', 'Case No not available for create ASN Please contact TMMIN team'),
    ('MNSPXD00006I', 'I', 'All case labels are available.'),
    ('MNSPXD00007I', 'I', 'Case Lable Already update and available'),
    ('MNSPXD00008E', 'E', 'TMMIN users only.'),
    ('MNSPXD01001I', 'I', 'Data saved successfully.'),
    ('MNSPXD00010E', 'E', 'Unable to save data.'),
    ('MNSPXD00011E', 'E', 'Case Label {0} still used on ASN No {1}. Please Generate New Case Label!'),
    ('MNSPXD00012E', 'E', 'Selected delivery date, route or rit is not available for the selected cases. Please select another combination.'),
    ('MNSPXD00013E', 'E', 'CONVERT_MONTH not set for month {0}'),
    ('MNSPXD00014E', 'E', 'ASN sequence is full for {0}'),
    ('MNSPXD00015E', 'E', 'Sub manifest sequence is full for {0}'),
    ('MNSPXD00016I', 'I', 'ASN {0} is submitted.'),
    ('MNSPXD00017E', 'E', 'Generate Draft is already running.'),
    ('MNSPXD00018E', 'E', 'Error found : Data order customer not exist'),
    ('MNSPXD00019E', 'E', 'Error found : Data PO Supplier not exist'),
    ('MNSPXD00020E', 'E', 'Error found : No PCS_CASE for part {0} period {1}'),
    ('MNSPXD00021E', 'E', 'Error found : No Data CaseLable Available for Supplier/Sub Code {0}, Supplier/Sub Plant {1}, Palletize Code -'),
    ('MNSPXD00022E', 'E', 'Error found : Case label sequence is full for {0} / {1} / {2}'),
    ('MNSPSTD100E', 'E', '{0} is ended with error {1} {2}'),
    ('MNSPXD00024E', 'E', 'Error found : {0}'),
    ('MNSPSTD099I', 'I', '{0} is ended with success'),
    ('MNSPSTD021I', 'I', 'Succesfully Insert data into table {0}'),
    ('MNSPSTD020I', 'I', 'Executing Insert data into table {0}'),
    ('MNSPSTD002I', 'I', 'Executing {0} process'),
    ('MNSPSTD001I', 'I', '{0} is started'),
    ('MNSPXD00033E', 'E', 'Unable to process the request.'),
    ('MNSPXD00034I', 'I', 'Re-Map completed.'),
    ('MNSPXD00035E', 'E', 'Unable to re-map orders.'),
    ('MNSPSTD010E', 'E', '{0} should not be empty'),
    ('MNSPXD00037E', 'E', 'Unable to load orders.'),
    ('MNSPXD00038E', 'E', 'Unable to load Part No.'),
    ('MNSPXD00039E', 'E', 'Unable to load Route and Rit for this Delivery Date.'),
    ('MNSPXD00040E', 'E', 'Unable to load case details.'),
    ('MNSPXD00041C', 'C', 'Are you sure to create ASN?'),
    ('MNSPXD00042E', 'E', 'Please select Delivery Date, Route and Rit.'),
    ('MNSPXD00043C', 'C', 'Are you sure to re-map customer orders and PO?'),
    ('MNSPXD00044C', 'C', 'Are you sure to {0} Order Date {1} and Part No {2}'),
    ('MNSPXD00045C', 'C', 'Are you sure to {0} Case No {1}'),
    ('MNSPXD00046C', 'C', 'Are you sure to submit ASN No from Case No {0} and PO No {1}?'),
    ('MNSPXD00047E', 'E', 'Manifest number exceeds the existing ASN table column size.'),
    ('MNSPXD00048E', 'E', 'Some case are in HOLD, Please request RE-MAP before create ASN'),
    ('MNSPSTD019E', 'E', 'System error has occurred : {0}'),
    ('MNSPSTD101E', 'I', 'Use by another user'),
    ('MNSPSTD006E', 'E', 'No Data Found');

    DECLARE @CONFLICT NVARCHAR(2048);
    SELECT TOP (1) @CONFLICT = N'Message ID ' + S.MSG_ID
        + N' is already used for another text or type. Reconcile XD09/XD10 references before deployment.'
    FROM @MESSAGES S JOIN dbo.TB_M_MESSAGE M WITH (UPDLOCK, HOLDLOCK) ON M.MSG_ID = S.MSG_ID
    WHERE CONVERT(VARBINARY(MAX), M.MSG_TEXT) <> CONVERT(VARBINARY(MAX), S.MSG_TEXT)
       OR CONVERT(VARBINARY(MAX), M.MSG_TYPE) <> CONVERT(VARBINARY(MAX), S.MSG_TYPE);
    IF @CONFLICT IS NOT NULL THROW 51001, @CONFLICT, 1;

    SELECT TOP (1) @CONFLICT = N'Message for ' + S.MSG_ID + N' already exists under ID '
        + M.MSG_ID + N'. Reuse that ID in XD09/XD10 and reconcile the seed before deployment.'
    FROM @MESSAGES S JOIN dbo.TB_M_MESSAGE M WITH (UPDLOCK, HOLDLOCK) ON M.MSG_TEXT = S.MSG_TEXT
    WHERE S.MSG_ID LIKE 'MNSPXD000%' AND M.MSG_ID <> S.MSG_ID;
    IF @CONFLICT IS NOT NULL THROW 51002, @CONFLICT, 1;

    INSERT dbo.TB_M_MESSAGE (MSG_ID, MSG_TYPE, MSG_TEXT, CREATED_BY, CREATED_DT)
    SELECT S.MSG_ID, S.MSG_TYPE, S.MSG_TEXT, 'SYSTEM', GETDATE()
    FROM @MESSAGES S
    WHERE NOT EXISTS (SELECT 1 FROM dbo.TB_M_MESSAGE M WITH (UPDLOCK, HOLDLOCK) WHERE M.MSG_ID = S.MSG_ID);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
