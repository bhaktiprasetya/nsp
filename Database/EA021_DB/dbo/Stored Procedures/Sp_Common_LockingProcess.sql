


-- =============================================
-- Author		: FID.Ahmad Thabib
-- Create date	: 22-05-2023
-- Description	: Common Locking Process
-- =============================================

CREATE PROCEDURE [dbo].[Sp_Common_LockingProcess] 
		@PROCESS_ID		bigint, 
		@FUNCTION_ID	VARCHAR(MAX),	
		@REFERENCE_NO	VARCHAR(MAX),
		@USER_ID		VARCHAR(MAX),
		@CALLING_TYPE	VARCHAR(MAX),
		@ERR_MSG		VARCHAR(MAX) OUTPUT,
		@ERR_NUMBER  	INT OUTPUT
		
AS
 BEGIN
	DECLARE @MSG_ID				    VARCHAR(20),
			@MSG_TXT				VARCHAR(MAX),
			@MSG_TYPE				VARCHAR(MAX),
			@NR_ERR					INT,
			@L_V_PROCESSED_BY       VARCHAR(20),
			@L_D_START_TIME			DATETIME


	SET @ERR_MSG = '';
	-- check data existence on locking table
	SELECT TOP 1 @L_V_PROCESSED_BY = T.PROCESSED_BY, @L_D_START_TIME = T.START_TIME
	FROM TB_T_LOCK T
	WHERE T.LOCK_REFF = @REFERENCE_NO;
		        
	-- exists
	IF @L_V_PROCESSED_BY IS NOT NULL AND LEN(@L_V_PROCESSED_BY) > 0
		BEGIN
			EXEC [Sp_Common_GetMessage] 'MINVDPR044E', @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
			SET @MSG_TXT = REPLACE(@MSG_TXT,'{0}', @L_V_PROCESSED_BY);	   
			SET @ERR_MSG = REPLACE(@MSG_TXT,'{1}', CONVERT(varchar, @L_D_START_TIME, 113));
			SET @ERR_NUMBER = 1;			  

			RETURN @ERR_NUMBER;
		END
	ELSE
		BEGIN
	-- insert reference number
			INSERT INTO TB_T_LOCK
			(PROCESS_ID,
				FUNCTION_ID,
				LOCK_REFF,
				PROCESSED_BY,
				START_TIME)
			VALUES
			(@PROCESS_ID,
				@FUNCTION_ID,
				@REFERENCE_NO,
				@USER_ID,
				GETDATE());

			SET @ERR_MSG = ''
			SET @ERR_NUMBER = 0;

			RETURN @ERR_NUMBER;
		END
  END

