;WITH OrderData AS (
    SELECT 
        CONCAT(A.SUPPLIER_CD,'-', A.SUPPLIER_PLANT) as SUPPLIER_CD,
        CONCAT(A.SUB_SUPP_CD,'-',A.SUB_SUPP_PLANT) as SUB_SUPP_CD,
        ISNULL(ISNULL(A.SUB_SUPP_PLANT,A.SUPPLIER_PLANT),A.SUPPLIER_PLANT) AS SUPPLIER_PLANT_CD,
        A.SUPPLIER_NAME,
        A.PO_NO,
        A.MANIFEST_NO,
        A.DOCK_CD,
        A.ORDER_TYPE,
        A.TOTAL_QTY as ORDER_QTY,
        A.TOTAL_QTY_DELIVERY as DELIVERY_QTY,
        A.RECEIVED_QTY,
        A.TOTAL_QTY_REMAIN as REMAIN_QTY,
        A.PO_DT,
        A.DELIVERY_DT,
        A.RECEIVED_DT,
        CONCAT(C.SYSTEM_CD, ' - ', C.SYSTEM_VALUE) As [STATUS],
        'H' AS SearchType,
        COALESCE(A.CANCEL_QTY,0) AS CANCEL_QTY
    FROM TB_R_PRA_DAILY_ORDER_MANIFEST A WITH (NOLOCK)
    INNER JOIN TB_M_SYSTEM C WITH (NOLOCK) 
        ON A.[STATUS] = C.SYSTEM_CD 
        AND C.SYSTEM_TYPE = 'ORDER_STATUS'
    WHERE A.PO_DT BETWEEN @ORDER_DT_FR AND @ORDER_DT_TO
    AND (
        ISNULL(@STATUS, '') = ''
        OR A.STATUS = @STATUS
    )
    AND (
        ISNULL(@SUPPLIER_CD, '') = '' 
        OR (A.SUPPLIER_CD = LEFT(@SUPPLIER_CD, 4) AND A.SUPPLIER_PLANT = RIGHT(@SUPPLIER_CD, 1))
        OR (A.SUB_SUPP_CD = LEFT(@SUPPLIER_CD, 4) AND A.SUB_SUPP_PLANT = RIGHT(@SUPPLIER_CD, 1))
    )
    AND (
        ISNULL(@COMPANY_CD,'') = '' 
        OR A.SUB_SUPP_CD = @COMPANY_CD 
        OR A.SUPPLIER_CD = @COMPANY_CD
    )
    AND (
        ISNULL(@PO_NO, '') = ''
        OR EXISTS (
            SELECT 1 
            FROM STRING_SPLIT(@PO_NO, ';') s
            WHERE A.PO_NO LIKE '%' + s.VALUE + '%'
        )
    )
    AND (
        ISNULL(@MANIFEST_NO, '') = ''
        OR A.MANIFEST_NO LIKE '%' + TRIM(@MANIFEST_NO) + '%'
    )
    AND (
        ISNULL(@ORDER_TYPE, '') = ''
        OR A.ORDER_TYPE LIKE '%' + @ORDER_TYPE + '%'
    )
    AND (
        ISNULL(@DOCK_CD, '') = ''
        OR A.DOCK_CD LIKE '%' + @DOCK_CD + '%'
    )
    AND (
        (@REMAIN_ORDER = '1' AND (A.TOTAL_QTY_REMAIN = 0 OR A.TOTAL_QTY_REMAIN < A.TOTAL_QTY))
        OR (@REMAIN_ORDER = '0' AND A.TOTAL_QTY_REMAIN > 0)
        OR (ISNULL(@REMAIN_ORDER,'') = '')
    )
)
SELECT *
FROM (
    SELECT 
        ROW_NUMBER() OVER(ORDER BY PO_DT DESC, MANIFEST_NO DESC) AS seq_no,
        OrderData.*
    FROM OrderData
    GROUP BY 
        SUPPLIER_CD,
        SUB_SUPP_CD,
        SUPPLIER_NAME,
        SUPPLIER_PLANT_CD,
        PO_NO,
        MANIFEST_NO,
        DOCK_CD,
        ORDER_TYPE,
        ORDER_QTY,
        DELIVERY_QTY,
        RECEIVED_QTY,
        REMAIN_QTY,
        PO_DT,
        DELIVERY_DT,
        RECEIVED_DT,
        [STATUS],
        SearchType,
        CANCEL_QTY
) AS B
WHERE seq_no BETWEEN @RowStart AND @RowEnd
ORDER BY PO_DT DESC, MANIFEST_NO DESC;
