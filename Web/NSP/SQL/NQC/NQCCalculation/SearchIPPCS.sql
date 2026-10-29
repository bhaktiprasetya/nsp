SELECT * FROM
(
    SELECT 
        ROW_NUMBER() OVER(ORDER BY PART_NO) SEQ_NO, *
    FROM (
        SELECT *,
            CONCAT(SUPPLIER_CD, '-', S_PLANT_CD) SUPPLIER,
            FORMAT([CREATED_DT], 'yyyy-MM-dd HH:mm:ss') [CREATED_DT_STR], 
            FORMAT([CHANGED_DT], 'yyyy-MM-dd HH:mm:ss') [CHANGED_DT_STR]
        FROM TB_R_NCS A WITH (NOLOCK)
        WHERE (ISNULL(@PACK_MONTH, '') = '' OR A.PACK_MONTH = @PACK_MONTH)
	        AND (ISNULL(@SUPPLIER,'') = '' OR CONCAT(A.SUPPLIER_CD,'-',A.S_PLANT_CD) = @SUPPLIER)
            AND (ISNULL(@COMP_CD, '') = '' OR A.COMP_CD = @COMP_CD)
            AND (ISNULL(@DOCK_CD, '') = '' OR A.DOCK_CD = @DOCK_CD)
            AND (ISNULL(@PART_NO, '') = '' OR A.PART_NO = @PART_NO)
    ) X
) DATA
WHERE SEQ_NO BETWEEN @RowStart AND @RowEnd
ORDER BY SEQ_NO ASC;