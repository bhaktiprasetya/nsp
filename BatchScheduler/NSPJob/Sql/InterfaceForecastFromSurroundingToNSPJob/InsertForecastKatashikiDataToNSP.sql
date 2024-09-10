DECLARE
@@PROCESS_LOC  VARCHAR(MAX),               
@@MSG_ID VARCHAR(20),                
@@MSG_TXT VARCHAR(MAX),
@@MSG_TYPE  VARCHAR(1) = 'E',
@@NR_ERR INT = NULL 

IF NOT EXISTS(SELECT 1 FROM #TEMP_TB_T_H0252_PRELIMINARY_CAL A
WHERE A.DT_REQUEST_MONTH = CONCAT(YEAR(GETDATE()),FORMAT(DATEADD(month, 1,(GETDATE())),'MM'))
)
BEGIN
   
   SET @@PROCESS_LOC = 'Checking Request Month';                
   SET @@MSG_ID = 'MNSPSTD013E'; 
   SET @@MSG_TXT = '';  
   
   EXEC [Sp_Common_GetMessage] @@MSG_ID, @@MSG_TXT OUTPUT, @@MSG_TYPE OUTPUT, @@NR_ERR OUTPUT          
   INSERT INTO TB_R_LOG_D ([PROCESS_ID],[USER_ID],[SEQ_NO],[ERR_DT],[LOC],[MSG_ID],[MSG_TYPE],[MSG_TEXT])          
   SELECT DISTINCT      
    @processId,           
    @UserId,           
    ROW_NUMBER() OVER (ORDER BY @processId) + (SELECT MAX(SEQ_NO) FROM TB_R_LOG_D WHERE PROCESS_ID = @processId),           
    GETDATE(),           
    @@PROCESS_LOC,           
    @@MSG_ID,           
    @@MSG_TYPE,          
    REPLACE(@@MSG_TXT,'{0}', 'Request month = '+ CONCAT(YEAR(GETDATE()),FORMAT(DATEADD(month, 1,(GETDATE())),'MM')) +' not exist')	
END
ELSE
BEGIN
   
   SET @@PROCESS_LOC = 'Checking Request Month';                
   SET @@MSG_ID = 'MNSPSTD013I'; 
   SET @@MSG_TXT = '';  
   
   EXEC [Sp_Common_GetMessage] @@MSG_ID, @@MSG_TXT OUTPUT, @@MSG_TYPE OUTPUT, @@NR_ERR OUTPUT          
   INSERT INTO TB_R_LOG_D ([PROCESS_ID],[USER_ID],[SEQ_NO],[ERR_DT],[LOC],[MSG_ID],[MSG_TYPE],[MSG_TEXT])          
   SELECT DISTINCT      
    @processId,           
    @UserId,           
    ROW_NUMBER() OVER (ORDER BY @processId) + (SELECT MAX(SEQ_NO) FROM TB_R_LOG_D WHERE PROCESS_ID = @processId),           
    GETDATE(),           
    @@PROCESS_LOC,           
    @@MSG_ID,           
    @@MSG_TYPE,          
    REPLACE(@@MSG_TXT,'{0}', 'Request month = '+ CONCAT(YEAR(GETDATE()),FORMAT(DATEADD(month, 1,(GETDATE())),'MM')) +' exist')	
END


