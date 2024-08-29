IF OBJECT_ID('TempDb..#TEMP') IS NOT NULL    
DROP TABLE #TEMP    

 CREATE TABLE #TEMP(     
                        PART_NO VARCHAR(50),
                        SUPPLIER_CD VARCHAR(50),
						DOCK_CD VARCHAR(50),
                        )  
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
INSERT INTO #TEMP (PART_NO,SUPPLIER_CD, DOCK_CD)
SELECT
    MAX(CASE WHEN rn = 1 THEN DataValue END) AS PART_NO,
    MAX(CASE WHEN rn = 2 THEN DataValue END) AS SUPPLIER_CD,
    MAX(CASE WHEN rn = 3 THEN DataValue END) AS DOCK_CD
FROM SplitCTE
GROUP BY ID;


DELETE A
FROM TB_T_PART_MASTER A
JOIN TB_M_SUPPLIER B
        ON A.SUPPLIER_CD = B.SUPPLIER_CD
        AND A.SUPPLIER_PLANT_CD = B.SUPPLIER_PLANT_CD
		INNER JOIN (select distinct PART_NO, SUPPLIER_CD, DOCK_CD FROM #TEMP) T 
		  ON A.PART_NO = T.PART_NO
            AND A.SUPPLIER_CD = LEFT(T.SUPPLIER_CD,4)
            AND A.SUPPLIER_PLANT_CD = RIGHT(T.SUPPLIER_CD,1)
            AND A.DOCK_CD = T.DOCK_CD