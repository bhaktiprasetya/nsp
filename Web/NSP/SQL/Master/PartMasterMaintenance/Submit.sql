DECLARE  
		 @@COUNT INT
		,@@MSG varchar(max)
        ,@@COUNTDUPLICATE INT
		,@@PART_NO varchar(max)
        ,@@SUPPLIER_CD varchar(max)
        ,@@SUPPLIER_PLANT_CD varchar(max)       
        ,@@DOCK_CD varchar(max)
        ,@@MSG_STS varchar(max) = 'SUCCESS'

DROP TABLE IF EXISTS ##LIST_MSG_ERR
CREATE TABLE ##LIST_MSG_ERR (
	PART_NO varchar(max)
   ,SUPPLIER_CD varchar(max)
   ,SUPPLIER_PLANT_CD varchar(max)       
   ,DOCK_CD varchar(max)
   ,MSG_TEXT varchar(max)
   ,MSG_STS varchar(max)
)   

DECLARE cursor_name CURSOR FOR      
    SELECT  PART_NO,        
            SUPPLIER_CD,      
            SUPPLIER_PLANT_CD,        
            DOCK_CD      
    FROM TB_T_PART_MASTER TM
	WHERE 
	GETDATE() > CAST(TM.VALID_TO AS DATE);    
    OPEN cursor_name;      
          
    FETCH NEXT FROM cursor_name INTO      
                    @@PART_NO,  
                    @@SUPPLIER_CD,      
                    @@SUPPLIER_PLANT_CD,           
                    @@DOCK_CD  
        
    WHILE @@@FETCH_STATUS = 0      
    BEGIN      
		--PRINT @@PART_NO  
		SET @@MSG_STS = 'ERROR'
   		set @@MSG = (select MSG_TEXT from TB_M_MESSAGE where MSG_ID = 'MNSPSTD013E')
		set @@MSG = REPLACE('MNSPSTD013E :' + @@MSG,'{0}','Part No. '+@@PART_NO+', Supplier cd '+@@SUPPLIER_CD
		+', Supplier plant cd '+ @@SUPPLIER_PLANT_CD +', Dock cd '+@@DOCK_CD+' is expired'
		)
		INSERT INTO ##LIST_MSG_ERR(PART_NO, SUPPLIER_CD, SUPPLIER_PLANT_CD, DOCK_CD, MSG_TEXT, MSG_STS) VALUES(@@PART_NO,  
                    @@SUPPLIER_CD,      
                    @@SUPPLIER_PLANT_CD,           
                    @@DOCK_CD,
					@@MSG,
                    @@MSG_STS) 

     

     FETCH NEXT FROM cursor_name INTO       
                    @@PART_NO,  
                    @@SUPPLIER_CD,      
                    @@SUPPLIER_PLANT_CD,           
                    @@DOCK_CD
    END; 
         
    CLOSE cursor_name;      
    DEALLOCATE cursor_name; 



