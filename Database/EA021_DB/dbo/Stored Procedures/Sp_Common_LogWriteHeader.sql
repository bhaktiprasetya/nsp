

-- =============================================
-- Author		: FID.Ahmad Thabib
-- Create date	: 22-05-2023
-- Description	: Common Log Write Header
-- =============================================

CREATE PROCEDURE [dbo].[Sp_Common_LogWriteHeader] 
	@PROCESS_ID bigint OUTPUT, 
	@FUNCTION_ID VARCHAR(MAX),
	@MODULE_ID VARCHAR(MAX),
	@PROCESS_STS VARCHAR(MAX)= '4',
	@USER_ID VARCHAR(MAX),
	@READ_FLAG VARCHAR(MAX),
	@REMARK VARCHAR(50)
AS

DECLARE @START_DT DATETIME;
DECLARE @END_DT DATETIME;
	--SELECT @@PROCESS_ID = ISNULL(MAX(PROCESS_ID)+1,1) FROM TB_R_LOG_H;

SELECT @PROCESS_ID = next value for SEQUENCE_ProcessID


SET @START_DT = GETDATE()
SET @END_DT = GETDATE()


INSERT TB_R_LOG_H(
     PROCESS_ID
  	,FUNCTION_ID
		,MODULE_ID
		,START_DT
		,END_DT
		,PROCESS_STS
		,USER_ID
		,READ_FLAG
		,REMARK
		)
		VALUES
		(
    @PROCESS_ID
		,@FUNCTION_ID
		,@MODULE_ID
		,@START_DT
		,@END_DT
		,'4'  --@PROCESS_STS
		,@USER_ID
		,@READ_FLAG
		,@REMARK
		)

--SET @PROCESS_ID = @@IDENTITY


