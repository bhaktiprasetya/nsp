DECLARE 
@@SUP_CD varchar(max) 
,@@SUPP_PLAN varchar(max)

set @@SUP_CD = CASE WHEN LEN(@SUP) > 4 THEN LEFT(@SUP,4) else @SUP END
set @@SUPP_PLAN =CASE WHEN LEN(@SUP) > 4 THEN RIGHT(@SUP,1) else  null END

SELECT 1 FROM (
select
  ROW_NUMBER() over(order by (select 1)) seq_no
, d.TL_TYPE
, d.LOGPTCD
, d.PLANTCD
, d.RTEGRPCD
, d.RTEDATE
, d.RUNSEQ
, d.DOCKCD
, d.ARRVDATETIME
, d.DPTDATETIME
, d.LOGPARTNERCD
from TB_R_DRIVER_DATA d
join (select try_convert(datetime, nullif(@DFR,'')) dfr, try_convert(datetime, nullif(@DTO,'')) dto, 
      try_convert(varchar(15), @SUP) sup, try_convert(varchar(4), @RTE) rte ) x on 1=1
left join (select distinct try_convert(bigint, value) id from string_split(@IDLIST, ',') v ) v 
   on (NULLIF(@IDLIST, '') is null or v.id = d.dd_id )
where ((x.DFR IS NULL AND x.DTO is null) OR  CAST(d.ARRVDATETIME AS DATE) >= CAST(x.DFR AS DATE) AND CAST(d.ARRVDATETIME AS DATE) <= CAST(x.DTO AS DATE))
 --AND (nullif(x.SUP,'') IS NULL OR D.LOGPTCD = x.SUP)
 AND (nullif(x.RTE,'') IS NULL OR D.RTEGRPCD like '%' + x.RTE + '%')
 AND (NULLIF(@IDLIST,'') IS NULL OR v.id IS NOT NULL)
AND (
    ISNULL(@@SUP_CD, '') = ''
	OR (
		@@SUP_CD = D.LOGPTCD
		)
	) 
	AND (
    ISNULL(@@SUPP_PLAN, '') = ''
	OR (
			@@SUPP_PLAN = D.PLANTCD
		)
	) 
AND (@TL_TYPE IS NULL OR D.TL_TYPE  = @TL_TYPE)
) A 