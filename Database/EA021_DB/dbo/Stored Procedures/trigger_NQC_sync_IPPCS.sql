USE EA021_NSP_DB
DECLARE @PROCESS_ID_ bigint;

EXEC dbo.Sp_NSP_RegisterODBLog
    @FUNCTION_ID = 'NQC02',
    @USER_ID = 'system',
    @PROCESS_ID = @PROCESS_ID_ OUTPUT;

USE EA021_NSP_ODB
EXEC dbo.Sp_NSP_RegisterODBQueue
    @FUNCTION_ID = 'NQC02',
    @FUNCTION_NAME = 'NQC Batch Sync IPPCS',
    @BATCH_NAME = 'NQCSynchronization',
    @CONTROLLER_NAME = 'NQCSynchronization',
    @USER_ID = 'system',
    @PROCESS_ID = @PROCESS_ID_, -- ganti dengan PROCESS_ID dari prosedur log
    @PARAMETER = 'D:\01_projects\nsp\local\EA021_NSP_BATCH\NSPBatch.exe',
    @COMPANY = '1000';


--USE EA021_NSP_DB
--SELECT * FROM TB_R_LOG_H WHERE PROCESS_ID = @PROCESS_ID_
--SELECT * FROM TB_R_LOG_D WHERE PROCESS_ID = @PROCESS_ID_


