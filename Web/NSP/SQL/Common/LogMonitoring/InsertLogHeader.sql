INSERT TB_R_LOG_H
		(  
		   PROCESS_ID  
		  ,FUNCTION_ID  
		  ,MODULE_ID  
		  ,START_DT  
		  ,END_DT  
		  ,PROCESS_STS  
		  ,USER_ID  
		  ,READ_FLAG  
		  ,REMARK  
		 )  
		  VALUES  
		  (  
			@PROCESS_ID  
		  ,@FUNCTION_ID 
		  ,@MODULE_ID 
		  ,GETDATE()  
		  ,GETDATE()  
		  ,'4' 
		  ,@USER_ID 
		  ,@READ_FLAG
		  ,@REMARK
		  )  

SELECT 0