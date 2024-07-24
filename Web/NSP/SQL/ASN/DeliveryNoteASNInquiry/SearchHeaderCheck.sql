IF OBJECT_ID('TempDb..#TEMP') IS NOT NULL    
    DROP TABLE #TEMP;    
        
CREATE TABLE #TEMP( 
    MANIFEST_NO VARCHAR(50),    
    SUB_MANIFEST_NO VARCHAR(50)
); 

INSERT INTO #TEMP 
SELECT 
    REVERSE(PARSENAME(REPLACE(REVERSE(value), ';', '.'), 1)) AS MANIFEST_NO,
    REVERSE(PARSENAME(REPLACE(REVERSE(value), ';', '.'), 2)) AS SUB_MANIFEST_NO
FROM (
    SELECT *
    FROM STRING_SPLIT(@DATA, '|')
    WHERE value != ''
) a;

-- Perbaikan pada JOIN untuk memastikan filter pada SUB_MANIFEST_NO juga diterapkan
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
    SELECT DISTINCT MANIFEST_NO, SUB_MANIFEST_NO 
    FROM #TEMP
) T ON A.MANIFEST_NO = T.MANIFEST_NO AND A.SUB_MANIFEST_NO = T.SUB_MANIFEST_NO
LEFT JOIN TB_M_SUPPLIER B WITH (NOLOCK) ON A.SUPPLIER_CD = B.SUPPLIER_CD
                                         AND A.SUPPLIER_PLANT = B.SUPPLIER_PLANT_CD
										 AND (B.SUB_SUPPLIER_CD IS NULL OR A.SUB_SUPP_CD = B.SUB_SUPPLIER_CD)
										 AND (B.SUB_SUPPLIER_PLANT_CD IS NULL OR A.SUB_SUPP_PLANT = B.SUB_SUPPLIER_PLANT_CD)
LEFT JOIN TB_M_SYSTEM C WITH (NOLOCK) 
    ON A.[STATUS] = C.SYSTEM_CD AND C.SYSTEM_TYPE = 'ORDER_STATUS_ASN';
