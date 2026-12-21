CREATE PROCEDURE [dbo].[SP_ASN02_ValidateGenerateCaseLabel]
    @SUPPLIER_CD VARCHAR(6),
    @DOCK_CD VARCHAR(4),
    @QTY INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SUPPLIER VARCHAR(4) = LEFT(@SUPPLIER_CD, 4),
            @PLANT VARCHAR(1) = RIGHT(@SUPPLIER_CD, 1),
            @PALLETIZE VARCHAR(1) = LEFT(@DOCK_CD, 1),
            @AVAILABLE_COUNT INT = 0,
            @ERROR_CODE INT = 0,
            @ERROR_MESSAGE NVARCHAR(255) = N'Success';

    IF @QTY IS NULL OR @QTY <= 0
    BEGIN
        SET @ERROR_CODE = 3;
        SET @ERROR_MESSAGE = N'Quantity must be greater than 0.';
    END
    ELSE IF @QTY > 100
    BEGIN
        SET @ERROR_CODE = 4;
        SET @ERROR_MESSAGE = N'Quantity cannot exceed 100 per request.';
    END
    ELSE IF NOT EXISTS
    (
        SELECT 1 FROM dbo.TB_R_CASE_LABEL_LAST_SEQ
        WHERE SUPPLIER_CD = @SUPPLIER AND SUPPLIER_PLANT_CD = @PLANT
          AND INITIAL_PALLETIZE = @PALLETIZE
    )
    BEGIN
        SET @ERROR_CODE = 1;
        SET @ERROR_MESSAGE = N'No case label sequences found for this supplier/dock combination. Please initialize the sequences first.';
    END
    ELSE
    BEGIN
        SELECT @AVAILABLE_COUNT = COUNT(*)
        FROM dbo.TB_R_CASE_LABEL_LAST_SEQ L
        WHERE L.SUPPLIER_CD = @SUPPLIER AND L.SUPPLIER_PLANT_CD = @PLANT
          AND L.INITIAL_PALLETIZE = @PALLETIZE AND L.ASN_LAST_SEQ IS NULL
          AND (L.USED_FLAG IS NULL OR L.USED_FLAG = '0') AND LEN(L.CASE_LABEL_LAST_SEQ) = 2
          AND L.CHANGED_BY IS NULL AND L.CHANGED_DT IS NULL
          AND NOT EXISTS
          (
              SELECT 1 FROM dbo.TB_R_INSTRUCTION_D D
              WHERE D.CASE_NO = L.SUPPLIER_CD + L.SUPPLIER_PLANT_CD + L.INITIAL_PALLETIZE + L.CASE_LABEL_LAST_SEQ
          );

        IF @AVAILABLE_COUNT < @QTY
        BEGIN
            SET @ERROR_CODE = 2;
            SET @ERROR_MESSAGE = N'The available case labels ' + CONVERT(NVARCHAR(10), @AVAILABLE_COUNT)
                + N', are less than request quantity: ' + CONVERT(NVARCHAR(10), @QTY);
        END;
    END;

    SELECT @ERROR_CODE AS ErrorCode, @ERROR_MESSAGE AS ErrorMessage,
           @AVAILABLE_COUNT AS AvailableCount, @QTY AS RequestedQuantity;
    RETURN @ERROR_CODE;
END;
