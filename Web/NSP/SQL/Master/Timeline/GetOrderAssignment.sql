SELECT 1 FROM (
select
  ROW_NUMBER() over(order by (select 1)) seq_no
, roa.RTEGRPCD
, try_convert(int, roa.RUNSEQ) runseq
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
WHERE (@SUP IS NULL OR @SUP = roa.SUPPCD)
 AND (@RTE IS NULL OR @RTE = roa.RTEGRPCD)
 and ((@DFR IS NULL AND @DTO IS NULL) OR  roa.rtedate between @DFR AND @DTO)
) A 