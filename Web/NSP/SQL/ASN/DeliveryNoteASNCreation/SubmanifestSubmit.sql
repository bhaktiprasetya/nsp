
BEGIN TRANSACTION
BEGIN TRY  
DECLARE 
	    @@COUNT INT
	   ,@@MSG varchar(max)='SUCCESS'
       ,@@COUNTDUPLICATE INT
       ,@@MAX_RECORD INT
       ,@@CURRENT_RECORD INT
	   
	   
SET @@COUNT = (SELECT count(*) from [TB_T_ASN] WHERE 
MANIFEST_NO = @MANIFEST_NO  
AND MANIFEST_ITEM = @MANIFEST_ITEM
AND PO_NO = @PO_NO
AND [ORDER_TYPE] = @ORDER_TYPE
AND[PART_NO] = @PART_NO
AND [PART_NAME] = @PART_NAME
AND [REMAIN_QTY] = @REMAIN_QTY
AND [CREATED_BY] = @USERNAME
AND [SUPPLIER_CD] = @SUPPLIER_CD
AND [SUPPLIER_PLANT] = @SUPPLIER_PLANT
AND [SUB_SUPP_CD] = @SUB_SUPP_CD
AND [SUB_SUPP_PLANT] = @SUB_SUPP_PLANT
 )


--IF @@COUNT > 0 
--BEGIN
--If, system will check data from TB_T_ASN(
--MANIFEST_NO == Param.MANIFEST_NO 
--MANIFEST_ITEM_NO == Param.MANIFEST_ITEM_NO
--exist)
--System will insert new record data

	--DELETE EXISITING DATA IN TB_T_ASN
	--DELETE FROM TB_T_ASN WHERE MANIFEST_NO = @MANIFEST_NO
	--					AND MANIFEST_ITEM = @MANIFEST_ITEM 
	--					AND PO_NO = @PO_NO
 --                       AND SUPPLIER_CD = @SUPPLIER_CD
 --                       AND [ORDER_TYPE] = @ORDER_TYPE
 --                       AND [PART_NO] = @PART_NO
 --                       AND [PART_NAME] = @PART_NAME
 --                       AND [REMAIN_QTY] = @REMAIN_QTY
 --                       AND [CREATED_BY] = @USERNAME
 --                       AND [SUPPLIER_CD] = @SUPPLIER_CD
 --                       AND [SUPPLIER_PLANT] = @SUPPLIER_PLANT
 --                       AND [SUB_SUPP_CD] = @SUB_SUPP_CD
 --                       AND [SUB_SUPP_PLANT] = @SUB_SUPP_PLANT
						 
--END

--If, system will check data from TB_T_ASN(
--MANIFEST_NO == Param.MANIFEST_NO 
--MANIFEST_ITEM_NO == Param.MANIFEST_ITEM_NO
--exist)
--System will insert new record data

INSERT INTO [dbo].[TB_T_ASN]
           ([MANIFEST_NO]
           ,[MANIFEST_ITEM]
           ,[PO_NO]
           ,[ORDER_TYPE]
           ,[PART_NO]
           ,[PART_NAME]
           ,[REMAIN_QTY]
           ,[CREATED_BY]
           ,[CREATED_DT]
           ,[SUPPLIER_CD]
           ,[SUPPLIER_PLANT]
           ,[SUB_SUPP_CD]
           ,[SUB_SUPP_PLANT]
           ,[ROUTE]
           ,[PALLETIZE_CD]
           ,[SEQ_NO]
           ,[DOCK_CD]
           ,[ORDER_DT]
           ,[ORDER_QTY]
           )
     VALUES
           (RTRIM(LTRIM(@MANIFEST_NO))
           ,RTRIM(LTRIM(@MANIFEST_ITEM))
           ,RTRIM(LTRIM(@PO_NO))
           ,RTRIM(LTRIM(@ORDER_TYPE))
           ,RTRIM(LTRIM(@PART_NO))
           ,RTRIM(LTRIM(@PART_NAME))
		   ,RTRIM(LTRIM(@REMAIN_QTY))
           ,RTRIM(LTRIM(@USERNAME))
           ,RTRIM(LTRIM(GETDATE()))
           ,RTRIM(LTRIM(@SUPPLIER_CD))
           ,RTRIM(LTRIM(@SUPPLIER_PLANT))
           ,RTRIM(LTRIM(@SUB_SUPP_CD))
           ,RTRIM(LTRIM(@SUB_SUPP_PLANT))
           ,RTRIM(LTRIM(@ROUTE))
           ,RTRIM(LTRIM(@PALLETIZE_CD))
           ,(SELECT ISNULL(MAX(COALESCE(SEQ_NO,0)),0)+1  AS SEQ_NO FROM TB_T_ASN)
           ,RTRIM(LTRIM(@DOCK_CD))
           ,RTRIM(LTRIM(@ORDER_DATE))
           ,RTRIM(LTRIM(@ORDER_QTY))
           )


SET @@MAX_RECORD = (Select SYSTEM_VALUE from TB_M_SYSTEM where SYSTEM_TYPE = 'ASN_CREATION' and SYSTEM_CD = 'MAX_RECORD')
SET @@CURRENT_RECORD = (SELECT COUNT(1) from TB_T_ASN where CREATED_BY =  @USERNAME)
if  @@CURRENT_RECORD > @@MAX_RECORD

BEGIN
    ROLLBACK
	SET @@MSG = (select MSG_TEXT from TB_M_MESSAGE where MSG_ID = 'MNSPASN008E')
END
ELSE
BEGIN
 
    COMMIT
END
--System will display error message 'Cannot select data, maximal record (50) in sub manifest creation'
--Else, 

SELECT @@MSG AS RESULT

END TRY 

BEGIN CATCH                        
 IF XACT_STATE() <> 0                        
 BEGIN                                       
  ROLLBACK                        
 END           
END CATCH  
