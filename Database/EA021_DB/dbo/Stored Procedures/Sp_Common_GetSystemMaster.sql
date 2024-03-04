

-- =============================================
-- Author		: FID.Ahmad Thabib
-- Create date	: 22-05-2023
-- Description	: Common Get System Master Value
-- =============================================

CREATE PROCEDURE [dbo].[Sp_Common_GetSystemMaster]
	@SYSTEM_TYPE VARCHAR(50),
	@SYSTEM_CD VARCHAR(50),
	@SYSTEM_VALUE VARCHAR(MAX) OUTPUT
AS
BEGIN
	SELECT @SYSTEM_VALUE= COALESCE(SYSTEM_VALUE,'') FROM TB_M_SYSTEM WHERE 1=1 
	AND SYSTEM_TYPE=@SYSTEM_TYPE AND SYSTEM_CD=@SYSTEM_CD
END



