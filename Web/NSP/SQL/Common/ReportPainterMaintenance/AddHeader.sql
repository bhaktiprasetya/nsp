DECLARE @@SEQ INT, @@REPORT_PAINTER_ID varchar(90)

select @@SEQ = CAST(RIGHT(REPORT_PAINTER_ID,3) AS INT) from TB_M_REPORT_PAINTER_H 
where REPORT_PAINTER_CAT=@REPORT_PAINTER_CAT
AND REPORT_PAINTER_SUB_CAT=@REPORT_PAINTER_SUB_CAT

IF @@SEQ IS NULL
BEGIN
	SET @@SEQ = 0
END

SET @@SEQ = @@SEQ +1

SET @@REPORT_PAINTER_ID = @REPORT_PAINTER_CAT + '-'+@REPORT_PAINTER_SUB_CAT+'-' +RIGHT('000'+CAST(@@SEQ AS VARCHAR(3)),3)


INSERT INTO [dbo].[TB_M_REPORT_PAINTER_H]
           ([REPORT_PAINTER_ID]
           ,[REPORT_PAINTER_NM]
           ,[REPORT_PAINTER_SUB_CAT]
           ,[REPORT_PAINTER_CAT]
           ,[TEXT_QUERY]
           ,[LIMIT_ROW]
           ,[LAST_DOWNLOAD_BY]
           ,[LAST_DOWNLOAD_DT]
           ,[CREATED_BY]
           ,[CREATED_DT]
           ,[CHANGED_BY]
           ,[CHANGED_DT])
     VALUES
           (
			@@REPORT_PAINTER_ID
           ,@REPORT_PAINTER_NM
           ,@REPORT_PAINTER_SUB_CAT
           ,@REPORT_PAINTER_CAT
           ,@TEXT_QUERY
           ,@LIMIT_ROW
           ,null
           ,null
           ,@USERID
           ,GETDATE()
           ,null
           ,null)

SELECT @@REPORT_PAINTER_ID