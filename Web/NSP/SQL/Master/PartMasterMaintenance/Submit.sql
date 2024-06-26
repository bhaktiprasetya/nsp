MERGE INTO TB_M_PART_MASTER AS target
USING TB_T_PART_MASTER AS source
ON source.PART_NO = target.PART_NO 
AND source.DOCK_CD  = target.DOCK_CD
AND source.SUPPLIER_CD = target.SUPPLIER_CD
AND source.SUPPLIER_PLANT_CD = target.SUPPLIER_PLANT_CD
WHEN MATCHED THEN
    UPDATE SET target.PCK_TYPE = source.PCK_TYPE,
		     target.KANBAN_NO = source.KANBAN_NO,
		     target.RE_EXPORT_CD= source.RE_EXPORT_CD,
             target.MAINTAIN_STS= 'Y'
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
           ,source.[DG_FLAG]
           ,source.[SYNC_DATE]
           ,source.[VALID_FROM]
           ,source.[VALID_TO]
           ,source.[LOCATION_GROUP_CD]
           ,source.[PALLETIZE_CD]
           ,source.[CREATED_DT]
           ,source.[CREATED_BY]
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

--UPDATE TB_M_PART_MASTER
--   SET PCK_TYPE		   = B.PCK_TYPE,
--		     KANBAN_NO			   = B.KANBAN_NO,
--		     RE_EXPORT_CD			   = B.RE_EXPORT_CD
-- FROM TB_M_PART_MASTER A 
--   JOIN TB_T_PART_MASTER B 
--   ON B.PART_NO = A.PART_NO 
--  AND B.DOCK_CD  = A.DOCK_CD
--  AND B.SUPPLIER_CD = A.SUPPLIER_CD
--  AND B.SUPPLIER_PLANT_CD = A.SUPPLIER_PLANT_CD

