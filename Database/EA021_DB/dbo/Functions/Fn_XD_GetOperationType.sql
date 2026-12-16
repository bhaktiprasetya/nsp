-- Operation type mapping from Operation_Type_Matrix_5.xlsx, worksheet "Sheet1".
-- Type 1: N-1 MAX_CASE_DAY / summed CASE_DAY is greater than N.
-- Type 2: N-1 MAX_CASE_DAY / summed CASE_DAY is less than N.
-- Type 3: N-1 MAX_CASE_DAY / summed CASE_DAY equals N.
-- Type 4: PART_NO does not exist in period N-1.
-- Type 5: Active destination code changes between periods (including screen DELETE).
-- Sheet1 target routing: part triggers write KANBAN for types 1-4; destination
-- triggers write Export and GTOPAS actions; type 5 never writes to KANBAN.
-- Inactive part triggers create destination DELETE rows only when CASE_DAY is zero.
-- Candidate parts and unmatched conditions return NULL; callers must skip target writes.
CREATE FUNCTION [dbo].[Fn_XD_GetOperationType]
(
    @PART_NO VARCHAR(15),
    @PERIOD VARCHAR(6),
    @TRIGGER_LEVEL VARCHAR(1), -- 'P' = part, 'D' = destination
    @TRIGGER_SOURCE VARCHAR(10), -- PART, SCREEN, UPLOAD, or DAD
    @ACTION VARCHAR(10),
    @DEST_CODE VARCHAR(7),
    @DEST_CASE_DAY NUMERIC(8,0),
    @INPUT_CHANGED BIT
)
RETURNS VARCHAR(1)
AS
BEGIN
    DECLARE @PREVIOUS_PERIOD CHAR(6) = CONVERT(CHAR(6), DATEADD(MONTH, -1, CONVERT(DATE, @PERIOD + '01', 112)), 112);
    DECLARE @PART_STATUS VARCHAR(1);
    DECLARE @PREVIOUS_MAX_CASE_DAY NUMERIC(8,0);
    DECLARE @CURRENT_MAX_CASE_DAY NUMERIC(8,0);
    DECLARE @PREVIOUS_CASE_DAY NUMERIC(38,0) = 0;
    DECLARE @CURRENT_CASE_DAY NUMERIC(38,0) = 0;
    DECLARE @PART_EXISTS_PREVIOUS BIT = 0;
    IF ISNULL(@INPUT_CHANGED, 0) = 0
        RETURN NULL;

    SELECT @PART_STATUS = C.PART_STATUS,
           @CURRENT_MAX_CASE_DAY = C.MAX_CASE_DAY
    FROM dbo.TB_M_PART_CANDIDATE C
    WHERE C.PART_NO = @PART_NO AND C.PERIOD = @PERIOD;

    IF @PART_STATUS IS NULL
        RETURN NULL;

    SELECT @PREVIOUS_MAX_CASE_DAY = C.MAX_CASE_DAY,
           @PART_EXISTS_PREVIOUS = 1
    FROM dbo.TB_M_PART_CANDIDATE C
    WHERE C.PART_NO = @PART_NO AND C.PERIOD = @PREVIOUS_PERIOD;

    IF @PART_STATUS = '0' -- Candidate
        RETURN NULL;

    IF @TRIGGER_LEVEL = 'P'
    BEGIN
        IF @PART_STATUS <> '1' -- Only Active part-level rows are staged to KANBAN.
            RETURN NULL;

        IF @PART_EXISTS_PREVIOUS = 0
            RETURN '4';

        IF @PREVIOUS_MAX_CASE_DAY > @CURRENT_MAX_CASE_DAY
            RETURN '1';

        IF @PREVIOUS_MAX_CASE_DAY < @CURRENT_MAX_CASE_DAY
            RETURN '2';

        IF @PREVIOUS_MAX_CASE_DAY = @CURRENT_MAX_CASE_DAY
            RETURN '3';

        RETURN NULL;
    END;

    IF @TRIGGER_LEVEL <> 'D'
        RETURN NULL;

    IF @PART_STATUS = '1'
    BEGIN
        IF @ACTION = 'DELETE'
        BEGIN
            IF @TRIGGER_SOURCE = 'SCREEN'
               AND EXISTS (
                   SELECT 1 FROM dbo.TB_M_PART_CANDIDATE_DEST D
                   WHERE D.PART_NO = @PART_NO AND D.PERIOD = @PREVIOUS_PERIOD
                     AND D.DEST_CODE = @DEST_CODE
               )
               AND NOT EXISTS (
                   SELECT 1 FROM dbo.TB_M_PART_CANDIDATE_DEST D
                   WHERE D.PART_NO = @PART_NO AND D.PERIOD = @PERIOD
                     AND D.DEST_CODE = @DEST_CODE
               )
                RETURN '5';

            RETURN NULL;
        END;

        IF @PART_EXISTS_PREVIOUS = 0
            RETURN '4';

        IF EXISTS (
            SELECT 1 FROM dbo.TB_M_PART_CANDIDATE_DEST D
            WHERE D.PART_NO = @PART_NO AND D.PERIOD = @PERIOD
              AND D.DEST_CODE = @DEST_CODE
        )
        AND NOT EXISTS (
            SELECT 1 FROM dbo.TB_M_PART_CANDIDATE_DEST D
            WHERE D.PART_NO = @PART_NO AND D.PERIOD = @PREVIOUS_PERIOD
              AND D.DEST_CODE = @DEST_CODE
        )
            RETURN '5';

        SELECT @PREVIOUS_CASE_DAY = COALESCE(SUM(D.CASE_DAY), 0)
        FROM dbo.TB_M_PART_CANDIDATE_DEST D
        WHERE D.PART_NO = @PART_NO AND D.PERIOD = @PREVIOUS_PERIOD;

        SELECT @CURRENT_CASE_DAY = COALESCE(SUM(D.CASE_DAY), 0)
        FROM dbo.TB_M_PART_CANDIDATE_DEST D
        WHERE D.PART_NO = @PART_NO AND D.PERIOD = @PERIOD;

        IF @PREVIOUS_CASE_DAY > @CURRENT_CASE_DAY
            RETURN '1';

        IF @PREVIOUS_CASE_DAY < @CURRENT_CASE_DAY
            RETURN '2';

        IF @PREVIOUS_CASE_DAY = @CURRENT_CASE_DAY
            RETURN '3';

        RETURN NULL;
    END;

    IF @PART_STATUS = '2'
       AND @TRIGGER_SOURCE IN ('PART', 'DAD')
       AND ISNULL(@DEST_CASE_DAY, -1) = 0
    BEGIN
        IF @PART_EXISTS_PREVIOUS = 0
            RETURN '4';

        SELECT @PREVIOUS_CASE_DAY = COALESCE(SUM(D.CASE_DAY), 0)
        FROM dbo.TB_M_PART_CANDIDATE_DEST D
        WHERE D.PART_NO = @PART_NO AND D.PERIOD = @PREVIOUS_PERIOD;

        SELECT @CURRENT_CASE_DAY = COALESCE(SUM(D.CASE_DAY), 0)
        FROM dbo.TB_M_PART_CANDIDATE_DEST D
        WHERE D.PART_NO = @PART_NO AND D.PERIOD = @PERIOD;

        IF @PREVIOUS_CASE_DAY > @CURRENT_CASE_DAY
            RETURN '1';

        IF @PREVIOUS_CASE_DAY < @CURRENT_CASE_DAY
            RETURN '2';

        IF @PREVIOUS_CASE_DAY = @CURRENT_CASE_DAY
            RETURN '3';
    END;

    RETURN NULL;
END;
