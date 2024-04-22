

-- =============================================
-- Author		: FID.Ahmad Thabib, Implemented in NSP by fid.teguh
-- Create date	: 18-07-2023
-- Description	: Update Status Master Config File
-- =============================================

CREATE PROCEDURE [dbo].[Sp_CO01_UpdateStatusMasterConfigDb]
@PROCESS_ID INT
,@PROCESS_NAME VARCHAR(100)
,@LAST_PROCESS_STS INT

AS

BEGIN

  UPDATE TB_M_DB_ARCHIVE_PURGE_CONFIG
  SET LAST_PROCESS_STS = @LAST_PROCESS_STS																																	
	, LAST_PROCESSED_DT = GETDATE()																		
	, CHANGED_DT = GETDATE()																		
  WHERE PROCESS_NM=@PROCESS_NAME AND LAST_PROCESS_ID = @PROCESS_ID	

END