SET @@COUNT = (SELECT COUNT(*) FROM ##LIST_MSG_ERR)

IF @@COUNT > 0 
BEGIN
	SELECT MSG_TEXT, MSG_STS FROM ##LIST_MSG_ERR
	return;
END
ELSE
BEGIN
	SET @@MSG_STS = 'SUCCESS'
	INSERT INTO ##LIST_MSG_ERR(PART_NO, SUPPLIER_CD, SUPPLIER_PLANT_CD, DOCK_CD, MSG_TEXT, MSG_STS) VALUES(@@PART_NO,  
                @@SUPPLIER_CD,      
                @@SUPPLIER_PLANT_CD,           
                @@DOCK_CD,
				@@MSG,
                @@MSG_STS) 
    MERGE INTO TB_M_PART_MASTER AS target
    USING TB_T_PART_MASTER AS source
    ON source.PART_NO = target.PART_NO 
    AND source.DOCK_CD  = target.DOCK_CD
    AND source.SUPPLIER_CD = target.SUPPLIER_CD
    AND source.SUPPLIER_PLANT_CD = target.SUPPLIER_PLANT_CD
    AND source.VALID_FROM = target.VALID_FROM
    WHEN MATCHED THEN
        UPDATE SET target.PCK_TYPE = source.PCK_TYPE,
		         target.KANBAN_NO = source.KANBAN_NO,
		         target.RE_EXPORT_CD= source.RE_EXPORT_CD,
                 target.CHANGED_DT = CASE WHEN (source.PCK_TYPE IS NOT NULL AND source.PCK_TYPE  <> '')
			        OR (source.KANBAN_NO IS NOT NULL AND source.KANBAN_NO  <> '')
			        OR (source.RE_EXPORT_CD IS NOT NULL AND source.RE_EXPORT_CD  <> '') THEN GETDATE() ELSE target.CHANGED_DT END
                 ,target.CHANGED_BY = CASE WHEN (source.PCK_TYPE IS NOT NULL AND source.PCK_TYPE  <> '')
			        OR (source.KANBAN_NO IS NOT NULL AND source.KANBAN_NO  <> '')
			        OR (source.RE_EXPORT_CD IS NOT NULL AND source.RE_EXPORT_CD  <> '') THEN @USER_ID ELSE target.CHANGED_BY END
                 ,target.SEND_TO_IFAST_DT =  CASE WHEN (source.PCK_TYPE IS NOT NULL AND source.PCK_TYPE  <> '')
			        OR (source.KANBAN_NO IS NOT NULL AND source.KANBAN_NO  <> '')
			        OR (source.RE_EXPORT_CD IS NOT NULL AND source.RE_EXPORT_CD  <> '') THEN NULL ELSE target.SEND_TO_IFAST_DT END
                 ,target.SEND_TO_IFAST_FLAG = CASE WHEN (source.PCK_TYPE IS NOT NULL AND source.PCK_TYPE  <> '')
			        OR (source.KANBAN_NO IS NOT NULL AND source.KANBAN_NO  <> '')
			        OR (source.RE_EXPORT_CD IS NOT NULL AND source.RE_EXPORT_CD  <> '') THEN NULL ELSE target.SEND_TO_IFAST_FLAG END
                 ,target.SEND_TO_SPEX_DT =  CASE WHEN (source.PCK_TYPE IS NOT NULL AND source.PCK_TYPE  <> '')
			        OR (source.KANBAN_NO IS NOT NULL AND source.KANBAN_NO  <> '')
			        OR (source.RE_EXPORT_CD IS NOT NULL AND source.RE_EXPORT_CD  <> '') THEN NULL ELSE target.SEND_TO_SPEX_DT END
                 ,target.SEND_TO_SPEX_FLAG =  CASE WHEN (source.PCK_TYPE IS NOT NULL AND source.PCK_TYPE  <> '')
			        OR (source.KANBAN_NO IS NOT NULL AND source.KANBAN_NO  <> '')
			        OR (source.RE_EXPORT_CD IS NOT NULL AND source.RE_EXPORT_CD  <> '') THEN NULL ELSE target.SEND_TO_SPEX_FLAG END
                 ,target.SEND_TO_IPPCS_DT =  CASE WHEN (source.PCK_TYPE IS NOT NULL AND source.PCK_TYPE  <> '')
			        OR (source.KANBAN_NO IS NOT NULL AND source.KANBAN_NO  <> '')
			        OR (source.RE_EXPORT_CD IS NOT NULL AND source.RE_EXPORT_CD  <> '') THEN NULL ELSE target.SEND_TO_IPPCS_DT END
                 ,target.SEND_TO_IPPCS_FLAG =  CASE WHEN (source.PCK_TYPE IS NOT NULL AND source.PCK_TYPE  <> '')
			        OR (source.KANBAN_NO IS NOT NULL AND source.KANBAN_NO  <> '')
			        OR (source.RE_EXPORT_CD IS NOT NULL AND source.RE_EXPORT_CD  <> '') THEN NULL ELSE target.SEND_TO_IPPCS_FLAG END
                 ,target.MAINTAIN_STS = CASE WHEN (source.PCK_TYPE IS NOT NULL AND source.PCK_TYPE  <> '')
			        OR (source.KANBAN_NO IS NOT NULL AND source.KANBAN_NO  <> '')
			        OR (source.RE_EXPORT_CD IS NOT NULL AND source.RE_EXPORT_CD  <> '') THEN 'Y' ELSE NULL END
    WHEN NOT MATCHED THEN
        INSERT  ([PART_NO]
               ,[PART_NAME]
               ,[COO]
               ,[SUPPLIER_CD]
               ,[SUPPLIER_PLANT_CD]
               ,[SUB_SUPPLIER_CD]
               ,[SUB_SUPPLIER_PLANT_CD]
               ,[PCK_TYPE]
               ,[KANBAN_QTY]
               ,[KANBAN_NO]
               ,[DOCK_CD]
               ,[PCC_CD]
               ,[LOCATION_NO_FULL]
               ,[DG_FLAG]
               ,[SYNC_DATE]
               ,[VALID_FROM]
               ,[VALID_TO]
               ,[LOCATION_GROUP_CD]
               ,[PALLETIZE_CD]
               ,[CREATED_DT]
               ,[CREATED_BY]
               ,[CHANGED_DT]
               ,[CHANGED_BY]
               ,[MAINTAIN_STS]
               ,[SEND_TO_IFAST_DT]
               ,[SEND_TO_IFAST_FLAG]
               ,[SEND_TO_SPEX_DT]
               ,[SEND_TO_SPEX_FLAG]
               ,[SEND_TO_IPPCS_DT]
               ,[SEND_TO_IPPCS_FLAG]
               ,[RE_EXPORT_CD]
               ,[CAR_FAMILY_CD])
        VALUES (source.[PART_NO]
               ,source.[PART_NAME]
               ,source.[COO]
               ,source.[SUPPLIER_CD]
               ,source.[SUPPLIER_PLANT_CD]
               ,source.[SUB_SUPPLIER_CD]
               ,source.[SUB_SUPPLIER_PLANT_CD]
               ,source.[PCK_TYPE]
               ,source.[KANBAN_QTY]
               ,source.[KANBAN_NO]
               ,source.[DOCK_CD]
               ,source.[PCC_CD]
               ,source.[LOCATION_NO_FULL]
               ,source.[DG_FLAG]
               ,source.[SYNC_DATE]
               ,source.[VALID_FROM]
               ,source.[VALID_TO]
               ,source.[LOCATION_GROUP_CD]
               ,source.[PALLETIZE_CD]
               ,GETDATE()
               ,@USER_ID
               ,source.[CHANGED_DT]
               ,source.[CHANGED_BY]
               ,source.[MAINTAIN_STS]
               ,source.[SEND_TO_IFAST_DT]
               ,source.[SEND_TO_IFAST_FLAG]
               ,source.[SEND_TO_SPEX_DT]
               ,source.[SEND_TO_SPEX_FLAG]
               ,source.[SEND_TO_IPPCS_DT]
               ,source.[SEND_TO_IPPCS_FLAG]
               ,source.[RE_EXPORT_CD]
               ,source.[CAR_FAMILY_CD]);

    DELETE FROM TB_T_PART_MASTER

    SELECT MSG_TEXT, MSG_STS FROM ##LIST_MSG_ERR
    RETURN;
END