DECLARE @@CNT BIGINT

IF OBJECT_ID('tempdb..#Result1') IS NOT NULL DROP TABLE #Result1
IF OBJECT_ID('tempdb..#RETURNRESULT1') IS NOT NULL DROP TABLE #RETURNRESULT1

IF OBJECT_ID('tempdb..#Result2') IS NOT NULL DROP TABLE #Result2
IF OBJECT_ID('tempdb..#RETURNRESULT2') IS NOT NULL DROP TABLE #RETURNRESULT2

IF @Type = 'ByProcessId'
BEGIN
    select [PROCESS_ID]
        ,[MODULE_ID]
        ,[FUNCTION_ID]
	    ,(SELECT T.FUNCTION_ID +': ' + FUNCTION_NM FROM TB_M_FUNCTION T with (nolock) WHERE T.FUNCTION_ID = H.FUNCTION_ID) as FUNCTION_NM
	    ,(SELECT T.MODULE_ID +': ' + MODULE_NM FROM TB_M_MODULE T with (nolock) WHERE T.MODULE_ID = H.MODULE_ID) as MODULE_NM
        ,[START_DT]
	    --,[END_DT]
        ,isnull((SELECT TOP 1 ERR_DT FROM TB_R_LOG_D T with (nolock) WHERE T.PROCESS_ID = H.PROCESS_ID ORDER BY SEQ_NO DESC), END_DT) as END_DT 
        ,(SELECT SYSTEM_VAL_TXT FROM TB_M_SYSTEM T with (nolock) WHERE T.SYSTEM_TYPE = 'PROCESS_STS' AND T.SYSTEM_CD = H.PROCESS_STS) [PROCESS_STS]
        ,[USER_ID]
        ,[READ_FLAG]
        ,[REMARK]
    INTO #Result1
    FROM [TB_R_LOG_H] H WITH (NOLOCK)
    WHERE PROCESS_ID = @processId

    SELECT ROW_NUMBER() OVER(ORDER BY [START_DT]) AS seq_no,* 
    INTO #RETURNRESULT1
    FROM #Result1

    SELECT @@CNT = COUNT(1) FROM #Result1

    SELECT *, @@CNT as CNT FROM #RETURNRESULT1

END
ELSE
BEGIN
	select * INTO #Result2 from (
    select [PROCESS_ID]
        ,[MODULE_ID]
        ,[FUNCTION_ID]
	    ,(SELECT T.FUNCTION_ID +': ' + FUNCTION_NM FROM TB_M_FUNCTION T with (nolock) WHERE T.FUNCTION_ID = H.FUNCTION_ID) as FUNCTION_NM
	    ,(SELECT T.MODULE_ID +': ' + MODULE_NM FROM TB_M_MODULE T with (nolock) WHERE T.MODULE_ID = H.MODULE_ID) as MODULE_NM
        ,[START_DT]
	    --,[END_DT]
        ,isnull((SELECT TOP 1 ERR_DT FROM TB_R_LOG_D T with (nolock) WHERE T.PROCESS_ID = H.PROCESS_ID ORDER BY SEQ_NO DESC), END_DT) as END_DT 
        ,(SELECT SYSTEM_VAL_TXT FROM TB_M_SYSTEM T with (nolock) WHERE T.SYSTEM_TYPE = 'PROCESS_STS' AND T.SYSTEM_CD = H.PROCESS_STS) [PROCESS_STS]
        ,[USER_ID]
        ,[READ_FLAG]
        ,[REMARK] from [TB_R_LOG_H] H WITH (NOLOCK)
    WHERE 
    (( @logDateFrom IS NULL AND @logDateTo IS NULL) 
     OR
     ( @logDateFrom IS NOT NULL AND @logDateTo IS NULL AND cast(START_DT as date) >= CONVERT(datetime, @logDateFrom, 104)) 
     OR 
     ( @logDateFrom IS  NULL AND @logDateTo IS NOT NULL AND cast(START_DT as date) <= CONVERT(datetime, @logDateTo, 104))
     OR
      ( @logDateFrom IS  NOT NULL AND @logDateTo IS NOT NULL AND cast(START_DT as date) BETWEEN CONVERT(datetime, @logDateFrom, 104) AND CONVERT(datetime, @logDateTo, 104))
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
    ) tb WHERE 1=1  

    SELECT ROW_NUMBER() OVER(ORDER BY [START_DT] desc) AS seq_no,* 
    INTO #RETURNRESULT2
    FROM #Result2

    SELECT @@CNT = COUNT(1) FROM #Result2

    SELECT *, @@CNT as CNT FROM #RETURNRESULT2
    WHERE seq_no between @RowStart and @RowEnd order by seq_no asc
END