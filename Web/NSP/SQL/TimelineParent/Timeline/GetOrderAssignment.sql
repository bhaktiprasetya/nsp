DECLARE 
@@SUP_CD varchar(max) 
,@@SUPP_PLAN varchar(max)

set @@SUP_CD = CASE WHEN LEN(@SUP) > 4 THEN LEFT(@SUP,4) else @SUP END
set @@SUPP_PLAN =CASE WHEN LEN(@SUP) > 4 THEN RIGHT(@SUP,1) else  null END

SELECT 1 FROM (
select
  ROW_NUMBER() over(order by (select 1)) seq_no
, roa.TL_TYPE 
, roa.RTEGRPCD
, try_convert(int, roa.RUNSEQ) RUNSEQ
, roa.RTEDATE
, roa.RCVCOMPDOCKCD
, roa.SUPPCD
, roa.SUPPPLANTCD
, roa.SUPPDOCKCD
, roa.DHNDSTRTIME2
, roa.DHNDENDTIME2
, roa.UNLOADSTRDATE
, roa.UNLOADSTRTIME
, roa.UNLOADENDDATE
, roa.UNLOADENDTIME
, roa.DORDDATE
, roa.ORDDATE
, roa.ORDSEQ
, roa.PLANE
from TB_R_ORDER_ASSIGNMENT roa
join (select try_convert(datetime, nullif(@DFR,'')) dfr, try_convert(datetime, nullif(@DTO,'')) dto, 
      try_convert(varchar(15), nullif(@SUP,'')) sup, try_convert(varchar(4), nullif(@RTE,'')) rte ) x on 1=1
left join (select distinct try_convert(bigint, value) id from string_split(@IDLIST, ',') v ) v 
   on (NULLIF(@IDLIST, '') is null or v.id = roa.oa_id )
WHERE 1=1
 AND (x.RTE IS NULL OR roa.RTEGRPCD like '%' + x.RTE + '%')
 and ((x.DFR IS NULL AND x.DTO IS NULL) OR  (CAST(roa.UNLOADSTRDATE AS DATE) >= CAST(x.DFR AS DATE) AND CAST(roa.UNLOADSTRDATE AS DATE) <=  CAST(x.DTO AS DATE) AND CAST(roa.UNLOADENDDATE AS DATE) >= CAST(x.DFR AS DATE) AND CAST(roa.UNLOADENDDATE AS DATE) <= CAST(x.DTO AS DATE)))
 AND (NULLIF(@IDLIST,'') IS NULL OR v.id IS NOT NULL)
 AND (@TL_TYPE IS NULL OR roa.TL_TYPE  = @TL_TYPE)
 AND (
    ISNULL(@@SUP_CD, '') = ''
	OR (
		@@SUP_CD = roa.SUPPCD
		)
	) 
	AND (
    ISNULL(@@SUPP_PLAN, '') = ''
	OR (
			@@SUPP_PLAN = roa.SUPPPLANTCD
		)
	) 
) A 