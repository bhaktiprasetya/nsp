INSERT INTO [dbo].[TB_M_REPORT_PAINTER_D]
           (
            [NO]
           ,[REPORT_PAINTER_ID]
           ,[PARAMETER_NM]
           ,[VARIABLE_NM]
           ,[MANDATORY_FLAG]
           ,[CREATED_BY]
           ,[CREATED_DT])
     VALUES
           (
           @NO
           ,@REPORT_PAINTER_ID
           ,@PARAMETER_NM
           ,@VARIABLE_NM
           ,@MANDATORY_FLAG
           ,@USERID
           ,GETDATE())