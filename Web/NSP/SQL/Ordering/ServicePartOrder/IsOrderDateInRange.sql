DECLARE
@@days VARCHAR(30) = (select system_value from tb_m_system where 
	system_type = 'SERVICE_ORDER'
	and system_cd = 'ORDER_DATE_RANGE')

IF(select DATEDIFF(day,@ORDER_DT_FR ,@ORDER_DT_TO)) > @@days
BEGIN
SELECT 'please select Order Date from - to maximal '+ CAST(@@days AS VARCHAR) +' days' as result
END
ELSE
SELECT '' as result