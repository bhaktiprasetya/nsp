DECLARE @NR_ERR INT;

EXEC dbo.Sp_Common_LogWriteFinish
    #PROCESS_ID#,
    #USER_ID#,
    #PROCESS_NAME#,
    #PROCESS_STS#,
    @NR_ERR OUTPUT;

SELECT @NR_ERR;
