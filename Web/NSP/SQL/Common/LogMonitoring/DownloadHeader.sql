SELECT * FROM (
	SELECT row_number() OVER(ORDER BY [START_DT] DESC) AS seq_no, 
		[PROCESS_ID],
		[MODULE_ID],
		[FUNCTION_ID],
		(SELECT T.FUNCTION_ID +': ' + FUNCTION_NM FROM TB_M_FUNCTION T WITH (nolock) WHERE T.FUNCTION_ID = H.FUNCTION_ID) AS FUNCTION_NM,
		(SELECT T.MODULE_ID +': ' + MODULE_NM FROM TB_M_MODULE T WITH (nolock) WHERE T.MODULE_ID = H.MODULE_ID) AS MODULE_NM,
		[START_DT],
				--,[END_DT]
		isnull((SELECT TOP 1 ERR_DT FROM TB_R_LOG_D T WITH (nolock) WHERE T.PROCESS_ID = H.PROCESS_ID ORDER BY SEQ_NO DESC), END_DT) AS END_DT,
		(SELECT SYSTEM_VAL_TXT FROM TB_M_SYSTEM T WITH (nolock) WHERE T.SYSTEM_TYPE = 'PROCESS_STS' AND T.SYSTEM_CD = H.PROCESS_STS) [PROCESS_STS],
		[USER_ID],
		[READ_FLAG],
		[REMARK] FROM [TB_R_LOG_H] H WITH (NOLOCK)
	WHERE 
		(
			( @logDateFrom IS NULL AND @logDateTo IS NULL) 
			OR ( @logDateFrom IS NOT NULL AND @logDateTo IS NULL AND cast(START_DT AS DATE) >= CONVERT(DATETIME, @logDateFrom, 104))
			OR ( @logDateFrom IS  NULL AND @logDateTo IS NOT NULL AND cast(START_DT AS DATE) <= CONVERT(DATETIME, @logDateTo, 104))
			OR ( @logDateFrom IS  NOT NULL AND @logDateTo IS NOT NULL AND cast(START_DT AS DATE) BETWEEN CONVERT(DATETIME, @logDateFrom, 104) AND CONVERT(DATETIME, @logDateTo, 104))
		)
		AND 
		(
			@processId is null OR
			EXISTS (
				SELECT NULL FROM dbo.Fn_Common_SplitString(@processId, ';') sdht
				WHERE ISNULL(PROCESS_ID,'') LIKE '%' + sdht.splitdata + '%'
			)
		)
		AND (@moduleId is null OR MODULE_ID = @moduleId)
		AND (@userId is null OR [USER_ID] = @userId)
		AND (@functionId is null OR FUNCTION_ID = @functionId)
		AND (@processSts is null OR PROCESS_STS = @processSts)
) tb WHERE seq_no between @RowStart and @RowEnd ORDER BY seq_no ASC