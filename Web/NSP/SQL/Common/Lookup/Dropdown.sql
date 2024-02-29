DECLARE @@SQL NVARCHAR(MAX);
declare @@delimer varchar(1) = ';';

declare @@param_pos int = 0;
DECLARE @@pos INT = 0;
DECLARE @@len INT = 0
DECLARE @@value varchar(8000)	

	SELECT @@SQL = SYSTEM_VALUE FROM TB_M_SYSTEM WHERE SYSTEM_TYPE = 'DROPDOWN' AND SYSTEM_CD = @DROPDOWN_ID;

	IF @@SQL IS NOT NULL
	BEGIN
		WHILE CHARINDEX(@@delimer, @param, @@pos+1)>0
			BEGIN
				set @@len = CHARINDEX(@@delimer,@param, @@pos+1) - @@pos
				set @@value = SUBSTRING(@param, @@pos, @@len)
				set @@SQL  = replace(@@SQL,'{'+ CAST(@@param_pos as varchar(2)) +'}', @@value);
	
				set @@pos = CHARINDEX(@@delimer, @param, @@pos+@@len) +1
				set @@param_pos = @@param_pos+1
			END
			EXEC (@@SQL)
	END
	ELSE
		SELECT '' AS VALUE, '' AS DESCRIPTION
		
