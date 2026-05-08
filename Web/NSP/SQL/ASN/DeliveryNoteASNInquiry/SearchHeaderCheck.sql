IF OBJECT_ID('TempDb..#TEMP') IS NOT NULL    
    DROP TABLE #TEMP;    
        
CREATE TABLE #TEMP( ASN_NO VARCHAR(80),
						SUB_MANIFEST_NO VARCHAR(80))
DECLARE @@TempTable TABLE (
    ID INT IDENTITY(1,1),
    RowData VARCHAR(MAX)
);

INSERT INTO @@TempTable (RowData)
SELECT value
FROM STRING_SPLIT(@DATA, '|')
WHERE value IS NOT NULL and value != '';

WITH SplitCTE AS (
    SELECT
        ID,
        value AS DataValue,
        ROW_NUMBER() OVER (PARTITION BY ID ORDER BY (SELECT NULL)) AS rn
    FROM @@TempTable
    CROSS APPLY STRING_SPLIT(RowData, ';')
)
INSERT INTO #TEMP (ASN_NO, SUB_MANIFEST_NO)
SELECT
    MAX(CASE WHEN rn = 6 THEN DataValue END) AS ASN_NO,
    MAX(CASE WHEN rn = 2 THEN DataValue END) AS SUB_MANIFEST_NO
FROM SplitCTE
GROUP BY ID;

SELECT 
    ROW_NUMBER() OVER(ORDER BY A.MANIFEST_NO asc) AS seq_no, 
    CONCAT(A.SUPPLIER_CD, '-', A.SUPPLIER_PLANT) as SUPPLIER_CD,
    CONCAT(A.SUB_SUPP_CD, '-', A.SUB_SUPP_PLANT) as SUB_SUPP_CD,
    A.SUPPLIER_NAME,
    A.MANIFEST_NO,    
    A.SUB_MANIFEST_NO,    
    A.DOCK_CD,                                    
    A.ASN_NO,                                    
    CONCAT(A.SUB_ROUTE_CD, '-', A.SUB_ROUTE_SEQ) AS ROUTE_RATE,                                    
    A.CASE_DELIVERED,                                    
    A.ITEM_DELIVERED,                                    
    A.QTY_DELIVERED,                                    
    A.CASE_RECEIVED,                                    
    A.ITEM_RECEIVED,                                    
    A.QTY_RECEIVED,                                    
    A.DELIVERY_DT_ADJUST,
    A.SEND_ASN_DT,
    A.SEND_ASN_FLAG,
    A.COMPLETE_DT,
    A.SUPP_REFF_1,
    A.SUPP_REFF_2,
    CONCAT(C.SYSTEM_CD, ' - ', C.SYSTEM_VALUE) As [STATUS],                                    
    A.CREATED_DT as _CREATED_DT,
    'H' AS SearchType
FROM TB_R_DAILY_ORDER_MANIFEST A WITH (NOLOCK)
INNER JOIN (
    SELECT DISTINCT ASN_NO, SUB_MANIFEST_NO 
    FROM #TEMP
) T ON A.ASN_NO = T.ASN_NO AND A.SUB_MANIFEST_NO = T.SUB_MANIFEST_NO
INNER JOIN TB_M_SYSTEM C WITH (NOLOCK) 
    ON A.[STATUS] = C.SYSTEM_CD AND C.SYSTEM_TYPE = 'ORDER_STATUS_ASN';
