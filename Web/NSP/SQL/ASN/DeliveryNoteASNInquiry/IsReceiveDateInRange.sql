DECLARE
@@days VARCHAR(30) = (select system_value from tb_m_system where 
	system_type = 'ASN_INQUIRY'
	and system_cd = 'RECEIVE_DATE_RANGE')

IF(select DATEDIFF(day,@RECEIVE_DT_FR ,@RECEIVE_DT_TO)) > @@days
BEGIN
SELECT 'please select Receive Date from - to maximal '+ CAST(@@days AS VARCHAR) +' days' as result
END
ELSE
SELECT '' as result