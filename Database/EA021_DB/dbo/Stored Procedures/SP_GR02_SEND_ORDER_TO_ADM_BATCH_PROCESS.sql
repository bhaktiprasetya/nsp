

CREATE PROCEDURE [dbo].[SP_GR02_SEND_ORDER_TO_ADM_BATCH_PROCESS]
	@ri_n_process_id		bigint
	--@ri_v_function_id		varchar(10),
	--@ri_v_module_id			varchar(10),
	--@ri_v_user_id			varchar(20)
	--@ri_n_is_empty			int OUTPUT,
	--@ri_n_err				int OUTPUT

AS
BEGIN
	--IF OBJECT_ID('tempdb..#temp') IS NOT NULL
	--	DROP TABLE #temp

	IF OBJECT_ID('tempdb..#temp_loop') IS NOT NULL
		DROP TABLE #temp_loop

	DECLARE
		@l_v_sql_queries		varchar(max) = '',
		@l_v_file_name			varchar(MAX) = '',
		@l_v_substr_file_name	varchar(MAX) = '',
		@l_v_log_position		varchar(max) = 'SendGRtoADM.GenerateData',
		@l_v_interface_name		varchar(100) = 'ADM_GOOD_RECEIPT', 
		@l_v_file_id			varchar(100) = 'F4FSUU01',
		@l_v_supp_cd			varchar(max),
		@l_v_file_date			varchar(max),
		@l_n_row_count			int = 0,
		@l_n_process_status		tinyint = 0,
		@l_v_log_mesg			varchar(max),
		@l_v_log_type			varchar(max),
		@l_n_max_loop			int = 0,
		@l_n_index_loop			int = 1,
		@l_v_rcv_no				varchar(10),
		@l_v_po_tam				varchar(16),
		@l_v_supplier_tam		varchar(6),
		@l_v_part_no			varchar(12),
		@l_v_bining_dt			varchar(100),
		@l_n_bining_qty			int,
		@l_n_error_loop			int = 0,
		@l_n_send_record		int = 0,
		@l_n_po_adm_success		int = 0,
		@ri_n_err				int = 0,
		@ri_n_is_empty			int = 0,
		@ri_v_function_id		varchar(10) = 'GR01' ,
		@ri_v_module_id			varchar(10) = 'GR',
		@ri_v_user_id			varchar(20) = 'SYSTEM'
	BEGIN TRY
		PRINT 'TB_T_ORDER_TO_ADM_INTERFACE'
		DELETE FROM TB_T_ORDER_TO_ADM_INTERFACE WHERE FUNCTION_ID = @ri_v_function_id
		PRINT 'GET SUPPLIER BY TB_M_SYSTEM'
		SELECT @l_v_supp_cd = SYSTEM_VALUE FROM TB_M_SYSTEM WHERE SYSTEM_TYPE = 'SEND_GR_TO_ADM' AND SYSTEM_CD = 'SUPPLIER_CD'


		/*
			CUSTOM BEDA DENGAN SPEX BY JODI
		*/
	DROP TABLE IF EXISTS ##TB_T_ORDER_TO_ADM;

	PRINT 'INSERT INTO ##TB_T_ORDER_TO_ADM'

	SELECT

		PROCESS_ID = @ri_n_process_id
		,INVOICE_NO = ''
		,CASE_NO = P.MANIFEST_ITEM
		,PO_TAM = M.MANIFEST_NO
		,PO_TMMIN =M.SUB_MANIFEST_NO
		,SUPPLIER_TAM = m.SUPPLIER_CD
		,SUPPLIER_TMMIN = ''
		,P.PART_NO
		,MATERIAL_DESC = ''
		,UNLOADING_DT = P.DELIVERY_DT_ACTUAL
		,BINING_DT = NULL
		,UNLOADING_QTY = P.DELIVERY_QTY_ACTUAL
		,BINING_QTY = 0
		,[YEAR] = YEAR(p.DELIVERY_DT_ACTUAL)
		,[MONTH] = MONTH(p.DELIVERY_DT_ACTUAL)
		,[DAY] = DAY(p.DELIVERY_DT_ACTUAL)
		,S.SYSTEM_VALUE
		,@ri_v_user_id CREATED_BY
		,GETDATE() CREATED_DT
		,NULL CHANGED_BY
		,NULL CHANGED_DT
		,NULL VALIDATION_STS
		,'N' SEND_ADM_STS
		INTO ##TB_T_ORDER_TO_ADM
		FROM TB_R_DAILY_ORDER_MANIFEST M
		INNER JOIN TB_R_DAILY_ORDER_PART P
			ON M.[STATUS] = 2 
			AND (M.SEND_GR_ADM_FLAG = 'N' or M.SEND_GR_ADM_FLAG = '' or M.SEND_GR_ADM_FLAG is null)  
			AND M.SEND_GR_ADM_DT IS NULL 
			AND M.PO_NO = P.PO_NO
			AND M.MANIFEST_NO = P.MANIFEST_NO
			AND M.SUB_MANIFEST_NO = P.SUB_MANIFEST_NO
		JOIN TB_M_SYSTEM S ON S.SYSTEM_CD = MONTH(P.DELIVERY_DT_ACTUAL) AND SYSTEM_TYPE = 'CONVERT_MONTH'
		WHERE M.SUPPLIER_CD IN (SELECT splitdata FROM dbo.Fn_Common_SplitString(@l_v_supp_cd, ';'))

		PRINT 'CHECK SEQUENCE TB_M_RECEIVENO'

		INSERT INTO TB_M_RECEIVENO ([YEAR], [MONTH], [DAY])
		SELECT DISTINCT S.[YEAR], S.[MONTH], S.[DAY]
		FROM ##TB_T_ORDER_TO_ADM S
		LEFT JOIN TB_M_RECEIVENO d ON s.YEAR = d.[YEAR] AND s.[MONTH] = d.[MONTH] AND s.[DAY] = d.[DAY]  
		WHERE D.[YEAR] is null and d.[MONTH] is null and d.[DAY] is null

		DROP TABLE IF EXISTS ##TB_T_ORDER_TO_ADM_SEQ;

		PRINT 'MAPPING SEQUENCE';
		WITH RCV_CTE ([YEAR], [MONTH], [DAY], SEQ_NO)
		AS
		(
			SELECT [YEAR], [MONTH], [DAY] , MAX(COALESCE(SEQ_NO,1)) AS SEQ_NO FROM TB_M_RECEIVENO
			GROUP BY [YEAR], [MONTH], [DAY]
		)
		SELECT ROW_NUMBER() OVER (PARTITION BY s.[DAY] ORDER BY s.[YEAR]) + D.SEQ_NO AS LAST_SEQ,
		RCV_NO = CONCAT(RIGHT(CAST(DATEPART(YEAR, S.UNLOADING_DT) AS VARCHAR(4)), 2)
		,S.SYSTEM_VALUE
		,RIGHT('0' + CAST(DAY(S.UNLOADING_DT) AS VARCHAR(2)), 2)
		,RIGHT('0000' + CAST((ROW_NUMBER() OVER (PARTITION BY s.[DAY] ORDER BY s.[YEAR]) + D.SEQ_NO ) AS VARCHAR(5)),5)) -- 2 DIGIT Y + MONTH + DAY + SEQ_NO
		,s.* 
		INTO ##TB_T_ORDER_TO_ADM_SEQ 
		FROM ##TB_T_ORDER_TO_ADM S
		LEFT JOIN RCV_CTE d ON s.YEAR = d.[YEAR] AND s.[MONTH] = d.[MONTH] AND s.[DAY] = d.[DAY] ;

		SELECT @l_n_row_count = @@ROWCOUNT;
		PRINT 'UPDATE LAST SEQUENCE';
		WITH RCV_CTE_UPDATE ([YEAR], [MONTH], [DAY], LAST_SEQ)
		AS
		(
			SELECT [YEAR], [MONTH], [DAY] , MAX(CAST(RIGHT(RCV_NO, 5) AS INT)) LAST_SEQ FROM ##TB_T_ORDER_TO_ADM_SEQ
			GROUP BY [YEAR], [MONTH], [DAY]
		)
		UPDATE A
		SET SEQ_NO = B.LAST_SEQ
		FROM
		TB_M_RECEIVENO A
		JOIN RCV_CTE_UPDATE B ON A.YEAR = B.[YEAR] AND A.[MONTH] = B.[MONTH] AND A.[DAY] = B.[DAY]  

		--EXEC [Sp_Common_GetMessage] 'MSPXPR003INF', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_n_row_count
		--EXEC [Sp_Common_LogWriteDetail] @ri_n_process_id,@ri_v_user_id, 'INF', 'MSPXPR003INF' , @l_v_log_mesg, @ri_n_err OUTPUT;

		--DELETE FROM TB_S_GR_TO_ADM WHERE ISNULL(SEND_ADM_STS, '') = 'Y'
		--SELECT @l_n_row_count = @@ROWCOUNT

		--EXEC [Sp_Common_GetMessage] 'MSPXPR004INF', @l_v_log_mesg OUTPUT,@l_v_log_type OUTPUT ,@ri_n_err OUTPUT, @l_n_row_count
		--EXEC [Sp_Common_LogWriteDetail] @ri_n_process_id,@ri_v_user_id, 'INF', 'MSPXPR003INF' , @l_v_log_mesg, @ri_n_err OUTPUT;

		--MERGE TB_S_GR_TO_ADM AS b --DESTINATION
		--USING (SELECT DISTINCT 
		--			PO_TAM
		--		FROM #temp) AS a --SOURCE
		--ON (b.PO_TAM = a.PO_TAM)
		--WHEN MATCHED
		--	THEN DELETE;
		--SELECT @l_n_row_count = @@ROWCOUNT

		--EXEC [Sp_Common_GetMessage] 'MSPXPR005INF', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_n_row_count
		--EXEC [Sp_Common_LogWriteDetail] @ri_n_process_id,@ri_v_user_id, 'INF', 'MSPXPR003INF' , @l_v_log_mesg, @ri_n_err OUTPUT;
		
		DELETE FROM TB_S_GR_TO_ADM 
		PRINT 'INSERT TB_S_GR_TO_ADM'
		INSERT INTO TB_S_GR_TO_ADM (
			[RCV_NO]
           ,[INVOICE_NO]
           ,[CASE_NO]
           ,[PO_TAM]
           ,[PO_TMMIN]
           ,[SUPPLIER_TAM]
           ,[SUPPLIER_TMMIN]
           ,[PART_NO]
           ,[MATERIAL_DESC]
           ,[UNLOADING_DT]
           ,BINING_DT
           ,[UNLOADING_QTY]
           ,BINING_QTY
           ,[VALIDATION_STS]
           ,[SEND_ADM_STS]
           ,[CREATED_BY]
           ,[CREATED_DT]
           ,[CHANGED_BY]
           ,[CHANGED_DT]
           ,[PROCESS_ID]
		)
		SELECT
			[RCV_NO]
           ,[INVOICE_NO]
           ,[CASE_NO]
           ,[PO_TAM]
           ,[PO_TMMIN]
           ,[SUPPLIER_TAM]
           ,[SUPPLIER_TMMIN]
           ,[PART_NO]
           ,[MATERIAL_DESC]
           ,[UNLOADING_DT]
           ,BINING_DT
           ,[UNLOADING_QTY]
           ,BINING_QTY
           ,[VALIDATION_STS]
           ,[SEND_ADM_STS]
           ,[CREATED_BY]
           ,[CREATED_DT]
           ,[CHANGED_BY]
           ,[CHANGED_DT]
           ,@ri_n_process_id
		FROM ##TB_T_ORDER_TO_ADM_SEQ
		SELECT @l_n_row_count = @@ROWCOUNT

		--EXEC [Sp_Common_GetMessage] 'MSPXPR006INF', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_n_row_count
		--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR006INF', 'INF', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
		PRINT 'BEGIN LOOP'
		SELECT
			ROW_NUMBER() OVER(ORDER BY RCV_NO) [NO], 
			t.RCV_NO,
			t.PO_TAM,
			t.SUPPLIER_TAM,
			t.PART_NO,
			t.BINING_DT,
			t.BINING_QTY
		INTO #temp_loop
		FROM TB_S_GR_TO_ADM t
		
		SELECT @l_n_max_loop = MAX([NO]) FROM #temp_loop
		WHILE(@l_n_index_loop <= @l_n_max_loop)


		BEGIN
			SET @l_n_error_loop = 0
			SELECT 
				@l_v_rcv_no = RCV_NO,
				@l_v_po_tam = PO_TAM,
				@l_v_supplier_tam = SUPPLIER_TAM,
				@l_v_part_no = PART_NO,
				@l_v_bining_dt = BINING_DT,
				@l_n_bining_qty = BINING_QTY
			FROM #temp_loop
			WHERE [NO] = @l_n_index_loop

			IF(ISNULL(@l_v_rcv_no, '') = '')
			BEGIN
				--EXEC [Sp_Common_GetMessage] 'MSPXPR002ERR', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_v_po_tam, @l_v_part_no
				--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR002ERR', 'ERR', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
				SET @l_n_error_loop = @l_n_error_loop + 1
			END

			IF(ISNULL(@l_v_po_tam, '') = '')
			BEGIN
				--EXEC [Sp_Common_GetMessage] 'MSPXPR007ERR', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT
				--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR007ERR', 'ERR', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
				SET @l_n_error_loop = @l_n_error_loop + 1
			END

			IF(ISNULL(@l_v_supplier_tam, '') = '')
			BEGIN
				--EXEC [Sp_Common_GetMessage] 'MSPXPR003ERR', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_v_po_tam, @l_v_part_no
				--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR003ERR', 'ERR', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
				SET @l_n_error_loop = @l_n_error_loop + 1
			END

			IF(ISNULL(@l_v_part_no, '') = '')
			BEGIN
				--EXEC [Sp_Common_GetMessage] 'MSPXPR004ERR', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_v_po_tam
				--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR004ERR', 'ERR', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
				SET @l_n_error_loop = @l_n_error_loop + 1
			END

			IF(ISNULL(@l_v_bining_dt, '') = '')
			BEGIN
				--EXEC [Sp_Common_GetMessage] 'MSPXPR005ERR', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_v_po_tam, @l_v_part_no
				--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR005ERR', 'ERR', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
				SET @l_n_error_loop = @l_n_error_loop + 1
			END

			IF(ISNULL(@l_n_bining_qty, 0) = 0)
			BEGIN
				--EXEC [Sp_Common_GetMessage] 'MSPXPR006ERR', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_v_po_tam, @l_v_part_no
				--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR006ERR', 'ERR', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
				SET @l_n_error_loop = @l_n_error_loop + 1
			END
			
			--IF(@l_n_error_loop > 0)
			--BEGIN
			--	UPDATE TB_S_GR_TO_ADM
			--		SET VALIDATION_STS = 'NG'
			--	WHERE ISNULL(PO_TAM, '')  = ISNULL(@l_v_po_tam, '')
			--		  AND ISNULL(PART_NO, '') = ISNULL(@l_v_part_no, '')
			--END
			--ELSE
			--BEGIN
				UPDATE TB_S_GR_TO_ADM
					SET VALIDATION_STS = 'OK'
				WHERE ISNULL(PO_TAM, '')  = ISNULL(@l_v_po_tam, '')
					  AND ISNULL(PART_NO, '') = ISNULL(@l_v_part_no, '')
			--END

			SET @l_n_index_loop = @l_n_index_loop + 1
		END
	
		UPDATE TB_S_GR_TO_ADM
			SET VALIDATION_STS = 'NG'
		WHERE PO_TAM IN (SELECT PO_TAM FROM TB_S_GR_TO_ADM WHERE ISNULL(VALIDATION_STS, '') = 'NG')

		SELECT @l_n_row_count = COUNT(1) FROM TB_S_GR_TO_ADM WHERE ISNULL(VALIDATION_STS, '') = 'NG'
		--EXEC [Sp_Common_GetMessage] 'MSPXPR007INF', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_n_row_count, 'NG'
		--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR007INF', 'INF', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;

		SELECT @l_n_row_count = COUNT(1) FROM TB_S_GR_TO_ADM WHERE ISNULL(VALIDATION_STS, '') = 'OK'
		--EXEC [Sp_Common_GetMessage] 'MSPXPR007INF', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_n_row_count, 'OK'
		--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR007INF', 'INF', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;

		IF(EXISTS(SELECT 'x' FROM TB_S_GR_TO_ADM WHERE ISNULL(VALIDATION_STS, '') = 'OK' AND ISNULL(SEND_ADM_STS, '') = 'N'))
		BEGIN
			--EXEC [Sp_Common_GetMessage] 'MSPXPR008INF', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT
			--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR008INF', 'INF', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
			SELECT @l_v_file_name = [FILE_ID] FROM TB_M_INTERFACE_FILE WHERE INTERFACE_NAME = @l_v_interface_name
			PRINT 'FILENAME : ' + @l_v_file_name
			--SELECT @l_v_file_name = @l_v_file_id
			SELECT @l_v_substr_file_name = CASE WHEN LEN(@l_v_file_name) > 8 THEN LEFT(@l_v_file_name, 8) ELSE @l_v_file_name END
			PRINT 'FILENAME2 : ' + @l_v_substr_file_name
			SELECT @l_n_row_count = COUNT(1) FROM TB_S_GR_TO_ADM WHERE ISNULL(VALIDATION_STS, '') = 'OK' AND ISNULL(SEND_ADM_STS, '') = 'N'
			PRINT 'ROWCOUNT : ' + CAST(@l_n_row_count AS VARCHAR(MAX))
			SELECT @l_v_file_date = CONVERT(VARCHAR(10), GETDATE(), 112) + REPLACE(CONVERT(VARCHAR(10), GETDATE(), 108), ':', '')
			PRINT 'FILEDATE : ' + CAST( @l_v_file_date AS VARCHAR(MAX))

			INSERT INTO TB_T_ORDER_TO_ADM_INTERFACE (FUNCTION_ID, PROCESS_ID, [STAGE], [DATA])
			SELECT
				@ri_v_function_id,
				@ri_n_process_id,
				[STAGE], 
				[DATA]
			FROM (
				SELECT 1 [STAGE], '##H##' + '0' + SPACE(5) + @l_v_substr_file_name + @l_v_file_date + SPACE(99) + 
								 RIGHT(REPLICATE('0', 10) + CONVERT(VARCHAR(MAX), @l_n_row_count), 10) + SPACE(58) DATA
				UNION 
				SELECT
					2 [STAGE], 
					ISNULL(RCV_NO, '') + CHAR(9) +
					ISNULL(INVOICE_NO, '') + CHAR(9) + 
					ISNULL(CONVERT(VARCHAR(MAX), CASE_NO), '') + CHAR(9) +
					ISNULL(PO_TAM, '') + CHAR(9) +
					ISNULL(PO_TMMIN, '') + CHAR(9) +
					ISNULL(SUPPLIER_TAM, '') + CHAR(9) +
					ISNULL(SUPPLIER_TMMIN, '') + CHAR(9) +
					ISNULL(PART_NO, '') + CHAR(9) +
					ISNULL(MATERIAL_DESC, '') + CHAR(9) +
					ISNULL(CONVERT(VARCHAR(MAX), UNLOADING_DT), '') + CHAR(9) +
					ISNULL(CONVERT(VARCHAR(MAX), BINING_DT), '') + CHAR(9) +
					ISNULL(CONVERT(VARCHAR(MAX), UNLOADING_QTY), '') + CHAR(9) +
					ISNULL(CONVERT(VARCHAR(MAX), BINING_QTY), '') + REPLICATE(CHAR(9), 14) [DATA]
				FROM TB_S_GR_TO_ADM WHERE ISNULL(VALIDATION_STS, '') = 'OK' AND ISNULL(SEND_ADM_STS, '') = 'N'
				--UNION
				--SELECT 3 STAGE, '#' + 'T' + '#' + @l_n_row_count + '#' DATA
			)TBL
			ORDER BY STAGE ASC

			SET @l_v_sql_queries = '"SELECT DATA FROM TB_T_ORDER_TO_ADM_INTERFACE WHERE PROCESS_ID = ' + ISNULL(CONVERT(VARCHAR(MAX), @ri_n_process_id), '#') + ' AND FUNCTION_ID = ''' + ISNULL(CONVERT(VARCHAR(100), @ri_v_function_id), '#') + ''' ORDER BY STAGE ASC"'
			SELECT DATA FROM TB_T_ORDER_TO_ADM_INTERFACE WHERE PROCESS_ID = ISNULL(CONVERT(VARCHAR(MAX), @ri_n_process_id), '#') AND FUNCTION_ID = ISNULL(CONVERT(VARCHAR(100), @ri_v_function_id), '#') ORDER BY STAGE ASC
			-- EXEC [spex].[SP_SEND_GR_TO_ADM_BATCH_CREATE_FILE] @ri_n_process_id, @l_v_file_name, @l_v_interface_name, @ri_v_module_id, @ri_v_function_id, @ri_v_user_id, @l_v_sql_queries, @ri_n_err OUTPUT, ''
		
			-- IF(@ri_n_err = 0)
			-- BEGIN
				-- UPDATE TB_S_GR_TO_ADM 
				-- SET SEND_ADM_STS = 'Y', CHANGED_BY = @ri_v_user_id, CHANGED_DT = GETDATE()
				-- WHERE ISNULL(VALIDATION_STS, '') = 'OK' AND ISNULL(SEND_ADM_STS, '') = 'N'
				-- SELECT @l_n_send_record = @@ROWCOUNT

				-- SELECT @l_n_po_adm_success = COUNT(DISTINCT PO_TAM) 
				-- FROM TB_S_GR_TO_ADM WHERE SEND_ADM_STS = 'Y'

				-- EXEC [Sp_Common_GetMessage] 'MSPXPR014INF', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_n_send_record, @l_n_po_adm_success
				-- EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR014INF', 'INF', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
			
				-- UPDATE TB_R_DAILY_ORDER_MANIFEST
				-- SET SEND_GR_ADM_FLAG = 'Y', CHANGED_BY = @ri_v_user_id, CHANGED_DT = GETDATE()
				-- WHERE MANIFEST_NO IN (
					-- SELECT DISTINCT PO_TMMIN FROM TB_S_GR_TO_ADM WHERE SEND_ADM_STS = 'Y'
				-- )
				-- SELECT @l_n_row_count = @@ROWCOUNT
			
				-- EXEC [Sp_Common_GetMessage] 'MSPXPR017INF', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_n_row_count
				-- EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR017INF', 'INF', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;

			-- END
		END
		ELSE
		BEGIN
			--EXEC [Sp_Common_GetMessage] 'MSPXPR008ERR', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT
			--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR008ERR', 'ERR', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
			SET @ri_n_err = ISNULL(@ri_n_err, 0) + 1
			SET @ri_n_is_empty = ISNULL(@ri_n_is_empty, 0) + 1
		END
	END TRY
	BEGIN CATCH
	PRINT 'CATCH ERROR'
		SET @l_v_log_mesg = ERROR_MESSAGE()
		PRINT @l_v_log_mesg
		--RAISERROR(@l_v_log_mesg, 16, 1)
		--EXEC [Sp_Common_GetMessage] 'MSPXPR001ERR', @l_v_log_mesg OUTPUT, @ri_n_err OUTPUT, @l_v_log_mesg
		--EXEC [Sp_Common_LogWriteDetail] @l_v_log_mesg, @ri_v_user_id, @l_v_log_position, @ri_n_process_id OUTPUT, 'MSPXPR001ERR', 'ERR', @ri_v_module_id, @ri_v_function_id, @l_n_process_status;
		SET @ri_n_err = ISNULL(@ri_n_err, 0) + 1
	END CATCH
END