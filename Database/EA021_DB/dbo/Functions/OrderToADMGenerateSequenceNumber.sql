CREATE FUNCTION dbo.OrderToADMGenerateSequenceNumber()
RETURNS VARCHAR(5)
AS
BEGIN
    DECLARE @NextSequence INT;
    DECLARE @SequenceNumber VARCHAR(5);

    -- Get the next sequence number
    SELECT @NextSequence = ISNULL(MAX(RIGHT(RCV_NO, 5)), 0) + 1
    FROM TB_S_ORDER_TO_ADM A;

    -- Format the sequence number to 5 digits
    SET @SequenceNumber = RIGHT('0000' + CAST(@NextSequence AS VARCHAR(5)), 5);

    RETURN @SequenceNumber;
END;