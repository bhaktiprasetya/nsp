CREATE PROCEDURE [dbo].[SP_XD09_MAPPING_CUSTOMER_ORDER_PO]
    @PROCESS_ID BIGINT = NULL OUTPUT,
    @USER_LOGIN VARCHAR(20),
    @DEBUG BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @LOCK_RESULT INT,
            @OK BIT = 1,
            @ERROR_TEXT NVARCHAR(4000) = NULL,
            @NOW DATETIME = GETDATE(),
            @ORDERS INT = 0,
            @CANCELLED_DELETED INT = 0,
            @DELETED INT = 0,
            @INSERTED INT = 0,
            @WITH_PO INT = 0,
            @WITHOUT_PO INT = 0,
            @MAPPED INT = 0,
            @NEW_LABELS INT = 0;

    DECLARE @LOG TABLE
    (
        MSG_NO VARCHAR(5) NOT NULL,
        MSG_TYPE VARCHAR(10) NOT NULL,
        MSG_TEXT NVARCHAR(4000) NOT NULL
    );

    EXEC @LOCK_RESULT = sys.sp_getapplock
        @Resource = N'XD09', @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 0;

    IF @LOCK_RESULT < 0
    BEGIN
        SELECT CAST(0 AS BIT) AS OK, CAST(NULL AS BIGINT) AS PROCESS_ID,
               0 AS ORDERS, 0 AS CANCELLED_DELETED, 0 AS DELETED, 0 AS INSERTED,
               0 AS WITH_PO, 0 AS WITHOUT_PO, 0 AS MAPPED, 0 AS NEW_LABELS,
               dbo.FN_XD_MESSAGE('MNSPXD00017E', NULL, NULL, NULL) AS ERROR_TEXT,
               'MNSPXD00017E' AS MessageId;
        SELECT CAST(NULL AS VARCHAR(5)) AS MSG_NO, CAST(NULL AS VARCHAR(10)) AS MSG_TYPE,
               CAST(NULL AS NVARCHAR(4000)) AS MSG_TEXT WHERE 1 = 0;
        RETURN;
    END;

    BEGIN TRY
        EXEC dbo.Sp_Common_LogWriteHeader
            @PROCESS_ID = @PROCESS_ID OUTPUT,
            @FUNCTION_ID = 'XD09',
            @MODULE_ID = 'XD',
            @PROCESS_STS = '4',
            @USER_ID = @USER_LOGIN,
            @READ_FLAG = 'N',
            @REMARK = 'Mapping Customer Order PO';

        INSERT @LOG VALUES
            ('1', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD001I', N'XD09_UISS_Batch_MappingCustomerOrderPO', NULL, NULL)),
            ('2', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD002I', N'Get Data Customer Order', NULL, NULL));

        CREATE TABLE #ORDER
        (
            SORT_NO INT IDENTITY(1,1) NOT NULL,
            CUSTOMER_CD VARCHAR(7) NOT NULL,
            CUSTOMER_ORDER_NO VARCHAR(8) NOT NULL,
            ORDER_DT DATE NOT NULL,
            ORDER_TIME VARCHAR(6) NOT NULL,
            DESTINATION_CD VARCHAR(7) NOT NULL,
            DETAILED_ITEM_NO VARCHAR(4) NOT NULL,
            SHIPPING_PART_NO VARCHAR(15) NOT NULL,
            SERIAL_NO VARCHAR(7) NOT NULL,
            ORDER_STATUS_QTY INT NOT NULL
        );

        INSERT #ORDER (CUSTOMER_CD, CUSTOMER_ORDER_NO, ORDER_DT, ORDER_TIME, DESTINATION_CD,
                       DETAILED_ITEM_NO, SHIPPING_PART_NO, SERIAL_NO, ORDER_STATUS_QTY)
        SELECT CUSTOMER_CD, CUSTOMER_ORDER_NO, ORDER_DT, ORDER_TIME, DESTINATION_CD,
               DETAILED_ITEM_NO, SHIPPING_PART_NO, SERIAL_NO, ORDER_STATUS_QTY
        FROM dbo.TB_R_H0253_ORDER_CONTROL_PRE
        WHERE ORDER_STATUS = '7' AND PO_MAPPED_FLAG IS NULL
        ORDER BY ORDER_DT DESC, CUSTOMER_ORDER_NO, DETAILED_ITEM_NO, SERIAL_NO, DESTINATION_CD;

        SELECT @ORDERS = COUNT(*) FROM #ORDER;
        IF @ORDERS = 0
        BEGIN
            SET @OK = 0;
            SET @ERROR_TEXT = dbo.FN_XD_MESSAGE('MNSPXD00018E', NULL, NULL, NULL);
            INSERT @LOG VALUES ('3.b', 'Error', @ERROR_TEXT);
        END
        ELSE
        BEGIN
            INSERT @LOG VALUES ('3.a', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD002I', N'Data order customer exist', NULL, NULL));

            CREATE TABLE #PO_LINE
            (
                PO_LINE_ID INT IDENTITY(1,1) NOT NULL,
                PART_NO VARCHAR(15) NOT NULL,
                PO_NO VARCHAR(20) NOT NULL,
                PO_ITEM VARCHAR(4) NOT NULL,
                MANIFEST_NO VARCHAR(20) NOT NULL,
                MANIFEST_ITEM VARCHAR(4) NOT NULL,
                PO_DT DATETIME NULL,
                SUPPLIER_CD VARCHAR(4) NOT NULL,
                SUPPLIER_PLANT VARCHAR(1) NOT NULL,
                SUB_SUPP_CD VARCHAR(4) NULL,
                SUB_SUPP_PLANT VARCHAR(1) NULL,
                LABEL_OWNER_CD VARCHAR(4) NOT NULL,
                LABEL_OWNER_PLANT VARCHAR(1) NOT NULL,
                DELIVERY_DT DATETIME NULL,
                SUB_ROUTE_CD VARCHAR(10) NULL,
                SUB_ROUTE_SEQ VARCHAR(10) NULL,
                REMAIN_QTY INT NOT NULL,
                OPEN_QTY INT NOT NULL
            );

            INSERT #PO_LINE (PART_NO, PO_NO, PO_ITEM, MANIFEST_NO, MANIFEST_ITEM, PO_DT,
                             SUPPLIER_CD, SUPPLIER_PLANT, SUB_SUPP_CD, SUB_SUPP_PLANT,
                             LABEL_OWNER_CD, LABEL_OWNER_PLANT, DELIVERY_DT, SUB_ROUTE_CD,
                             SUB_ROUTE_SEQ, REMAIN_QTY, OPEN_QTY)
            SELECT C.PART_NO, C.PO_NO,
                   RIGHT('0000' + CONVERT(VARCHAR(20), C.PO_ITEM), 4),
                   C.MANIFEST_NO,
                   RIGHT('0000' + CONVERT(VARCHAR(20), C.MANIFEST_ITEM), 4),
                   B.PO_DT, B.SUPPLIER_CD, B.SUPPLIER_PLANT, B.SUB_SUPP_CD, B.SUB_SUPP_PLANT,
                   COALESCE(NULLIF(B.SUB_SUPP_CD, ''), B.SUPPLIER_CD),
                   CASE WHEN NULLIF(B.SUB_SUPP_CD, '') IS NOT NULL THEN B.SUB_SUPP_PLANT ELSE B.SUPPLIER_PLANT END,
                   B.DELIVERY_DT, B.SUB_ROUTE_CD, B.SUB_ROUTE_SEQ,
                   CONVERT(INT, ISNULL(C.REMAIN_QTY, 0)), CONVERT(INT, ISNULL(C.REMAIN_QTY, 0))
            FROM dbo.TB_R_PRA_DAILY_ORDER_PART C
            INNER JOIN dbo.TB_R_PRA_DAILY_ORDER_MANIFEST B ON B.MANIFEST_NO = C.MANIFEST_NO
            WHERE B.CROSS_DOCK_FLAG = 'X'
              AND C.PART_NO IN (SELECT DISTINCT SHIPPING_PART_NO FROM #ORDER)
            ORDER BY B.PO_DT, C.PO_NO, C.MANIFEST_ITEM;

            INSERT @LOG VALUES
                ('4', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD002I', N'Get data PO Supplier', NULL, NULL)),
                ('4.a', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD002I', N'Data PO Supplier exist', NULL, NULL));

            IF @DEBUG = 1
            BEGIN
                SELECT CUSTOMER_CD, CUSTOMER_ORDER_NO, ORDER_DT, ORDER_TIME, DESTINATION_CD,
                       DETAILED_ITEM_NO, SHIPPING_PART_NO, SERIAL_NO, ORDER_STATUS_QTY, SORT_NO
                FROM #ORDER ORDER BY SORT_NO;
                SELECT * FROM #PO_LINE ORDER BY PO_DT, PO_NO, MANIFEST_ITEM;
            END
            ELSE
            BEGIN
                BEGIN TRANSACTION;

                CREATE TABLE #TOUCHED
                (
                    ORDER_DT DATE NOT NULL,
                    SHIPPING_PART_NO VARCHAR(15) NOT NULL,
                    SUPPLIER_CD VARCHAR(4) NOT NULL,
                    SUPPLIER_PLANT VARCHAR(1) NOT NULL,
                    CONSTRAINT PK_XD09_TOUCHED PRIMARY KEY (ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT)
                );
                CREATE TABLE #OLD_H
                (
                    ORDER_DT DATE NOT NULL,
                    SHIPPING_PART_NO VARCHAR(15) NOT NULL,
                    SUPPLIER_CD VARCHAR(4) NOT NULL,
                    SUPPLIER_PLANT VARCHAR(1) NOT NULL,
                    HOLD_STS VARCHAR(1) NULL,
                    CONSTRAINT PK_XD09_OLD_H PRIMARY KEY (ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT)
                );
                CREATE TABLE #OPEN_CASE
                (
                    ORDER_DT DATE NOT NULL,
                    SHIPPING_PART_NO VARCHAR(15) NOT NULL,
                    SUPPLIER_CD VARCHAR(4) NOT NULL,
                    SUPPLIER_PLANT VARCHAR(1) NOT NULL,
                    CASE_NO VARCHAR(8) NOT NULL,
                    PIECES INT NOT NULL,
                    CONSTRAINT PK_XD09_OPEN_CASE PRIMARY KEY (ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT)
                );

                INSERT #TOUCHED
                SELECT DISTINCT D.ORDER_DT, D.SHIPPING_PART_NO, D.SUPPLIER_CD, D.SUPPLIER_PLANT
                FROM dbo.TB_R_INSTRUCTION_D D
                INNER JOIN dbo.TB_R_H0253_ORDER_CONTROL_PRE A
                    ON A.ORDER_DT = D.ORDER_DT AND A.SHIPPING_PART_NO = D.SHIPPING_PART_NO
                   AND A.CUSTOMER_ORDER_NO = D.CUSTOMER_ORDER_NO AND A.DESTINATION_CD = D.DESTINATION_CD
                   AND A.DETAILED_ITEM_NO = D.DETAILED_ITEM_NO AND A.SERIAL_NO = D.SERIAL_NO
                WHERE A.UPD_STATUS = '2'
                  AND ISNULL(D.ALREADY_SUBMIT_STS, '') <> '1' AND ISNULL(D.HOLD_STS, '') <> '1';

                DELETE D
                FROM dbo.TB_R_INSTRUCTION_D D
                INNER JOIN dbo.TB_R_H0253_ORDER_CONTROL_PRE A
                    ON A.ORDER_DT = D.ORDER_DT AND A.SHIPPING_PART_NO = D.SHIPPING_PART_NO
                   AND A.CUSTOMER_ORDER_NO = D.CUSTOMER_ORDER_NO AND A.DESTINATION_CD = D.DESTINATION_CD
                   AND A.DETAILED_ITEM_NO = D.DETAILED_ITEM_NO AND A.SERIAL_NO = D.SERIAL_NO
                WHERE A.UPD_STATUS = '2'
                  AND ISNULL(D.ALREADY_SUBMIT_STS, '') <> '1' AND ISNULL(D.HOLD_STS, '') <> '1';
                SET @CANCELLED_DELETED = @@ROWCOUNT;

                INSERT #OLD_H
                SELECT H.ORDER_DT, H.SHIPPING_PART_NO, H.SUPPLIER_CD, H.SUPPLIER_PLANT, H.HOLD_STS
                FROM dbo.TB_R_INSTRUCTION_H H
                WHERE EXISTS (SELECT 1 FROM #TOUCHED T WHERE T.ORDER_DT = H.ORDER_DT
                              AND T.SHIPPING_PART_NO = H.SHIPPING_PART_NO
                              AND T.SUPPLIER_CD = H.SUPPLIER_CD AND T.SUPPLIER_PLANT = H.SUPPLIER_PLANT)
                  AND NOT EXISTS (SELECT 1 FROM #OLD_H X WHERE X.ORDER_DT = H.ORDER_DT
                              AND X.SHIPPING_PART_NO = H.SHIPPING_PART_NO
                              AND X.SUPPLIER_CD = H.SUPPLIER_CD AND X.SUPPLIER_PLANT = H.SUPPLIER_PLANT);

                UPDATE P
                SET OPEN_QTY = P.REMAIN_QTY - ISNULL(U.USED_QTY, 0)
                FROM #PO_LINE P
                OUTER APPLY
                (
                    SELECT SUM(D.PO_QTY) AS USED_QTY
                    FROM dbo.TB_R_INSTRUCTION_D D
                    WHERE D.MANIFEST_NO = P.MANIFEST_NO AND D.MANIFEST_ITEM = P.MANIFEST_ITEM
                ) U;

                IF NOT EXISTS (SELECT 1 FROM #PO_LINE WHERE OPEN_QTY > 0)
                BEGIN
                    SET @OK = 0;
                    SET @ERROR_TEXT = dbo.FN_XD_MESSAGE('MNSPXD00019E', NULL, NULL, NULL);
                    INSERT @LOG VALUES ('4.b', 'Error', @ERROR_TEXT);
                    ROLLBACK TRANSACTION;
                END
                ELSE
                BEGIN
                    INSERT @LOG VALUES ('5', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD020I', N'temporary process', NULL, NULL));

                    INSERT #TOUCHED
                    SELECT DISTINCT D.ORDER_DT, D.SHIPPING_PART_NO, D.SUPPLIER_CD, D.SUPPLIER_PLANT
                    FROM dbo.TB_R_INSTRUCTION_D D
                    INNER JOIN #ORDER O ON O.ORDER_DT = D.ORDER_DT AND O.SHIPPING_PART_NO = D.SHIPPING_PART_NO
                        AND O.CUSTOMER_ORDER_NO = D.CUSTOMER_ORDER_NO AND O.DESTINATION_CD = D.DESTINATION_CD
                        AND O.DETAILED_ITEM_NO = D.DETAILED_ITEM_NO AND O.SERIAL_NO = D.SERIAL_NO
                    WHERE ISNULL(D.ALREADY_SUBMIT_STS, '') <> '1' AND ISNULL(D.HOLD_STS, '') <> '1'
                      AND NOT EXISTS (SELECT 1 FROM #TOUCHED T WHERE T.ORDER_DT = D.ORDER_DT
                          AND T.SHIPPING_PART_NO = D.SHIPPING_PART_NO AND T.SUPPLIER_CD = D.SUPPLIER_CD
                          AND T.SUPPLIER_PLANT = D.SUPPLIER_PLANT);

                    DELETE D
                    FROM dbo.TB_R_INSTRUCTION_D D
                    INNER JOIN #ORDER O ON O.ORDER_DT = D.ORDER_DT AND O.SHIPPING_PART_NO = D.SHIPPING_PART_NO
                        AND O.CUSTOMER_ORDER_NO = D.CUSTOMER_ORDER_NO AND O.DESTINATION_CD = D.DESTINATION_CD
                        AND O.DETAILED_ITEM_NO = D.DETAILED_ITEM_NO AND O.SERIAL_NO = D.SERIAL_NO
                    WHERE ISNULL(D.ALREADY_SUBMIT_STS, '') <> '1' AND ISNULL(D.HOLD_STS, '') <> '1';
                    SET @DELETED = @@ROWCOUNT;

                    UPDATE P
                    SET OPEN_QTY = P.REMAIN_QTY - ISNULL(U.USED_QTY, 0)
                    FROM #PO_LINE P
                    OUTER APPLY
                    (
                        SELECT SUM(D.PO_QTY) AS USED_QTY
                        FROM dbo.TB_R_INSTRUCTION_D D
                        WHERE D.MANIFEST_NO = P.MANIFEST_NO AND D.MANIFEST_ITEM = P.MANIFEST_ITEM
                    ) U;

                    DECLARE @CUSTOMER_CD VARCHAR(7), @CUSTOMER_ORDER_NO VARCHAR(8), @ORDER_DT DATE,
                            @ORDER_TIME VARCHAR(6), @DESTINATION_CD VARCHAR(7), @DETAILED_ITEM_NO VARCHAR(4),
                            @PART_NO VARCHAR(15), @SERIAL_NO VARCHAR(7), @ORDER_QTY INT,
                            @KEPT INT, @NEED INT, @START_SEQ INT, @PCS_CASE INT,
                            @PO_LINE_ID INT, @PO_NO VARCHAR(20), @PO_ITEM VARCHAR(4),
                            @MANIFEST_NO VARCHAR(20), @MANIFEST_ITEM VARCHAR(4),
                            @SUPPLIER_CD VARCHAR(4), @SUPPLIER_PLANT VARCHAR(1), @SUB_SUPP_CD VARCHAR(4),
                            @SUB_SUPP_PLANT VARCHAR(1), @OWNER_CD VARCHAR(4), @OWNER_PLANT VARCHAR(1),
                            @PALETTE VARCHAR(1), @CASE_NO VARCHAR(8), @SEQ_NO VARCHAR(4), @I INT,
                            @SEQ_VALUE INT, @SEQ_TEXT VARCHAR(2), @OWNER_ROWS INT, @LABEL_VALUE INT;

                    DECLARE ORDER_CURSOR CURSOR LOCAL FAST_FORWARD FOR
                        SELECT CUSTOMER_CD, CUSTOMER_ORDER_NO, ORDER_DT, ORDER_TIME, DESTINATION_CD,
                               DETAILED_ITEM_NO, SHIPPING_PART_NO, SERIAL_NO, ORDER_STATUS_QTY
                        FROM #ORDER ORDER BY SORT_NO;
                    OPEN ORDER_CURSOR;
                    FETCH NEXT FROM ORDER_CURSOR INTO @CUSTOMER_CD, @CUSTOMER_ORDER_NO, @ORDER_DT, @ORDER_TIME,
                        @DESTINATION_CD, @DETAILED_ITEM_NO, @PART_NO, @SERIAL_NO, @ORDER_QTY;
                    WHILE @@FETCH_STATUS = 0 AND @OK = 1
                    BEGIN
                        SET @KEPT = 0;
                        SELECT @KEPT = COUNT(*), @START_SEQ = ISNULL(MAX(TRY_CONVERT(INT, SEQ_NO)), 0)
                        FROM dbo.TB_R_INSTRUCTION_D
                        WHERE ORDER_DT = @ORDER_DT AND SHIPPING_PART_NO = @PART_NO
                          AND CUSTOMER_ORDER_NO = @CUSTOMER_ORDER_NO AND DESTINATION_CD = @DESTINATION_CD
                          AND DETAILED_ITEM_NO = @DETAILED_ITEM_NO AND SERIAL_NO = @SERIAL_NO
                          AND HOLD_STS = '1';
                        SET @NEED = @ORDER_QTY - @KEPT;

                        IF @NEED > 0 AND EXISTS (SELECT 1 FROM #PO_LINE WHERE PART_NO = @PART_NO)
                        BEGIN
                            SELECT TOP (1) @PO_LINE_ID = PO_LINE_ID
                            FROM #PO_LINE WHERE PART_NO = @PART_NO AND OPEN_QTY >= @NEED
                            ORDER BY PO_DT, PO_NO, MANIFEST_ITEM;
                            IF @PO_LINE_ID IS NULL
                                SELECT TOP (1) @PO_LINE_ID = PO_LINE_ID FROM #PO_LINE WHERE PART_NO = @PART_NO
                                ORDER BY PO_DT, PO_NO, MANIFEST_ITEM;

                            SELECT @PO_NO = PO_NO, @PO_ITEM = PO_ITEM, @MANIFEST_NO = MANIFEST_NO,
                                   @MANIFEST_ITEM = MANIFEST_ITEM, @SUPPLIER_CD = SUPPLIER_CD,
                                   @SUPPLIER_PLANT = SUPPLIER_PLANT, @SUB_SUPP_CD = SUB_SUPP_CD,
                                   @SUB_SUPP_PLANT = SUB_SUPP_PLANT, @OWNER_CD = LABEL_OWNER_CD,
                                   @OWNER_PLANT = LABEL_OWNER_PLANT
                            FROM #PO_LINE WHERE PO_LINE_ID = @PO_LINE_ID;

                            SELECT @PCS_CASE = CONVERT(INT, PCS_CASE)
                            FROM dbo.TB_M_PART_CANDIDATE
                            WHERE PART_NO = @PART_NO AND PERIOD = CONVERT(CHAR(6), @ORDER_DT, 112);
                            IF ISNULL(@PCS_CASE, 0) <= 0
                            BEGIN
                                SET @OK = 0;
                                SET @ERROR_TEXT = dbo.FN_XD_MESSAGE('MNSPXD00020E', @PART_NO, CONVERT(CHAR(6), @ORDER_DT, 112), NULL);
                                INSERT @LOG VALUES ('5.b', 'Error', @ERROR_TEXT);
                            END
                            ELSE
                            BEGIN
                                IF EXISTS (SELECT 1 FROM #PO_LINE WHERE PO_LINE_ID = @PO_LINE_ID AND OPEN_QTY >= @NEED)
                                    UPDATE #PO_LINE SET OPEN_QTY = OPEN_QTY - @NEED WHERE PO_LINE_ID = @PO_LINE_ID;
                                ELSE
                                BEGIN
                                    SET @PO_NO = NULL; SET @PO_ITEM = NULL; SET @MANIFEST_NO = NULL; SET @MANIFEST_ITEM = NULL;
                                END;

                                SET @I = 1;
                                WHILE @I <= @NEED AND @OK = 1
                                BEGIN
                                    SET @CASE_NO = NULL;
                                    IF @PO_NO IS NOT NULL
                                    BEGIN
                                        IF EXISTS (SELECT 1 FROM #OPEN_CASE WHERE ORDER_DT = @ORDER_DT
                                                   AND SHIPPING_PART_NO = @PART_NO AND SUPPLIER_CD = @SUPPLIER_CD
                                                   AND SUPPLIER_PLANT = @SUPPLIER_PLANT AND PIECES < @PCS_CASE)
                                        BEGIN
                                            SELECT @CASE_NO = CASE_NO FROM #OPEN_CASE WHERE ORDER_DT = @ORDER_DT
                                                AND SHIPPING_PART_NO = @PART_NO AND SUPPLIER_CD = @SUPPLIER_CD
                                                AND SUPPLIER_PLANT = @SUPPLIER_PLANT;
                                            UPDATE #OPEN_CASE SET PIECES = PIECES + 1 WHERE ORDER_DT = @ORDER_DT
                                                AND SHIPPING_PART_NO = @PART_NO AND SUPPLIER_CD = @SUPPLIER_CD
                                                AND SUPPLIER_PLANT = @SUPPLIER_PLANT;
                                        END
                                        ELSE
                                        BEGIN
                                            SET @CASE_NO = NULL; SET @PALETTE = NULL; SET @SEQ_TEXT = NULL;
                                            SELECT TOP (1) @SEQ_TEXT = L.CASE_LABEL_LAST_SEQ, @PALETTE = L.INITIAL_PALLETIZE
                                            FROM dbo.TB_R_CASE_LABEL_LAST_SEQ L WITH (UPDLOCK, HOLDLOCK)
                                            WHERE L.SUPPLIER_CD = @OWNER_CD AND L.SUPPLIER_PLANT_CD = @OWNER_PLANT
                                              AND LEN(L.CASE_LABEL_LAST_SEQ) = 2
                                              AND (L.USED_FLAG IS NULL OR L.USED_FLAG = '0') AND L.ASN_LAST_SEQ IS NULL
                                              AND L.CHANGED_BY IS NULL AND L.CHANGED_DT IS NULL
                                              AND NOT EXISTS (SELECT 1 FROM dbo.TB_R_INSTRUCTION_D X
                                                  WHERE X.CASE_NO = L.SUPPLIER_CD + L.SUPPLIER_PLANT_CD + L.INITIAL_PALLETIZE + L.CASE_LABEL_LAST_SEQ)
                                            ORDER BY L.CASE_LABEL_LAST_SEQ;

                                            IF @SEQ_TEXT IS NULL
                                            BEGIN
                                                SELECT @OWNER_ROWS = COUNT(*) FROM dbo.TB_R_CASE_LABEL_LAST_SEQ
                                                WHERE SUPPLIER_CD = @OWNER_CD AND SUPPLIER_PLANT_CD = @OWNER_PLANT
                                                  AND LEN(CASE_LABEL_LAST_SEQ) = 2;
                                                IF @OWNER_ROWS = 0
                                                BEGIN
                                                    SET @OK = 0;
                                                    SET @ERROR_TEXT = dbo.FN_XD_MESSAGE('MNSPXD00021E', @OWNER_CD, @OWNER_PLANT, NULL);
                                                    INSERT @LOG VALUES ('5.b', 'Error', @ERROR_TEXT);
                                                END
                                                ELSE
                                                BEGIN
                                                    SELECT TOP (1) @SEQ_TEXT = CASE_LABEL_LAST_SEQ, @PALETTE = INITIAL_PALLETIZE
                                                    FROM dbo.TB_R_CASE_LABEL_LAST_SEQ WITH (UPDLOCK, HOLDLOCK)
                                                    WHERE SUPPLIER_CD = @OWNER_CD AND SUPPLIER_PLANT_CD = @OWNER_PLANT
                                                      AND LEN(CASE_LABEL_LAST_SEQ) = 2
                                                    ORDER BY CASE_LABEL_LAST_SEQ DESC;
                                                    SET @SEQ_VALUE = (CHARINDEX(LEFT(@SEQ_TEXT, 1), '0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ') - 1) * 36
                                                                   + CHARINDEX(RIGHT(@SEQ_TEXT, 1), '0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ') - 1;
                                                    IF @SEQ_VALUE >= 1295
                                                    BEGIN
                                                        SET @OK = 0;
                                                        SET @ERROR_TEXT = dbo.FN_XD_MESSAGE('MNSPXD00022E', @OWNER_CD, @OWNER_PLANT, @PALETTE);
                                                        INSERT @LOG VALUES ('5.b', 'Error', @ERROR_TEXT);
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        SET @SEQ_VALUE = @SEQ_VALUE + 1;
                                                        SET @SEQ_TEXT = SUBSTRING('0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ', (@SEQ_VALUE / 36) + 1, 1)
                                                                      + SUBSTRING('0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ', (@SEQ_VALUE % 36) + 1, 1);
                                                        INSERT dbo.TB_R_CASE_LABEL_LAST_SEQ (SUPPLIER_CD, SUPPLIER_PLANT_CD, INITIAL_PALLETIZE,
                                                            CASE_LABEL_LAST_SEQ, USED_FLAG, ASN_LAST_SEQ, CREATED_BY, CREATED_DT)
                                                        VALUES (@OWNER_CD, @OWNER_PLANT, @PALETTE, @SEQ_TEXT, NULL, NULL, @USER_LOGIN, @NOW);
                                                        SET @NEW_LABELS = @NEW_LABELS + 1;
                                                    END;
                                                END;
                                            END;

                                            IF @OK = 1
                                            BEGIN
                                                SET @CASE_NO = @OWNER_CD + @OWNER_PLANT + @PALETTE + @SEQ_TEXT;
                                                IF EXISTS (SELECT 1 FROM #OPEN_CASE WHERE ORDER_DT = @ORDER_DT
                                                           AND SHIPPING_PART_NO = @PART_NO AND SUPPLIER_CD = @SUPPLIER_CD
                                                           AND SUPPLIER_PLANT = @SUPPLIER_PLANT)
                                                    UPDATE #OPEN_CASE SET CASE_NO = @CASE_NO, PIECES = 1 WHERE ORDER_DT = @ORDER_DT
                                                        AND SHIPPING_PART_NO = @PART_NO AND SUPPLIER_CD = @SUPPLIER_CD
                                                        AND SUPPLIER_PLANT = @SUPPLIER_PLANT;
                                                ELSE
                                                    INSERT #OPEN_CASE VALUES (@ORDER_DT, @PART_NO, @SUPPLIER_CD, @SUPPLIER_PLANT, @CASE_NO, 1);
                                            END;
                                        END;
                                    END;

                                    IF @OK = 1
                                    BEGIN
                                        IF NOT EXISTS (SELECT 1 FROM dbo.TB_R_INSTRUCTION_H WITH (UPDLOCK, HOLDLOCK)
                                            WHERE ORDER_DT = @ORDER_DT AND SHIPPING_PART_NO = @PART_NO
                                              AND SUPPLIER_CD = @SUPPLIER_CD AND SUPPLIER_PLANT = @SUPPLIER_PLANT)
                                        BEGIN
                                            INSERT dbo.TB_R_INSTRUCTION_H
                                            (
                                                ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT,
                                                ORDER_STATUS_QTY, SUB_SUPP_CD, SUB_SUPP_PLANT, [CASE],
                                                DELIVERY_DATE, SUB_ROUTE_CD, SUB_ROUTE_SEQ, SUBMIT_ASN_STS,
                                                HOLD_STS, ALREADY_SUBMIT_STS, CREATED_BY, CREATED_DT
                                            )
                                            SELECT @ORDER_DT, @PART_NO, @SUPPLIER_CD, @SUPPLIER_PLANT,
                                                   0, @SUB_SUPP_CD, @SUB_SUPP_PLANT, 0,
                                                   CONVERT(DATE, DELIVERY_DT), LEFT(SUB_ROUTE_CD, 4), LEFT(SUB_ROUTE_SEQ, 1),
                                                   '0', NULL, NULL, @USER_LOGIN, @NOW
                                            FROM #PO_LINE WHERE PO_LINE_ID = @PO_LINE_ID;
                                        END;

                                        SET @SEQ_NO = RIGHT('0000' + CONVERT(VARCHAR(10), @START_SEQ + @I), 4);
                                        INSERT dbo.TB_R_INSTRUCTION_D
                                        (
                                            ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT,
                                            CUSTOMER_ORDER_NO, DESTINATION_CD, DETAILED_ITEM_NO, SERIAL_NO, SEQ_NO,
                                            SUB_SUPP_CD, SUB_SUPP_PLANT, ORDER_STATUS_QTY,
                                            PO_NO, PO_ITEM, MANIFEST_NO, MANIFEST_ITEM,
                                            PO_QTY, REMAINING_QTY, CASE_NO, PO_STS,
                                            HOLD_STS, ALREADY_SUBMIT_STS, ASN_NO, SUB_MANIFEST_NO,
                                            CREATED_BY, CREATED_DT
                                        )
                                        VALUES
                                        (
                                            @ORDER_DT, @PART_NO, @SUPPLIER_CD, @SUPPLIER_PLANT,
                                            @CUSTOMER_ORDER_NO, @DESTINATION_CD, @DETAILED_ITEM_NO, @SERIAL_NO, @SEQ_NO,
                                            @SUB_SUPP_CD, @SUB_SUPP_PLANT, 1,
                                            @PO_NO, @PO_ITEM, @MANIFEST_NO, @MANIFEST_ITEM,
                                            CASE WHEN @PO_NO IS NULL THEN 0 ELSE 1 END,
                                            CASE WHEN @PO_NO IS NULL THEN 1 ELSE 0 END,
                                            @CASE_NO, CASE WHEN @PO_NO IS NULL THEN '0' ELSE '1' END,
                                            NULL, NULL, NULL, NULL, @USER_LOGIN, @NOW
                                        );
                                        SET @INSERTED = @INSERTED + 1;
                                        IF @PO_NO IS NULL SET @WITHOUT_PO = @WITHOUT_PO + 1 ELSE SET @WITH_PO = @WITH_PO + 1;
                                    END;
                                    SET @I = @I + 1;
                                END;
                            END;
                        END;

                        SET @PO_LINE_ID = NULL; SET @PO_NO = NULL; SET @PO_ITEM = NULL;
                        SET @MANIFEST_NO = NULL; SET @MANIFEST_ITEM = NULL; SET @PCS_CASE = NULL;
                        FETCH NEXT FROM ORDER_CURSOR INTO @CUSTOMER_CD, @CUSTOMER_ORDER_NO, @ORDER_DT, @ORDER_TIME,
                            @DESTINATION_CD, @DETAILED_ITEM_NO, @PART_NO, @SERIAL_NO, @ORDER_QTY;
                    END;
                    CLOSE ORDER_CURSOR;
                    DEALLOCATE ORDER_CURSOR;

                    IF @OK = 1
                    BEGIN
                        INSERT #TOUCHED
                        SELECT DISTINCT D.ORDER_DT, D.SHIPPING_PART_NO, D.SUPPLIER_CD, D.SUPPLIER_PLANT
                        FROM dbo.TB_R_INSTRUCTION_D D
                        INNER JOIN #ORDER O ON O.ORDER_DT = D.ORDER_DT AND O.SHIPPING_PART_NO = D.SHIPPING_PART_NO
                            AND O.CUSTOMER_ORDER_NO = D.CUSTOMER_ORDER_NO AND O.DESTINATION_CD = D.DESTINATION_CD
                            AND O.DETAILED_ITEM_NO = D.DETAILED_ITEM_NO AND O.SERIAL_NO = D.SERIAL_NO
                        WHERE NOT EXISTS (SELECT 1 FROM #TOUCHED T WHERE T.ORDER_DT = D.ORDER_DT
                            AND T.SHIPPING_PART_NO = D.SHIPPING_PART_NO AND T.SUPPLIER_CD = D.SUPPLIER_CD
                            AND T.SUPPLIER_PLANT = D.SUPPLIER_PLANT);

                        INSERT #OLD_H
                        SELECT H.ORDER_DT, H.SHIPPING_PART_NO, H.SUPPLIER_CD, H.SUPPLIER_PLANT, H.HOLD_STS
                        FROM dbo.TB_R_INSTRUCTION_H H
                        WHERE EXISTS (SELECT 1 FROM #TOUCHED T WHERE T.ORDER_DT = H.ORDER_DT
                                      AND T.SHIPPING_PART_NO = H.SHIPPING_PART_NO
                                      AND T.SUPPLIER_CD = H.SUPPLIER_CD AND T.SUPPLIER_PLANT = H.SUPPLIER_PLANT)
                          AND NOT EXISTS (SELECT 1 FROM #OLD_H X WHERE X.ORDER_DT = H.ORDER_DT
                                      AND X.SHIPPING_PART_NO = H.SHIPPING_PART_NO
                                      AND X.SUPPLIER_CD = H.SUPPLIER_CD AND X.SUPPLIER_PLANT = H.SUPPLIER_PLANT);
                        IF EXISTS
                        (
                            SELECT 1 FROM #TOUCHED T
                            INNER JOIN dbo.TB_R_INSTRUCTION_D D ON D.ORDER_DT = T.ORDER_DT AND D.SHIPPING_PART_NO = T.SHIPPING_PART_NO
                                AND D.SUPPLIER_CD = T.SUPPLIER_CD AND D.SUPPLIER_PLANT = T.SUPPLIER_PLANT
                            LEFT JOIN dbo.TB_M_PART_CANDIDATE P ON P.PART_NO = T.SHIPPING_PART_NO
                                AND P.PERIOD = CONVERT(CHAR(6), T.ORDER_DT, 112)
                            WHERE ISNULL(P.PCS_CASE, 0) <= 0
                        )
                        BEGIN
                            SET @OK = 0;
                            SELECT TOP (1) @ERROR_TEXT = dbo.FN_XD_MESSAGE('MNSPXD00020E', T.SHIPPING_PART_NO, CONVERT(CHAR(6), T.ORDER_DT, 112), NULL)
                            FROM #TOUCHED T LEFT JOIN dbo.TB_M_PART_CANDIDATE P ON P.PART_NO = T.SHIPPING_PART_NO
                                AND P.PERIOD = CONVERT(CHAR(6), T.ORDER_DT, 112) WHERE ISNULL(P.PCS_CASE, 0) <= 0;
                            INSERT @LOG VALUES ('5.b', 'Error', @ERROR_TEXT);
                        END;

                        IF @OK = 1
                        BEGIN
                        CREATE TABLE #HEADER_SUM
                        (
                            ORDER_DT DATE NOT NULL,
                            SHIPPING_PART_NO VARCHAR(15) NOT NULL,
                            SUPPLIER_CD VARCHAR(4) NOT NULL,
                            SUPPLIER_PLANT VARCHAR(1) NOT NULL,
                            ORDER_STATUS_QTY INT NOT NULL,
                            SUB_SUPP_CD VARCHAR(4) NULL,
                            SUB_SUPP_PLANT VARCHAR(1) NULL,
                            [CASE] INT NOT NULL,
                            DELIVERY_DATE DATE NULL,
                            SUB_ROUTE_CD VARCHAR(4) NULL,
                            SUB_ROUTE_SEQ VARCHAR(1) NULL,
                            SUBMIT_ASN_STS VARCHAR(1) NOT NULL,
                            HOLD_STS VARCHAR(1) NULL,
                            PRIMARY KEY (ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT)
                        );

                        INSERT #HEADER_SUM
                            (
                                ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT, ORDER_STATUS_QTY,
                            SUB_SUPP_CD, SUB_SUPP_PLANT, [CASE], DELIVERY_DATE, SUB_ROUTE_CD, SUB_ROUTE_SEQ,
                            SUBMIT_ASN_STS, HOLD_STS
                            )
                            SELECT T.ORDER_DT, T.SHIPPING_PART_NO, T.SUPPLIER_CD, T.SUPPLIER_PLANT,
                                   SUM(D.ORDER_STATUS_QTY), MAX(D.SUB_SUPP_CD), MAX(D.SUB_SUPP_PLANT),
                                   CEILING(CONVERT(DECIMAL(18,4), SUM(D.ORDER_STATUS_QTY)) / NULLIF(MAX(P.PCS_CASE), 0)),
                                   CONVERT(DATE, COALESCE(M.DELIVERY_DT, FALLBACK.DELIVERY_DT)),
                                   LEFT(COALESCE(M.SUB_ROUTE_CD, FALLBACK.SUB_ROUTE_CD), 4),
                                   LEFT(COALESCE(M.SUB_ROUTE_SEQ, FALLBACK.SUB_ROUTE_SEQ), 1),
                            CASE WHEN SUM(CASE WHEN D.PO_NO IS NOT NULL THEN 1 ELSE 0 END) = 0 THEN '0'
                                        WHEN SUM(CASE WHEN D.PO_NO IS NOT NULL THEN 1 ELSE 0 END) = COUNT(*) THEN '1' ELSE '2' END,
                                   MAX(OLD.HOLD_STS)
                            FROM #TOUCHED T
                            INNER JOIN dbo.TB_R_INSTRUCTION_D D ON D.ORDER_DT = T.ORDER_DT AND D.SHIPPING_PART_NO = T.SHIPPING_PART_NO
                                AND D.SUPPLIER_CD = T.SUPPLIER_CD AND D.SUPPLIER_PLANT = T.SUPPLIER_PLANT
                            INNER JOIN dbo.TB_M_PART_CANDIDATE P ON P.PART_NO = T.SHIPPING_PART_NO
                                AND P.PERIOD = CONVERT(CHAR(6), T.ORDER_DT, 112)
                            OUTER APPLY
                            (
                                SELECT TOP (1) B.DELIVERY_DT, B.SUB_ROUTE_CD, B.SUB_ROUTE_SEQ
                                FROM dbo.TB_R_INSTRUCTION_D DX
                                INNER JOIN dbo.TB_R_PRA_DAILY_ORDER_PART CX ON CX.MANIFEST_NO = DX.MANIFEST_NO AND RIGHT('0000' + CONVERT(VARCHAR(20), CX.MANIFEST_ITEM), 4) = DX.MANIFEST_ITEM
                                INNER JOIN dbo.TB_R_PRA_DAILY_ORDER_MANIFEST B ON B.MANIFEST_NO = CX.MANIFEST_NO
                                WHERE DX.ORDER_DT = T.ORDER_DT AND DX.SHIPPING_PART_NO = T.SHIPPING_PART_NO
                                  AND DX.SUPPLIER_CD = T.SUPPLIER_CD AND DX.SUPPLIER_PLANT = T.SUPPLIER_PLANT
                                  AND DX.PO_NO IS NOT NULL
                                ORDER BY B.PO_DT, CX.PO_NO, CX.MANIFEST_ITEM
                            ) M
                            OUTER APPLY
                            (
                                SELECT TOP (1) B.DELIVERY_DT, B.SUB_ROUTE_CD, B.SUB_ROUTE_SEQ
                                FROM #PO_LINE P0 INNER JOIN dbo.TB_R_PRA_DAILY_ORDER_MANIFEST B ON B.MANIFEST_NO = P0.MANIFEST_NO
                                WHERE P0.PART_NO = T.SHIPPING_PART_NO AND P0.SUPPLIER_CD = T.SUPPLIER_CD
                                  AND P0.SUPPLIER_PLANT = T.SUPPLIER_PLANT
                                ORDER BY P0.PO_DT, P0.PO_NO, P0.MANIFEST_ITEM
                            ) FALLBACK
                            LEFT JOIN #OLD_H OLD ON OLD.ORDER_DT = T.ORDER_DT AND OLD.SHIPPING_PART_NO = T.SHIPPING_PART_NO
                                AND OLD.SUPPLIER_CD = T.SUPPLIER_CD AND OLD.SUPPLIER_PLANT = T.SUPPLIER_PLANT
                            GROUP BY T.ORDER_DT, T.SHIPPING_PART_NO, T.SUPPLIER_CD, T.SUPPLIER_PLANT,
                                M.DELIVERY_DT, M.SUB_ROUTE_CD, M.SUB_ROUTE_SEQ, FALLBACK.DELIVERY_DT,
                                FALLBACK.SUB_ROUTE_CD, FALLBACK.SUB_ROUTE_SEQ;

                            DELETE H
                            FROM dbo.TB_R_INSTRUCTION_H H
                            INNER JOIN #TOUCHED T ON T.ORDER_DT = H.ORDER_DT AND T.SHIPPING_PART_NO = H.SHIPPING_PART_NO
                                AND T.SUPPLIER_CD = H.SUPPLIER_CD AND T.SUPPLIER_PLANT = H.SUPPLIER_PLANT
                            WHERE NOT EXISTS (SELECT 1 FROM dbo.TB_R_INSTRUCTION_D D WHERE D.ORDER_DT = H.ORDER_DT
                                AND D.SHIPPING_PART_NO = H.SHIPPING_PART_NO AND D.SUPPLIER_CD = H.SUPPLIER_CD
                                AND D.SUPPLIER_PLANT = H.SUPPLIER_PLANT);

                            UPDATE H
                            SET ORDER_STATUS_QTY = S.ORDER_STATUS_QTY, SUB_SUPP_CD = S.SUB_SUPP_CD,
                                SUB_SUPP_PLANT = S.SUB_SUPP_PLANT, [CASE] = S.[CASE],
                                DELIVERY_DATE = S.DELIVERY_DATE, SUB_ROUTE_CD = S.SUB_ROUTE_CD,
                                SUB_ROUTE_SEQ = S.SUB_ROUTE_SEQ, SUBMIT_ASN_STS = S.SUBMIT_ASN_STS,
                                HOLD_STS = S.HOLD_STS, CREATED_BY = @USER_LOGIN, CREATED_DT = @NOW
                            FROM dbo.TB_R_INSTRUCTION_H H
                            INNER JOIN #HEADER_SUM S ON S.ORDER_DT = H.ORDER_DT AND S.SHIPPING_PART_NO = H.SHIPPING_PART_NO
                                AND S.SUPPLIER_CD = H.SUPPLIER_CD AND S.SUPPLIER_PLANT = H.SUPPLIER_PLANT;

                            INSERT dbo.TB_R_INSTRUCTION_H
                            (
                                ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT, ORDER_STATUS_QTY,
                                SUB_SUPP_CD, SUB_SUPP_PLANT, [CASE], DELIVERY_DATE, SUB_ROUTE_CD, SUB_ROUTE_SEQ,
                                SUBMIT_ASN_STS, HOLD_STS, ALREADY_SUBMIT_STS, CREATED_BY, CREATED_DT
                            )
                            SELECT S.ORDER_DT, S.SHIPPING_PART_NO, S.SUPPLIER_CD, S.SUPPLIER_PLANT,
                                S.ORDER_STATUS_QTY, S.SUB_SUPP_CD, S.SUB_SUPP_PLANT, S.[CASE], S.DELIVERY_DATE,
                                S.SUB_ROUTE_CD, S.SUB_ROUTE_SEQ, S.SUBMIT_ASN_STS, S.HOLD_STS, NULL, @USER_LOGIN, @NOW
                            FROM #HEADER_SUM S
                            WHERE NOT EXISTS (SELECT 1 FROM dbo.TB_R_INSTRUCTION_H H WHERE H.ORDER_DT = S.ORDER_DT
                                AND H.SHIPPING_PART_NO = S.SHIPPING_PART_NO AND H.SUPPLIER_CD = S.SUPPLIER_CD
                                AND H.SUPPLIER_PLANT = S.SUPPLIER_PLANT);

                            UPDATE A
                            SET PO_MAPPED_FLAG = 'Y', CHANGED_BY = @USER_LOGIN, CHANGED_DT = @NOW
                            FROM dbo.TB_R_H0253_ORDER_CONTROL_PRE A
                            INNER JOIN #ORDER O ON O.CUSTOMER_CD = A.CUSTOMER_CD AND O.CUSTOMER_ORDER_NO = A.CUSTOMER_ORDER_NO
                                AND O.ORDER_DT = A.ORDER_DT AND O.ORDER_TIME = A.ORDER_TIME
                                AND O.DESTINATION_CD = A.DESTINATION_CD AND O.DETAILED_ITEM_NO = A.DETAILED_ITEM_NO
                                AND O.SHIPPING_PART_NO = A.SHIPPING_PART_NO AND O.SERIAL_NO = A.SERIAL_NO
                            WHERE EXISTS (SELECT 1 FROM dbo.TB_R_INSTRUCTION_D D WHERE D.ORDER_DT = O.ORDER_DT
                                AND D.SHIPPING_PART_NO = O.SHIPPING_PART_NO AND D.CUSTOMER_ORDER_NO = O.CUSTOMER_ORDER_NO
                                AND D.DESTINATION_CD = O.DESTINATION_CD AND D.DETAILED_ITEM_NO = O.DETAILED_ITEM_NO
                                AND D.SERIAL_NO = O.SERIAL_NO)
                              AND NOT EXISTS (SELECT 1 FROM dbo.TB_R_INSTRUCTION_D D WHERE D.ORDER_DT = O.ORDER_DT
                                AND D.SHIPPING_PART_NO = O.SHIPPING_PART_NO AND D.CUSTOMER_ORDER_NO = O.CUSTOMER_ORDER_NO
                                AND D.DESTINATION_CD = O.DESTINATION_CD AND D.DETAILED_ITEM_NO = O.DETAILED_ITEM_NO
                                AND D.SERIAL_NO = O.SERIAL_NO AND D.PO_NO IS NULL);
                            SET @MAPPED = @@ROWCOUNT;

                            INSERT @LOG VALUES ('5.a', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD021I', N'temporary process', NULL, NULL));
                        END;
                    END;

                    IF @OK = 1 COMMIT TRANSACTION
                    ELSE IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                END;
            END;
        END;

        IF @OK = 1 AND @DEBUG = 0
        BEGIN
            INSERT @LOG VALUES ('6', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD099I', CONVERT(NVARCHAR(30), @PROCESS_ID), NULL, NULL));
            UPDATE dbo.TB_R_LOG_H SET END_DT = GETDATE(), PROCESS_STS = '0' WHERE PROCESS_ID = @PROCESS_ID;
        END
        ELSE IF @OK = 1
        BEGIN
            UPDATE dbo.TB_R_LOG_H SET END_DT = GETDATE(), PROCESS_STS = '0' WHERE PROCESS_ID = @PROCESS_ID;
        END
        ELSE
        BEGIN
            INSERT @LOG VALUES ('7', 'Error', dbo.FN_XD_MESSAGE('MNSPSTD100E', CONVERT(NVARCHAR(30), @PROCESS_ID), NULL, NULL));
            UPDATE dbo.TB_R_LOG_H SET END_DT = GETDATE(), PROCESS_STS = '1' WHERE PROCESS_ID = @PROCESS_ID;
        END;

        INSERT dbo.TB_R_LOG_D (PROCESS_ID, SEQ_NO, ERR_DT, LOC, USER_ID, MSG_ID, MSG_TYPE, MSG_TEXT)
        SELECT @PROCESS_ID,
               ISNULL((SELECT MAX(SEQ_NO) FROM dbo.TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID), 0)
                   + ROW_NUMBER() OVER (ORDER BY (SELECT 1)),
               GETDATE(), 'XD09', @USER_LOGIN, LEFT(MSG_TEXT, CHARINDEX(':', MSG_TEXT) - 1),
               CASE WHEN MSG_TYPE = 'Info' THEN 'I' ELSE 'E' END, MSG_TEXT
        FROM @LOG;

        EXEC sys.sp_releaseapplock @Resource = N'XD09', @LockOwner = 'Session';

        SELECT @OK AS OK, @PROCESS_ID AS PROCESS_ID, @ORDERS AS ORDERS,
               @CANCELLED_DELETED AS CANCELLED_DELETED, @DELETED AS DELETED, @INSERTED AS INSERTED,
               @WITH_PO AS WITH_PO, @WITHOUT_PO AS WITHOUT_PO, @MAPPED AS MAPPED,
               @NEW_LABELS AS NEW_LABELS, @ERROR_TEXT AS ERROR_TEXT, CASE WHEN @OK = 1 THEN 'MNSPSTD099I' ELSE LEFT(@ERROR_TEXT, CHARINDEX(':', @ERROR_TEXT + ':') - 1) END AS MessageId,
               (SELECT MSG_NO, LEFT(MSG_TEXT, CHARINDEX(':', MSG_TEXT) - 1) AS MSG_ID, MSG_TYPE, MSG_TEXT FROM @LOG ORDER BY MSG_NO FOR JSON PATH) AS LOG_JSON;
        SELECT MSG_NO, LEFT(MSG_TEXT, CHARINDEX(':', MSG_TEXT) - 1) AS MSG_ID, MSG_TYPE, MSG_TEXT FROM @LOG ORDER BY CASE MSG_NO
            WHEN '1' THEN 1 WHEN '2' THEN 2 WHEN '3.a' THEN 3 WHEN '3.b' THEN 4
            WHEN '4' THEN 5 WHEN '4.a' THEN 6 WHEN '4.b' THEN 7 WHEN '5' THEN 8
            WHEN '5.a' THEN 9 WHEN '5.b' THEN 10 WHEN '6' THEN 11 WHEN '7' THEN 12 ELSE 99 END;
    END TRY
    BEGIN CATCH
        IF CURSOR_STATUS('local', 'ORDER_CURSOR') >= 0 CLOSE ORDER_CURSOR;
        IF CURSOR_STATUS('local', 'ORDER_CURSOR') > -3 DEALLOCATE ORDER_CURSOR;
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

        SET @OK = 0;
        SET @ERROR_TEXT = dbo.FN_XD_MESSAGE('MNSPXD00024E', ERROR_MESSAGE(), NULL, NULL);
        INSERT @LOG VALUES ('5.b', 'Error', @ERROR_TEXT),
                           ('7', 'Error', dbo.FN_XD_MESSAGE('MNSPSTD100E', CONVERT(NVARCHAR(30), @PROCESS_ID), NULL, NULL));
        UPDATE dbo.TB_R_LOG_H SET END_DT = GETDATE(), PROCESS_STS = '1' WHERE PROCESS_ID = @PROCESS_ID;
        INSERT dbo.TB_R_LOG_D (PROCESS_ID, SEQ_NO, ERR_DT, LOC, USER_ID, MSG_ID, MSG_TYPE, MSG_TEXT)
        SELECT @PROCESS_ID,
               ISNULL((SELECT MAX(SEQ_NO) FROM dbo.TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID), 0)
                   + ROW_NUMBER() OVER (ORDER BY (SELECT 1)),
               GETDATE(), 'XD09', @USER_LOGIN, LEFT(MSG_TEXT, CHARINDEX(':', MSG_TEXT) - 1), 'E', MSG_TEXT
        FROM @LOG;
        EXEC sys.sp_releaseapplock @Resource = N'XD09', @LockOwner = 'Session';

        SELECT @OK AS OK, @PROCESS_ID AS PROCESS_ID, @ORDERS AS ORDERS,
               @CANCELLED_DELETED AS CANCELLED_DELETED, @DELETED AS DELETED, @INSERTED AS INSERTED,
               @WITH_PO AS WITH_PO, @WITHOUT_PO AS WITHOUT_PO, @MAPPED AS MAPPED,
               @NEW_LABELS AS NEW_LABELS, @ERROR_TEXT AS ERROR_TEXT, CASE WHEN @OK = 1 THEN 'MNSPSTD099I' ELSE LEFT(@ERROR_TEXT, CHARINDEX(':', @ERROR_TEXT + ':') - 1) END AS MessageId,
               (SELECT MSG_NO, LEFT(MSG_TEXT, CHARINDEX(':', MSG_TEXT) - 1) AS MSG_ID, MSG_TYPE, MSG_TEXT FROM @LOG ORDER BY MSG_NO FOR JSON PATH) AS LOG_JSON;
        SELECT MSG_NO, LEFT(MSG_TEXT, CHARINDEX(':', MSG_TEXT) - 1) AS MSG_ID, MSG_TYPE, MSG_TEXT FROM @LOG ORDER BY CASE MSG_NO
            WHEN '1' THEN 1 WHEN '2' THEN 2 WHEN '3.a' THEN 3 WHEN '3.b' THEN 4
            WHEN '4' THEN 5 WHEN '4.a' THEN 6 WHEN '4.b' THEN 7 WHEN '5' THEN 8
            WHEN '5.a' THEN 9 WHEN '5.b' THEN 10 WHEN '6' THEN 11 WHEN '7' THEN 12 ELSE 99 END;
    END CATCH;
END;
