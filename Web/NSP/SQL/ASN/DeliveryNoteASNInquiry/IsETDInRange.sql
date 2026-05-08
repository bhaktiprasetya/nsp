DECLARE
@@days VARCHAR(30) = (select system_value from tb_m_system where 
	system_type = 'ASN_INQUIRY'
	and system_cd = 'ETD_RANGE')

IF(select DATEDIFF(day,@ETD_FR ,@ETD_TO)) > @@days
BEGIN
SELECT 'please select ETD from - to maximal ' + CAST(@@days AS VARCHAR) +' days' as result
END
ELSE
SELECT '' as result