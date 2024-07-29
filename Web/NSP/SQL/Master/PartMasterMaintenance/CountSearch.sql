--DELETE FROM TB_T_PART_UPLOAD
--WHERE DATA_STATUS != 'U'

--INSERT INTO TB_T_PART_UPLOAD
--SELECT * FROM TB_M_PART_MASTER

--SELECT count(*)
--   FROM TB_M_PART_MASTER A
--       JOIN TB_M_SUPPLIER B
--		  ON A.SUPPLIER_CD						= B.SUPPLIER_CD
--	     AND A.SUPPLIER_PLANT_CD				= B.SUPPLIER_PLANT_CD
--		 AND ISNULL(A.SUB_SUPPLIER_CD,'')		= ISNULL(B.SUB_SUPPLIER_CD,'')
--		 AND ISNULL(A.SUB_SUPPLIER_PLANT_CD,'')	= ISNULL(B.SUB_SUPPLIER_PLANT_CD,'')


select count(1) from 
(
	 SELECT 
        ROW_NUMBER() OVER(ORDER BY A.PART_NO) AS seq_no, 
        A.PART_NO,
        A.PART_NAME,
        A.COO,
        CONCAT(A.SUPPLIER_CD, '-', A.SUPPLIER_PLANT_CD) AS SUPPLIER_CD,
        A.SUPPLIER_PLANT_CD,
        A.SUB_SUPPLIER_PLANT_CD,
        CONCAT(B.GT_SUPPLIER_CD, '-', B.GT_SUPPLIER_PLANT_CD) AS GT_SUPPLIER_CD,
        CONCAT(A.SUB_SUPPLIER_CD, '-', A.SUB_SUPPLIER_PLANT_CD) AS SUB_SUPPLIER_CD,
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
        A.CHANGED_DT
    FROM 
        TB_M_PART_MASTER A
        JOIN TB_M_SUPPLIER B ON A.SUPPLIER_CD = B.SUPPLIER_CD
                              AND A.SUPPLIER_PLANT_CD = B.SUPPLIER_PLANT_CD
                              AND ISNULL(A.SUB_SUPPLIER_CD, '') = ISNULL(B.SUB_SUPPLIER_CD, '')
                              AND ISNULL(A.SUB_SUPPLIER_PLANT_CD, '') = ISNULL(B.SUB_SUPPLIER_PLANT_CD, '')
    WHERE 1=1 
	--and a.PART_NO = '13041BZ010' 
        -- Filter for SYNC_DATE
        AND (ISNULL(@START_SYNC_DT, '') = '' OR A.SYNC_DATE >= @START_SYNC_DT  AND  A.SYNC_DATE< DATEADD(DAY,1, @END_SYNC_DT))
	AND (ISNULL(@CHANGED_DT_FR, '') = '' OR A.CHANGED_DT >= @CHANGED_DT_FR AND A.CHANGED_DT < DATEADD(DAY, 1, @CHANGED_DT_TO))
        AND
        -- Filter for SEND DATE conditions
        (
            (
                (ISNULL(@START_SEND_TO_IFAST_DT, '') != '' AND ISNULL(@END_SEND_TO_IFAST_DT, '') != '')
                AND (A.SEND_TO_IFAST_DT >= @START_SEND_TO_IFAST_DT AND A.SEND_TO_IFAST_DT < DATEADD(DAY, 1, @END_SEND_TO_IFAST_DT))
            )
            OR (
                (ISNULL(@START_SEND_TO_IPPCS_DT, '') != '' AND ISNULL(@END_SEND_TO_IPPCS_DT, '') != '')
                AND (A.SEND_TO_IPPCS_DT >= @START_SEND_TO_IPPCS_DT AND A.SEND_TO_IPPCS_DT < DATEADD(DAY, 1, @END_SEND_TO_IPPCS_DT))
            )
            OR (
                (ISNULL(@START_SEND_TO_SPEX_DT, '') != '' AND ISNULL(@END_SEND_TO_SPEX_DT, '') != '')
                AND (A.SEND_TO_SPEX_DT >= @START_SEND_TO_SPEX_DT AND A.SEND_TO_SPEX_DT < DATEADD(DAY, 1, @END_SEND_TO_SPEX_DT))
            )
            OR (
                -- Ensure SEND DATE is not used if none of the above conditions are met
                ISNULL(@START_SEND_TO_IFAST_DT, '') = '' AND ISNULL(@END_SEND_TO_IFAST_DT, '') = ''
                AND ISNULL(@START_SEND_TO_IPPCS_DT, '') = '' AND ISNULL(@END_SEND_TO_IPPCS_DT, '') = ''
                AND ISNULL(@START_SEND_TO_SPEX_DT, '') = '' AND ISNULL(@END_SEND_TO_SPEX_DT, '') = ''
            )
        )
        AND (ISNULL(@PART_NAME,'') = '' OR A.PART_NAME LIKE  '%'+@PART_NAME+'%')
        AND (ISNULL(@PART_NO,'') = '' OR A.PART_NO LIKE '%'+@PART_NO+'%')
        AND (ISNULL(@LOCATION_GRP_CD,'') = ''OR A.LOCATION_GROUP_CD LIKE '%'+@LOCATION_GRP_CD+'%')
        AND (ISNULL(@CHANGED_BY,'') = '' OR A.CHANGED_BY LIKE '%'+@CHANGED_BY+'%')
        AND (ISNULL(@GT_SUPPLIER_CD, '') = '' OR B.GT_SUPPLIER_CD = @GT_SUPPLIER_CD)
        AND (ISNULL(@GT_SUPPLIER_PLANT_CD, '') = '' OR B.GT_SUPPLIER_PLANT_CD = @GT_SUPPLIER_PLANT_CD)
        AND (ISNULL(@SUPPLIER_CD, '') = '' OR A.SUPPLIER_CD = @SUPPLIER_CD)
        AND (ISNULL(@PALLETIZE_CD, '') = '' OR A.PALLETIZE_CD = @PALLETIZE_CD)
        AND (ISNULL(@MAINTAIN_STS, '') = '' OR A.MAINTAIN_STS = @MAINTAIN_STS OR 
        (@MAINTAIN_STS = 'N' AND (A.MAINTAIN_STS = '0' OR A.MAINTAIN_STS = 'N' OR A.MAINTAIN_STS IS NULL OR A.MAINTAIN_STS = ''))
        OR (@MAINTAIN_STS = 'Y' AND A.MAINTAIN_STS = 'Y'))
        AND (ISNULL(@SUPPLIER_PLANT_CD, '') = '' OR A.SUPPLIER_PLANT_CD = @SUPPLIER_PLANT_CD)
        AND (ISNULL(@VALID_DT_FROM, '') = '' OR A.VALID_FROM >= @VALID_DT_FROM)
        AND (ISNULL(@VALID_DT_FROM, '') = '' OR A.VALID_FROM < DATEADD(DAY, 1, @VALID_DT_FROM))
        AND (ISNULL(@VALID_DT_TO, '') = '' OR A.VALID_TO >= @VALID_DT_TO)
        AND (ISNULL(@VALID_DT_TO, '') = '' OR A.VALID_TO < DATEADD(DAY, 1, @VALID_DT_TO))
        AND (
            (ISNULL(@SUB_SUPPLIER_CD, '') = '' OR A.SUB_SUPPLIER_CD = @SUB_SUPPLIER_CD)
            AND (ISNULL(@SUB_SUPPLIER_PLANT_CD, '') = '' OR A.SUB_SUPPLIER_PLANT_CD = @SUB_SUPPLIER_PLANT_CD)
        )
        OR (
            @SUB_SUPPLIER_CD = '0000' AND @SUB_SUPPLIER_PLANT_CD = '0'
            AND (A.SUB_SUPPLIER_CD IS NULL OR A.SUB_SUPPLIER_CD = '')
            AND (A.SUB_SUPPLIER_PLANT_CD IS NULL OR A.SUB_SUPPLIER_PLANT_CD = '')
            AND (ISNULL(@GT_SUPPLIER_CD,'') = '' OR B.GT_SUPPLIER_CD = @GT_SUPPLIER_CD) 
            AND (ISNULL(@GT_SUPPLIER_PLANT_CD,'') = '' OR B.GT_SUPPLIER_PLANT_CD = @GT_SUPPLIER_PLANT_CD) 
            AND (ISNULL(@SUPPLIER_CD, '') = '' OR A.SUPPLIER_CD = @SUPPLIER_CD)
            AND (ISNULL(@SUPPLIER_PLANT_CD, '') = '' OR A.SUPPLIER_PLANT_CD = @SUPPLIER_PLANT_CD)
            AND (ISNULL(@PALLETIZE_CD, '') = '' OR A.PALLETIZE_CD = @PALLETIZE_CD)
             AND (ISNULL(@LOCATION_GRP_CD,'') = ''OR A.LOCATION_GROUP_CD LIKE '%'+@LOCATION_GRP_CD+'%')
			 AND (ISNULL(@PART_NO,'') = '' OR A.PART_NO LIKE '%'+@PART_NO+'%')
			 AND (ISNULL(@CHANGED_BY,'') = '' OR A.CHANGED_BY LIKE '%'+@CHANGED_BY+'%')
			  AND (ISNULL(@PART_NAME,'') = '' OR A.PART_NAME LIKE  '%'+@PART_NAME+'%')
            AND (ISNULL(@MAINTAIN_STS, '') = '' OR A.MAINTAIN_STS = @MAINTAIN_STS OR 
            (@MAINTAIN_STS = 'N' AND (A.MAINTAIN_STS = '0' OR A.MAINTAIN_STS = 'N' OR A.MAINTAIN_STS IS NULL OR A.MAINTAIN_STS = ''))
            OR (@MAINTAIN_STS = 'Y' AND A.MAINTAIN_STS = 'Y'))
            AND (ISNULL(@CHANGED_DT_FR, '') = '' OR A.CHANGED_DT >= @CHANGED_DT_FR)
            AND (ISNULL(@CHANGED_DT_TO, '') = '' OR A.CHANGED_DT < DATEADD(DAY, 1, @CHANGED_DT_TO))
            AND (ISNULL(@VALID_DT_FROM, '') = '' OR A.VALID_FROM >= @VALID_DT_FROM)
            AND (ISNULL(@VALID_DT_FROM, '') = '' OR A.VALID_FROM < DATEADD(DAY, 1, @VALID_DT_FROM))
            AND (ISNULL(@VALID_DT_TO, '') = '' OR A.VALID_TO >= @VALID_DT_TO)
            AND (ISNULL(@VALID_DT_TO, '') = '' OR A.VALID_TO < DATEADD(DAY, 1, @VALID_DT_TO))
            AND
             --Filter for SEND DATE conditions
            (
                (
                    (ISNULL(@START_SEND_TO_IFAST_DT, '') != '' AND ISNULL(@END_SEND_TO_IFAST_DT, '') != '')
                    AND (A.SEND_TO_IFAST_DT >= @START_SEND_TO_IFAST_DT AND A.SEND_TO_IFAST_DT < DATEADD(DAY, 1, @END_SEND_TO_IFAST_DT))
                )
                OR (
                    (ISNULL(@START_SEND_TO_IPPCS_DT, '') != '' AND ISNULL(@END_SEND_TO_IPPCS_DT, '') != '')
                    AND (A.SEND_TO_IPPCS_DT >= @START_SEND_TO_IPPCS_DT AND A.SEND_TO_IPPCS_DT < DATEADD(DAY, 1, @END_SEND_TO_IPPCS_DT))
                )
                OR (
                    (ISNULL(@START_SEND_TO_SPEX_DT, '') != '' AND ISNULL(@END_SEND_TO_SPEX_DT, '') != '')
                    AND (A.SEND_TO_SPEX_DT >= @START_SEND_TO_SPEX_DT AND A.SEND_TO_SPEX_DT < DATEADD(DAY, 1, @END_SEND_TO_SPEX_DT))
                )
                OR (
                    -- Ensure SEND DATE is not used if none of the above conditions are met
                    ISNULL(@START_SEND_TO_IFAST_DT, '') = '' AND ISNULL(@END_SEND_TO_IFAST_DT, '') = ''
                    AND ISNULL(@START_SEND_TO_IPPCS_DT, '') = '' AND ISNULL(@END_SEND_TO_IPPCS_DT, '') = ''
                    AND ISNULL(@START_SEND_TO_SPEX_DT, '') = '' AND ISNULL(@END_SEND_TO_SPEX_DT, '') = ''
                )
            )
        )
) A
