select COUNT(1) from [TB_R_LOG_H] WITH (NOLOCK)
WHERE 
(( @logDateFrom IS NULL AND @logDateTo IS NULL) 
 OR
 ( @logDateFrom IS NOT NULL AND @logDateTo IS NULL AND cast(START_DT as date) >= CAST(@logDateFrom AS DATE)) 
 OR 
 ( @logDateFrom IS  NULL AND @logDateTo IS NOT NULL AND cast(START_DT as date) <= CAST(@logDateTo AS DATE))
 OR
  ( @logDateFrom IS  NOT NULL AND @logDateTo IS NOT NULL AND cast(START_DT as date) BETWEEN CAST(@logDateFrom AS DATE) AND CAST(@logDateTo AS DATE))
  )
AND (@processId is null OR
EXISTS (
		SELECT NULL FROM dbo.Fn_Common_SplitString(@processId, ';') sdht
		WHERE ISNULL(PROCESS_ID,'') LIKE '%' + sdht.splitdata + '%'
		))
AND (@moduleId is null OR MODULE_ID = @moduleId)
AND (@userId is null OR [USER_ID] = @userId)
AND (@functionId is null OR FUNCTION_ID = @functionId)
AND (@processSts is null OR PROCESS_STS = @processSts)


