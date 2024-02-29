DECLARE	@@return_value int,
		@@NR_ERR int

EXEC	@@return_value = [dbo].[Sp_Common_LogWriteDetail]
		@@PROCESS_ID = @PROCESS_ID,
		@@USER_ID = @USER_ID,
		@@ERR_LOC = @ERR_LOC,
		@@MSG_ID = @MSG_ID,
		@@MSG_TEXT = @MSG_TEXT,
		@@NR_ERR = @@NR_ERR OUTPUT

SELECT	@@NR_ERR 

