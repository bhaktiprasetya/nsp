DECLARE @@exists char;

IF EXISTS (SELECT 1 FROM TB_T_ASN T JOIN TB_R_DAILY_ORDER_PART P ON P.CASE_NO = @CASE_NO)
    SET @@exists = '1';
ELSE
    SET @@exists = '0';

SELECT 
    CASE 
        WHEN @@exists = '1' THEN 'true'
        ELSE ''
    END as result;