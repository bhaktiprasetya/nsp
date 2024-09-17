
DECLARE 
	    @@COUNT INT
	   ,@@MSG varchar(max)='SUCCESS'
       ,@@COUNTDUPLICATE INT
	   
	   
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


IF @@COUNT > 0 
BEGIN
	--DELETE EXISITING DATA IN TB_T_ASN
	DELETE FROM TB_T_ASN WHERE MANIFEST_NO = @MANIFEST_NO
						AND MANIFEST_ITEM = @MANIFEST_ITEM 
						AND PO_NO = @PO_NO
                        AND SUPPLIER_CD = @SUPPLIER_CD
                        AND [ORDER_TYPE] = @ORDER_TYPE
                        AND[PART_NO] = @PART_NO
                        AND [PART_NAME] = @PART_NAME
                        AND [REMAIN_QTY] = @REMAIN_QTY
                        AND [CREATED_BY] = @USERNAME
                        AND [SUPPLIER_CD] = @SUPPLIER_CD
                        AND [SUPPLIER_PLANT] = @SUPPLIER_PLANT
                        AND [SUB_SUPP_CD] = @SUB_SUPP_CD
                        AND [SUB_SUPP_PLANT] = @SUB_SUPP_PLANT
						 
END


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
           )

SELECT @@MSG AS RESULT


