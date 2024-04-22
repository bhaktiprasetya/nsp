

-- =============================================
-- Author		: FID.Ahmad Thabib, Implemented in NSP by fid.teguh
-- Create date	: 18-07-2023
-- Description	: Update Status History Db
-- =============================================

CREATE PROCEDURE [dbo].[Sp_CO01_UpdateStatusHistoryDb]
@PROCESS_ID INT
,@PROCESS_SEQ INT
,@LAST_PROCESS_STS INT
,@TABLE_NM VARCHAR(MAX)
AS
BEGIN
  UPDATE TB_H_DB_ARCHIVE_PURGE
  SET PROCESS_STS=3
  WHERE PROCESS_ID=@PROCESS_ID AND PROCESS_SEQ = @PROCESS_SEQ AND TABLE_NAME= @TABLE_NM

END