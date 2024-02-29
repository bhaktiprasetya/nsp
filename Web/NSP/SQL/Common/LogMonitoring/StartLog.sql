DECLARE	@@return_value int,
		@@PROCESS_ID bigint

EXEC	@@return_value = [dbo].[Sp_Common_LogWriteHeader]
		@@PROCESS_ID = @@PROCESS_ID OUTPUT,
		@@FUNCTION_ID = @FUNCTION_ID,
		@@MODULE_ID = @MODULE_ID,
		@@PROCESS_STS = '4', /*Inprogress*/
		@@USER_ID = @USER_ID,
		@@READ_FLAG = @READ_FLAG,
		@@REMARK = @REMARK

SELECT	@@PROCESS_ID

