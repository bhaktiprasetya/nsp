IF OBJECT_ID('TempDb..#TEMP') IS NOT NULL    
DROP TABLE #TEMP    

 CREATE TABLE #TEMP( SUPPLIER_CD VARCHAR(50),    
                        PART_NO VARCHAR(50) ,
						SUPPLIER_PLANT_CD VARCHAR(50),
						DOCK_CD VARCHAR(50),
						GT_SUPPLIER_CD VARCHAR(50),
						VALID_FROM DATETIME2,
						VALID_TO DATETIME2)  
-- Temporary table to store split results
DECLARE @@TempTable TABLE (
    ID INT IDENTITY(1,1),
    RowData VARCHAR(MAX)
);

-- Insert split rows into the temporary table
INSERT INTO @@TempTable (RowData)
SELECT value
FROM STRING_SPLIT(@DATA, '|')
WHERE value IS NOT NULL and value != '';

-- Split each row by ';' and insert into the final table
WITH SplitCTE AS (
    SELECT
        ID,
        value AS DataValue,
        ROW_NUMBER() OVER (PARTITION BY ID ORDER BY (SELECT NULL)) AS rn
    FROM @@TempTable
    CROSS APPLY STRING_SPLIT(RowData, ';')
)
INSERT INTO #TEMP (PART_NO,SUPPLIER_CD, SUPPLIER_PLANT_CD, DOCK_CD, GT_SUPPLIER_CD,VALID_FROM, VALID_TO)
SELECT
    MAX(CASE WHEN rn = 1 THEN DataValue END) AS PART_NO,
    MAX(CASE WHEN rn = 2 THEN DataValue END) AS SUPPLIER_CD,
    MAX(CASE WHEN rn = 3 THEN DataValue END) AS SUPPLIER_PLANT_CD,
    MAX(CASE WHEN rn = 4 THEN DataValue END) AS DOCK_CD,
    MAX(CASE WHEN rn = 5 THEN DataValue END) AS GT_SUPPLIER_CD,
    TRY_CONVERT(DATETIME2, MAX(CASE WHEN rn = 6 THEN DataValue END), 101) AS VALID_FROM,
    TRY_CONVERT(DATETIME2, MAX(CASE WHEN rn = 7 THEN DataValue END), 101) AS VALID_TO
FROM SplitCTE
GROUP BY ID;

