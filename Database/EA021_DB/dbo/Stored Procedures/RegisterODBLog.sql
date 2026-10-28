/*
    Creates the process log used by BaseController.RegisterODB and writes the
    two "Submitting to Batch Queue" status entries.

    Run in the database used by the application's default DB context, where
    Sp_Common_LogWriteHeader and Sp_Common_LogWriteDetail are available.
*/
CREATE PROCEDURE [dbo].[Sp_NSP_RegisterODBLog]
    @FUNCTION_ID   varchar(50),
    @USER_ID       varchar(100),
    @PROCESS_ID    bigint OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RETURN_VALUE int;
    DECLARE @NR_ERR int;
    DECLARE @MESSAGE_TEXT nvarchar(1000);
    DECLARE @WAITING_MESSAGE_TEXT nvarchar(1100);
    DECLARE @MODULE_ID varchar(2);

    SET @MODULE_ID = LEFT(@FUNCTION_ID, 2);

    EXEC @RETURN_VALUE = [dbo].[Sp_Common_LogWriteHeader]
        @PROCESS_ID = @PROCESS_ID OUTPUT,
        @FUNCTION_ID = @FUNCTION_ID,
        @MODULE_ID = @MODULE_ID,
        @PROCESS_STS = '4', /* In progress */
        @USER_ID = @USER_ID,
        @READ_FLAG = '',
        @REMARK = '';

    SELECT @MESSAGE_TEXT = MSG_TEXT
    FROM dbo.TB_M_MESSAGE
    WHERE MSG_ID = 'MNSPSTD001I';

    /* Matches MessageRepository.getTextMessage("MNSPSTD001I", "Submitting to Batch Queue"). */
    SET @MESSAGE_TEXT = 'MNSPSTD001I: ' + REPLACE(@MESSAGE_TEXT, '{0}', 'Submitting to Batch Queue');
    SET @WAITING_MESSAGE_TEXT = @MESSAGE_TEXT + ' Waiting for Batch Execution.';

    EXEC @RETURN_VALUE = [dbo].[Sp_Common_LogWriteDetail]
        @PROCESS_ID = @PROCESS_ID,
        @USER_ID = @USER_ID,
        @ERR_LOC = 'Batch Queue Registration',
        @MSG_ID = 'MNSPSTD001I',
        @MSG_TEXT = @MESSAGE_TEXT,
        @NR_ERR = @NR_ERR OUTPUT;

    EXEC @RETURN_VALUE = [dbo].[Sp_Common_LogWriteDetail]
        @PROCESS_ID = @PROCESS_ID,
        @USER_ID = @USER_ID,
        @ERR_LOC = 'Batch Queue Registration',
        @MSG_ID = 'MNSPSTD001I',
        @MSG_TEXT = @WAITING_MESSAGE_TEXT,
        @NR_ERR = @NR_ERR OUTPUT;

    SELECT @PROCESS_ID AS PROCESS_ID;
END;
GO
