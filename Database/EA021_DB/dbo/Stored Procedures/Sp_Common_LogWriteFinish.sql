

-- =============================================
-- Author		: FID.Ahmad Thabib
-- Create date	: 22-05-2023
-- Description	: Common Log Write Finish
-- =============================================

CREATE PROCEDURE [dbo].[Sp_Common_LogWriteFinish] 
	@PROCESS_ID bigint, 
	@USER_ID VARCHAR(20),
	@PROCESS_NAME VARCHAR(MAX),
	@PROCESS_STS VARCHAR(MAX),
	@NR_ERR INT OUTPUT
AS

DECLARE @END_DT DATETIME
DECLARE @L_MSG_ID VARCHAR(12)
DECLARE @L_MSG_TEXT VARCHAR(500)
DECLARE @MSG VARCHAR(MAX)
DECLARE @MSG_TYPE VARCHAR(3)

SET @END_DT = GETDATE()
SET @NR_ERR = 0

BEGIN
	IF @PROCESS_STS = '0'--success
	BEGIN
		SET @L_MSG_ID = 'MNSPSTD004I'
	END
	ELSE --with error success
	BEGIN
		SET @L_MSG_ID = 'MNSPSTD003I'
	END
	
	-- get message text
	EXEC Sp_Common_GetMessage @L_MSG_ID
		,@MSG OUTPUT
		,@MSG_TYPE OUTPUT
		,@NR_ERR OUTPUT
		,@PROCESS_NAME
		,NULL
		,NULL
		,NULL
		,NULL

	 SET @L_MSG_TEXT =  @MSG-- @L_MSG_ID + ' : ' +@MSG

	EXEC Sp_Common_LogWriteDetail @PROCESS_ID
		,@USER_ID
		,'End Log'
		,@L_MSG_ID
		,@L_MSG_TEXT
		,@NR_ERR OUTPUT

	UPDATE T 
		SET T.END_DT = @END_DT,
			T.PROCESS_STS = ISNULL(@PROCESS_STS,'1')
	FROM TB_R_LOG_H T
	WHERE T.PROCESS_ID = @PROCESS_ID

	IF @@ERROR <> 0
	BEGIN
		SET @NR_ERR = 1
		RETURN
	END
END


