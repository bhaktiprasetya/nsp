INSERT INTO [dbo].[TB_M_REPORT_PAINTER_USER]
           ([REPORT_PAINTER_ID]
           ,[USER_NM]
           ,[CREATED_BY]
           ,[CREATED_DT])
     VALUES
           (@REPORT_PAINTER_ID
           ,@USER_NM
           ,@USERID
           ,GETDATE()
           )