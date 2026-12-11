CREATE PROCEDURE [dbo].[SP_XD02_Batch_CrossDockPartMasterUpload]
    @PROCESS_ID BIGINT,
    @USER_ID VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- REVIEW LATER: N is currently interpreted as the SQL Server calendar month. Confirm the authoritative business period.
    DECLARE @EXPECTED_PERIOD CHAR(6) = CONVERT(CHAR(6), DATEADD(MONTH, 1, GETDATE()), 112);
    DECLARE @LOG_SEQ INT;
    DECLARE @VALID_PART_STATUSES VARCHAR(MAX);

    SELECT @VALID_PART_STATUSES = STUFF((
        SELECT ', ' + S.SYSTEM_CD + ' - ' + COALESCE(S.SYSTEM_VALUE, '')
        FROM dbo.TB_M_SYSTEM S
        WHERE S.SYSTEM_TYPE = 'XDOCK_PART_STATUS'
        ORDER BY S.SYSTEM_CD
        FOR XML PATH(''), TYPE
    ).value('.', 'VARCHAR(MAX)'), 1, 2, '');

    CREATE TABLE #UploadRaw (
        SEQ_NO INT NOT NULL PRIMARY KEY,
        PART_NO VARCHAR(MAX) NULL,
        PERIOD VARCHAR(MAX) NULL,
        MIN_MAD VARCHAR(MAX) NULL,
        PCS_CASE VARCHAR(MAX) NULL,
        MAX_CASE_DAY VARCHAR(MAX) NULL,
        PART_STATUS VARCHAR(MAX) NULL
    );

    INSERT INTO #UploadRaw (SEQ_NO, PART_NO, PERIOD, MIN_MAD, PCS_CASE, MAX_CASE_DAY, PART_STATUS)
    SELECT SEQ_NO, NULLIF(LTRIM(RTRIM(PART_NO)), ''), NULLIF(LTRIM(RTRIM(PERIOD)), ''),
           NULLIF(LTRIM(RTRIM(MIN_MAD)), ''), NULLIF(LTRIM(RTRIM(PCS_CASE)), ''),
           NULLIF(LTRIM(RTRIM(MAX_CASE_DAY)), ''), NULLIF(LTRIM(RTRIM(PART_STATUS)), '')
    FROM dbo.TB_T_PART_CANDIDATE
    WHERE PROCESS_ID = @PROCESS_ID;

    CREATE TABLE #Errors (
        SEQ_NO INT NOT NULL,
        MESSAGE_TEXT VARCHAR(5000) NOT NULL
    );

    IF NOT EXISTS (SELECT 1 FROM #UploadRaw)
        INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT) VALUES (0, 'The upload template has no data rows.');

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') + ', Part No must be provided.'
    FROM #UploadRaw WHERE PART_NO IS NULL;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Part No ' + COALESCE(PART_NO, '') + ', Period ' + COALESCE(PERIOD, '') + ': Part No must have a maximum length of 12 characters.'
    FROM #UploadRaw WHERE PART_NO IS NOT NULL AND LEN(PART_NO) > 12;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') + ', Period must be a valid YYYYMM value with 6 characters.'
    FROM #UploadRaw
    WHERE PERIOD IS NULL OR LEN(PERIOD) <> 6 OR PERIOD LIKE '%[^0-9]%'
       OR TRY_CONVERT(DATE, PERIOD + '01', 112) IS NULL;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') + ', MIN MAD must be a non-negative integer.'
    FROM #UploadRaw
    WHERE MIN_MAD IS NULL OR MIN_MAD LIKE '%[^0-9]%'
       OR TRY_CONVERT(DECIMAL(30,15), MIN_MAD) IS NULL;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') + ', PCS/Case must be a non-negative integer that fits the database field.'
    FROM #UploadRaw
    WHERE PCS_CASE IS NULL OR PCS_CASE LIKE '%[^0-9]%'
       OR TRY_CONVERT(NUMERIC(8,0), PCS_CASE) IS NULL;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') + ', MAX Case/Day must be a non-negative integer that fits the database field.'
    FROM #UploadRaw
    WHERE MAX_CASE_DAY IS NULL OR MAX_CASE_DAY LIKE '%[^0-9]%'
       OR TRY_CONVERT(NUMERIC(8,0), MAX_CASE_DAY) IS NULL;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') + ', Part Status must have 1 character.'
    FROM #UploadRaw WHERE PART_STATUS IS NULL OR LEN(PART_STATUS) <> 1;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT MIN(SEQ_NO), 'Error duplication from Part No ' + PART_NO + ', Period ' + PERIOD
    FROM #UploadRaw
    WHERE PART_NO IS NOT NULL AND PERIOD IS NOT NULL
    GROUP BY PART_NO, PERIOD
    HAVING COUNT(*) > 1;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT R.SEQ_NO, 'Part No ' + R.PART_NO + ', Period ' + COALESCE(R.PERIOD, '') +
           ': Part Status must match a Cross Dock Part Status in TB_M_SYSTEM. Valid values: ' +
           COALESCE(@VALID_PART_STATUSES, '(none configured)') + '. Uploaded value: ' + COALESCE(R.PART_STATUS, '') + '.'
    FROM #UploadRaw R
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.TB_M_SYSTEM S
        WHERE S.SYSTEM_TYPE = 'XDOCK_PART_STATUS' AND S.SYSTEM_CD = R.PART_STATUS
    );

    IF EXISTS (SELECT 1 FROM #Errors)
    BEGIN
        SELECT @LOG_SEQ = ISNULL(MAX(SEQ_NO), 0) FROM dbo.TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID;
        INSERT INTO dbo.TB_R_LOG_D (PROCESS_ID, SEQ_NO, ERR_DT, LOC, USER_ID, MSG_ID, MSG_TYPE, MSG_TEXT)
        SELECT @PROCESS_ID, @LOG_SEQ + ROW_NUMBER() OVER (ORDER BY SEQ_NO, MESSAGE_TEXT), GETDATE(),
               'CrossDockPartMasterUpload', @USER_ID, 'MNSPSTD013E', 'E', MESSAGE_TEXT
        FROM #Errors;
        THROW 51001, 'Cross Dock Part Master upload basic validation failed.', 1;
    END;

    IF EXISTS (
        SELECT 1 FROM #UploadRaw R
        WHERE TRY_CONVERT(DECIMAL(38,0), R.PCS_CASE) * TRY_CONVERT(DECIMAL(38,0), R.MAX_CASE_DAY) > 99999999
    )
    BEGIN
        INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
        SELECT R.SEQ_NO, 'Error checking basic validation for Part No ' + R.PART_NO + ', Total PCS/Day must fit the database field.'
        FROM #UploadRaw R
        WHERE TRY_CONVERT(DECIMAL(38,0), R.PCS_CASE) * TRY_CONVERT(DECIMAL(38,0), R.MAX_CASE_DAY) > 99999999;
    END;

    IF EXISTS (SELECT 1 FROM #Errors)
    BEGIN
        SELECT @LOG_SEQ = ISNULL(MAX(SEQ_NO), 0) FROM dbo.TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID;
        INSERT INTO dbo.TB_R_LOG_D (PROCESS_ID, SEQ_NO, ERR_DT, LOC, USER_ID, MSG_ID, MSG_TYPE, MSG_TEXT)
        SELECT @PROCESS_ID, @LOG_SEQ + ROW_NUMBER() OVER (ORDER BY SEQ_NO, MESSAGE_TEXT), GETDATE(),
               'CrossDockPartMasterUpload', @USER_ID, 'MNSPSTD013E', 'E', MESSAGE_TEXT
        FROM #Errors;
        THROW 51001, 'Cross Dock Part Master upload basic validation failed.', 1;
    END;

    CREATE TABLE #UploadRows (
        SEQ_NO INT NOT NULL PRIMARY KEY,
        PART_NO VARCHAR(12) NOT NULL,
        PERIOD VARCHAR(6) NOT NULL,
        MIN_MAD NUMERIC(30,15) NOT NULL,
        PCS_CASE NUMERIC(8,0) NOT NULL,
        MAX_CASE_DAY NUMERIC(8,0) NOT NULL,
        PART_STATUS VARCHAR(1) NOT NULL,
        PART_NAME VARCHAR(50) NOT NULL
    );

    -- REVIEW LATER: TB_M_PART_MASTER permits 100-character names; candidate and interface tables permit 50.
    INSERT INTO #UploadRows (SEQ_NO, PART_NO, PERIOD, MIN_MAD, PCS_CASE, MAX_CASE_DAY, PART_STATUS, PART_NAME)
    SELECT R.SEQ_NO, R.PART_NO, R.PERIOD, TRY_CONVERT(NUMERIC(30,15), R.MIN_MAD),
           TRY_CONVERT(NUMERIC(8,0), R.PCS_CASE), TRY_CONVERT(NUMERIC(8,0), R.MAX_CASE_DAY),
           R.PART_STATUS, LEFT(M.PART_NAME, 50)
    FROM #UploadRaw R
    OUTER APPLY (
        SELECT TOP (1) PM.PART_NAME
        FROM dbo.TB_M_PART_MASTER PM
        WHERE PM.PART_NO = R.PART_NO
          AND CONVERT(DATE, PM.VALID_FROM) <= CONVERT(DATE, GETDATE())
          AND (PM.VALID_TO IS NULL OR CONVERT(DATE, PM.VALID_TO) >= CONVERT(DATE, GETDATE()))
        ORDER BY PM.VALID_FROM DESC
    ) M
    WHERE M.PART_NAME IS NOT NULL;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT R.SEQ_NO, 'Part No ' + R.PART_NO + ' not exist in table Part Master'
    FROM #UploadRaw R
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.TB_M_PART_MASTER PM
        WHERE PM.PART_NO = R.PART_NO
          AND CONVERT(DATE, PM.VALID_FROM) <= CONVERT(DATE, GETDATE())
          AND (PM.VALID_TO IS NULL OR CONVERT(DATE, PM.VALID_TO) >= CONVERT(DATE, GETDATE()))
    );

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT R.SEQ_NO,
           'Part No ' + R.PART_NO + ', Period ' + R.PERIOD +
           ' Max Case/Day must be less than or equal to total CASE/DAY mapping destination (Value SUM(CASE_DAY) FROM TB_M_PART_CANDIDATE_DEST)'
    FROM #UploadRows R
    OUTER APPLY (
        SELECT SUM(D.CASE_DAY) AS TOTAL_CASE_DAY
        FROM dbo.TB_M_PART_CANDIDATE_DEST D
        WHERE D.PART_NO = R.PART_NO AND D.PERIOD = R.PERIOD
    ) D
    -- Upload rule confirmed by the requester: MAX_CASE_DAY may equal but must not exceed SUM(CASE_DAY).
    -- REVIEW LATER: Manual Add/Edit currently enforces the opposite relationship; align it only after separate approval.
    WHERE D.TOTAL_CASE_DAY IS NOT NULL AND R.MAX_CASE_DAY > D.TOTAL_CASE_DAY;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Part No ' + PART_NO + ', Period ' + PERIOD + ' must be ' + @EXPECTED_PERIOD
    FROM #UploadRows WHERE PERIOD <> @EXPECTED_PERIOD;

    IF EXISTS (SELECT 1 FROM #Errors)
    BEGIN
        SELECT @LOG_SEQ = ISNULL(MAX(SEQ_NO), 0) FROM dbo.TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID;
        INSERT INTO dbo.TB_R_LOG_D (PROCESS_ID, SEQ_NO, ERR_DT, LOC, USER_ID, MSG_ID, MSG_TYPE, MSG_TEXT)
        SELECT @PROCESS_ID, @LOG_SEQ + ROW_NUMBER() OVER (ORDER BY SEQ_NO, MESSAGE_TEXT), GETDATE(),
               'CrossDockPartMasterUpload', @USER_ID, 'MNSPSTD013E', 'E', MESSAGE_TEXT
        FROM #Errors;
        THROW 51001, 'Cross Dock Part Master upload business validation failed.', 1;
    END;

    -- REVIEW LATER: Batch writes are currently all-or-nothing after whole-file validation.
    BEGIN TRY
        BEGIN TRANSACTION;

        CREATE TABLE #Changes (
            SEQ_NO INT NOT NULL PRIMARY KEY,
            PART_NO VARCHAR(15) NOT NULL,
            PERIOD VARCHAR(6) NOT NULL,
            IS_UPDATE BIT NOT NULL,
            PART_NAME VARCHAR(50) NOT NULL,
            MIN_MAD NUMERIC(30,15) NOT NULL,
            PCS_CASE NUMERIC(8,0) NOT NULL,
            MAX_CASE_DAY NUMERIC(8,0) NOT NULL,
            TOTAL_PCS_DAY NUMERIC(8,0) NOT NULL,
            PART_STATUS VARCHAR(1) NOT NULL,
            OLD_EFFECTIVE_START_DATE DATETIME NULL,
            OLD_PART_NAME VARCHAR(50) NULL,
            OLD_MIN_MAD NUMERIC(30,15) NULL,
            OLD_PCS_CASE NUMERIC(8,0) NULL,
            OLD_MAX_CASE_DAY NUMERIC(8,0) NULL,
            OLD_TOTAL_PCS_DAY NUMERIC(8,0) NULL,
            OLD_PART_STATUS VARCHAR(1) NULL,
            OLD_SYNC_STATUS VARCHAR(1) NULL
        );

        INSERT INTO #Changes
        SELECT R.SEQ_NO, R.PART_NO, R.PERIOD,
               CASE WHEN C.PART_NO IS NULL THEN 0 ELSE 1 END,
               R.PART_NAME, R.MIN_MAD, R.PCS_CASE, R.MAX_CASE_DAY,
               CONVERT(NUMERIC(8,0), R.PCS_CASE * R.MAX_CASE_DAY), R.PART_STATUS,
               C.EFFECTIVE_START_DATE, C.PART_NAME, C.MIN_MAD, C.PCS_CASE,
               C.MAX_CASE_DAY, C.TOTAL_PCS_DAY, C.PART_STATUS, C.SYNC_STATUS
        FROM #UploadRows R
        LEFT JOIN dbo.TB_M_PART_CANDIDATE C WITH (UPDLOCK, HOLDLOCK)
          ON C.PART_NO = R.PART_NO AND C.PERIOD = R.PERIOD;

        -- EFFECTIVE_START_DATE is the first day of the uploaded YYYYMM period.
        UPDATE C
        SET EFFECTIVE_START_DATE = CONVERT(DATE, U.PERIOD + '01', 112),
            PART_NAME = U.PART_NAME,
            MIN_MAD = U.MIN_MAD,
            PCS_CASE = U.PCS_CASE,
            MAX_CASE_DAY = U.MAX_CASE_DAY,
            TOTAL_PCS_DAY = U.TOTAL_PCS_DAY,
            PART_STATUS = U.PART_STATUS,
            SYNC_STATUS = '0',
            SYNC_DT = NULL,
            LAST_SOURCE = 'UPLOAD',
            LAST_UPLOAD_ID = @PROCESS_ID,
            CHANGED_BY = @USER_ID,
            CHANGED_DT = GETDATE()
        FROM dbo.TB_M_PART_CANDIDATE C
        INNER JOIN #Changes U ON U.PART_NO = C.PART_NO AND U.PERIOD = C.PERIOD
        WHERE U.IS_UPDATE = 1;

        -- Inactive candidates must not retain destination allocation quantities after upload.
        UPDATE D
        SET CASE_DAY = 0,
            PCS_DAY = 0,
            PERCENTAGE = 0,
            CHANGED_BY = @USER_ID,
            CHANGED_DT = GETDATE()
        FROM dbo.TB_M_PART_CANDIDATE_DEST D
        INNER JOIN #Changes U ON U.PART_NO = D.PART_NO AND U.PERIOD = D.PERIOD
        WHERE U.IS_UPDATE = 1 AND U.PART_STATUS = '2';

        INSERT INTO dbo.TB_M_PART_CANDIDATE
            (PART_NO, PERIOD, EFFECTIVE_START_DATE, PART_NAME, MIN_MAD, PCS_CASE,
             MAX_CASE_DAY, TOTAL_PCS_DAY, PART_STATUS, SYNC_STATUS, LAST_SOURCE,
             LAST_UPLOAD_ID, CREATED_BY, CREATED_DT)
        SELECT U.PART_NO, U.PERIOD, CONVERT(DATE, U.PERIOD + '01', 112), U.PART_NAME,
               U.MIN_MAD, U.PCS_CASE, U.MAX_CASE_DAY, U.TOTAL_PCS_DAY, U.PART_STATUS,
               '0', 'UPLOAD', @PROCESS_ID, @USER_ID, GETDATE()
        FROM #Changes U
        WHERE U.IS_UPDATE = 0;

        CREATE TABLE #History (
            PART_NO VARCHAR(15) NOT NULL,
            PERIOD VARCHAR(6) NOT NULL,
            EVENT_TYPE VARCHAR(10) NOT NULL,
            FIELD_NAME VARCHAR(50) NOT NULL,
            OLD_VALUE VARCHAR(255) NULL,
            NEW_VALUE VARCHAR(255) NOT NULL
        );

        INSERT INTO #History (PART_NO, PERIOD, EVENT_TYPE, FIELD_NAME, OLD_VALUE, NEW_VALUE)
        SELECT U.PART_NO, U.PERIOD, 'Add', F.FIELD_NAME, NULL, F.NEW_VALUE
        FROM #Changes U
        CROSS APPLY (VALUES
            ('Part No', CONVERT(VARCHAR(255), U.PART_NO)),
            ('Period', CONVERT(VARCHAR(255), U.PERIOD)),
            ('Effective Date', CONVERT(VARCHAR(255), CONVERT(DATE, U.PERIOD + '01', 112), 121)),
            ('Part Name', CONVERT(VARCHAR(255), U.PART_NAME)),
            ('Min MAD', CONVERT(VARCHAR(255), U.MIN_MAD)),
            ('PCS/Case', CONVERT(VARCHAR(255), U.PCS_CASE)),
            ('Max Case/Day', CONVERT(VARCHAR(255), U.MAX_CASE_DAY)),
            ('Total PCS/Day', CONVERT(VARCHAR(255), U.TOTAL_PCS_DAY)),
            ('Part Status', CONVERT(VARCHAR(255), U.PART_STATUS))
        ) F(FIELD_NAME, NEW_VALUE)
        WHERE U.IS_UPDATE = 0;

        INSERT INTO #History (PART_NO, PERIOD, EVENT_TYPE, FIELD_NAME, OLD_VALUE, NEW_VALUE)
        SELECT U.PART_NO, U.PERIOD, 'Edit', F.FIELD_NAME, F.OLD_VALUE, F.NEW_VALUE
        FROM #Changes U
        CROSS APPLY (VALUES
            ('Effective Date', CONVERT(VARCHAR(255), U.OLD_EFFECTIVE_START_DATE, 121), CONVERT(VARCHAR(255), CONVERT(DATE, U.PERIOD + '01', 112), 121)),
            ('Part Name', CONVERT(VARCHAR(255), U.OLD_PART_NAME), CONVERT(VARCHAR(255), U.PART_NAME)),
            ('Min MAD', CONVERT(VARCHAR(255), U.OLD_MIN_MAD), CONVERT(VARCHAR(255), U.MIN_MAD)),
            ('PCS/Case', CONVERT(VARCHAR(255), U.OLD_PCS_CASE), CONVERT(VARCHAR(255), U.PCS_CASE)),
            ('Max Case/Day', CONVERT(VARCHAR(255), U.OLD_MAX_CASE_DAY), CONVERT(VARCHAR(255), U.MAX_CASE_DAY)),
            ('Total PCS/Day', CONVERT(VARCHAR(255), U.OLD_TOTAL_PCS_DAY), CONVERT(VARCHAR(255), U.TOTAL_PCS_DAY)),
            ('Part Status', CONVERT(VARCHAR(255), U.OLD_PART_STATUS), CONVERT(VARCHAR(255), U.PART_STATUS))
        ) F(FIELD_NAME, OLD_VALUE, NEW_VALUE)
        WHERE U.IS_UPDATE = 1 AND ISNULL(F.OLD_VALUE, '') <> ISNULL(F.NEW_VALUE, '');

        -- REVIEW LATER: The history primary key allows one row per field/event; repeat uploads refresh that row's old/new values.
        UPDATE H
        SET SOURCE = 'UPLOAD', UPLOAD_ID = @PROCESS_ID, OLD_VALUE = F.OLD_VALUE,
            NEW_VALUE = F.NEW_VALUE, CHANGED_BY = @USER_ID, CHANGED_DT = GETDATE()
        FROM dbo.TB_H_PART_CANDIDATE H
        INNER JOIN #History F
          ON F.PART_NO = H.PART_NO AND F.PERIOD = H.PERIOD
         AND F.EVENT_TYPE = H.EVENT_TYPE AND F.FIELD_NAME = H.FIELD_NAME;

        INSERT INTO dbo.TB_H_PART_CANDIDATE
            (PART_NO, PERIOD, EVENT_TYPE, SOURCE, UPLOAD_ID, FIELD_NAME, OLD_VALUE,
             NEW_VALUE, CREATED_BY, CREATED_DT)
        SELECT F.PART_NO, F.PERIOD, F.EVENT_TYPE, 'UPLOAD', @PROCESS_ID, F.FIELD_NAME,
               F.OLD_VALUE, F.NEW_VALUE, @USER_ID, GETDATE()
        FROM #History F
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.TB_H_PART_CANDIDATE H WITH (UPDLOCK, HOLDLOCK)
            WHERE H.PART_NO = F.PART_NO AND H.PERIOD = F.PERIOD
              AND H.EVENT_TYPE = F.EVENT_TYPE AND H.FIELD_NAME = F.FIELD_NAME
        );

        CREATE TABLE #InterfaceRows (
            PERIOD VARCHAR(6) NOT NULL,
            [ACTION] VARCHAR(10) NOT NULL,
            PART_STATUS VARCHAR(1) NOT NULL,
            PART_NO VARCHAR(15) NOT NULL,
            PART_NAME VARCHAR(50) NOT NULL,
            PCS_CASE NUMERIC(8,0) NOT NULL,
            MAX_CASE_DAY NUMERIC(8,0) NOT NULL,
            TOTAL_PCS_DAY NUMERIC(8,0) NOT NULL,
            OPERATION_TYPE VARCHAR(1) NOT NULL,
            NSP_PART_NO VARCHAR(25) NOT NULL
        );

        INSERT INTO #InterfaceRows
        SELECT U.PERIOD, CASE WHEN U.IS_UPDATE = 1 THEN 'EDIT' ELSE 'ADD' END,
               U.PART_STATUS, U.PART_NO, U.PART_NAME, U.PCS_CASE, U.MAX_CASE_DAY,
               U.TOTAL_PCS_DAY,
               CASE
                   WHEN Prev.PERIOD IS NULL OR Prev.SYNC_STATUS = '0' THEN '4'
                   WHEN Prev.TOTAL_PCS_DAY > U.TOTAL_PCS_DAY THEN '1'
                   WHEN Prev.TOTAL_PCS_DAY < U.TOTAL_PCS_DAY THEN '2'
                   WHEN Prev.TOTAL_PCS_DAY = U.TOTAL_PCS_DAY AND ISNULL(Prev.PCS_CASE, 0) <> U.PCS_CASE THEN '3'
                   WHEN Prev.TOTAL_PCS_DAY = U.TOTAL_PCS_DAY AND ISNULL(Prev.PCS_CASE, 0) = U.PCS_CASE
                        AND (EXISTS (SELECT 1 FROM dbo.TB_H_STG_APPOLE_EXPORT E WHERE E.PERIOD = U.PERIOD AND E.PART_NO = U.PART_NO AND E.[ACTION] IN ('ADD', 'EDIT'))
                             OR EXISTS (SELECT 1 FROM dbo.TB_H_STG_GTOPAS G WHERE G.PERIOD = CONVERT(CHAR(6), GETDATE(), 112) AND G.P_NO = P.NSP_PART_NO AND G.[ACTION] IN ('ADD', 'EDIT'))) THEN '5'
                   ELSE '0'
               END,
               P.NSP_PART_NO
        FROM #Changes U
        OUTER APPLY (
            SELECT P.PERIOD, P.TOTAL_PCS_DAY, P.PCS_CASE, P.SYNC_STATUS
            FROM dbo.TB_M_PART_CANDIDATE P WITH (UPDLOCK, HOLDLOCK)
            WHERE P.PART_NO = U.PART_NO
              AND P.PERIOD = CONVERT(CHAR(6), DATEADD(MONTH, -1, CONVERT(DATE, U.PERIOD + '01', 112)), 112)
        ) Prev
        -- REVIEW LATER: Five-character grouping can make a 15-character PART_NO longer than TB_H_STG_GTOPAS.P_NO (VARCHAR(15)).
        CROSS APPLY (
            SELECT CASE WHEN LEN(U.PART_NO) > 10 THEN STUFF(STUFF(U.PART_NO, 6, 0, '-'), 12, 0, '-')
                        WHEN LEN(U.PART_NO) > 5 THEN STUFF(U.PART_NO, 6, 0, '-')
                        ELSE U.PART_NO END AS NSP_PART_NO
        ) P;

        UPDATE H
        SET PART_STATUS = I.PART_STATUS, OPERATOR_ID = 'P6', PART_NAME = I.PART_NAME,
            SHIPPING_BOX_QTY = I.PCS_CASE, MAX_SHIPPING_BOX_QTY = I.MAX_CASE_DAY,
            MAX_ALLOWANCE_QTY = I.TOTAL_PCS_DAY, OPERATION_TYPE = I.OPERATION_TYPE,
            SOURCE = 'UPLOAD', SYNC_STATUS = '0', SYNC_DT = NULL,
            CHANGED_BY = @USER_ID, CHANGED_DT = GETDATE()
        FROM dbo.TB_H_STG_APPOLE_KANBAN H WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN #InterfaceRows I
          ON I.PERIOD = H.PERIOD AND I.[ACTION] = H.[ACTION] AND I.PART_NO = H.PART_NO;

        -- REVIEW LATER: Confirm how a prior ADD staging row should interact with a later EDIT staging row for the same part and period.
        INSERT INTO dbo.TB_H_STG_APPOLE_KANBAN
            (PERIOD, [ACTION], PART_STATUS, OPERATOR_ID, PART_NO, PART_NAME,
             SHIPPING_BOX_QTY, MAX_SHIPPING_BOX_QTY, MAX_ALLOWANCE_QTY, OPERATION_TYPE,
             SOURCE, SYNC_STATUS, SYNC_DT, CREATED_BY, CREATED_DT)
        SELECT I.PERIOD, I.[ACTION], I.PART_STATUS, 'P6', I.PART_NO, I.PART_NAME,
               I.PCS_CASE, I.MAX_CASE_DAY, I.TOTAL_PCS_DAY, I.OPERATION_TYPE,
               'UPLOAD', '0', NULL, @USER_ID, GETDATE()
        FROM #InterfaceRows I
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.TB_H_STG_APPOLE_KANBAN H WITH (UPDLOCK, HOLDLOCK)
            WHERE H.PERIOD = I.PERIOD AND H.[ACTION] = I.[ACTION] AND H.PART_NO = I.PART_NO
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;

    SELECT 'SUCCESS' AS RESULT;
END;
