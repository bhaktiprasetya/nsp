declare
 @@page INT = coalesce(try_convert(int, @page), 1)
,@@lim INT = COALESCE(TRY_CONVERT(INT, @RowsPerPage), 10)
,@@SUPP VARCHAR(15) = TRY_CONVERT(VARCHAR(15), NULLIF(@SUP,''))
,@@RTE VARCHAR(15) = TRY_CONVERT(VARCHAR(15), NULLIF(@RTE,''))
,@@DFR DATETIME = TRY_CONVERT(DATETIME, NULLIF(@DFR,''))
,@@DTO DATETIME = TRY_CONVERT(DATETIME, NULLIF(@DTO,''))
,@@seqfr INT,@@seqto INT,@@tot int
,@@SUP_CD varchar(max) 
,@@SUPP_PLAN varchar(max)

set @@SUP_CD = CASE WHEN LEN(@@SUPP) > 4 THEN LEFT(@@SUPP,4) else @@SUPP END
set @@SUPP_PLAN =CASE WHEN LEN(@@SUPP) > 4 THEN RIGHT(@@SUPP,1) else  null END

SELECT
    @@seqfr= ((@@page - 1) * @@lim)
  , @@seqto = @@page * @@lim
select @@tot = count(1) from tB_R_DRIVER_DATA D
JOIN (
   SELECT      
      @@SUP_CD SUP_CD 
    , @@SUPP_PLAN SUPP_PLAN
    , @@RTE RTE
    , @@DFR DFR
    , @@DTO DTO
    ) P ON 1=1
where ((P.dfr IS NULL AND P.dto IS NULL) OR  CAST(D.ARRVDATETIME AS DATE) >= CAST(P.dfr AS DATE) AND CAST(D.ARRVDATETIME AS DATE) <= CAST(P.dto AS DATE))
        AND (
        ISNULL(@@SUP_CD, '') = ''
		OR (
			P.SUP_CD = D.LOGPTCD
			)
		) 
		AND (
        ISNULL(@@SUPP_PLAN, '') = ''
		OR (
			 P.SUPP_PLAN = D.PLANTCD
			)
		) 
		AND (
		ISNULL(@@RTE, '') = ''
		OR D.RTEGRPCD LIKE '%' + @@RTE + '%'
		)
		AND (@TL_TYPE IS NULL OR D.TL_TYPE  = @TL_TYPE)
select
  ROW_NUMBER() over(order by (select 1)) seq_no
, @@tot [RowsCount]
, d.TL_TYPE
, d.DATAID
, d.RTEGRPCD
, d.RUNSEQ
, d.RTEDATE
, d.LOGPTCD
, d.PLANTCD
, d.DOCKCD
, d.ARRVDATETIME
, d.DPTDATETIME
, d.LOGPARTNERCD
, CONVERT(VARCHAR(12), d.DD_ID) PK
from TB_R_DRIVER_DATA D
JOIN (
   SELECT      
      @@SUP_CD SUP_CD 
    , @@SUPP_PLAN SUPP_PLAN
    , @@RTE RTE
    , @@DFR DFR
    , @@DTO DTO
    ) P ON 1=1
where ((P.dfr IS NULL AND P.dto IS NULL) OR  CAST(D.ARRVDATETIME AS DATE) >= CAST(P.dfr AS DATE) AND CAST(D.ARRVDATETIME AS DATE) <= CAST(P.dto AS DATE))
		AND (
        ISNULL(@@SUP_CD, '') = ''
		OR (
			P.SUP_CD = D.LOGPTCD
			)
		) 
		AND (
        ISNULL(@@SUPP_PLAN, '') = ''
		OR (
			 P.SUPP_PLAN = D.PLANTCD
			)
		) 

		AND (
		ISNULL(@@RTE, '') = ''
		OR D.RTEGRPCD LIKE '%' + @@RTE + '%'
		)
		AND (@TL_TYPE IS NULL OR D.TL_TYPE  = @TL_TYPE)
  ORDER BY D.rtedate
 OFFSET @@SEQFR ROWS
 FETCH NEXT @@lim ROWS ONLY