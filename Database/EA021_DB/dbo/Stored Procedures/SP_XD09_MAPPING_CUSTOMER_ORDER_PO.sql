CREATE PROCEDURE [dbo].[SP_XD09_MAPPING_CUSTOMER_ORDER_PO]
    @PROCESS_ID BIGINT = NULL OUTPUT,
    @USER_LOGIN VARCHAR(20),
    @DEBUG BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @DEBUG = ISNULL(@DEBUG, 0);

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
        MSG_TEXT NVARCHAR(4000) NOT NULL,
        PART_NO VARCHAR(15) NULL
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

        INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT) VALUES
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

        -- SORT_NO gives the oldest customer orders first choice of the oldest eligible PO.
        INSERT #ORDER (CUSTOMER_CD, CUSTOMER_ORDER_NO, ORDER_DT, ORDER_TIME, DESTINATION_CD,
                       DETAILED_ITEM_NO, SHIPPING_PART_NO, SERIAL_NO, ORDER_STATUS_QTY)
        SELECT A.CUSTOMER_CD, A.CUSTOMER_ORDER_NO, A.ORDER_DT, A.ORDER_TIME, A.DESTINATION_CD,
               A.DETAILED_ITEM_NO, A.SHIPPING_PART_NO, A.SERIAL_NO, A.ORDER_STATUS_QTY
        FROM dbo.TB_R_H0253_ORDER_CONTROL_PRE A
        WHERE A.ORDER_STATUS = '7' AND ISNULL(A.UPD_STATUS, '') <> '2'
          AND ISNULL(A.PO_MAPPED_FLAG, '') NOT IN ('Y', '1')
          AND NOT EXISTS (SELECT 1 FROM dbo.TB_R_INSTRUCTION_H H
                          WHERE H.ORDER_DT = A.ORDER_DT AND H.SHIPPING_PART_NO = A.SHIPPING_PART_NO
                            AND H.HOLD_STS = '1')
        ORDER BY A.ORDER_DT ASC, A.CUSTOMER_ORDER_NO, A.DETAILED_ITEM_NO, A.SERIAL_NO, A.DESTINATION_CD;

        SELECT @ORDERS = COUNT(*) FROM #ORDER;

        -- Use the same packing quantity for allocation and header totals. Cancellations
        -- can affect previously mapped orders outside the current pending order set.
        CREATE TABLE #PART_CASE
        (
            PART_NO VARCHAR(15) NOT NULL,
            PERIOD CHAR(6) NOT NULL,
            PCS_CASE INT NULL,
            PRIMARY KEY (PART_NO, PERIOD)
        );

        IF @ORDERS > 0 AND @DEBUG = 0
        BEGIN
            ;WITH PART_PERIOD AS
            (
                SELECT SHIPPING_PART_NO, CONVERT(CHAR(6), ORDER_DT, 112) AS PERIOD
                FROM #ORDER
                UNION
                SELECT A.SHIPPING_PART_NO, CONVERT(CHAR(6), A.ORDER_DT, 112)
                FROM dbo.TB_R_H0253_ORDER_CONTROL_PRE A
                INNER JOIN dbo.TB_R_INSTRUCTION_D D
                    ON A.ORDER_DT = D.ORDER_DT AND A.SHIPPING_PART_NO = D.SHIPPING_PART_NO
                   AND A.CUSTOMER_ORDER_NO = D.CUSTOMER_ORDER_NO AND A.DESTINATION_CD = D.DESTINATION_CD
                   AND A.DETAILED_ITEM_NO = D.DETAILED_ITEM_NO AND A.SERIAL_NO = D.SERIAL_NO
                WHERE A.UPD_STATUS = '2'
                  AND ISNULL(A.PO_MAPPED_FLAG, '') NOT IN ('Y', '1')
                  AND ISNULL(D.ALREADY_SUBMIT_STS, '') <> '1' AND ISNULL(D.HOLD_STS, '') <> '1'
            )
            INSERT #PART_CASE (PART_NO, PERIOD, PCS_CASE)
            SELECT K.SHIPPING_PART_NO, K.PERIOD, P.PCS_CASE
            FROM PART_PERIOD K
            LEFT JOIN dbo.TB_M_PART_CANDIDATE P ON P.PART_NO = K.SHIPPING_PART_NO AND P.PERIOD = K.PERIOD;

            INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT)
            SELECT '5.b', 'Error', dbo.FN_XD_MESSAGE('MNSPXD00020E', PART_NO, PERIOD, NULL)
            FROM #PART_CASE WHERE ISNULL(PCS_CASE, 0) <= 0;

            -- Leave skipped orders and their existing instruction rows intact for a later Re-map.
            DELETE FROM #PART_CASE WHERE ISNULL(PCS_CASE, 0) <= 0;
            DELETE O FROM #ORDER O
            WHERE NOT EXISTS (SELECT 1 FROM #PART_CASE P
                              WHERE P.PART_NO = O.SHIPPING_PART_NO AND P.PERIOD = CONVERT(CHAR(6), O.ORDER_DT, 112));
        END;

        IF @ORDERS = 0
        BEGIN
            SET @OK = 0;
            SET @ERROR_TEXT = dbo.FN_XD_MESSAGE('MNSPXD00018E', NULL, NULL, NULL);
            INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT) VALUES ('3.b', 'Error', @ERROR_TEXT);
        END
        ELSE IF NOT EXISTS (SELECT 1 FROM #ORDER)
        BEGIN
            SET @OK = 0;
            SELECT TOP (1) @ERROR_TEXT = MSG_TEXT FROM @LOG WHERE MSG_NO = '5.b' ORDER BY MSG_TEXT;
        END
        ELSE
        BEGIN
            INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT) VALUES ('3.a', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD002I', N'Data order customer exist', NULL, NULL));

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
                INITIAL_PALLETIZE VARCHAR(1) NOT NULL,
                DELIVERY_DT DATETIME NULL,
                SUB_ROUTE_CD VARCHAR(10) NULL,
                SUB_ROUTE_SEQ VARCHAR(10) NULL,
                REMAIN_QTY INT NOT NULL,
                OPEN_QTY INT NOT NULL
            );

            INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT)
            VALUES ('4', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD002I', N'Get data PO Supplier', NULL, NULL));

            -- Keep the PO balance stable while reading the corresponding submission statuses.
            IF @DEBUG = 0 BEGIN TRANSACTION;

            INSERT #PO_LINE (PART_NO, PO_NO, PO_ITEM, MANIFEST_NO, MANIFEST_ITEM, PO_DT,
                             SUPPLIER_CD, SUPPLIER_PLANT, SUB_SUPP_CD, SUB_SUPP_PLANT,
                             LABEL_OWNER_CD, LABEL_OWNER_PLANT, INITIAL_PALLETIZE, DELIVERY_DT, SUB_ROUTE_CD,
                             SUB_ROUTE_SEQ, REMAIN_QTY, OPEN_QTY)
            SELECT C.PART_NO, C.PO_NO,
                   RIGHT('0000' + CONVERT(VARCHAR(20), C.PO_ITEM), 4),
                   C.MANIFEST_NO,
                   RIGHT('0000' + CONVERT(VARCHAR(20), C.MANIFEST_ITEM), 4),
                   B.PO_DT, B.SUPPLIER_CD, B.SUPPLIER_PLANT, B.SUB_SUPP_CD, B.SUB_SUPP_PLANT,
                   COALESCE(NULLIF(B.SUB_SUPP_CD, ''), B.SUPPLIER_CD),
                   CASE WHEN NULLIF(B.SUB_SUPP_CD, '') IS NOT NULL THEN B.SUB_SUPP_PLANT ELSE B.SUPPLIER_PLANT END,
                   COALESCE(LEFT(NULLIF(LTRIM(B.DOCK_CD), ''), 1), 'X'),
                   B.DELIVERY_DT, B.SUB_ROUTE_CD, B.SUB_ROUTE_SEQ,
                   CONVERT(INT, C.REMAIN_QTY), CONVERT(INT, C.REMAIN_QTY)
            FROM dbo.TB_R_PRA_DAILY_ORDER_PART C WITH (REPEATABLEREAD)
            INNER JOIN dbo.TB_R_PRA_DAILY_ORDER_MANIFEST B ON B.MANIFEST_NO = C.MANIFEST_NO
            WHERE B.CROSS_DOCK_FLAG = 'X'
              AND C.REMAIN_QTY > 0
              AND C.PART_NO IN (SELECT DISTINCT SHIPPING_PART_NO FROM #ORDER)
            ORDER BY B.PO_DT ASC, C.PO_NO, C.MANIFEST_ITEM, C.MANIFEST_NO;

            IF @DEBUG = 1
            BEGIN
                SELECT CUSTOMER_CD, CUSTOMER_ORDER_NO, ORDER_DT, ORDER_TIME, DESTINATION_CD,
                       DETAILED_ITEM_NO, SHIPPING_PART_NO, SERIAL_NO, ORDER_STATUS_QTY, SORT_NO
                FROM #ORDER ORDER BY SORT_NO;
                SELECT * FROM #PO_LINE ORDER BY PO_DT ASC, PO_NO, MANIFEST_ITEM, MANIFEST_NO;
            END
            ELSE
            BEGIN
                CREATE TABLE #TOUCHED
                (
                    ORDER_DT DATE NOT NULL,
                    SHIPPING_PART_NO VARCHAR(15) NOT NULL,
                    SUPPLIER_CD VARCHAR(4) NOT NULL,
                    SUPPLIER_PLANT VARCHAR(1) NOT NULL,
                    PRIMARY KEY (ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT)
                );
                CREATE TABLE #RELOCATED
                (
                    ORDER_DT DATE NOT NULL,
                    SHIPPING_PART_NO VARCHAR(15) NOT NULL,
                    SUPPLIER_CD VARCHAR(4) NOT NULL,
                    SUPPLIER_PLANT VARCHAR(1) NOT NULL,
                    PRIMARY KEY (ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT)
                );
                CREATE TABLE #OPEN_CASE
                (
                    ORDER_DT DATE NOT NULL,
                    SHIPPING_PART_NO VARCHAR(15) NOT NULL,
                    SUPPLIER_CD VARCHAR(4) NOT NULL,
                    SUPPLIER_PLANT VARCHAR(1) NOT NULL,
                    LABEL_OWNER_CD VARCHAR(4) NOT NULL,
                    LABEL_OWNER_PLANT VARCHAR(1) NOT NULL,
                    INITIAL_PALLETIZE VARCHAR(1) NOT NULL,
                    CASE_NO VARCHAR(8) NOT NULL,
                    PIECES INT NOT NULL,
                    PRIMARY KEY (SHIPPING_PART_NO, ORDER_DT, SUPPLIER_CD, SUPPLIER_PLANT,
                                 LABEL_OWNER_CD, LABEL_OWNER_PLANT, INITIAL_PALLETIZE)
                );

                -- Stage the exact detail keys. Delay both kinds of delete until the part's
                -- savepoint so an exhausted label pool leaves that part's previous draft intact.
                ;WITH SOURCE_LINES AS
                (
                    SELECT ORDER_DT, SHIPPING_PART_NO, CUSTOMER_ORDER_NO, DESTINATION_CD,
                           DETAILED_ITEM_NO, SERIAL_NO, 0 AS CANCELLED
                    FROM #ORDER
                    UNION ALL
                    SELECT A.ORDER_DT, A.SHIPPING_PART_NO, A.CUSTOMER_ORDER_NO, A.DESTINATION_CD,
                           A.DETAILED_ITEM_NO, A.SERIAL_NO, 1
                    FROM dbo.TB_R_H0253_ORDER_CONTROL_PRE A
                    INNER JOIN #PART_CASE P ON P.PART_NO = A.SHIPPING_PART_NO AND P.PERIOD = CONVERT(CHAR(6), A.ORDER_DT, 112)
                    WHERE A.UPD_STATUS = '2'
                      AND ISNULL(A.PO_MAPPED_FLAG, '') NOT IN ('Y', '1')
                ), TARGETS AS
                (
                    SELECT ORDER_DT, SHIPPING_PART_NO, CUSTOMER_ORDER_NO, DESTINATION_CD,
                           DETAILED_ITEM_NO, SERIAL_NO, MAX(CANCELLED) AS CANCELLED
                    FROM SOURCE_LINES
                    GROUP BY ORDER_DT, SHIPPING_PART_NO, CUSTOMER_ORDER_NO, DESTINATION_CD, DETAILED_ITEM_NO, SERIAL_NO
                )
                SELECT D.ORDER_DT, D.SHIPPING_PART_NO, D.SUPPLIER_CD, D.SUPPLIER_PLANT,
                       D.CUSTOMER_ORDER_NO, D.DESTINATION_CD, D.DETAILED_ITEM_NO, D.SERIAL_NO, D.SEQ_NO,
                       D.PO_NO, D.PO_ITEM, D.MANIFEST_NO, D.MANIFEST_ITEM, D.PO_QTY, D.CASE_NO,
                       D.SUB_SUPP_CD, D.SUB_SUPP_PLANT, D.CREATED_BY, D.CREATED_DT, D.CHANGED_BY, D.CHANGED_DT,
                       T.CANCELLED,
                       -- Match replaceable pieces even if retained cases shift the new sequence numbers.
                       ROW_NUMBER() OVER (PARTITION BY D.SHIPPING_PART_NO, D.ORDER_DT, D.CUSTOMER_ORDER_NO,
                           D.DESTINATION_CD, D.DETAILED_ITEM_NO, D.SERIAL_NO
                           ORDER BY D.SEQ_NO, D.SUPPLIER_CD, D.SUPPLIER_PLANT) AS PIECE_NO
                INTO #REMOVALS
                FROM dbo.TB_R_INSTRUCTION_D D WITH (UPDLOCK)
                INNER JOIN TARGETS T ON T.ORDER_DT = D.ORDER_DT AND T.SHIPPING_PART_NO = D.SHIPPING_PART_NO
                    AND T.CUSTOMER_ORDER_NO = D.CUSTOMER_ORDER_NO AND T.DESTINATION_CD = D.DESTINATION_CD
                    AND T.DETAILED_ITEM_NO = D.DETAILED_ITEM_NO AND T.SERIAL_NO = D.SERIAL_NO
                WHERE ISNULL(D.ALREADY_SUBMIT_STS, '') <> '1' AND ISNULL(D.HOLD_STS, '') <> '1';
                CREATE UNIQUE CLUSTERED INDEX IX_REMOVALS_PART ON #REMOVALS
                    (SHIPPING_PART_NO, ORDER_DT, CUSTOMER_ORDER_NO, DESTINATION_CD, DETAILED_ITEM_NO, SERIAL_NO, PIECE_NO);

                -- Submitted pieces already reduced REMAIN_QTY. Keep unsubmitted reservations
                -- (including holds), releasing cancellations and replaceable drafts exactly once.
                UPDATE P
                SET OPEN_QTY = P.REMAIN_QTY - ISNULL(U.USED_QTY, 0) + ISNULL(R.RELEASE_QTY, 0)
                FROM #PO_LINE P
                OUTER APPLY
                (
                    SELECT SUM(D.PO_QTY) AS USED_QTY
                    FROM dbo.TB_R_INSTRUCTION_D D
                    WHERE D.MANIFEST_NO = P.MANIFEST_NO AND D.MANIFEST_ITEM = P.MANIFEST_ITEM
                      AND ISNULL(D.ALREADY_SUBMIT_STS, '') <> '1'
                ) U
                LEFT JOIN
                (
                    SELECT MANIFEST_NO, MANIFEST_ITEM, SUM(PO_QTY) AS RELEASE_QTY
                    FROM #REMOVALS GROUP BY MANIFEST_NO, MANIFEST_ITEM
                ) R ON R.MANIFEST_NO = P.MANIFEST_NO AND R.MANIFEST_ITEM = P.MANIFEST_ITEM;

                CREATE INDEX IX_PO_LINE_PART ON #PO_LINE (PART_NO, PO_DT, PO_NO, MANIFEST_ITEM, MANIFEST_NO);

                -- Skip unavailable parts before deleting drafts or updating headers.
                SELECT DISTINCT O.SHIPPING_PART_NO AS PART_NO
                INTO #NO_PO
                FROM #ORDER O
                WHERE NOT EXISTS (SELECT 1 FROM #PO_LINE P
                                  WHERE P.PART_NO = O.SHIPPING_PART_NO AND P.OPEN_QTY > 0);

                INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT, PART_NO)
                SELECT '4.b', 'Error', dbo.FN_XD_MESSAGE('MNSPXD00019E', NULL, NULL, NULL), PART_NO
                FROM #NO_PO;

                DELETE O FROM #ORDER O INNER JOIN #NO_PO N ON N.PART_NO = O.SHIPPING_PART_NO;
                DELETE R FROM #REMOVALS R INNER JOIN #NO_PO N ON N.PART_NO = R.SHIPPING_PART_NO
                WHERE R.CANCELLED = 0;

                IF NOT EXISTS (SELECT 1 FROM #ORDER)
                BEGIN
                    SET @OK = 0;
                    SET @ERROR_TEXT = dbo.FN_XD_MESSAGE('MNSPXD00019E', NULL, NULL, NULL);
                    ROLLBACK TRANSACTION;
                END
                ELSE
                BEGIN
                    INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT) VALUES ('4.a', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD002I', N'Data PO Supplier exist', NULL, NULL));
                    INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT) VALUES ('5', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD020I', N'temporary process', NULL, NULL));

                    -- Process cancellation-only parts first, then each part in the order
                    -- of its first pending line. Preserve SORT_NO within the part.
                    DECLARE @PART_COUNT INT, @PART_INDEX INT = 0;
                    SELECT ROW_NUMBER() OVER (ORDER BY MIN(O.SORT_NO), P.PART_NO) AS PART_INDEX, P.PART_NO
                    INTO #PART_QUEUE
                    FROM (SELECT SHIPPING_PART_NO AS PART_NO FROM #ORDER
                          UNION SELECT SHIPPING_PART_NO FROM #REMOVALS WHERE CANCELLED = 1) P
                    LEFT JOIN #ORDER O ON O.SHIPPING_PART_NO = P.PART_NO
                    GROUP BY P.PART_NO;
                    SET @PART_COUNT = @@ROWCOUNT;
                    CREATE UNIQUE CLUSTERED INDEX IX_PART_QUEUE ON #PART_QUEUE (PART_INDEX);
                    CREATE INDEX IX_ORDER_PART ON #ORDER (SHIPPING_PART_NO, SORT_NO);

                    DECLARE @CUSTOMER_CD VARCHAR(7), @CUSTOMER_ORDER_NO VARCHAR(8), @ORDER_DT DATE,
                            @ORDER_TIME VARCHAR(6), @DESTINATION_CD VARCHAR(7), @DETAILED_ITEM_NO VARCHAR(4),
                            @PART_NO VARCHAR(15), @SERIAL_NO VARCHAR(7), @ORDER_QTY INT,
                            @KEPT INT, @NEED INT, @START_SEQ INT, @PCS_CASE INT,
                            @CREATED_BY VARCHAR(20), @CREATED_DT DATETIME, @CHANGED_BY VARCHAR(20), @CHANGED_DT DATETIME,
                            @OLD_SUPPLIER VARCHAR(4), @OLD_PLANT VARCHAR(1), @RELOCATED BIT,
                            @PO_LINE_ID INT, @PO_NO VARCHAR(20), @PO_ITEM VARCHAR(4),
                            @MANIFEST_NO VARCHAR(20), @MANIFEST_ITEM VARCHAR(4),
                            @SUPPLIER_CD VARCHAR(4), @SUPPLIER_PLANT VARCHAR(1), @SUB_SUPP_CD VARCHAR(4),
                            @SUB_SUPP_PLANT VARCHAR(1), @OWNER_CD VARCHAR(4), @OWNER_PLANT VARCHAR(1),
                            @CASE_NO VARCHAR(8), @SEQ_NO VARCHAR(4), @I INT, @DOCK_INITIAL VARCHAR(1),
                            @PART_ERROR NVARCHAR(1100), @PART_WITH_PO INT, @PART_WITHOUT_PO INT,
                            @PART_NEW_LABELS INT, @BASE36 VARCHAR(36) = '0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ';

                    WHILE @PART_INDEX < @PART_COUNT
                    BEGIN
                        SET @PART_INDEX += 1;
                        SELECT @PART_NO = PART_NO FROM #PART_QUEUE WHERE PART_INDEX = @PART_INDEX;
                        SELECT @PART_ERROR = NULL, @PART_WITH_PO = 0, @PART_WITHOUT_PO = 0, @PART_NEW_LABELS = 0;
                        SAVE TRANSACTION XD09_PART;

                        DELETE D
                        FROM dbo.TB_R_INSTRUCTION_D D
                        INNER JOIN #REMOVALS R ON R.ORDER_DT = D.ORDER_DT AND R.SHIPPING_PART_NO = D.SHIPPING_PART_NO
                            AND R.SUPPLIER_CD = D.SUPPLIER_CD AND R.SUPPLIER_PLANT = D.SUPPLIER_PLANT
                            AND R.CUSTOMER_ORDER_NO = D.CUSTOMER_ORDER_NO AND R.DESTINATION_CD = D.DESTINATION_CD
                            AND R.DETAILED_ITEM_NO = D.DETAILED_ITEM_NO AND R.SERIAL_NO = D.SERIAL_NO AND R.SEQ_NO = D.SEQ_NO
                        WHERE R.SHIPPING_PART_NO = @PART_NO;

                        DECLARE ORDER_CURSOR CURSOR LOCAL FAST_FORWARD FOR
                            SELECT O.CUSTOMER_CD, O.CUSTOMER_ORDER_NO, O.ORDER_DT, O.ORDER_TIME, O.DESTINATION_CD,
                                   O.DETAILED_ITEM_NO, O.SERIAL_NO, O.ORDER_STATUS_QTY, P.PCS_CASE
                            FROM #ORDER O
                            INNER JOIN #PART_CASE P ON P.PART_NO = O.SHIPPING_PART_NO AND P.PERIOD = CONVERT(CHAR(6), O.ORDER_DT, 112)
                            WHERE O.SHIPPING_PART_NO = @PART_NO
                            ORDER BY O.SORT_NO;
                        OPEN ORDER_CURSOR;
                        FETCH NEXT FROM ORDER_CURSOR INTO @CUSTOMER_CD, @CUSTOMER_ORDER_NO, @ORDER_DT, @ORDER_TIME,
                            @DESTINATION_CD, @DETAILED_ITEM_NO, @SERIAL_NO, @ORDER_QTY, @PCS_CASE;
                        WHILE @@FETCH_STATUS = 0
                        BEGIN
                            SET @KEPT = 0;
                            SELECT @KEPT = COUNT(*), @START_SEQ = ISNULL(MAX(TRY_CONVERT(INT, SEQ_NO)), 0)
                            FROM dbo.TB_R_INSTRUCTION_D
                            WHERE ORDER_DT = @ORDER_DT AND SHIPPING_PART_NO = @PART_NO
                              AND CUSTOMER_ORDER_NO = @CUSTOMER_ORDER_NO AND DESTINATION_CD = @DESTINATION_CD
                              AND DETAILED_ITEM_NO = @DETAILED_ITEM_NO AND SERIAL_NO = @SERIAL_NO
                              AND (HOLD_STS = '1' OR ALREADY_SUBMIT_STS = '1');
                            SET @NEED = @ORDER_QTY - @KEPT;

                            IF @NEED > 0
                            BEGIN
                                -- Pick the oldest single line covering the entire need. If none fits,
                                -- use the first manifest only for the existing draft without a PO.
                                SET @PO_LINE_ID = NULL;
                                SELECT TOP (1) @PO_LINE_ID = PO_LINE_ID
                                FROM #PO_LINE WHERE PART_NO = @PART_NO AND OPEN_QTY >= @NEED
                                ORDER BY PO_DT ASC, PO_NO, MANIFEST_ITEM, MANIFEST_NO;
                                IF @PO_LINE_ID IS NULL
                                    SELECT TOP (1) @PO_LINE_ID = PO_LINE_ID FROM #PO_LINE WHERE PART_NO = @PART_NO
                                    ORDER BY PO_DT ASC, PO_NO, MANIFEST_ITEM, MANIFEST_NO;

                                IF @PO_LINE_ID IS NOT NULL
                                BEGIN
                                    SELECT @PO_NO = PO_NO, @PO_ITEM = PO_ITEM, @MANIFEST_NO = MANIFEST_NO,
                                           @MANIFEST_ITEM = MANIFEST_ITEM, @SUPPLIER_CD = SUPPLIER_CD,
                                           @SUPPLIER_PLANT = SUPPLIER_PLANT, @SUB_SUPP_CD = SUB_SUPP_CD,
                                           @SUB_SUPP_PLANT = SUB_SUPP_PLANT, @OWNER_CD = LABEL_OWNER_CD,
                                           @OWNER_PLANT = LABEL_OWNER_PLANT, @DOCK_INITIAL = INITIAL_PALLETIZE
                                    FROM #PO_LINE WHERE PO_LINE_ID = @PO_LINE_ID;

                                    UPDATE #PO_LINE SET OPEN_QTY = OPEN_QTY - @NEED
                                    WHERE PO_LINE_ID = @PO_LINE_ID AND OPEN_QTY >= @NEED;
                                    IF @@ROWCOUNT = 1
                                    BEGIN
                                        -- Initialize 00..ZZ only if the entire supplier/plant/palletize pool is absent.
                                        IF NOT EXISTS
                                        (
                                            SELECT 1 FROM dbo.TB_R_CASE_LABEL_LAST_SEQ WITH (UPDLOCK, HOLDLOCK)
                                            WHERE SUPPLIER_CD = @OWNER_CD AND SUPPLIER_PLANT_CD = @OWNER_PLANT
                                              AND INITIAL_PALLETIZE = @DOCK_INITIAL
                                        )
                                        BEGIN
                                            ;WITH DIGITS AS
                                            (
                                                SELECT 1 AS N
                                                UNION ALL
                                                SELECT N + 1 FROM DIGITS WHERE N < LEN(@BASE36)
                                            )
                                            INSERT dbo.TB_R_CASE_LABEL_LAST_SEQ
                                                (SUPPLIER_CD, SUPPLIER_PLANT_CD, INITIAL_PALLETIZE, CASE_LABEL_LAST_SEQ,
                                                 ASN_LAST_SEQ, USED_FLAG, USED_STS, PROCESS_FLAG, CREATED_BY, CREATED_DT)
                                            SELECT @OWNER_CD, @OWNER_PLANT, @DOCK_INITIAL,
                                                   SUBSTRING(@BASE36, A.N, 1) + SUBSTRING(@BASE36, B.N, 1),
                                                   NULL, NULL, NULL, NULL, @USER_LOGIN, @NOW
                                            FROM DIGITS A CROSS JOIN DIGITS B;
                                            SET @PART_NEW_LABELS += @@ROWCOUNT;
                                        END;
                                    END
                                    ELSE
                                    BEGIN
                                        SET @PO_NO = NULL; SET @PO_ITEM = NULL; SET @MANIFEST_NO = NULL; SET @MANIFEST_ITEM = NULL;
                                    END;

                                    SET @I = 1;
                                    WHILE @I <= @NEED
                                    BEGIN
                                        SET @CASE_NO = NULL;
                                        IF @PO_NO IS NOT NULL
                                        BEGIN
                                            -- Only reuse an open case for the exact same label pool.
                                            UPDATE #OPEN_CASE
                                            SET @CASE_NO = CASE_NO, PIECES = PIECES + 1
                                            WHERE SHIPPING_PART_NO = @PART_NO AND ORDER_DT = @ORDER_DT
                                              AND SUPPLIER_CD = @SUPPLIER_CD AND SUPPLIER_PLANT = @SUPPLIER_PLANT
                                              AND LABEL_OWNER_CD = @OWNER_CD AND LABEL_OWNER_PLANT = @OWNER_PLANT
                                              AND INITIAL_PALLETIZE = @DOCK_INITIAL AND PIECES < @PCS_CASE;

                                            IF @CASE_NO IS NULL
                                            BEGIN
                                                SELECT TOP (1) @CASE_NO = L.SUPPLIER_CD + L.SUPPLIER_PLANT_CD
                                                                          + L.INITIAL_PALLETIZE + L.CASE_LABEL_LAST_SEQ
                                                FROM dbo.TB_R_CASE_LABEL_LAST_SEQ L WITH (UPDLOCK, HOLDLOCK)
                                                WHERE L.SUPPLIER_CD = @OWNER_CD AND L.SUPPLIER_PLANT_CD = @OWNER_PLANT
                                                  AND L.INITIAL_PALLETIZE = @DOCK_INITIAL
                                                  AND LEN(L.CASE_LABEL_LAST_SEQ) = 2
                                                  AND L.ASN_LAST_SEQ IS NULL AND ISNULL(L.USED_FLAG, '') <> '1'
                                                  AND L.CHANGED_BY IS NULL AND L.CHANGED_DT IS NULL
                                                  AND NOT EXISTS (SELECT 1 FROM dbo.TB_R_INSTRUCTION_D X
                                                      WHERE X.CASE_NO = L.SUPPLIER_CD + L.SUPPLIER_PLANT_CD + L.INITIAL_PALLETIZE + L.CASE_LABEL_LAST_SEQ)
                                                ORDER BY L.CASE_LABEL_LAST_SEQ;

                                                IF @CASE_NO IS NULL
                                                BEGIN
                                                    SET @PART_ERROR = dbo.FN_XD_MESSAGE('MNSPXD00022E', @OWNER_CD, @OWNER_PLANT, @DOCK_INITIAL);
                                                    BREAK;
                                                END;

                                                UPDATE #OPEN_CASE SET CASE_NO = @CASE_NO, PIECES = 1
                                                WHERE SHIPPING_PART_NO = @PART_NO AND ORDER_DT = @ORDER_DT
                                                  AND SUPPLIER_CD = @SUPPLIER_CD AND SUPPLIER_PLANT = @SUPPLIER_PLANT
                                                  AND LABEL_OWNER_CD = @OWNER_CD AND LABEL_OWNER_PLANT = @OWNER_PLANT
                                                  AND INITIAL_PALLETIZE = @DOCK_INITIAL;
                                                IF @@ROWCOUNT = 0
                                                    INSERT #OPEN_CASE
                                                        (ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT,
                                                         LABEL_OWNER_CD, LABEL_OWNER_PLANT, INITIAL_PALLETIZE, CASE_NO, PIECES)
                                                    VALUES (@ORDER_DT, @PART_NO, @SUPPLIER_CD, @SUPPLIER_PLANT,
                                                            @OWNER_CD, @OWNER_PLANT, @DOCK_INITIAL, @CASE_NO, 1);
                                            END;
                                        END;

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
                                        SELECT @CREATED_BY = @USER_LOGIN, @CREATED_DT = @NOW,
                                               @CHANGED_BY = NULL, @CHANGED_DT = NULL, @RELOCATED = 0;

                                        -- Rebuilding a draft must not reset its original creator or previous audit.
                                        SELECT @CREATED_BY = R.CREATED_BY, @CREATED_DT = R.CREATED_DT,
                                               @CHANGED_BY = R.CHANGED_BY, @CHANGED_DT = R.CHANGED_DT,
                                               @OLD_SUPPLIER = R.SUPPLIER_CD, @OLD_PLANT = R.SUPPLIER_PLANT,
                                               @RELOCATED = CASE WHEN EXISTS
                                               (
                                                   SELECT R.PO_NO, R.PO_ITEM, R.MANIFEST_NO, R.MANIFEST_ITEM, R.CASE_NO,
                                                          R.SUPPLIER_CD, R.SUPPLIER_PLANT, R.SUB_SUPP_CD, R.SUB_SUPP_PLANT, R.SEQ_NO
                                                   EXCEPT
                                                   SELECT @PO_NO, @PO_ITEM, @MANIFEST_NO, @MANIFEST_ITEM, @CASE_NO,
                                                          @SUPPLIER_CD, @SUPPLIER_PLANT, @SUB_SUPP_CD, @SUB_SUPP_PLANT, @SEQ_NO
                                               ) THEN 1 ELSE 0 END
                                        FROM #REMOVALS R
                                        WHERE R.SHIPPING_PART_NO = @PART_NO AND R.ORDER_DT = @ORDER_DT
                                          AND R.CUSTOMER_ORDER_NO = @CUSTOMER_ORDER_NO AND R.DESTINATION_CD = @DESTINATION_CD
                                          AND R.DETAILED_ITEM_NO = @DETAILED_ITEM_NO AND R.SERIAL_NO = @SERIAL_NO
                                          AND R.PIECE_NO = @I AND R.CANCELLED = 0;

                                        IF @RELOCATED = 1
                                        BEGIN
                                            SELECT @CHANGED_BY = @USER_LOGIN, @CHANGED_DT = @NOW;
                                            -- Track both header keys even when totals stay the same.
                                            INSERT #RELOCATED (ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT)
                                            SELECT DISTINCT @ORDER_DT, @PART_NO, K.SUPPLIER_CD, K.SUPPLIER_PLANT
                                            FROM (VALUES (@OLD_SUPPLIER, @OLD_PLANT), (@SUPPLIER_CD, @SUPPLIER_PLANT))
                                                K(SUPPLIER_CD, SUPPLIER_PLANT)
                                            WHERE NOT EXISTS (SELECT 1 FROM #RELOCATED X
                                                WHERE X.ORDER_DT = @ORDER_DT AND X.SHIPPING_PART_NO = @PART_NO
                                                  AND X.SUPPLIER_CD = K.SUPPLIER_CD AND X.SUPPLIER_PLANT = K.SUPPLIER_PLANT);
                                        END;

                                        INSERT dbo.TB_R_INSTRUCTION_D
                                        (
                                            ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT,
                                            CUSTOMER_ORDER_NO, DESTINATION_CD, DETAILED_ITEM_NO, SERIAL_NO, SEQ_NO,
                                            SUB_SUPP_CD, SUB_SUPP_PLANT, ORDER_STATUS_QTY,
                                            PO_NO, PO_ITEM, MANIFEST_NO, MANIFEST_ITEM,
                                            PO_QTY, REMAINING_QTY, CASE_NO, PO_STS,
                                            HOLD_STS, ALREADY_SUBMIT_STS, ASN_NO, SUB_MANIFEST_NO,
                                            CREATED_BY, CREATED_DT, CHANGED_BY, CHANGED_DT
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
                                            NULL, NULL, NULL, NULL,
                                            @CREATED_BY, @CREATED_DT, @CHANGED_BY, @CHANGED_DT
                                        );
                                        IF @PO_NO IS NULL SET @PART_WITHOUT_PO += 1 ELSE SET @PART_WITH_PO += 1;
                                        SET @I = @I + 1;
                                    END;
                                END;
                            END;

                            IF @PART_ERROR IS NOT NULL BREAK;
                            FETCH NEXT FROM ORDER_CURSOR INTO @CUSTOMER_CD, @CUSTOMER_ORDER_NO, @ORDER_DT, @ORDER_TIME,
                                @DESTINATION_CD, @DETAILED_ITEM_NO, @SERIAL_NO, @ORDER_QTY, @PCS_CASE;
                        END;
                        CLOSE ORDER_CURSOR;
                        DEALLOCATE ORDER_CURSOR;

                        IF @PART_ERROR IS NOT NULL
                        BEGIN
                            -- Roll back this part's pool inserts, instructions, open cases and PO allocations.
                            ROLLBACK TRANSACTION XD09_PART;
                            INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT, PART_NO)
                            VALUES ('5.b', 'Error', @PART_ERROR, @PART_NO);
                            DELETE FROM #ORDER WHERE SHIPPING_PART_NO = @PART_NO;
                            DELETE FROM #REMOVALS WHERE SHIPPING_PART_NO = @PART_NO;
                            CONTINUE;
                        END;

                        SET @WITH_PO += @PART_WITH_PO;
                        SET @WITHOUT_PO += @PART_WITHOUT_PO;
                        SET @NEW_LABELS += @PART_NEW_LABELS;
                    END;

                    SET @INSERTED = @WITH_PO + @WITHOUT_PO;
                    SELECT @CANCELLED_DELETED = COUNT(CASE WHEN CANCELLED = 1 THEN 1 END),
                           @DELETED = COUNT(CASE WHEN CANCELLED = 0 THEN 1 END)
                    FROM #REMOVALS;

                    IF NOT EXISTS (SELECT 1 FROM #ORDER) AND NOT EXISTS (SELECT 1 FROM #REMOVALS)
                    BEGIN
                        SET @OK = 0;
                        SELECT TOP (1) @ERROR_TEXT = MSG_TEXT FROM @LOG
                        WHERE MSG_NO = '5.b' AND PART_NO IS NOT NULL ORDER BY PART_NO;
                    END;

                    IF @OK = 1
                    BEGIN
                        -- Both sources now exclude parts rolled back at their savepoint.
                        INSERT #TOUCHED
                        SELECT ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT FROM #REMOVALS
                        UNION
                        SELECT D.ORDER_DT, D.SHIPPING_PART_NO, D.SUPPLIER_CD, D.SUPPLIER_PLANT
                        FROM dbo.TB_R_INSTRUCTION_D D
                        INNER JOIN #ORDER O ON O.ORDER_DT = D.ORDER_DT AND O.SHIPPING_PART_NO = D.SHIPPING_PART_NO
                            AND O.CUSTOMER_ORDER_NO = D.CUSTOMER_ORDER_NO AND O.DESTINATION_CD = D.DESTINATION_CD
                            AND O.DETAILED_ITEM_NO = D.DETAILED_ITEM_NO AND O.SERIAL_NO = D.SERIAL_NO;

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
                        INNER JOIN #PART_CASE P ON P.PART_NO = T.SHIPPING_PART_NO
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
                            ORDER BY B.PO_DT ASC, CX.PO_NO, CX.MANIFEST_ITEM, CX.MANIFEST_NO
                        ) M
                        OUTER APPLY
                        (
                            SELECT TOP (1) B.DELIVERY_DT, B.SUB_ROUTE_CD, B.SUB_ROUTE_SEQ
                            FROM #PO_LINE P0 INNER JOIN dbo.TB_R_PRA_DAILY_ORDER_MANIFEST B ON B.MANIFEST_NO = P0.MANIFEST_NO
                            WHERE P0.PART_NO = T.SHIPPING_PART_NO AND P0.SUPPLIER_CD = T.SUPPLIER_CD
                              AND P0.SUPPLIER_PLANT = T.SUPPLIER_PLANT
                            ORDER BY P0.PO_DT ASC, P0.PO_NO, P0.MANIFEST_ITEM, P0.MANIFEST_NO
                        ) FALLBACK
                        LEFT JOIN dbo.TB_R_INSTRUCTION_H OLD ON OLD.ORDER_DT = T.ORDER_DT AND OLD.SHIPPING_PART_NO = T.SHIPPING_PART_NO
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
                            HOLD_STS = S.HOLD_STS,
                            CHANGED_BY = CASE WHEN X.ORDER_DT IS NOT NULL THEN @USER_LOGIN ELSE H.CHANGED_BY END,
                            CHANGED_DT = CASE WHEN X.ORDER_DT IS NOT NULL THEN @NOW ELSE H.CHANGED_DT END
                        FROM dbo.TB_R_INSTRUCTION_H H
                        INNER JOIN #HEADER_SUM S ON S.ORDER_DT = H.ORDER_DT AND S.SHIPPING_PART_NO = H.SHIPPING_PART_NO
                            AND S.SUPPLIER_CD = H.SUPPLIER_CD AND S.SUPPLIER_PLANT = H.SUPPLIER_PLANT
                        LEFT JOIN #RELOCATED X ON X.ORDER_DT = H.ORDER_DT AND X.SHIPPING_PART_NO = H.SHIPPING_PART_NO
                            AND X.SUPPLIER_CD = H.SUPPLIER_CD AND X.SUPPLIER_PLANT = H.SUPPLIER_PLANT;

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

                        -- Report fully allocated orders without finalizing the source flag.
                        SELECT @MAPPED = COUNT(*)
                        FROM #ORDER O
                        WHERE EXISTS
                        (
                            SELECT 1
                            FROM dbo.TB_R_INSTRUCTION_D D
                            WHERE D.ORDER_DT = O.ORDER_DT AND D.SHIPPING_PART_NO = O.SHIPPING_PART_NO
                              AND D.CUSTOMER_ORDER_NO = O.CUSTOMER_ORDER_NO AND D.DESTINATION_CD = O.DESTINATION_CD
                              AND D.DETAILED_ITEM_NO = O.DETAILED_ITEM_NO AND D.SERIAL_NO = O.SERIAL_NO
                            HAVING COUNT(*) > 0 AND COUNT(NULLIF(D.PO_NO, '')) = COUNT(*)
                        );

                        INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT) VALUES ('5.a', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD021I', N'temporary process', NULL, NULL));
                    END;

                    IF @OK = 1 COMMIT TRANSACTION
                    ELSE IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                END;
            END;
        END;

        IF @OK = 1 AND @DEBUG = 0
        BEGIN
            INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT) VALUES ('6', 'Info', dbo.FN_XD_MESSAGE('MNSPSTD099I', CONVERT(NVARCHAR(30), @PROCESS_ID), NULL, NULL));
            UPDATE dbo.TB_R_LOG_H SET END_DT = GETDATE(), PROCESS_STS = '0' WHERE PROCESS_ID = @PROCESS_ID;
        END
        ELSE IF @OK = 1
        BEGIN
            UPDATE dbo.TB_R_LOG_H SET END_DT = GETDATE(), PROCESS_STS = '0' WHERE PROCESS_ID = @PROCESS_ID;
        END
        ELSE
        BEGIN
            INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT) VALUES ('7', 'Error', dbo.FN_XD_MESSAGE('MNSPSTD100E', CONVERT(NVARCHAR(30), @PROCESS_ID), NULL, NULL));
            UPDATE dbo.TB_R_LOG_H SET END_DT = GETDATE(), PROCESS_STS = '1' WHERE PROCESS_ID = @PROCESS_ID;
        END;

        INSERT dbo.TB_R_LOG_D (PROCESS_ID, SEQ_NO, ERR_DT, LOC, USER_ID, MSG_ID, MSG_TYPE, MSG_TEXT)
        SELECT @PROCESS_ID,
               ISNULL((SELECT MAX(SEQ_NO) FROM dbo.TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID), 0)
                   + ROW_NUMBER() OVER (ORDER BY (SELECT 1)),
               GETDATE(), CASE WHEN PART_NO IS NULL THEN 'XD09' ELSE 'XD09 / ' + PART_NO END,
               @USER_LOGIN, LEFT(MSG_TEXT, CHARINDEX(':', MSG_TEXT) - 1),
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
        INSERT @LOG (MSG_NO, MSG_TYPE, MSG_TEXT) VALUES ('5.b', 'Error', @ERROR_TEXT),
                           ('7', 'Error', dbo.FN_XD_MESSAGE('MNSPSTD100E', CONVERT(NVARCHAR(30), @PROCESS_ID), NULL, NULL));
        UPDATE dbo.TB_R_LOG_H SET END_DT = GETDATE(), PROCESS_STS = '1' WHERE PROCESS_ID = @PROCESS_ID;
        INSERT dbo.TB_R_LOG_D (PROCESS_ID, SEQ_NO, ERR_DT, LOC, USER_ID, MSG_ID, MSG_TYPE, MSG_TEXT)
        SELECT @PROCESS_ID,
               ISNULL((SELECT MAX(SEQ_NO) FROM dbo.TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID), 0)
                   + ROW_NUMBER() OVER (ORDER BY (SELECT 1)),
               GETDATE(), CASE WHEN PART_NO IS NULL THEN 'XD09' ELSE 'XD09 / ' + PART_NO END,
               @USER_LOGIN, LEFT(MSG_TEXT, CHARINDEX(':', MSG_TEXT) - 1), 'E', MSG_TEXT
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
