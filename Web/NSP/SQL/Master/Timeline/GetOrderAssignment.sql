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
WHERE (x.SUP IS NULL OR x.SUP = roa.SUPPCD)
 AND (x.RTE IS NULL OR x.RTE = roa.RTEGRPCD)
 and ((x.DFR IS NULL AND x.DTO IS NULL) OR  roa.rtedate between x.DFR AND x.DTO)
) A 