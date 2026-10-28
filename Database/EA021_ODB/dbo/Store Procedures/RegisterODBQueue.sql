/*
    Inserts the ODB batch queue row used by BaseController.RegisterODB.
    Run in the ODB database where TB_R_BATCH_QUEUE is available.
*/
CREATE PROCEDURE [dbo].[Sp_NSP_RegisterODBQueue]
    @FUNCTION_ID   varchar(50),
    @FUNCTION_NAME varchar(200) = NULL,
    @BATCH_NAME    varchar(200) = NULL,
    @CONTROLLER_NAME varchar(200),
    @USER_ID       varchar(100),
    @PROCESS_ID    varchar(50),
    @PARAMETER     nvarchar(max) = NULL,
    @COMPANY       varchar(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @BATCH_ID varchar(200);
    DECLARE @SCREEN_ID varchar(200);
    DECLARE @QUEUE_PARAMETER nvarchar(max);

    SET @BATCH_ID = COALESCE(@BATCH_NAME, @FUNCTION_ID);
    SET @SCREEN_ID = @CONTROLLER_NAME;
    IF NULLIF(@FUNCTION_NAME, '') IS NULL AND NULLIF(@BATCH_NAME, '') IS NULL
        SET @SCREEN_ID = @FUNCTION_ID;
    SET @QUEUE_PARAMETER = @BATCH_ID + '#:#' + @USER_ID + '#:#' + @PROCESS_ID
        + '#:#' + COALESCE(@PARAMETER, '') + '#:#' + @COMPANY + '#:#';

    INSERT INTO dbo.TB_R_BATCH_QUEUE
    (
        QUEUE_NO,
        PROJECT_CODE,
        BATCH_ID,
        REQUEST_ID,
        REQUEST_DATE,
        REQUEST_BY,
        SUPPORT_ID,
        PARAMETER
    )
    VALUES
    (
        @PROCESS_ID,
        'NSP',
        @SCREEN_ID,
        'BATCH',
        GETDATE(),
        @USER_ID,
        NULL,
        @QUEUE_PARAMETER
    );
END;
GO
