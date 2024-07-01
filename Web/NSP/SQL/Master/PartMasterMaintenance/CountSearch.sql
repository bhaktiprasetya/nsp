--DELETE FROM TB_T_PART_UPLOAD
--WHERE DATA_STATUS != 'U'

--INSERT INTO TB_T_PART_UPLOAD
--SELECT * FROM TB_M_PART_MASTER

SELECT count(*)
   FROM TB_M_PART_MASTER A
       JOIN TB_M_SUPPLIER B
		  ON A.SUPPLIER_CD						= B.SUPPLIER_CD
	     AND A.SUPPLIER_PLANT_CD				= B.SUPPLIER_PLANT_CD
		 AND ISNULL(A.SUB_SUPPLIER_CD,'')		= ISNULL(B.SUB_SUPPLIER_CD,'')
		 AND ISNULL(A.SUB_SUPPLIER_PLANT_CD,'')	= ISNULL(B.SUB_SUPPLIER_PLANT_CD,'')

WHERE 
        -- Filter for SYNC_DATE
        (ISNULL(@START_SYNC_DT, '') = '' OR A.SYNC_DATE BETWEEN @START_SYNC_DT AND @END_SYNC_DT)
        AND (ISNULL(@CHANGED_DT_FR, '') = '' OR A.CHANGED_DT >= @CHANGED_DT_FR)
        AND (ISNULL(@CHANGED_DT_TO, '') = '' OR A.CHANGED_DT < DATEADD(DAY, 1, @CHANGED_DT_TO))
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
        AND A.PART_NAME LIKE @PART_NAME
        AND A.PART_NO LIKE @PART_NO
        AND A.LOCATION_GROUP_CD LIKE @LOCATION_GRP_CD
        AND (A.CHANGED_BY LIKE @CHANGED_BY OR A.CHANGED_BY = @CHANGED_BY)
        AND (ISNULL(@GT_SUPPLIER_CD, '') = '' OR B.GT_SUPPLIER_CD = @GT_SUPPLIER_CD)
        AND (ISNULL(@GT_SUPPLIER_PLANT_CD, '') = '' OR B.GT_SUPPLIER_PLANT_CD = @GT_SUPPLIER_PLANT_CD)
        AND (ISNULL(@SUPPLIER_CD, '') = '' OR A.SUPPLIER_CD = @SUPPLIER_CD)
        AND (ISNULL(@PALLETIZE_CD, '') = '' OR A.PALLETIZE_CD = @PALLETIZE_CD)
        AND (ISNULL(@MAINTAIN_STS, '') = '' OR A.MAINTAIN_STS = @MAINTAIN_STS)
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
            AND A.LOCATION_GROUP_CD LIKE @LOCATION_GRP_CD
            AND A.PART_NO LIKE @PART_NO
            AND (A.CHANGED_BY LIKE @CHANGED_BY OR A.CHANGED_BY = @CHANGED_BY)
            AND (ISNULL(@MAINTAIN_STS, '') = '' OR A.MAINTAIN_STS = @MAINTAIN_STS)
            AND A.PART_NAME LIKE @PART_NAME
            AND (ISNULL(@CHANGED_DT_FR, '') = '' OR A.CHANGED_DT >= @CHANGED_DT_FR)
            AND (ISNULL(@CHANGED_DT_TO, '') = '' OR A.CHANGED_DT < DATEADD(DAY, 1, @CHANGED_DT_TO))
            AND (ISNULL(@VALID_DT_FROM, '') = '' OR A.VALID_FROM >= @VALID_DT_FROM)
            AND (ISNULL(@VALID_DT_FROM, '') = '' OR A.VALID_FROM < DATEADD(DAY, 1, @VALID_DT_FROM))
            AND (ISNULL(@VALID_DT_TO, '') = '' OR A.VALID_TO >= @VALID_DT_TO)
            AND (ISNULL(@VALID_DT_TO, '') = '' OR A.VALID_TO < DATEADD(DAY, 1, @VALID_DT_TO))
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
        )