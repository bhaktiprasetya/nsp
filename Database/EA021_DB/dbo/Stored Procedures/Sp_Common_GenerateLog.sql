

-- =============================================
-- Author		: FID.Ahmad Thabib abc
-- Create date	: 22-05-2023
-- Description	: Common Generate Log Process
-- =============================================

CREATE PROCEDURE [dbo].[Sp_Common_GenerateLog] @RESULT_PROCESS_ID AS BIGINT OUTPUT
	,@MOD_ID AS VARCHAR(10)
	,@FUNCT_ID AS VARCHAR(10)
	,@PROCESS_STS AS VARCHAR(1)
	,@CREATED_BY VARCHAR(70)
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @@PROCESS_ID BIGINT = 0;
	--SELECT @@PROCESS_ID = ISNULL(MAX(PROCESS_ID)+1,1) FROM TB_R_LOG_H;

	SELECT @@PROCESS_ID = next value for SEQUENCE_ProcessID

	BEGIN TRY
		
		INSERT INTO TB_R_LOG_H
		VALUES
		(
			@@PROCESS_ID,
			@FUNCT_ID,
			@MOD_ID,
			GETDATE(),
			GETDATE(),
			4,
			@CREATED_BY,
			'',
			''
		)
		SET @RESULT_PROCESS_ID = @@PROCESS_ID

	END TRY

	BEGIN CATCH

		SELECT ERROR_MESSAGE();

	END CATCH
END
