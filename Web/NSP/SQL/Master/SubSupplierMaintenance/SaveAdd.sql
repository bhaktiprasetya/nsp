
DECLARE  
		 @@COUNT INT
		,@@MSG varchar(max)='SUCCESS'
        ,@@COUNTDUPLICATE INT

SET @@COUNTDUPLICATE = (SELECT count(*) 
from [TB_M_SUB_SUPPLIER] 
WHERE 
SUB_SUPPLIER_CD = @SUB_SUPPLIER_CD
--AND SUPPLIER_CD = @SUPPLIER_CD
 )



--SET @@EXIST = (SELECT count(*) 
--from [TB_M_SUB_SUPPLIER] 
--WHERE 
--SUB_SUPPLIER_CD = @SUB_SUPPLIER_CD
--AND SUPPLIER_CD = @SUPPLIER_CD
--AND SUPPLIER_PLANT_CD = @SUPPLIER_PLANT_CD
-- )






--IF @@COUNTDUPLICATE > 0 
--BEGIN
--set @@MSG = (select MSG_TEXT from TB_M_MESSAGE where MSG_ID = 'MNSPSTD011E')

--set @@MSG = REPLACE('MNSPSTD011E :' + @@MSG,'{0}','SUB SUPPLIER CD = '+ UPPER(@SUB_SUPPLIER_CD))
--RAISERROR(@@MSG,16,1);
--END


--IF @@EXIST > 0
--set @@MSG = (select MSG_TEXT from TB_M_MESSAGE where MSG_ID = 'MNSPSTD011E')

--set @@MSG = REPLACE('MNSPSTD011E :' + @@MSG,'{0}','Sub Supplier Cd '+@SUB_SUPPLIER_CD+' Supplier Cd '+@SUPPLIER_CD+' Supplier plant Cd '+@SUPPLIER_PLANT_CD )
--END



IF @@MSG = 'SUCCESS'
BEGIN


INSERT INTO [dbo].[TB_M_SUB_SUPPLIER]
           ([SUB_SUPPLIER_CD]
           ,[SUPPLIER_CD]
           ,[SUPPLIER_PLANT_CD]
           ,[SUPPLIER_NAME]
           ,[CREATED_BY]
           ,[CREATED_DT]
           ,[CHANGED_BY]
           ,[CHANGED_DT]
           )
     VALUES
           (RTRIM(LTRIM(@SUB_SUPPLIER_CD))
           ,RTRIM(LTRIM(@SUPPLIER_CD))
           ,RTRIM(LTRIM(@SUPPLIER_PLANT_CD))
           ,RTRIM(LTRIM(@SUPPLIER_NAME))
           ,RTRIM(LTRIM(@USER_ID))
           ,GETDATE()
           ,NULL
           ,NULL
           )
END


SELECT @@MSG AS RESULT