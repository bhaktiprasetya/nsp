INSERT INTO TB_R_BATCH_QUEUE
(
	QUEUE_NO
	,	PROJECT_CODE
	,	BATCH_ID
	,	REQUEST_ID
	,	REQUEST_DATE
	,	REQUEST_BY
	,	SUPPORT_ID
	,	PARAMETER
)
SELECT 
	@ProcessId --NEWID()
	,	'NSP'
	--,	@FunctBatch  
	,	@FunctScreen
	, 'BATCH'
	,	GETDATE()
	,	@Username
	,	NULL
	--,   @Parameter
	,@FunctBatch + '#:#' + @Username  + '#:#' + @ProcessId + '#:#' + @Parameter + '#:#' + @Company + '#:#'


