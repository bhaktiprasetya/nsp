CREATE   PROCEDURE [dbo].[SP_MD03_PartMasterMaintenance_Upload]
    @PROCESS_ID bigint = 4,
    @USER_ID VARCHAR(20) = 'SYSTEM',
    @ERR_FLAG VARCHAR(1) = '0' OUTPUT,
    @RESULT INT = 0 OUTPUT
AS
BEGIN --begin at the first 
  DECLARE  @PROCESS_STATUS VARCHAR(10)
        ,@CURRENT_DATE VARCHAR (6) = (SELECT CONVERT(VARCHAR(6),GETDATE(),112))
        ,@TOT_REC INT
        ,@TOT_ERROR INT
        ,@TOT_SUCCESS INT
        ,@TOTAL INT
        ,@PROCESS_LOC VARCHAR(MAX)
        ,@MODULE_ID VARCHAR(15)
        ,@REMARK VARCHAR(10)
        ,@PROCESS_ERR VARCHAR(MAX)
        ,@PROCESS_STS VARCHAR(1)
        ,@READ_FLAG CHAR(1)
        ,@CURR_DATE VARCHAR(30)
        ,@PROCESS_NAME VARCHAR(MAX) = 'Part Master Maintenance Upload'
        ,@FUNCTION_LOCKED BIT = 0
        ,@RUN_PROCESS_ID VARCHAR(MAX)
        ,@MSG_ID VARCHAR(20)
        ,@MSG_TXT VARCHAR(MAX)
        ,@LINE_NO NUMERIC(16,0)
        ,@PARAM varchar(max)
        ,@ERR_LOC VARCHAR(20) = 'Lock Checking'
        ,@BASIC_ERR_CHECK VARCHAR(1) = '0'
        ,@MSG_TYPE VARCHAR (10)
        ,@FUNCTION_ID VARCHAR (12) = 'MD03'        
        ,@NR_ERR INT = NULL
        ,@LOCK_REF VARCHAR(50)
        ,@KANBAN_ADDRESS_CKD VARCHAR(MAX)
        ,@ROW_COUNT INT;


   BEGIN TRY -- begin try
   --commanded 1
      SET @LOCK_REF = @FUNCTION_ID
     EXEC [dbo].Sp_Common_LockingProcess @PROCESS_ID, @FUNCTION_ID, @LOCK_REF, @USER_ID,'',@PROCESS_ERR,@PROCESS_STS OUTPUT;

     IF @PROCESS_STS != '0'    --2
     BEGIN--2 begin
         SET @RESULT = 1
     END--2
     ELSE --2 else
     BEGIN--2
         SET @RESULT = 0
         SET @FUNCTION_LOCKED = 1;        
     END--2 end   
    --commanded 1
    --start here

    -- IF @RESULT = 0
    -- BEGIN
         -- --check if the file has any data at all
        -- if (select count(1) from TB_T_ASN_UPLOAD) = 0 
        -- begin
            -- set @RESULT = 1
            -- set @PROCESS_STS = '1'
            -- EXEC [Sp_Common_GetMessage] 'MNSPSTD006E', @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
            -- EXEC [Sp_Common_LogWriteDetail] @PROCESS_ID, @USER_ID, 'Basic validation', 'MNSPSTD006E', @MSG_TXT, @NR_ERR OUTPUT            
        -- end
    -- end
    --
     --start main upload MNSPSTD002I
    IF @RESULT = 0--3
    BEGIN--3 begin
          PRINT 'Debug Begin 3'
        -- UPDATE A
        -- SET ERR_FLAG = 'N' 
        -- FROM TB_T_ASN_UPLOAD A

        -- SELECT A.* INTO ##T_ASN_UPLOAD 
        -- FROM TB_T_ASN_UPLOAD A

        /*
        1. Mandatory Checking Validation (If Failed Stop the Process)
        */
        -- Null or Blank Check
        DROP TABLE IF EXISTS ##TMPMandatoryChecking
        SELECT * INTO ##TMPMandatoryChecking
          FROM TB_T_PART_UPLOAD T
         WHERE PROCESS_ID = @PROCESS_ID
           AND 
               (
                COALESCE(T.PART_NO,'')           = ''   OR
                COALESCE(T.PART_NAME,'')         = ''   OR
                COALESCE(T.COO,'')               = ''   OR
                COALESCE(T.SUPPLIER_CD,'')       = ''   OR
                COALESCE(T.SUPPLIER_PLANT_CD,'') = ''   OR
                COALESCE(T.SUB_SUPPLIER_CD,'')   = ''   OR
                COALESCE(T.DOCK_CD,'')           = ''   OR
                COALESCE(T.VALID_FROM,NULL)      = NULL
                 )
            PRINT 'Debug After Select Error'
            
        -- Insert log checking basic validation
        EXEC [Sp_Common_GetMessage] 'MNSPSTD002I', @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
        SET @MSG_TXT =  REPLACE(@MSG_TXT,'{0}','Checking Basic Validation')
        EXEC [Sp_Common_LogWriteDetail] @PROCESS_ID, @USER_ID, 'Checking Basic Validation', 'MNSPSTD002I', @MSG_TXT, @NR_ERR OUTPUT
        
        IF EXISTS (SELECT 1 FROM ##TMPMandatoryChecking T)--4
        BEGIN--4 begin
                PRINT 'Debug 6  Mandatory Checking Validation'
            
                SET @ERR_FLAG = '1'
                SET @BASIC_ERR_CHECK = '1'
                
                SET @PROCESS_LOC = 'Mandatory Checking';
                SET @MSG_ID = 'MNSPASN001E';
                PRINT 'Debug 6.1  Mandatory Checking Validation'
                PRINT @ERR_FLAG
                EXEC [Sp_Common_GetMessage] @MSG_ID, @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
                PRINT 'Debug 6.2  Mandatory Checking Validation'
                INSERT INTO TB_R_LOG_D ([PROCESS_ID],[USER_ID],[SEQ_NO],[ERR_DT],[LOC],[MSG_ID],[MSG_TYPE],[MSG_TEXT])
                
                SELECT @PROCESS_ID, 
                       @USER_ID, 
                       ROW_NUMBER() OVER (ORDER BY PROCESS_ID) + (SELECT MAX(SEQ_NO) 
                                                                    FROM TB_R_LOG_D 
                                                                   WHERE PROCESS_ID = @PROCESS_ID), 
                       GETDATE(), 
                       @PROCESS_LOC, 
                       @MSG_ID, 
                       @MSG_TYPE, 
                       REPLACE(REPLACE(@MSG_TXT, '{0}', CASE 
                       WHEN ISNULL(PART_NO, '')             = ''    THEN 'Part No, '
                       WHEN ISNULL(PART_NAME, '')           = ''    THEN 'Part Name, '
                       WHEN ISNULL(COO, '')                 = ''    THEN 'COO, '
                       WHEN ISNULL(SUPPLIER_CD, '')         = ''    THEN 'Supplier Cd, '
                       WHEN ISNULL(SUPPLIER_PLANT_CD, '')   = ''    THEN 'Supplier Plant Cd, '
                       WHEN ISNULL(SUB_SUPPLIER_CD, '')     = ''    THEN 'Sub Supplier Cd, '
                       WHEN ISNULL(DOCK_CD, '')             = ''    THEN 'Dock Cd, '
                       WHEN ISNULL(VALID_FROM, NULL)        = NULL  THEN 'Case No, '
                       END), '{1}', '[' + CAST(SEQ_NO AS VARCHAR) + '] ')
                  FROM ##TMPMandatoryChecking            
                  PRINT 'Debug 6.3  Mandatory Checking Validation'
        END--4 end
        ELSE
        BEGIN
            EXEC [Sp_Common_GetMessage] 'MNSPSTD013I', @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
            SET @MSG_TXT =  REPLACE(@MSG_TXT,'{0}','Successfully mandatory checking validation')
            EXEC [Sp_Common_LogWriteDetail] @PROCESS_ID, @USER_ID, 'Checking Basic Validation', 'MNSPSTD013I', @MSG_TXT, @NR_ERR OUTPUT
        END
        /*
        2. Format Checking Save
        */

        -- EXEC [Sp_Common_GetMessage] 'MNSPSTD002I', @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
        -- SET @MSG_TXT =  REPLACE(@MSG_TXT,'{0}','length and format data checking')
        -- EXEC [Sp_Common_LogWriteDetail] @PROCESS_ID, @USER_ID, 'Exec Length and format data checking', 'MNSPSTD002I', @MSG_TXT, @NR_ERR OUTPUT

        DROP TABLE IF EXISTS ##TMPFormatChecking
        SELECT * INTO ##TMPFormatChecking
          FROM TB_T_PART_UPLOAD T
         WHERE (
                LEN(T.PART_NO)              > 15  OR 
                LEN(T.PART_NAME)            > 100 OR 
                LEN(T.COO)                  > 25  OR 
                LEN(T.SUPPLIER_CD)          > 4   OR 
                LEN(T.SUPPLIER_PLANT_CD)    > 1   OR 
                LEN(T.SUB_SUPPLIER_CD)      > 4   OR 
                LEN(T.DOCK_CD)              > 2
            )

        IF EXISTS (SELECT 1 FROM ##TMPFormatChecking)--5        
        BEGIN--5 begin

            PRINT 'Debug 8 Length Checking Validation'
            SET @ERR_FLAG = '1'
            SET @BASIC_ERR_CHECK = '1'
            SET @PROCESS_LOC = 'Length Check Error';
            SET @MSG_ID = 'MNSPASN004E';
            
            EXEC [Sp_Common_GetMessage] @MSG_ID, @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
            
            INSERT INTO TB_R_LOG_D ([PROCESS_ID],[USER_ID],[SEQ_NO],[ERR_DT],[LOC],[MSG_ID],[MSG_TYPE],[MSG_TEXT])
            
            SELECT @PROCESS_ID, 
                   @USER_ID, 
                   ROW_NUMBER() OVER (ORDER BY PROCESS_ID) + (SELECT MAX(SEQ_NO) 
                                                                FROM TB_R_LOG_D 
                                                              WHERE PROCESS_ID = @PROCESS_ID), GETDATE(), 
                                                                    @PROCESS_LOC, @MSG_ID, @MSG_TYPE, REPLACE(REPLACE(REPLACE(@MSG_TXT, '{1}', CASE 
                                                                    WHEN LEN(PART_NO)            > 15  THEN 'Part No '
                                                                    WHEN LEN(PART_NAME)          > 100 THEN 'Part Name '
                                                                    WHEN LEN(COO)                > 25  THEN 'COO '
                                                                    WHEN LEN(SUPPLIER_CD)        > 4   THEN 'Supplier Cd '
                                                                    WHEN LEN(SUPPLIER_PLANT_CD)  > 1   THEN 'Supplier Plant Cd ' 
                                                                    WHEN LEN(SUB_SUPPLIER_CD)    > 4   THEN 'Sub Supplier Cd '
                                                                    WHEN LEN(DOCK_CD)            > 2   THEN 'Dock Cd 'END), '{2}', CASE
                                                                    WHEN LEN(PART_NO)            > 15  THEN '15 '
                                                                    WHEN LEN(PART_NAME)          > 100 THEN '20 '
                                                                    WHEN LEN(COO)                > 25  THEN '9 '
                                                                    WHEN LEN(SUPPLIER_CD)        > 4   THEN '10 '
                                                                    WHEN LEN(SUPPLIER_PLANT_CD)  > 1   THEN '2' 
                                                                    WHEN LEN(SUB_SUPPLIER_CD)    > 4   THEN '25 '
                                                                    WHEN LEN(DOCK_CD)            > 2   THEN '25 'END), '{0}', CASE 
                                                                    WHEN LEN(PART_NO)            > 15  THEN '[' + CAST(SEQ_NO AS VARCHAR) + '] '
                                                                    WHEN LEN(PART_NAME)          > 100 THEN '[' + CAST(SEQ_NO AS VARCHAR) + '] '
                                                                    WHEN LEN(COO)                > 25  THEN '[' + CAST(SEQ_NO AS VARCHAR) + '] '
                                                                    WHEN LEN(SUPPLIER_CD)        > 4   THEN '[' + CAST(SEQ_NO AS VARCHAR) + '] '
                                                                    WHEN LEN(SUPPLIER_PLANT_CD)  > 1   THEN '[' + CAST(SEQ_NO AS VARCHAR) + '] '
                                                                    WHEN LEN(SUB_SUPPLIER_CD)    > 4   THEN '[' + CAST(SEQ_NO AS VARCHAR) + '] ' 
                                                                    WHEN LEN(DOCK_CD)            > 2   THEN '[' + CAST(SEQ_NO AS VARCHAR) + '] ' END)
              FROM ##TMPFormatChecking
             PRINT 'Debug 8 Format Length ValidatioN2'
        END--5 end
        ELSE
        BEGIN
            EXEC [Sp_Common_GetMessage] 'MNSPSTD013I', @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
            SET @MSG_TXT =  REPLACE(@MSG_TXT,'{0}','Successfully length and data type checking validation')
            EXEC [Sp_Common_LogWriteDetail] @PROCESS_ID, @USER_ID, 'Checking Basic Validation', 'MNSPSTD013I', @MSG_TXT, @NR_ERR OUTPUT
        END
        
        /*
        3. Business Process
        */
        IF (@ERR_FLAG != '1')--6
        BEGIN--6 begin
            EXEC [Sp_Common_GetMessage] 'MNSPSTD002I', @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
            SET @MSG_TXT =  REPLACE(@MSG_TXT,'{0}','Insert Data into TB_T_PART_MASTER')
            EXEC [Sp_Common_LogWriteDetail] @PROCESS_ID, @USER_ID, 'Insert data into TB_T_PART_MASTER', 'MNSPSTD002I', @MSG_TXT, @NR_ERR OUTPUT
                PRINT 'UPDATE'
                INSERT INTO TB_T_PART_MASTER(
                            PART_NO,
                            PART_NAME,
                            COO,
                            SUPPLIER_CD,
                            SUPPLIER_PLANT_CD,
                            SUB_SUPPLIER_CD,
                            SUB_SUPPLIER_PLANT_CD,
                            PCK_TYPE,
                            KANBAN_QTY,
                            KANBAN_NO,
                            DOCK_CD,
                            DG_FLAG,
                            SYNC_DATE,
                            VALID_FROM,
                            VALID_TO,
                            LOCATION_GROUP_CD,
                            PALLETIZE_CD,
                            CREATED_DT,
                            CREATED_BY,
                            MAINTAIN_STS,
                            SEND_TO_IFAST_DT,
                            SEND_TO_IFAST_FLAG,
                            SEND_TO_IPPCS_DT,
                            SEND_TO_IPPCS_FLAG,
                            SEND_TO_SPEX_DT,
                            SEND_TO_SPEX_FLAG,
                            RE_EXPORT_CD,
                            CAR_FAMILY_CD,
                            CHANGED_DT,
                            CHANGED_BY
                            )
                     SELECT PART_NO,
                            PART_NAME,
                            COO,
                            SUPPLIER_CD,
                            SUPPLIER_PLANT_CD,
                            SUB_SUPPLIER_CD,
                            SUB_SUPPLIER_PLANT_CD,
                            PCK_TYPE,
                            KANBAN_QTY,
                            KANBAN_NO,
                            DOCK_CD,
                            DG_FLAG,
                            SYNC_DATE,
                            VALID_FROM,
                            VALID_TO,
                            LOCATION_GROUP_CD,
                            PALLETIZE_CD,
                            CREATED_DT,
                            CREATED_BY,
                            MAINTAIN_STS,
                            SEND_TO_IFAST_DT,
                            SEND_TO_IFAST_FLAG,
                            SEND_TO_IPPCS_DT,
                            SEND_TO_IPPCS_FLAG,
                            SEND_TO_SPEX_DT,
                            SEND_TO_SPEX_FLAG,
                            RE_EXPORT_CD,
                            CAR_FAMILY_CD,
                            CHANGED_DT,
                            CHANGED_BY
                       FROM TB_T_PART_UPLOAD
                       
                    
                    SET @ROW_COUNT = (SELECT COUNT(*) 
                                        FROM TB_T_PART_UPLOAD)
                    
                    EXEC [Sp_Common_GetMessage] 'MNSPSTD013I', @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
                    SET @MSG_TXT =  REPLACE(@MSG_TXT,'{0}',CONCAT('Successfully Insert ',CAST(@ROW_COUNT AS VARCHAR),' Data into TB_T_PART_MASTER'))
                    EXEC [Sp_Common_LogWriteDetail] @PROCESS_ID, @USER_ID, 'Insert data into TB_T_PART_MASTER', 'MNSPSTD013I', @MSG_TXT, @NR_ERR OUTPUT
                    
                    
            END--6 end
        END --3 end
    

        -- release lock
     IF @FUNCTION_LOCKED = 1
     BEGIN
         EXEC [dbo].Sp_Common_UnlockFunction @PROCESS_ID, @FUNCTION_ID;
         SELECT @TOT_ERROR = COUNT(1) FROM TB_T_ASN_UPLOAD WHERE PROCESS_ID = @PROCESS_ID AND ERR_FLAG = 'Y'
         IF @TOT_ERROR > 0
         BEGIN
           SET @PROCESS_STS = 1
         END                
    END
    
   EXEC [dbo].Sp_Common_LogWriteFinish @PROCESS_ID,@USER_ID,  @PROCESS_NAME, @PROCESS_STS , @NR_ERR;
   END TRY --end try
   BEGIN CATCH -- begin catch
    PRINT 'Debug CATCH ERROR'

        SET @PROCESS_LOC = 'System Error';
        SET @MSG_ID = 'MNSPSTD003I';
        SET @MSG_TXT = error_message();
        EXEC [dbo].Sp_Common_LogWriteDetail @PROCESS_ID,@USER_ID, @PROCESS_LOC, @MSG_ID, @MSG_TXT, @NR_ERR;
        
        print error_message()

        SET @RESULT = 2
        SET @PROCESS_STS = '2'

        EXEC [Sp_Common_GetMessage] @MSG_ID, @MSG_TXT OUTPUT, @MSG_TYPE OUTPUT, @NR_ERR OUTPUT
        SET @MSG_TXT = REPLACE(@MSG_TXT,'{0}',@PROCESS_NAME)
        EXEC [dbo].Sp_Common_LogWriteFinish @PROCESS_ID,@USER_ID,  @PROCESS_NAME, @PROCESS_STS , @NR_ERR;
        PRINT 'Debug CATCH ERROR1'
        PRINT @PROCESS_STS
  END CATCH --end catch
END -- begin at the first end