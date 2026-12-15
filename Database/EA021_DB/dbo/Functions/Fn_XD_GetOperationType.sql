-- Operation type mapping for Cross Dock AP POLE KANBAN staging.
-- Matrix source: Operation_Type_Matrix_5.xlsx, worksheet "Matrix", selection rules B64:I71.
-- Rule order is first-match-wins. Worksheet "Matrix" is used as the detailed rule set for
-- destination-only type 5 cases; callers must skip the target write when this function returns NULL.
--
-- 1. Candidate parts, inactive parts that remain inactive, and no-op/Min MAD-only changes: no row.
-- 2. No successful AP POLE KANBAN send yet (types 1-4): first send, type 4.
-- 3. New Max Case/Day is lower than the prior value: type 1.
-- 4. New Max Case/Day is higher than the prior value: type 2.
-- 5. Max is unchanged and PCS/Case, part status, or AP POLE period changes: type 3.
-- 6. Only destination allocation changed: type 5.
CREATE FUNCTION [dbo].[Fn_XD_GetOperationType]
(
    @PART_NO VARCHAR(15),
    @PERIOD VARCHAR(6),
    @OLD_MAX_CASE_DAY NUMERIC(8,0),
    @NEW_MAX_CASE_DAY NUMERIC(8,0),
    @OLD_PCS_CASE NUMERIC(8,0),
    @NEW_PCS_CASE NUMERIC(8,0),
    @OLD_PART_STATUS VARCHAR(1),
    @NEW_PART_STATUS VARCHAR(1),
    @DESTINATION_CHANGED BIT
)
RETURNS VARCHAR(1)
AS
BEGIN
    DECLARE @HAS_RECEIVED_MAX BIT = 0;
    DECLARE @HAS_RECEIVED_PERIOD BIT = 0;
    DECLARE @IS_NEW_APPOLE_PERIOD BIT = 0;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.TB_H_STG_APPOLE_KANBAN H
        WHERE H.PART_NO = @PART_NO
          AND H.SYNC_STATUS = '2'
          AND H.OPERATION_TYPE IN ('1', '2', '3', '4')
    )
        SET @HAS_RECEIVED_MAX = 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.TB_H_STG_APPOLE_KANBAN H
        WHERE H.PART_NO = @PART_NO
          AND H.PERIOD = @PERIOD
          AND H.SYNC_STATUS = '2'
          AND H.OPERATION_TYPE IN ('1', '2', '3', '4')
    )
        SET @HAS_RECEIVED_PERIOD = 1;

    IF @HAS_RECEIVED_MAX = 1 AND @HAS_RECEIVED_PERIOD = 0
        SET @IS_NEW_APPOLE_PERIOD = 1;

    IF @NEW_PART_STATUS = '0'
        RETURN NULL;

    IF @OLD_PART_STATUS = '2' AND @NEW_PART_STATUS = '2'
        RETURN NULL;

    IF @DESTINATION_CHANGED = 0
       AND @IS_NEW_APPOLE_PERIOD = 0
       AND @OLD_MAX_CASE_DAY = @NEW_MAX_CASE_DAY
       AND @OLD_PCS_CASE = @NEW_PCS_CASE
       AND ISNULL(@OLD_PART_STATUS, '') = ISNULL(@NEW_PART_STATUS, '')
        RETURN NULL;

    IF @HAS_RECEIVED_MAX = 0
        RETURN '4';

    IF @OLD_MAX_CASE_DAY > @NEW_MAX_CASE_DAY
        RETURN '1';

    IF @OLD_MAX_CASE_DAY < @NEW_MAX_CASE_DAY
        RETURN '2';

    IF @OLD_MAX_CASE_DAY = @NEW_MAX_CASE_DAY
       AND
       (
           ISNULL(@OLD_PCS_CASE, -1) <> ISNULL(@NEW_PCS_CASE, -1)
           OR ISNULL(@OLD_PART_STATUS, '') <> ISNULL(@NEW_PART_STATUS, '')
           OR @IS_NEW_APPOLE_PERIOD = 1
       )
        RETURN '3';

    IF @DESTINATION_CHANGED = 1
       AND @OLD_MAX_CASE_DAY = @NEW_MAX_CASE_DAY
       AND @OLD_PCS_CASE = @NEW_PCS_CASE
       AND ISNULL(@OLD_PART_STATUS, '') = ISNULL(@NEW_PART_STATUS, '')
        RETURN '5';

    RETURN NULL;
END;
