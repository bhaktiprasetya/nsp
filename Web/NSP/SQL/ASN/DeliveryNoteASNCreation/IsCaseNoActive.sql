DECLARE @@exists BIT;

IF EXISTS (SELECT 1 FROM TB_R_DAILY_ORDER_PART WHERE CASE_NO = @CASE_NO and STATUS < 2)
    SET @@exists = 1;
ELSE
    SET @@exists = 0;

SELECT 
    CASE 
        WHEN @@exists = 1 THEN 'true'
        ELSE 'false'
    END as result;