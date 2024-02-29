SELECT * FROM (
	SELECT ROW_NUMBER() OVER(ORDER BY PROCESS_ID, seq_no) AS seq, * FROM TB_R_LOG_D WITH (NOLOCK)
	WHERE 
	PROCESS_ID = @processId
	AND (@msgType is NULL or MSG_TYPE = @msgType)
) tbl
WHERE seq between @RowStart and @RowEnd