DELETE FROM TB_T_H0252_PRELIMINARY_CAL
INSERT INTO TB_T_H0252_PRELIMINARY_CAL
           (MAKER_CD
           ,PART_NO
           ,DEPOT_CD
           ,DT_REQUEST_MONTH
           ,ORIGINAL_POQ
           ,DAILY_POQ
           ,MONTHLY_FORECAST_QTY
           ,DAILY_KANBAN_QTY
           ,DAILY_KANBAN_UPPER_LIMIT_QTY
           ,DAILY_KANBAN_LOWER_LIMIT_QTY
           ,PRELIMINARY_ORD_DEPOT_CD
           ,SUPPLIER_CD
           ,SUPPLIER_NAME
           ,PRELIMINARY_ORD_OUTPUT_CTRL_CD
           ,PRELIMINARY_ORD_OUTPUT_MONTH
           ,FACTORY_CD
           ,PRODUCT_CD
           ,SUPPLIER_PART_NO
           ,BACK_NO
           ,PROCUREMENT_CTRL_CD
           ,DELIVERY_UNIT
           ,N1_PRELIMINARY_ORD_QTY
           ,N2_PRELIMINARY_ORD_QTY
           ,N3_PRELIMINARY_ORD_QTY
           ,N4_PRELIMINARY_ORD_QTY
           ,N5_PRELIMINARY_ORD_QTY
           ,N6_PRELIMINARY_ORD_QTY
           ,IMPORT_CD
           ,PO_CYCLE_CD
           ,KANBAN_CYCLE_STANDARD
           ,STANDARD_STOCK_DAYS
           ,SS_DEMAND_DAYS
           ,SS_DEMAND_QTY
           ,SS_LT_DAYS
           ,SS_LT_QTY
           ,KANBAN_UPPER_LIMIT_RATIO
           ,KANBAN_LOWER_LIMIT_RATIO
           ,HEIJUNKA_LEVELLING_CD
           ,FIXED_KANBAN_QTY
           ,DEPOT_CALENDAR_CD
           ,SUPPLIER_CALENDAR_CD
           ,RECEIVING_CONTAINER_BOX_CD
           ,DELIVERY_LT_STD
           ,PROCUREMENT_DIV_CD
           ,PROCUREMENT_OPERATOR_ID
           ,CAR_FAMILY_CD
           ,SEND_FLAG_TO_IPPCS
           ,SEND_FLAG_TO_NSP)
     SELECT 
           MAKER_CD
           ,PART_NO
           ,DEPOT_CD
           ,DT_REQUEST_MONTH
           ,ORIGINAL_POQ
           ,CEILING(DAILY_POQ)
           ,MONTHLY_FORECAST_QTY
           ,DAILY_KANBAN_QTY
           ,DAILY_KANBAN_UPPER_LIMIT_QTY
           ,DAILY_KANBAN_LOWER_LIMIT_QTY
           ,PRELIMINARY_ORD_DEPOT_CD
           ,SUPPLIER_CD
           ,SUPPLIER_NAME
           ,PRELIMINARY_ORD_OUTPUT_CTRL_CD
           ,PRELIMINARY_ORD_OUTPUT_MONTH
           ,FACTORY_CD
           ,PRODUCT_CD
           ,SUPPLIER_PART_NO
           ,BACK_NO
           ,PROCUREMENT_CTRL_CD
           ,DELIVERY_UNIT
           ,N1_PRELIMINARY_ORD_QTY
           ,N2_PRELIMINARY_ORD_QTY
           ,N3_PRELIMINARY_ORD_QTY
           ,N4_PRELIMINARY_ORD_QTY
           ,N5_PRELIMINARY_ORD_QTY
           ,N6_PRELIMINARY_ORD_QTY
           ,IMPORT_CD
           ,PO_CYCLE_CD
           ,KANBAN_CYCLE_STD
           ,STANDARD_STOCK_DAYS
           ,SS_DEMAND_DAYS
           ,SS_DEMAND_QTY
           ,SS_LT_DAYS
           ,SS_LT_QTY
           ,KANBAN_UPPER_LIMIT_RATIO
           ,KANBAN_LOWER_LIMIT_RATIO
           ,HEIJUNKA_LEVELLING_CD
           ,FIXED_KANBAN_QTY
           ,DEPOT_CALENDAR_CD
           ,SUPPLIER_CALENDAR_CD
           ,RECEIVING_CONTAINER_BOX_CD
           ,DELIVERY_LT_STD
           ,PROCUREMENT_DIV_CD
           ,PROCUREMENT_OPERATOR_ID
           ,CAR_FAMILY_CD
           ,'N'
           ,'Y'
      FROM #TEMP_TB_T_H0252_PRELIMINARY_CAL