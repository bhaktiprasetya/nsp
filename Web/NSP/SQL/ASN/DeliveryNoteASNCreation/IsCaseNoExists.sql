DECLARE @@exists BIT;

IF EXISTS (SELECT 1 FROM TB_R_PRA_DAILY_ORDER_MANIFEST WHERE SUPPLIER_CD = LEFT(@CASE_NO,4) AND SUPPLIER_PLANT = SUBSTRING(@CASE_NO,5,1))
    SET @@exists = 1;
ELSE
    SET @@exists = 0;

SELECT 
    CASE 
        WHEN @@exists = 1 THEN 'true'
        ELSE 'false'
    END as result;