MERGE INTO TB_T_PART_MASTER AS tgt
USING (
    SELECT 
        A.PART_NO,
        A.PART_NAME,
        A.COO,
        A.SUPPLIER_CD, 
        A.SUPPLIER_PLANT_CD,
        A.SUB_SUPPLIER_CD,
        A.SUB_SUPPLIER_PLANT_CD,
        A.RE_EXPORT_CD,
        A.CAR_FAMILY_CD,
        A.VALID_FROM,
        A.VALID_TO,
        A.PCK_TYPE,
        A.KANBAN_QTY,
        A.KANBAN_NO,
        A.LOCATION_GROUP_CD,
        A.PALLETIZE_CD,
        A.DOCK_CD,
        A.DG_FLAG,
        A.SYNC_DATE,
        A.MAINTAIN_STS,
        A.SEND_TO_IFAST_FLAG,
        A.SEND_TO_IFAST_DT,
        A.SEND_TO_IPPCS_FLAG,
        A.SEND_TO_IPPCS_DT,
        A.SEND_TO_SPEX_FLAG,
        A.SEND_TO_SPEX_DT,
        A.CHANGED_BY,
        A.CHANGED_DT,
        A.LOCATION_NO_FULL,
        A.PCC_CD
    FROM TB_M_PART_MASTER A
    JOIN TB_M_SUPPLIER B
        ON A.SUPPLIER_CD = B.SUPPLIER_CD
        AND A.SUPPLIER_PLANT_CD = B.SUPPLIER_PLANT_CD
		INNER JOIN (select distinct PART_NO, SUPPLIER_CD, SUPPLIER_PLANT_CD, DOCK_CD,GT_SUPPLIER_CD, VALID_FROM, VALID_TO FROM #TEMP) T 
		  ON A.PART_NO = T.PART_NO
		  AND CONCAT(A.SUPPLIER_CD,'-',A.SUPPLIER_PLANT_CD) = T.SUPPLIER_CD
		  AND CONCAT(B.GT_SUPPLIER_CD,'-',B.GT_SUPPLIER_PLANT_CD) = T.GT_SUPPLIER_CD
		  AND A.SUPPLIER_PLANT_CD = T.SUPPLIER_PLANT_CD
		  AND A.DOCK_CD = T.DOCK_CD
          AND A.VALID_FROM = T.VALID_FROM
          AND A.VALID_TO = T.VALID_TO
) AS src
ON (
    tgt.PART_NO = src.PART_NO
    AND tgt.SUPPLIER_CD = src.SUPPLIER_CD
    AND tgt.SUPPLIER_PLANT_CD = src.SUPPLIER_PLANT_CD
    AND tgt.DOCK_CD = src.DOCK_CD
)
WHEN MATCHED THEN 
    UPDATE SET 
        tgt.PART_NAME = src.PART_NAME,
        tgt.COO = src.COO,
        tgt.SUPPLIER_CD = src.SUPPLIER_CD,
        tgt.SUPPLIER_PLANT_CD = src.SUPPLIER_PLANT_CD,
        tgt.SUB_SUPPLIER_CD = src.SUB_SUPPLIER_CD,
        tgt.SUB_SUPPLIER_PLANT_CD = src.SUB_SUPPLIER_PLANT_CD,
        tgt.RE_EXPORT_CD = src.RE_EXPORT_CD,
        tgt.CAR_FAMILY_CD = src.CAR_FAMILY_CD,
        tgt.VALID_FROM = src.VALID_FROM,
        tgt.VALID_TO = src.VALID_TO,
        tgt.PCK_TYPE = src.PCK_TYPE,
        tgt.KANBAN_QTY = src.KANBAN_QTY,
        tgt.KANBAN_NO = src.KANBAN_NO,
        tgt.LOCATION_GROUP_CD = src.LOCATION_GROUP_CD,
        tgt.PALLETIZE_CD = src.PALLETIZE_CD,
        tgt.DG_FLAG = src.DG_FLAG,
        tgt.SYNC_DATE = src.SYNC_DATE,
        tgt.MAINTAIN_STS = src.MAINTAIN_STS,
        tgt.SEND_TO_IFAST_FLAG = src.SEND_TO_IFAST_FLAG,
        tgt.SEND_TO_IFAST_DT = src.SEND_TO_IFAST_DT,
        tgt.SEND_TO_IPPCS_FLAG = src.SEND_TO_IPPCS_FLAG,
        tgt.SEND_TO_IPPCS_DT = src.SEND_TO_IPPCS_DT,
        tgt.SEND_TO_SPEX_FLAG = src.SEND_TO_SPEX_FLAG,
        tgt.SEND_TO_SPEX_DT = src.SEND_TO_SPEX_DT,
        tgt.CHANGED_BY = src.CHANGED_BY,
        tgt.CHANGED_DT = src.CHANGED_DT,
        tgt.LOCATION_NO_FULL = src.LOCATION_NO_FULL,
        tgt.PCC_CD = src.PCC_CD
WHEN NOT MATCHED THEN
    INSERT (
        PART_NO,
        PART_NAME,
        COO,
        SUPPLIER_CD,
        SUPPLIER_PLANT_CD,
        SUB_SUPPLIER_CD,
        SUB_SUPPLIER_PLANT_CD,
        RE_EXPORT_CD,
        CAR_FAMILY_CD,
        VALID_FROM,
        VALID_TO,
        PCK_TYPE,
        KANBAN_QTY,
        KANBAN_NO,
        LOCATION_GROUP_CD,
        PALLETIZE_CD,
        DOCK_CD,
        DG_FLAG,
        SYNC_DATE,
        MAINTAIN_STS,
        SEND_TO_IFAST_FLAG,
        SEND_TO_IFAST_DT,
        SEND_TO_IPPCS_FLAG,
        SEND_TO_IPPCS_DT,
        SEND_TO_SPEX_FLAG,
        SEND_TO_SPEX_DT,
        CHANGED_BY,
        CHANGED_DT,
        LOCATION_NO_FULL,
        PCC_CD
    )
    VALUES (
        src.PART_NO,
        src.PART_NAME,
        src.COO,
        src.SUPPLIER_CD,
        src.SUPPLIER_PLANT_CD,
        src.SUB_SUPPLIER_CD,
        src.SUB_SUPPLIER_PLANT_CD,
        src.RE_EXPORT_CD,
        src.CAR_FAMILY_CD,
        src.VALID_FROM,
        src.VALID_TO,
        src.PCK_TYPE,
        src.KANBAN_QTY,
        src.KANBAN_NO,
        src.LOCATION_GROUP_CD,
        src.PALLETIZE_CD,
        src.DOCK_CD,
        src.DG_FLAG,
        src.SYNC_DATE,
        src.MAINTAIN_STS,
        src.SEND_TO_IFAST_FLAG,
        src.SEND_TO_IFAST_DT,
        src.SEND_TO_IPPCS_FLAG,
        src.SEND_TO_IPPCS_DT,
        src.SEND_TO_SPEX_FLAG,
        src.SEND_TO_SPEX_DT,
        src.CHANGED_BY,
        src.CHANGED_DT,
        src.LOCATION_NO_FULL,
        src.PCC_CD
    );