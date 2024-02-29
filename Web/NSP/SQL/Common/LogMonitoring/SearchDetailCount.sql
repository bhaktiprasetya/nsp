select count(1) 
 from TB_R_LOG_D WITH (NOLOCK)
WHERE 
PROCESS_ID = @processId
AND (@msgType is NULL or MSG_TYPE = @msgType)
