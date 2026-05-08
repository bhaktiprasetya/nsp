DECLARE
@@days VARCHAR(30) = (select system_value from tb_m_system where 
	system_type = 'ASN_INQUIRY'
	and system_cd = 'COMPLETE_DATE_RANGE')

IF(select DATEDIFF(day,@COMPLETE_DT_FR ,@COMPLETE_DT_TO)) > @@days
BEGIN
SELECT 'please select Complete Date from - to maximal '+ CAST(@@days AS VARCHAR) +' days' as result
END
ELSE
SELECT '' as result