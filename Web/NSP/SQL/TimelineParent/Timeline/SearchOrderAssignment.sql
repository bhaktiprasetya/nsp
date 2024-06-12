declare
 @@page INT = coalesce(try_convert(int, @page), 1)
,@@lim INT = COALESCE(TRY_CONVERT(INT, @RowsPerPage), 10)
,@@SUPP VARCHAR(15) = TRY_CONVERT(VARCHAR(15), NULLIF(@SUP,''))
,@@RTE VARCHAR(15) = TRY_CONVERT(VARCHAR(15), NULLIF(@RTE,'')) 
,@@DFR DATETIME = TRY_CONVERT(DATETIME, NULLIF(@DFR,''))
,@@DTO DATETIME = TRY_CONVERT(DATETIME, NULLIF(@DTO,''))
,@@seqfr INT
,@@seqto INT
,@@TOT INT = 0
SELECT
    @@seqfr= ((@@page - 1) * @@lim), @@seqto = @@page * @@lim
   
SELECT @@TOT=COUNT(1) FROM TB_R_ORDER_ASSIGNMENT roa
JOIN (
   SELECT
      @@SUPP SUPP 
    , @@RTE RTE
    , @@DFR DFR
    , @@DTO DTO
    ) P ON 1=1
WHERE (P.SUPP IS NULL OR P.SUPP = roa.SUPPCD)
 AND (P.RTE IS NULL OR P.RTE = roa.RTEGRPCD)
 and ((P.DFR IS NULL AND P.DTO IS NULL) OR  roa.UNLOADSTRDATE between P.DFR AND P.DTO)
 
select
  ROW_NUMBER() over(order by (select 1)) seq_no
, @@TOT [RowsCount]
, roa.TL_TYPE 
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
, try_convert(datetime, roa.ORDDATE) ORDDATE
, roa.ORDSEQ
, roa.PLANE
, CONVERT(VARCHAR(12), roa.OA_ID) PK
from TB_R_ORDER_ASSIGNMENT roa
JOIN (
   SELECT
      @@SUPP SUPP 
    , @@RTE RTE
    , @@DFR DFR
    , @@DTO DTO
    ) P ON 1=1
WHERE (P.SUPP IS NULL OR P.SUPP = roa.SUPPCD)
 AND (P.RTE IS NULL OR P.RTE = roa.RTEGRPCD)
 and ((P.DFR IS NULL AND P.DTO IS NULL) OR  roa.UNLOADSTRDATE between P.DFR AND P.DTO)
  ORDER BY roa.rtedate
  OFFSET @@SEQFR ROWS
 FETCH NEXT @@lim ROWS ONLY
 