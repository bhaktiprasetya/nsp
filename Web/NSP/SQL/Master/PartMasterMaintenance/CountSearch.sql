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
		A.PCC_CD,
        A.LOCATION_NO_FULL,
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
        AND (ISNULL(@START_SYNC_DT, '') = '' OR CAST(A.SYNC_DATE AS DATE) >= CAST(@START_SYNC_DT AS DATE) AND CAST(A.SYNC_DATE AS DATE) <= CAST(@END_SYNC_DT AS DATE))
        AND (ISNULL(@CHANGED_DT_FR, '') = '' OR CAST(A.CHANGED_DT AS DATE) >= CAST(@CHANGED_DT_FR AS DATE) AND CAST(A.CHANGED_DT AS DATE) <= CAST(@CHANGED_DT_TO AS DATE))
        AND
        -- Filter for SEND DATE conditions
        (
            (
                (ISNULL(@START_SEND_TO_IFAST_DT, '') != '' AND ISNULL(@END_SEND_TO_IFAST_DT, '') != '')
                AND (CAST(A.SEND_TO_IFAST_DT AS DATE) >= CAST(@START_SEND_TO_IFAST_DT AS DATE) AND CAST(A.SEND_TO_IFAST_DT AS DATE) <= CAST(@END_SEND_TO_IFAST_DT AS DATE))
            )
            OR (
                (ISNULL(@START_SEND_TO_IPPCS_DT, '') != '' AND ISNULL(@END_SEND_TO_IPPCS_DT, '') != '')
                AND (CAST(A.SEND_TO_IPPCS_DT AS DATE) >= CAST(@START_SEND_TO_IPPCS_DT AS DATE) AND CAST(A.SEND_TO_IPPCS_DT AS DATE) <= CAST(@END_SEND_TO_IPPCS_DT AS DATE))
            )
            OR (
                (ISNULL(@START_SEND_TO_SPEX_DT, '') != '' AND ISNULL(@END_SEND_TO_SPEX_DT, '') != '')
                AND (CAST(A.SEND_TO_SPEX_DT AS DATE) >= CAST(@START_SEND_TO_SPEX_DT AS DATE) AND CAST(A.SEND_TO_SPEX_DT AS DATE) <= CAST(@END_SEND_TO_SPEX_DT AS DATE))
            )
            OR (
                -- Ensure SEND DATE is not used if none of the above conditions are met
                ISNULL(@START_SEND_TO_IFAST_DT, '') = '' AND ISNULL(@END_SEND_TO_IFAST_DT, '') = ''
                AND ISNULL(@START_SEND_TO_IPPCS_DT, '') = '' AND ISNULL(@END_SEND_TO_IPPCS_DT, '') = ''
                AND ISNULL(@START_SEND_TO_SPEX_DT, '') = '' AND ISNULL(@END_SEND_TO_SPEX_DT, '') = ''
            )
        )
        AND (ISNULL(@PART_NAME,'') = '' OR A.PART_NAME LIKE '%'+@PART_NAME+'%')
        AND (ISNULL(@PART_NO,'') = '' OR A.PART_NO LIKE '%'+@PART_NO+'%')
        AND (ISNULL(@LOCATION_GRP_CD,'') = '' OR A.LOCATION_NO_FULL LIKE '%'+@LOCATION_GRP_CD+'%')
        AND (ISNULL(@CHANGED_BY,'') = '' OR A.CHANGED_BY LIKE '%'+@CHANGED_BY+'%')
        AND (ISNULL(@GT_SUPPLIER_CD, '') = '' OR B.GT_SUPPLIER_CD = @GT_SUPPLIER_CD)
        AND (ISNULL(@GT_SUPPLIER_PLANT_CD, '') = '' OR B.GT_SUPPLIER_PLANT_CD = @GT_SUPPLIER_PLANT_CD)
        AND (ISNULL(@SUPPLIER_CD, '') = '' OR A.SUPPLIER_CD = @SUPPLIER_CD)
        AND (ISNULL(@PALLETIZE_CD, '') = '' OR A.PALLETIZE_CD = @PALLETIZE_CD)
        AND (ISNULL(@PCC_CD, '') = '' OR A.PCC_CD = @PCC_CD)
        AND (ISNULL(@MAINTAIN_STS, '') = '' OR A.MAINTAIN_STS = @MAINTAIN_STS OR 
            (@MAINTAIN_STS = 'N' AND (A.MAINTAIN_STS = '0' OR A.MAINTAIN_STS = 'N' OR A.MAINTAIN_STS IS NULL OR A.MAINTAIN_STS = ''))
            OR (@MAINTAIN_STS = 'Y' AND A.MAINTAIN_STS = 'Y'))
        AND (ISNULL(@SUPPLIER_PLANT_CD, '') = '' OR A.SUPPLIER_PLANT_CD = @SUPPLIER_PLANT_CD)
        AND (
            (ISNULL(@VALID_DT_FROM, '') != '' AND ISNULL(@VALID_DT_TO, '') = '' AND CAST(A.VALID_FROM AS DATE) = CAST(@VALID_DT_FROM AS DATE))
        OR (ISNULL(@VALID_DT_FROM, '') = '' AND ISNULL(@VALID_DT_TO, '') != '' AND CAST(A.VALID_TO AS DATE) = CAST(@VALID_DT_TO AS DATE))
        OR (ISNULL(@VALID_DT_FROM, '') != '' AND ISNULL(@VALID_DT_TO, '') != '' AND CAST(A.VALID_FROM AS DATE) >= CAST(@VALID_DT_FROM AS DATE) AND CAST(A.VALID_TO AS DATE) <= CAST(@VALID_DT_TO AS DATE))
        OR (ISNULL(@VALID_DT_FROM, '') = '' AND ISNULL(@VALID_DT_TO, '') = '' AND 1=1)
        )
        -- Filter for VALID date range: show records that are valid within the specified period
        --AND (
        --    CASE
        --        -- Case when both params are null/empty
        --        WHEN ISNULL(@VALID_DT_FROM, '') = '' AND ISNULL(@VALID_DT_TO, '') = '' THEN 1
        --        -- Case when valid_to is null (only FROM param provided)
        --        WHEN ISNULL(@VALID_DT_FROM, '') != '' AND ISNULL(@VALID_DT_TO, '') = '' THEN
        --            CASE WHEN CAST(A.VALID_FROM AS DATE) >= CAST(@VALID_DT_FROM AS DATE) AND CAST(A.VALID_TO AS DATE) <= '2099-12-31' THEN 1 ELSE 0 END
        --        -- Case when valid_from is null (only TO param provided)
        --        WHEN ISNULL(@VALID_DT_FROM, '') = '' AND ISNULL(@VALID_DT_TO, '') != '' THEN
        --            CASE WHEN CAST(A.VALID_TO AS DATE) <= CAST(@VALID_DT_TO AS DATE) AND CAST(A.VALID_FROM AS DATE) >= '1999-01-07' THEN 1 ELSE 0 END
        --        -- Case when both params are provided
        --        WHEN ISNULL(@VALID_DT_FROM, '') != '' AND ISNULL(@VALID_DT_TO, '') != '' THEN
        --            CASE WHEN CAST(A.VALID_TO AS DATE) <= CAST(@VALID_DT_TO AS DATE) AND CAST(A.VALID_FROM AS DATE) >= CAST(@VALID_DT_FROM AS DATE) THEN 1 ELSE 0 END
        --        ELSE 0
        --    END = 1
        --)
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
            AND (ISNULL(@LOCATION_GRP_CD,'') = '' OR A.LOCATION_NO_FULL LIKE '%'+@LOCATION_GRP_CD+'%')
            AND (ISNULL(@PART_NO,'') = '' OR A.PART_NO LIKE '%'+@PART_NO+'%')
            AND (ISNULL(@CHANGED_BY,'') = '' OR A.CHANGED_BY LIKE '%'+@CHANGED_BY+'%')
            AND (ISNULL(@PART_NAME,'') = '' OR A.PART_NAME LIKE '%'+@PART_NAME+'%')
            AND (ISNULL(@MAINTAIN_STS, '') = '' OR A.MAINTAIN_STS = @MAINTAIN_STS OR 
                (@MAINTAIN_STS = 'N' AND (A.MAINTAIN_STS = '0' OR A.MAINTAIN_STS = 'N' OR A.MAINTAIN_STS IS NULL OR A.MAINTAIN_STS = ''))
                OR (@MAINTAIN_STS = 'Y' AND A.MAINTAIN_STS = 'Y'))
            AND (ISNULL(@CHANGED_DT_FR, '') = '' OR CAST(A.CHANGED_DT AS DATE) >= CAST(@CHANGED_DT_FR AS DATE))
            AND (ISNULL(@CHANGED_DT_TO, '') = '' OR CAST(A.CHANGED_DT AS DATE) <= CAST(@CHANGED_DT_TO AS DATE))
            -- Filter for VALID date range: show records that are valid within the specified period
            --AND (ISNULL(@VALID_DT_FROM, '') = '' OR CAST(A.VALID_FROM AS DATE) >= CAST(@VALID_DT_FROM AS DATE))
            --AND (ISNULL(@VALID_DT_TO, '') = '' OR CAST(A.VALID_TO AS DATE) <= CAST(@VALID_DT_TO AS DATE))
            AND (
                (ISNULL(@VALID_DT_FROM, '') != '' AND ISNULL(@VALID_DT_TO, '') = '' AND CAST(A.VALID_FROM AS DATE) = CAST(@VALID_DT_FROM AS DATE))
            OR (ISNULL(@VALID_DT_FROM, '') = '' AND ISNULL(@VALID_DT_TO, '') != '' AND CAST(A.VALID_TO AS DATE) = CAST(@VALID_DT_TO AS DATE))
            OR (ISNULL(@VALID_DT_FROM, '') != '' AND ISNULL(@VALID_DT_TO, '') != '' AND CAST(A.VALID_FROM AS DATE) >= CAST(@VALID_DT_FROM AS DATE) AND CAST(A.VALID_TO AS DATE) <= CAST(@VALID_DT_TO AS DATE))
            OR (ISNULL(@VALID_DT_FROM, '') = '' AND ISNULL(@VALID_DT_TO, '') = '' AND 1=1)
            )
            --AND (
            --    CASE
            --        -- Case when both params are null/empty
            --        WHEN ISNULL(@VALID_DT_FROM, '') = '' AND ISNULL(@VALID_DT_TO, '') = '' THEN 1
            --        -- Case when valid_to is null (only FROM param provided)
            --        WHEN ISNULL(@VALID_DT_FROM, '') != '' AND ISNULL(@VALID_DT_TO, '') = '' THEN
            --            CASE WHEN CAST(A.VALID_FROM AS DATE) >= CAST(@VALID_DT_FROM AS DATE) AND CAST(A.VALID_TO AS DATE) <= '2099-12-31' THEN 1 ELSE 0 END
            --        -- Case when valid_from is null (only TO param provided)
            --        WHEN ISNULL(@VALID_DT_FROM, '') = '' AND ISNULL(@VALID_DT_TO, '') != '' THEN
            --            CASE WHEN CAST(A.VALID_TO AS DATE) <= CAST(@VALID_DT_TO AS DATE) AND CAST(A.VALID_FROM AS DATE) >= '1999-01-07' THEN 1 ELSE 0 END
            --        -- Case when both params are provided
            --        WHEN ISNULL(@VALID_DT_FROM, '') != '' AND ISNULL(@VALID_DT_TO, '') != '' THEN
            --            CASE WHEN CAST(A.VALID_TO AS DATE) <= CAST(@VALID_DT_TO AS DATE) AND CAST(A.VALID_FROM AS DATE) >= CAST(@VALID_DT_FROM AS DATE) THEN 1 ELSE 0 END
            --        ELSE 0
            --    END = 1
            --)
            AND
            --Filter for SEND DATE conditions
            (
                (
                    (ISNULL(@START_SEND_TO_IFAST_DT, '') != '' AND ISNULL(@END_SEND_TO_IFAST_DT, '') != '')
                    AND (CAST(A.SEND_TO_IFAST_DT AS DATE) >= CAST(@START_SEND_TO_IFAST_DT AS DATE) AND CAST(A.SEND_TO_IFAST_DT AS DATE) <= CAST(@END_SEND_TO_IFAST_DT AS DATE))
                )
                OR (
                    (ISNULL(@START_SEND_TO_IPPCS_DT, '') != '' AND ISNULL(@END_SEND_TO_IPPCS_DT, '') != '')
                    AND (CAST(A.SEND_TO_IPPCS_DT AS DATE) >= CAST(@START_SEND_TO_IPPCS_DT AS DATE) AND CAST(A.SEND_TO_IPPCS_DT AS DATE) <= CAST(@END_SEND_TO_IPPCS_DT AS DATE))
                )
                OR (
                    (ISNULL(@START_SEND_TO_SPEX_DT, '') != '' AND ISNULL(@END_SEND_TO_SPEX_DT, '') != '')
                    AND (CAST(A.SEND_TO_SPEX_DT AS DATE) >= CAST(@START_SEND_TO_SPEX_DT AS DATE) AND CAST(A.SEND_TO_SPEX_DT AS DATE) <= CAST(@END_SEND_TO_SPEX_DT AS DATE))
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