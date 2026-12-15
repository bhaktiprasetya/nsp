CREATE PROCEDURE [dbo].[SP_XD03_Batch_PartDestinationMappingUpload]
    @PROCESS_ID BIGINT,
    @USER_ID VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EXPECTED_PERIOD CHAR(6) = CONVERT(CHAR(6), GETDATE(), 112);
    DECLARE @LOG_SEQ INT;

    CREATE TABLE #UploadRaw (
        SEQ_NO INT NOT NULL PRIMARY KEY,
        PART_NO VARCHAR(MAX) NULL,
        DEST_CODE VARCHAR(MAX) NULL,
        CASE_DAY VARCHAR(MAX) NULL,
        ORDER_TYPE VARCHAR(MAX) NULL,
        PERIOD VARCHAR(MAX) NULL
    );

    INSERT INTO #UploadRaw (SEQ_NO, PART_NO, DEST_CODE, CASE_DAY, ORDER_TYPE, PERIOD)
    SELECT SEQ_NO,
           NULLIF(LTRIM(RTRIM(PART_NO)), ''),
           NULLIF(LTRIM(RTRIM(DEST_CODE)), ''),
           NULLIF(LTRIM(RTRIM(CASE_DAY)), ''),
           NULLIF(LTRIM(RTRIM(ORDER_TYPE)), ''),
           NULLIF(LTRIM(RTRIM(PERIOD)), '')
    FROM dbo.TB_T_PART_CANDIDATE_DEST
    WHERE PROCESS_ID = @PROCESS_ID;

    CREATE TABLE #Errors (
        SEQ_NO INT NOT NULL,
        MESSAGE_TEXT VARCHAR(5000) NOT NULL
    );

    IF NOT EXISTS (SELECT 1 FROM #UploadRaw)
        INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT) VALUES (0, 'The upload template has no data rows.');

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') +
           ' and Dest Code ' + COALESCE(DEST_CODE, '') + ', Part No must be provided.'
    FROM #UploadRaw WHERE PART_NO IS NULL;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + PART_NO +
           ' and Dest Code ' + COALESCE(DEST_CODE, '') + ', Part No must have a maximum length of 12 characters.'
    FROM #UploadRaw WHERE PART_NO IS NOT NULL AND LEN(PART_NO) > 12;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') +
           ' and Dest Code ' + COALESCE(DEST_CODE, '') + ', Dest Code must be provided.'
    FROM #UploadRaw WHERE DEST_CODE IS NULL;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') +
           ' and Dest Code ' + DEST_CODE + ', Dest Code must have a maximum length of 7 characters.'
    FROM #UploadRaw WHERE DEST_CODE IS NOT NULL AND LEN(DEST_CODE) > 7;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') +
           ' and Dest Code ' + COALESCE(DEST_CODE, '') + ', CASE/DAY must be a positive integer.'
    FROM #UploadRaw
    WHERE CASE_DAY IS NULL OR CASE_DAY LIKE '%[^0-9]%'
       OR TRY_CONVERT(NUMERIC(8,0), CASE_DAY) IS NULL
       OR TRY_CONVERT(NUMERIC(8,0), CASE_DAY) <= 0;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') +
           ' and Dest Code ' + COALESCE(DEST_CODE, '') + ', PERIOD must be a valid YYYYMM value for the current month.'
    FROM #UploadRaw
    WHERE PERIOD IS NULL OR LEN(PERIOD) <> 6 OR PERIOD LIKE '%[^0-9]%'
       OR TRY_CONVERT(DATE, PERIOD + '01', 112) IS NULL OR PERIOD <> @EXPECTED_PERIOD;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') +
           ' and Dest Code ' + COALESCE(DEST_CODE, '') + ', ORDER_TYPE must be provided.'
    FROM #UploadRaw WHERE ORDER_TYPE IS NULL;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT SEQ_NO, 'Error checking basic validation for Part No ' + COALESCE(PART_NO, '') +
           ' and Dest Code ' + COALESCE(DEST_CODE, '') + ', ORDER_TYPE must have a maximum length of 4 characters.'
    FROM #UploadRaw WHERE ORDER_TYPE IS NOT NULL AND LEN(ORDER_TYPE) > 4;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT MIN(SEQ_NO), 'Error duplication from Part No ' + PART_NO + ' and Dest Code ' + DEST_CODE
    FROM #UploadRaw
    WHERE PART_NO IS NOT NULL AND DEST_CODE IS NOT NULL AND ORDER_TYPE IS NOT NULL AND PERIOD IS NOT NULL
    GROUP BY PART_NO, DEST_CODE, ORDER_TYPE, PERIOD
    HAVING COUNT(*) > 1;

    IF EXISTS (SELECT 1 FROM #Errors)
    BEGIN
        SELECT @LOG_SEQ = ISNULL(MAX(SEQ_NO), 0) FROM dbo.TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID;
        INSERT INTO dbo.TB_R_LOG_D (PROCESS_ID, SEQ_NO, ERR_DT, LOC, USER_ID, MSG_ID, MSG_TYPE, MSG_TEXT)
        SELECT @PROCESS_ID, @LOG_SEQ + ROW_NUMBER() OVER (ORDER BY SEQ_NO, MESSAGE_TEXT), GETDATE(),
               'CrossDockPartDestinationMappingUpload', @USER_ID, 'MNSPSTD013E', 'E', MESSAGE_TEXT
        FROM #Errors;
        THROW 51001, 'Cross Dock Part Destination Mapping upload basic validation failed.', 1;
    END;

    CREATE TABLE #UploadRows (
        SEQ_NO INT NOT NULL PRIMARY KEY,
        PART_NO VARCHAR(12) NOT NULL,
        DEST_CODE VARCHAR(7) NOT NULL,
        CASE_DAY NUMERIC(8,0) NOT NULL,
        PERIOD VARCHAR(6) NOT NULL,
        ORDER_TYPE VARCHAR(4) NOT NULL
    );

    INSERT INTO #UploadRows (SEQ_NO, PART_NO, DEST_CODE, CASE_DAY, PERIOD, ORDER_TYPE)
    SELECT SEQ_NO, PART_NO, DEST_CODE, TRY_CONVERT(NUMERIC(8,0), CASE_DAY), PERIOD, ORDER_TYPE
    FROM #UploadRaw;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT R.SEQ_NO, 'Part No ' + R.PART_NO + ', Period ' + R.PERIOD + ' not exist in table Part Master Candidate'
    FROM #UploadRows R
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.TB_M_PART_CANDIDATE P
        WHERE P.PART_NO = R.PART_NO AND P.PERIOD = R.PERIOD
    );

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT R.SEQ_NO, 'Part No ' + R.PART_NO + ' not exist in table Destination Master ' + R.DEST_CODE
    FROM #UploadRows R
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.TB_M_H0125_DESTINATION D
        WHERE D.DESTINATION_CD = R.DEST_CODE
    );

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT R.SEQ_NO, 'Part No ' + R.PART_NO + ', Destination Code ' + R.DEST_CODE +
           ', Period ' + R.PERIOD + ', ORDER TYPE MUST **, 9, 3'
    FROM #UploadRows R
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.TB_M_SYSTEM S
        WHERE S.SYSTEM_TYPE = 'XDOCK_ORDER_TYPE' AND S.SYSTEM_CD = R.ORDER_TYPE
    );

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT R.SEQ_NO, 'Part No ' + R.PART_NO + ', CASE/DAY calculation exceeds the permanent table field size.'
    FROM #UploadRows R
    INNER JOIN dbo.TB_M_PART_CANDIDATE P
        ON P.PART_NO = R.PART_NO AND P.PERIOD = R.PERIOD
    WHERE CONVERT(DECIMAL(20,0), P.PCS_CASE) * CONVERT(DECIMAL(20,0), R.CASE_DAY) > 99999999;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT R.SEQ_NO, 'Part No ' + R.PART_NO + ', PERCENTAGE calculation exceeds the permanent table field size.'
    FROM #UploadRows R
    INNER JOIN dbo.TB_M_PART_CANDIDATE P
        ON P.PART_NO = R.PART_NO AND P.PERIOD = R.PERIOD
    WHERE P.TOTAL_PCS_DAY > 0
      AND CEILING((CONVERT(DECIMAL(20,0), P.PCS_CASE) * CONVERT(DECIMAL(20,0), R.CASE_DAY) * 100)
                  / CONVERT(DECIMAL(20,0), P.TOTAL_PCS_DAY)) > 99999999;

    INSERT INTO #Errors (SEQ_NO, MESSAGE_TEXT)
    SELECT R.SEQ_NO,
           'Part No ' + R.PART_NO + ', Period ' + R.PERIOD + ' Total CASE/DAY mapping destination (' +
           CONVERT(VARCHAR(40), ISNULL(CurrentMap.TOTAL_CASE_DAY, 0) + FileMap.TOTAL_CASE_DAY) +
           ') must not exceed Max Case/Day ' + CONVERT(VARCHAR(20), P.MAX_CASE_DAY)
    FROM #UploadRows R
    INNER JOIN dbo.TB_M_PART_CANDIDATE P
        ON P.PART_NO = R.PART_NO AND P.PERIOD = R.PERIOD
    INNER JOIN (
        SELECT PART_NO, PERIOD, SUM(CASE_DAY) AS TOTAL_CASE_DAY
        FROM #UploadRows
        GROUP BY PART_NO, PERIOD
    ) FileMap
        ON FileMap.PART_NO = R.PART_NO AND FileMap.PERIOD = R.PERIOD
    OUTER APPLY (
        SELECT SUM(D.CASE_DAY) AS TOTAL_CASE_DAY
        FROM dbo.TB_M_PART_CANDIDATE_DEST D
        WHERE D.PART_NO = R.PART_NO AND D.PERIOD = R.PERIOD
          AND NOT EXISTS (
              SELECT 1 FROM #UploadRows U
              WHERE U.PART_NO = D.PART_NO AND U.PERIOD = D.PERIOD
                AND U.DEST_CODE = D.DEST_CODE AND U.ORDER_TYPE = D.ORDER_TYPE
          )
    ) CurrentMap
    WHERE ISNULL(CurrentMap.TOTAL_CASE_DAY, 0) + FileMap.TOTAL_CASE_DAY > P.MAX_CASE_DAY;

    IF EXISTS (SELECT 1 FROM #Errors)
    BEGIN
        SELECT @LOG_SEQ = ISNULL(MAX(SEQ_NO), 0) FROM dbo.TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID;
        INSERT INTO dbo.TB_R_LOG_D (PROCESS_ID, SEQ_NO, ERR_DT, LOC, USER_ID, MSG_ID, MSG_TYPE, MSG_TEXT)
        SELECT @PROCESS_ID, @LOG_SEQ + ROW_NUMBER() OVER (ORDER BY SEQ_NO, MESSAGE_TEXT), GETDATE(),
               'CrossDockPartDestinationMappingUpload', @USER_ID, 'MNSPSTD013E', 'E', MESSAGE_TEXT
        FROM #Errors;
        THROW 51001, 'Cross Dock Part Destination Mapping upload business validation failed.', 1;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        CREATE TABLE #Changes (
            SEQ_NO INT NOT NULL PRIMARY KEY,
            PART_NO VARCHAR(12) NOT NULL,
            DEST_CODE VARCHAR(7) NOT NULL,
            CASE_DAY NUMERIC(8,0) NOT NULL,
            PERIOD VARCHAR(6) NOT NULL,
            ORDER_TYPE VARCHAR(4) NOT NULL,
            IS_UPDATE BIT NOT NULL,
            IS_DESTINATION_CHANGED BIT NOT NULL,
            PCS_DAY NUMERIC(8,0) NOT NULL,
            PERCENTAGE NUMERIC(8,0) NOT NULL
        );

        INSERT INTO #Changes (SEQ_NO, PART_NO, DEST_CODE, CASE_DAY, PERIOD, ORDER_TYPE, IS_UPDATE,
                              IS_DESTINATION_CHANGED, PCS_DAY, PERCENTAGE)
        SELECT R.SEQ_NO, R.PART_NO, R.DEST_CODE, R.CASE_DAY, R.PERIOD, R.ORDER_TYPE,
               CASE WHEN D.PART_NO IS NULL THEN 0 ELSE 1 END,
               CASE WHEN D.PART_NO IS NULL OR D.CASE_DAY <> R.CASE_DAY
                          OR D.PCS_DAY <> CONVERT(NUMERIC(8,0), P.PCS_CASE * R.CASE_DAY)
                          OR D.PERCENTAGE <> CASE WHEN P.TOTAL_PCS_DAY = 0 THEN 0
                               ELSE CONVERT(NUMERIC(8,0), CEILING((CONVERT(DECIMAL(20,0), P.PCS_CASE) * R.CASE_DAY * 100)
                                                                  / CONVERT(DECIMAL(20,0), P.TOTAL_PCS_DAY))) END
                    THEN 1 ELSE 0 END,
               CONVERT(NUMERIC(8,0), P.PCS_CASE * R.CASE_DAY),
               CASE WHEN P.TOTAL_PCS_DAY = 0 THEN 0
                    ELSE CONVERT(NUMERIC(8,0), CEILING((CONVERT(DECIMAL(20,0), P.PCS_CASE) * R.CASE_DAY * 100)
                                                       / CONVERT(DECIMAL(20,0), P.TOTAL_PCS_DAY))) END
        FROM #UploadRows R
        INNER JOIN dbo.TB_M_PART_CANDIDATE P WITH (UPDLOCK, HOLDLOCK)
            ON P.PART_NO = R.PART_NO AND P.PERIOD = R.PERIOD
        LEFT JOIN dbo.TB_M_PART_CANDIDATE_DEST D WITH (UPDLOCK, HOLDLOCK)
            ON D.PART_NO = R.PART_NO AND D.DEST_CODE = R.DEST_CODE
           AND D.PERIOD = R.PERIOD AND D.ORDER_TYPE = R.ORDER_TYPE;

        UPDATE D
        SET CASE_DAY = C.CASE_DAY,
            PCS_DAY = C.PCS_DAY,
            PERCENTAGE = C.PERCENTAGE,
            CHANGED_BY = @USER_ID,
            CHANGED_DT = GETDATE()
        FROM dbo.TB_M_PART_CANDIDATE_DEST D
        INNER JOIN #Changes C
            ON C.PART_NO = D.PART_NO AND C.DEST_CODE = D.DEST_CODE
           AND C.PERIOD = D.PERIOD AND C.ORDER_TYPE = D.ORDER_TYPE
        WHERE C.IS_UPDATE = 1;

        INSERT INTO dbo.TB_M_PART_CANDIDATE_DEST
            (PART_NO, DEST_CODE, PERIOD, ORDER_TYPE, CASE_DAY, PCS_DAY, PERCENTAGE, CREATED_BY, CREATED_DT)
        SELECT PART_NO, DEST_CODE, PERIOD, ORDER_TYPE, CASE_DAY, PCS_DAY, PERCENTAGE, @USER_ID, GETDATE()
        FROM #Changes
        WHERE IS_UPDATE = 0;

        UPDATE P
        SET SYNC_STATUS = '0', SYNC_DT = NULL, CHANGED_BY = @USER_ID, CHANGED_DT = GETDATE()
        FROM dbo.TB_M_PART_CANDIDATE P
        WHERE EXISTS (
            SELECT 1 FROM #Changes C
            WHERE C.PART_NO = P.PART_NO AND C.PERIOD = P.PERIOD
        );

        CREATE TABLE #OperationRows (
            PERIOD VARCHAR(6) NOT NULL,
            [ACTION] VARCHAR(10) NOT NULL,
            PART_NO VARCHAR(15) NOT NULL,
            PART_STATUS VARCHAR(1) NOT NULL,
            PART_NAME VARCHAR(50) NOT NULL,
            PCS_CASE NUMERIC(8,0) NOT NULL,
            MAX_CASE_DAY NUMERIC(8,0) NOT NULL,
            TOTAL_PCS_DAY NUMERIC(8,0) NOT NULL,
            OPERATION_TYPE VARCHAR(1) NOT NULL,
            PRIMARY KEY (PERIOD, PART_NO)
        );

        INSERT INTO #OperationRows
            (PERIOD, [ACTION], PART_NO, PART_STATUS, PART_NAME, PCS_CASE,
             MAX_CASE_DAY, TOTAL_PCS_DAY, OPERATION_TYPE)
        SELECT P.PERIOD,
               COALESCE(Pending.[ACTION], CASE WHEN M.OPERATION_TYPE IN ('3', '4') THEN 'ADD' ELSE 'EDIT' END),
               P.PART_NO, P.PART_STATUS, P.PART_NAME, P.PCS_CASE,
               P.MAX_CASE_DAY, P.TOTAL_PCS_DAY, M.OPERATION_TYPE
        FROM
        (
            SELECT DISTINCT PART_NO, PERIOD
            FROM #Changes
        ) C
        INNER JOIN dbo.TB_M_PART_CANDIDATE P
            ON P.PART_NO = C.PART_NO AND P.PERIOD = C.PERIOD
        OUTER APPLY
        (
            SELECT TOP (1) H.[ACTION]
            FROM dbo.TB_H_STG_APPOLE_KANBAN H
            WHERE H.PERIOD = P.PERIOD AND H.PART_NO = P.PART_NO
              AND H.SYNC_STATUS = '0'
            ORDER BY CASE WHEN H.[ACTION] = 'ADD' THEN 0 ELSE 1 END, H.CREATED_DT DESC
        ) Pending
        CROSS APPLY
        (
            SELECT dbo.Fn_XD_GetOperationType(
                P.PART_NO, P.PERIOD,
                P.MAX_CASE_DAY, P.MAX_CASE_DAY,
                P.PCS_CASE, P.PCS_CASE,
                P.PART_STATUS, P.PART_STATUS,
                CASE WHEN EXISTS (
                    SELECT 1 FROM #Changes Changed
                    WHERE Changed.PART_NO = P.PART_NO AND Changed.PERIOD = P.PERIOD
                      AND Changed.IS_DESTINATION_CHANGED = 1
                ) THEN 1 ELSE 0 END) AS OPERATION_TYPE
        ) M
        WHERE M.OPERATION_TYPE IS NOT NULL;

        UPDATE K WITH (UPDLOCK, HOLDLOCK)
        SET PART_STATUS = O.PART_STATUS,
            OPERATOR_ID = 'P6',
            PART_NAME = O.PART_NAME,
            SHIPPING_BOX_QTY = O.PCS_CASE,
            MAX_SHIPPING_BOX_QTY = O.MAX_CASE_DAY,
            MAX_ALLOWANCE_QTY = O.TOTAL_PCS_DAY,
            OPERATION_TYPE = O.OPERATION_TYPE,
            SOURCE = 'UPLOAD',
            SYNC_STATUS = '0',
            SYNC_DT = NULL,
            CHANGED_BY = @USER_ID,
            CHANGED_DT = GETDATE()
        FROM dbo.TB_H_STG_APPOLE_KANBAN K
        INNER JOIN #OperationRows O
            ON O.PERIOD = K.PERIOD AND O.[ACTION] = K.[ACTION] AND O.PART_NO = K.PART_NO;

        INSERT INTO dbo.TB_H_STG_APPOLE_KANBAN
            (PERIOD, [ACTION], PART_STATUS, OPERATOR_ID, PART_NO, PART_NAME,
             SHIPPING_BOX_QTY, MAX_SHIPPING_BOX_QTY, MAX_ALLOWANCE_QTY, OPERATION_TYPE,
             SOURCE, SYNC_STATUS, SYNC_DT, CREATED_BY, CREATED_DT)
        SELECT O.PERIOD, O.[ACTION], O.PART_STATUS, 'P6', O.PART_NO, O.PART_NAME,
               O.PCS_CASE, O.MAX_CASE_DAY, O.TOTAL_PCS_DAY, O.OPERATION_TYPE,
               'UPLOAD', '0', NULL, @USER_ID, GETDATE()
        FROM #OperationRows O
        WHERE NOT EXISTS
        (
            SELECT 1 FROM dbo.TB_H_STG_APPOLE_KANBAN K WITH (UPDLOCK, HOLDLOCK)
            WHERE K.PERIOD = O.PERIOD AND K.[ACTION] = O.[ACTION] AND K.PART_NO = O.PART_NO
        );

        CREATE TABLE #InterfaceRows (
            SEQ_NO INT NOT NULL PRIMARY KEY,
            PERIOD VARCHAR(6) NOT NULL,
            [ACTION] VARCHAR(10) NOT NULL,
            PART_NO VARCHAR(12) NOT NULL,
            NSP_PART_NO VARCHAR(15) NOT NULL,
            DEST_CODE VARCHAR(7) NOT NULL,
            ORDER_TYPE VARCHAR(4) NOT NULL,
            PCS_CASE NUMERIC(8,0) NOT NULL
        );

        INSERT INTO #InterfaceRows (SEQ_NO, PERIOD, [ACTION], PART_NO, NSP_PART_NO, DEST_CODE, ORDER_TYPE, PCS_CASE)
        SELECT C.SEQ_NO,
               C.PERIOD,
               CASE
                   WHEN EXISTS (
                       SELECT 1 FROM dbo.TB_H_STG_APPOLE_EXPORT E
                       WHERE E.PERIOD = C.PERIOD AND E.DEST_CODE = LEFT(C.DEST_CODE, 5)
                         AND E.[ACTION] = 'ADD' AND E.PART_NO = C.PART_NO
                         AND E.BUYER_PD = RIGHT(C.DEST_CODE, 2) AND E.ORDER_TYPE = C.ORDER_TYPE
                   ) THEN 'ADD'
                   WHEN C.IS_UPDATE = 1 THEN 'EDIT'
                   ELSE 'ADD'
               END,
               C.PART_NO,
               CASE
                   WHEN CHARINDEX('-', C.PART_NO) > 0 THEN C.PART_NO
                   WHEN LEN(C.PART_NO) > 10 THEN STUFF(STUFF(C.PART_NO, 6, 0, '-'), 12, 0, '-')
                   WHEN LEN(C.PART_NO) > 5 THEN STUFF(C.PART_NO, 6, 0, '-')
                   ELSE C.PART_NO
               END,
               C.DEST_CODE,
               C.ORDER_TYPE,
               P.PCS_CASE
        FROM #Changes C
        INNER JOIN dbo.TB_M_PART_CANDIDATE P
            ON P.PART_NO = C.PART_NO AND P.PERIOD = C.PERIOD
        INNER JOIN #OperationRows O
            ON O.PART_NO = C.PART_NO AND O.PERIOD = C.PERIOD;

        UPDATE E WITH (UPDLOCK, HOLDLOCK)
        SET NSP_PART_NO = I.NSP_PART_NO,
            TRANSPORT_CODE = '2',
            MAX_SHIPPING_BOX_PCS = I.PCS_CASE,
            SOURCE = 'BATCH', SYNC_STATUS = '0', SYNC_DT = NULL,
            CHANGED_BY = @USER_ID, CHANGED_DT = GETDATE()
        FROM dbo.TB_H_STG_APPOLE_EXPORT E
        INNER JOIN #InterfaceRows I
            ON E.PERIOD = I.PERIOD AND E.DEST_CODE = LEFT(I.DEST_CODE, 5)
           AND E.[ACTION] = I.[ACTION] AND E.PART_NO = I.PART_NO
           AND E.BUYER_PD = RIGHT(I.DEST_CODE, 2) AND E.ORDER_TYPE = I.ORDER_TYPE;

        INSERT INTO dbo.TB_H_STG_APPOLE_EXPORT
            (PERIOD, NSP_PART_NO, DEST_CODE, [ACTION], PART_NO, BUYER_PD, ORDER_TYPE,
             TRANSPORT_CODE, MAX_SHIPPING_BOX_PCS, SOURCE, SYNC_STATUS, SYNC_DT,
             CREATED_BY, CREATED_DT, CHANGED_BY, CHANGED_DT)
        SELECT I.PERIOD, I.NSP_PART_NO, LEFT(I.DEST_CODE, 5), I.[ACTION], I.PART_NO,
               RIGHT(I.DEST_CODE, 2), I.ORDER_TYPE, '2', I.PCS_CASE,
               'BATCH', '0', NULL, @USER_ID, GETDATE(), NULL, NULL
        FROM #InterfaceRows I
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.TB_H_STG_APPOLE_EXPORT E WITH (UPDLOCK, HOLDLOCK)
            WHERE E.PERIOD = I.PERIOD AND E.DEST_CODE = LEFT(I.DEST_CODE, 5)
              AND E.[ACTION] = I.[ACTION] AND E.PART_NO = I.PART_NO
              AND E.BUYER_PD = RIGHT(I.DEST_CODE, 2) AND E.ORDER_TYPE = I.ORDER_TYPE
        );

        CREATE TABLE #GtopasRows (
            PERIOD VARCHAR(6) NOT NULL,
            [ACTION] VARCHAR(10) NOT NULL,
            P_NO VARCHAR(15) NOT NULL,
            DESTINATION_CODE VARCHAR(7) NOT NULL,
            PRIMARY KEY (PERIOD, [ACTION], P_NO, DESTINATION_CODE)
        );

        INSERT INTO #GtopasRows (PERIOD, [ACTION], P_NO, DESTINATION_CODE)
        SELECT I.PERIOD,
               CASE
                   WHEN EXISTS (
                       SELECT 1 FROM dbo.TB_H_STG_GTOPAS G
                       WHERE G.PERIOD = I.PERIOD AND G.[ACTION] = 'ADD'
                         AND G.P_NO = I.NSP_PART_NO AND G.DESTINATION_CODE = I.DEST_CODE
                   ) THEN 'ADD'
                   WHEN MAX(CASE WHEN I.[ACTION] = 'EDIT' THEN 1 ELSE 0 END) = 1 THEN 'EDIT'
                   ELSE 'ADD'
               END,
               I.NSP_PART_NO,
               I.DEST_CODE
        FROM #InterfaceRows I
        GROUP BY I.PERIOD, I.NSP_PART_NO, I.DEST_CODE;

        UPDATE G WITH (UPDLOCK, HOLDLOCK)
        SET DEPOT_CODE = '01', MAKER_CODE = 'A', DOMESTIC_OVERSEAS = '2',
            TOPAS_ORDER_TYPE = '3', ORDER_TRANSPORTATION_CODE = 2,
            SOURCE = 'BATCH', SYNC_STATUS = '0', SYNC_DT = NULL,
            CHANGED_BY = @USER_ID, CHANGED_DT = GETDATE()
        FROM dbo.TB_H_STG_GTOPAS G
        INNER JOIN #GtopasRows I
            ON G.PERIOD = I.PERIOD AND G.[ACTION] = I.[ACTION]
           AND G.P_NO = I.P_NO AND G.DESTINATION_CODE = I.DESTINATION_CODE;

        INSERT INTO dbo.TB_H_STG_GTOPAS
            (PERIOD, [ACTION], DEPOT_CODE, P_NO, DESTINATION_CODE, MAKER_CODE,
             DOMESTIC_OVERSEAS, TOPAS_ORDER_TYPE, ORDER_TRANSPORTATION_CODE,
             SOURCE, SYNC_STATUS, SYNC_DT, CREATED_BY, CREATED_DT, CHANGED_BY, CHANGED_DT)
        SELECT I.PERIOD, I.[ACTION], '01', I.P_NO, I.DESTINATION_CODE, 'A',
               '2', '3', 2, 'BATCH', '0', NULL, @USER_ID, GETDATE(), NULL, NULL
        FROM #GtopasRows I
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.TB_H_STG_GTOPAS G WITH (UPDLOCK, HOLDLOCK)
            WHERE G.PERIOD = I.PERIOD AND G.[ACTION] = I.[ACTION]
              AND G.P_NO = I.P_NO AND G.DESTINATION_CODE = I.DESTINATION_CODE
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;

    SELECT 'SUCCESS' AS RESULT;
END;
