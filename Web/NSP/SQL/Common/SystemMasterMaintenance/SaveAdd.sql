
DECLARE  
		 @@COUNT INT
		,@@MSG varchar(max)='SUCCESS'
        ,@@COUNTDUPLICATE INT

SET @@COUNT = (SELECT count(*) from [TB_M_SYSTEM] WHERE 
SYSTEM_CD = @SYSTEM_CD
AND SYSTEM_TYPE = @SYSTEM_TYPE
 )






IF @@COUNT > 0 
BEGIN
set @@MSG = (select MSG_TEXT from TB_M_MESSAGE where MSG_ID = 'MNSPSTD011E')

set @@MSG = REPLACE('MNSPSTD011E :' + @@MSG,'{0}','System Type '+@SYSTEM_TYPE+' System Code '+@SYSTEM_CD )
--RAISERROR(@@MSG,16,1);
END


IF @@MSG = 'SUCCESS'
BEGIN


INSERT INTO [dbo].[TB_M_SYSTEM]
           ([SYSTEM_TYPE]
           ,[SYSTEM_CD]
           ,[SYSTEM_VALUE]
           ,[REMARK]
           ,[CREATED_BY]
           ,[CREATED_DT]
           ,[CHANGED_BY]
           ,[CHANGED_DT]
           )
     VALUES
           (RTRIM(LTRIM(@SYSTEM_TYPE))
           ,RTRIM(LTRIM(@SYSTEM_CD))
           ,RTRIM(LTRIM(@SYSTEM_VALUE))
           ,RTRIM(LTRIM(@REMARK))
           ,RTRIM(LTRIM(@USER_ID))
           ,GETDATE()
           ,NULL
           ,NULL
           )
END


SELECT @@MSG AS RESULT