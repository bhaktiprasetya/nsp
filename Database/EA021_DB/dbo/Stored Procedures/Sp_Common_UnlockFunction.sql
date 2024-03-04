
-- =============================================
-- Author		: FID.Ahmad Thabib
-- Create date	: 22-05-2023
-- Description	: Common Unlock Function
-- =============================================

CREATE PROCEDURE [dbo].[Sp_Common_UnlockFunction]
	@PROCESS_ID INT,
	@FUNCTION_ID VARCHAR(MAX)
AS
BEGIN
	SET NOCOUNT ON;

	DELETE TB_T_LOCK
	WHERE FUNCTION_ID = @FUNCTION_ID
	AND PROCESS_ID = @PROCESS_ID;
END


